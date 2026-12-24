using System.Diagnostics;
using System.Text.Json;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/tutor")]
public sealed class TutorApplicationsController : ControllerBase
{
    private static readonly HashSet<string> ReviewDecisions = new(StringComparer.Ordinal)
    {
        TutorApplicationStatuses.UnderReview,
        TutorApplicationStatuses.VerificationPending,
        TutorApplicationStatuses.MoreInformationRequired,
        TutorApplicationStatuses.Approved,
        TutorApplicationStatuses.Rejected
    };

    private readonly LampDbContext _db;
    private readonly UserManager<LampUser> _users;
    private readonly IRoleAssignmentService _roleAssignments;
    private readonly IPlatformNervousSystemBroker _platformEvents;

    public TutorApplicationsController(
        LampDbContext db,
        UserManager<LampUser> users,
        IRoleAssignmentService roleAssignments,
        IPlatformNervousSystemBroker platformEvents)
    {
        _db = db;
        _users = users;
        _roleAssignments = roleAssignments;
        _platformEvents = platformEvents;
    }

    [Authorize]
    [HttpGet("application/me")]
    [ProducesResponseType(typeof(TutorApplicationResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyApplication(CancellationToken cancellationToken)
    {
        var userId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var application = await _db.TutorApplications
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);
        if (application is null)
        {
            return NotFound(new { message = "No tutor application has been started." });
        }

        var user = await _users.FindByIdAsync(userId);
        if (user is null)
        {
            return Unauthorized();
        }

        var reviews = await _db.TutorApplicationReviews
            .AsNoTracking()
            .Where(item => item.ApplicationId == application.ApplicationId)
            .OrderByDescending(item => item.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return Ok(ToResponse(application, user, reviews.Select(ToReviewResponse).ToList()));
    }

    [Authorize]
    [HttpPut("application/me")]
    [ProducesResponseType(typeof(TutorApplicationResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> SaveMyDraft(
        [FromBody] TutorApplicationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await SaveDraftAsync(request, cancellationToken);
        return result.Result ?? Ok(result.Response);
    }

    [Authorize]
    [HttpPost("application/me/submit")]
    [ProducesResponseType(typeof(TutorApplicationResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> SubmitMyApplication(
        [FromBody] TutorApplicationRequest request,
        CancellationToken cancellationToken)
    {
        var draftResult = await SaveDraftAsync(request, cancellationToken);
        if (draftResult.Result is not null)
        {
            return draftResult.Result;
        }

        var application = draftResult.Application!;
        ValidateSubmission(application);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (!TutorApplicationPolicy.IsEditable(application.Status))
        {
            return Conflict(new { message = "This application cannot be submitted in its current state." });
        }

        var previousStatus = application.Status;
        application.Status = TutorApplicationStatuses.Submitted;
        application.SubmittedAtUtc = DateTime.UtcNow;
        application.ReviewedAtUtc = null;
        application.UpdatedAtUtc = DateTime.UtcNow;
        AddOutboxEvent(
            "TutorApplicationSubmitted",
            new { applicationId = application.ApplicationId, applicantUserId = application.UserId },
            application.ApplicationId.ToString(),
            application.Revision);
        await _db.SaveChangesAsync(cancellationToken);

        var user = await _users.FindByIdAsync(application.UserId);
        if (user is null)
        {
            return Unauthorized();
        }

        return Ok(ToResponse(application, user, new List<TutorApplicationReviewResponse>()));
    }

    [Authorize(Policy = "PlatformOwner")]
    [HttpGet("admin/applications")]
    [ProducesResponseType(typeof(List<TutorApplicationResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetApplications(
        [FromQuery] string status = "OPEN",
        CancellationToken cancellationToken = default)
    {
        var normalizedStatus = status.Trim().ToUpperInvariant();
        if (normalizedStatus != "OPEN" &&
            normalizedStatus != "ALL" &&
            !IsKnownStatus(normalizedStatus))
        {
            return BadRequest(new { message = "The requested application status is not supported." });
        }

        var query = _db.TutorApplications.AsNoTracking();
        if (normalizedStatus == "OPEN")
        {
            query = query.Where(item =>
                item.Status == TutorApplicationStatuses.Submitted ||
                item.Status == TutorApplicationStatuses.UnderReview ||
                item.Status == TutorApplicationStatuses.VerificationPending ||
                item.Status == TutorApplicationStatuses.MoreInformationRequired);
        }
        else if (normalizedStatus != "ALL")
        {
            query = query.Where(item => item.Status == normalizedStatus);
        }

        var applications = await query
            .OrderByDescending(item => item.SubmittedAtUtc)
            .ThenByDescending(item => item.UpdatedAtUtc)
            .Take(100)
            .ToListAsync(cancellationToken);
        var userIds = applications.Select(item => item.UserId).Distinct().ToList();
        var users = await _users.Users
            .Where(user => userIds.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, cancellationToken);
        if (applications.Any(application => !users.ContainsKey(application.UserId)))
        {
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                detail: "A tutor application references an unavailable account.");
        }
        var applicationIds = applications.Select(item => item.ApplicationId).ToList();
        var reviews = await _db.TutorApplicationReviews
            .AsNoTracking()
            .Where(item => applicationIds.Contains(item.ApplicationId))
            .OrderByDescending(item => item.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        var reviewsByApplication = reviews
            .GroupBy(item => item.ApplicationId)
            .ToDictionary(
                group => group.Key,
                group => group.Select(ToReviewResponse).ToList());

        return Ok(applications
            .Where(application => users.ContainsKey(application.UserId))
            .Select(application => ToResponse(
                application,
                users[application.UserId],
                reviewsByApplication.GetValueOrDefault(application.ApplicationId) ?? new List<TutorApplicationReviewResponse>()))
            .ToList());
    }

    [Authorize(Policy = "PlatformOwner")]
    [HttpPost("admin/applications/{applicationId:guid}/review")]
    [ProducesResponseType(typeof(TutorApplicationResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ReviewApplication(
        Guid applicationId,
        [FromBody] TutorApplicationReviewRequest request,
        CancellationToken cancellationToken)
    {
        var reviewerId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(reviewerId))
        {
            return Unauthorized();
        }

        var decision = request.Decision.Trim().ToUpperInvariant();
        var identityStatus = request.IdentityVerificationStatus.Trim().ToUpperInvariant();
        var qualificationStatus = request.QualificationVerificationStatus.Trim().ToUpperInvariant();
        var safeguardingStatus = request.SafeguardingVerificationStatus.Trim().ToUpperInvariant();

        if (!ReviewDecisions.Contains(decision))
        {
            ModelState.AddModelError(nameof(request.Decision), "Choose a supported review decision.");
        }
        if (!TutorVerificationStatuses.IsValid(identityStatus))
        {
            ModelState.AddModelError(nameof(request.IdentityVerificationStatus), "Choose PENDING, VERIFIED, or FAILED.");
        }
        if (!TutorVerificationStatuses.IsValid(qualificationStatus))
        {
            ModelState.AddModelError(nameof(request.QualificationVerificationStatus), "Choose PENDING, VERIFIED, or FAILED.");
        }
        if (!TutorVerificationStatuses.IsValid(safeguardingStatus))
        {
            ModelState.AddModelError(nameof(request.SafeguardingVerificationStatus), "Choose PENDING, VERIFIED, or FAILED.");
        }
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var application = await _db.TutorApplications
            .SingleOrDefaultAsync(item => item.ApplicationId == applicationId, cancellationToken);
        if (application is null)
        {
            return NotFound(new { message = "Tutor application not found." });
        }
        if (TutorApplicationPolicy.IsFinal(application.Status))
        {
            return Conflict(new { message = "A final application decision has already been recorded." });
        }
        if (!TutorApplicationPolicy.IsReviewable(application.Status))
        {
            return Conflict(new { message = "Only submitted tutor applications can be reviewed." });
        }
        if (decision == TutorApplicationStatuses.Approved &&
            !TutorApplicationPolicy.CanApproveFromStatus(application.Status))
        {
            return Conflict(new { message = "The applicant must resubmit requested information before approval." });
        }
        if (decision == TutorApplicationStatuses.Approved &&
            !TutorApplicationPolicy.CanApprove(
                application.SafeguardingDeclarationAccepted,
                identityStatus,
                qualificationStatus,
                safeguardingStatus))
        {
            return Conflict(new
            {
                message = "Approval requires verified identity, qualifications, and safeguarding review, plus the applicant's safeguarding declaration."
            });
        }

        var applicant = await _users.FindByIdAsync(application.UserId);
        if (applicant is null)
        {
            return Conflict(new { message = "The applicant account no longer exists." });
        }

        var expectedRevision = application.Revision;
        var reviewId = Guid.NewGuid();
        var reviewedAtUtc = DateTime.UtcNow;
        var correlationId = Activity.Current?.TraceId.ToString() ?? HttpContext.TraceIdentifier;
        var strategy = _db.Database.CreateExecutionStrategy();
        try
        {
            await strategy.ExecuteInTransactionAsync(
                _db,
                operation: async (context, token) =>
                {
                    context.ChangeTracker.Clear();
                    application = await context.TutorApplications
                        .SingleOrDefaultAsync(item => item.ApplicationId == applicationId, token)
                        ?? throw new DbUpdateConcurrencyException("The tutor application no longer exists.");
                    if (application.Revision != expectedRevision)
                    {
                        throw new DbUpdateConcurrencyException("The tutor application changed during review.");
                    }

                    applicant = await _users.FindByIdAsync(application.UserId)
                        ?? throw new DbUpdateConcurrencyException("The applicant account no longer exists.");
                    var previousStatus = application.Status;
                    application.Status = decision;
                    application.Revision++;
                    application.IdentityVerificationStatus = identityStatus;
                    application.QualificationVerificationStatus = qualificationStatus;
                    application.SafeguardingVerificationStatus = safeguardingStatus;
                    application.UpdatedAtUtc = reviewedAtUtc;
                    application.ReviewedAtUtc = reviewedAtUtc;

                    if (decision == TutorApplicationStatuses.Approved)
                    {
                        await _roleAssignments.GrantTutorRoleAsync(application.UserId, reviewerId, token);
                    }

                    context.TutorApplicationReviews.Add(new TutorApplicationReviewEntity
                    {
                        ReviewId = reviewId,
                        ApplicationId = application.ApplicationId,
                        ReviewedByUserId = reviewerId,
                        PreviousStatus = previousStatus,
                        Decision = decision,
                        IdentityVerificationStatus = identityStatus,
                        QualificationVerificationStatus = qualificationStatus,
                        SafeguardingVerificationStatus = safeguardingStatus,
                        Notes = request.Notes.Trim(),
                        CorrelationId = correlationId,
                        CreatedAtUtc = reviewedAtUtc
                    });
                    AddOutboxEvent(
                        "TutorApplicationReviewed",
                        new { applicationId = application.ApplicationId, applicantUserId = application.UserId, decision, reviewerId },
                        application.ApplicationId.ToString(),
                        application.Revision);

                    await context.SaveChangesAsync(acceptAllChangesOnSuccess: false, token);
                },
                verifySucceeded: (context, token) => context.TutorApplicationReviews
                    .AsNoTracking()
                    .AnyAsync(item => item.ReviewId == reviewId, token),
                cancellationToken: cancellationToken);
            _db.ChangeTracker.AcceptAllChanges();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "Another owner updated this application. Refresh the review queue and try again." });
        }

        var reviews = await _db.TutorApplicationReviews
            .AsNoTracking()
            .Where(item => item.ApplicationId == application.ApplicationId)
            .OrderByDescending(item => item.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        return Ok(ToResponse(application, applicant, reviews.Select(ToReviewResponse).ToList()));
    }

    private async Task<DraftSaveResult> SaveDraftAsync(
        TutorApplicationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetAuthenticatedUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return new DraftSaveResult(Unauthorized(), null, null);
        }

        var user = await _users.FindByIdAsync(userId);
        if (user is null)
        {
            return new DraftSaveResult(Unauthorized(), null, null);
        }
        if (user.AccountStatus != IdentityStatusCodes.Active)
        {
            return new DraftSaveResult(Forbid(), null, null);
        }
        if (!string.IsNullOrWhiteSpace(request.IntroductionVideoUrl) &&
            (!Uri.TryCreate(request.IntroductionVideoUrl, UriKind.Absolute, out var videoUri) ||
             videoUri.Scheme != Uri.UriSchemeHttps ||
             string.IsNullOrWhiteSpace(videoUri.Host)))
        {
            ModelState.AddModelError(nameof(request.IntroductionVideoUrl), "The introduction video must use a secure HTTPS URL.");
        }

        var subjects = NormalizeItems(request.Subjects, nameof(request.Subjects), 120);
        var grades = NormalizeItems(request.GradeLevels, nameof(request.GradeLevels), 80);
        var curricula = NormalizeItems(request.Curricula, nameof(request.Curricula), 80);
        var languages = NormalizeItems(request.TeachingLanguages, nameof(request.TeachingLanguages), 80);
        if (!ModelState.IsValid)
        {
            return new DraftSaveResult(ValidationProblem(ModelState), null, null);
        }

        var application = await _db.TutorApplications
            .SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);
        var isNewApplication = application is null;
        if (application is null)
        {
            application = new TutorApplicationEntity { UserId = userId };
            _db.TutorApplications.Add(application);
        }
        else if (!TutorApplicationPolicy.IsEditable(application.Status))
        {
            return new DraftSaveResult(
                Conflict(new { message = "This application cannot be edited in its current state." }),
                null,
                null);
        }

        application.PhoneNumber = request.PhoneNumber.Trim();
        application.Country = request.Country.Trim();
        application.Region = request.Region.Trim();
        application.PreferredLanguage = request.PreferredLanguage.Trim();
        application.QualificationsText = request.QualificationsText.Trim();
        application.SubjectsJson = JsonSerializer.Serialize(subjects);
        application.GradeLevelsJson = JsonSerializer.Serialize(grades);
        application.CurriculaJson = JsonSerializer.Serialize(curricula);
        application.TeachingLanguagesJson = JsonSerializer.Serialize(languages);
        application.ExperienceYears = request.ExperienceYears;
        application.TeachingStyle = request.TeachingStyle.Trim();
        application.ProfessionalIntroduction = request.ProfessionalIntroduction.Trim();
        application.IntroductionVideoUrl = string.IsNullOrWhiteSpace(request.IntroductionVideoUrl)
            ? null
            : request.IntroductionVideoUrl.Trim();
        application.SafeguardingDeclarationAccepted = request.SafeguardingDeclarationAccepted;
        application.UpdatedAtUtc = DateTime.UtcNow;
        if (!isNewApplication)
        {
            application.Revision++;
        }
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new DraftSaveResult(
                Conflict(new { message = "Another request updated this application. Reload it before saving again." }),
                null,
                null);
        }

        return new DraftSaveResult(null, application, ToResponse(application, user, new List<TutorApplicationReviewResponse>()));
    }

    private void ValidateSubmission(TutorApplicationEntity application)
    {
        if (application.PhoneNumber.Length < 7)
        {
            ModelState.AddModelError(nameof(application.PhoneNumber), "Enter a valid contact number.");
        }
        if (string.IsNullOrWhiteSpace(application.Country))
        {
            ModelState.AddModelError(nameof(application.Country), "Country is required.");
        }
        if (string.IsNullOrWhiteSpace(application.Region))
        {
            ModelState.AddModelError(nameof(application.Region), "Residential region is required.");
        }
        if (string.IsNullOrWhiteSpace(application.PreferredLanguage))
        {
            ModelState.AddModelError(nameof(application.PreferredLanguage), "Preferred communication language is required.");
        }
        if (string.IsNullOrWhiteSpace(application.QualificationsText))
        {
            ModelState.AddModelError(nameof(application.QualificationsText), "Add your qualification details.");
        }
        if (JsonSerializer.Deserialize<List<string>>(application.SubjectsJson)?.Count is not > 0)
        {
            ModelState.AddModelError(nameof(application.SubjectsJson), "Select at least one subject.");
        }
        if (JsonSerializer.Deserialize<List<string>>(application.GradeLevelsJson)?.Count is not > 0)
        {
            ModelState.AddModelError(nameof(application.GradeLevelsJson), "Select at least one grade level.");
        }
        if (JsonSerializer.Deserialize<List<string>>(application.CurriculaJson)?.Count is not > 0)
        {
            ModelState.AddModelError(nameof(application.CurriculaJson), "Select at least one curriculum.");
        }
        if (JsonSerializer.Deserialize<List<string>>(application.TeachingLanguagesJson)?.Count is not > 0)
        {
            ModelState.AddModelError(nameof(application.TeachingLanguagesJson), "Select at least one teaching language.");
        }
        if (string.IsNullOrWhiteSpace(application.TeachingStyle))
        {
            ModelState.AddModelError(nameof(application.TeachingStyle), "Describe your teaching style.");
        }
        if (application.ProfessionalIntroduction.Length < 40)
        {
            ModelState.AddModelError(nameof(application.ProfessionalIntroduction), "Provide an introduction of at least 40 characters.");
        }
        if (!application.SafeguardingDeclarationAccepted)
        {
            ModelState.AddModelError(nameof(application.SafeguardingDeclarationAccepted), "Accept the safeguarding declaration to submit.");
        }
    }

    private List<string> NormalizeItems(IEnumerable<string>? values, string fieldName, int maxLength)
    {
        var normalized = new List<string>();
        foreach (var value in values ?? Array.Empty<string>())
        {
            var item = value?.Trim() ?? string.Empty;
            if (item.Length == 0 || item.Length > maxLength)
            {
                ModelState.AddModelError(fieldName, $"Each value must contain 1 to {maxLength} characters.");
                continue;
            }

            if (!normalized.Contains(item, StringComparer.OrdinalIgnoreCase))
            {
                normalized.Add(item);
            }
        }

        return normalized;
    }

    private void AddOutboxEvent(
        string eventType,
        object payload,
        string aggregateId,
        long aggregateSequence)
    {
        _platformEvents.EnqueueEvent(
            eventType,
            payload,
            Activity.Current?.TraceId.ToString() ?? HttpContext.TraceIdentifier,
            aggregateId,
            aggregateSequence);
    }

    private static bool IsKnownStatus(string status) =>
        status is TutorApplicationStatuses.Draft or
            TutorApplicationStatuses.Submitted or
            TutorApplicationStatuses.UnderReview or
            TutorApplicationStatuses.VerificationPending or
            TutorApplicationStatuses.MoreInformationRequired or
            TutorApplicationStatuses.Approved or
            TutorApplicationStatuses.Rejected;

    private static TutorApplicationResponse ToResponse(
        TutorApplicationEntity application,
        LampUser user,
        List<TutorApplicationReviewResponse> reviews) =>
        new()
        {
            ApplicationId = application.ApplicationId,
            UserId = application.UserId,
            ApplicantName = user.DisplayName,
            ApplicantEmail = user.Email ?? string.Empty,
            Status = application.Status,
            PhoneNumber = application.PhoneNumber,
            Country = application.Country,
            Region = application.Region,
            PreferredLanguage = application.PreferredLanguage,
            QualificationsText = application.QualificationsText,
            Subjects = JsonSerializer.Deserialize<List<string>>(application.SubjectsJson) ?? new(),
            GradeLevels = JsonSerializer.Deserialize<List<string>>(application.GradeLevelsJson) ?? new(),
            Curricula = JsonSerializer.Deserialize<List<string>>(application.CurriculaJson) ?? new(),
            TeachingLanguages = JsonSerializer.Deserialize<List<string>>(application.TeachingLanguagesJson) ?? new(),
            ExperienceYears = application.ExperienceYears,
            TeachingStyle = application.TeachingStyle,
            ProfessionalIntroduction = application.ProfessionalIntroduction,
            IntroductionVideoUrl = application.IntroductionVideoUrl,
            SafeguardingDeclarationAccepted = application.SafeguardingDeclarationAccepted,
            IdentityVerificationStatus = application.IdentityVerificationStatus,
            QualificationVerificationStatus = application.QualificationVerificationStatus,
            SafeguardingVerificationStatus = application.SafeguardingVerificationStatus,
            CreatedAtUtc = application.CreatedAtUtc,
            UpdatedAtUtc = application.UpdatedAtUtc,
            SubmittedAtUtc = application.SubmittedAtUtc,
            ReviewedAtUtc = application.ReviewedAtUtc,
            Reviews = reviews
        };

    private static TutorApplicationReviewResponse ToReviewResponse(TutorApplicationReviewEntity review) =>
        new()
        {
            ReviewId = review.ReviewId,
            ReviewedByUserId = review.ReviewedByUserId,
            PreviousStatus = review.PreviousStatus,
            Decision = review.Decision,
            IdentityVerificationStatus = review.IdentityVerificationStatus,
            QualificationVerificationStatus = review.QualificationVerificationStatus,
            SafeguardingVerificationStatus = review.SafeguardingVerificationStatus,
            Notes = review.Notes,
            CorrelationId = review.CorrelationId,
            CreatedAtUtc = review.CreatedAtUtc
        };

    private sealed record DraftSaveResult(
        IActionResult? Result,
        TutorApplicationEntity? Application,
        TutorApplicationResponse? Response);
}
