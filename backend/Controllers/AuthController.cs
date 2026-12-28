using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.Json;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/auth")]
[EnableRateLimiting("authentication")]
public sealed class AuthController : ControllerBase
{
    private const string RefreshCookieName = "lamp_refresh";
    private readonly UserManager<LampUser> _userManager;
    private readonly SignInManager<LampUser> _signInManager;
    private readonly LampDbContext _db;
    private readonly IAccessTokenService _accessTokens;
    private readonly JwtAuthOptions _options;
    private readonly IHostEnvironment _environment;
    private readonly IRoleAssignmentService _roleAssignments;
    private readonly ISecurityAuditService _securityAudit;
    private readonly ICurriculumCatalogueService _curriculumCatalogue;
    private readonly TimeProvider _timeProvider;
    private readonly IPlatformNervousSystemBroker _platformEvents;
    private readonly IEmailOutbox _emailOutbox;
    private readonly EmailOptions _emailOptions;
    private static readonly HashSet<string> AllowedOrigins = new(StringComparer.OrdinalIgnoreCase)
    {
        "https://www.lampofwisdom.com",
        "https://lampofwisdom.com",
        "https://lamp-wisdom-frontend-staging.up.railway.app"
    };

    public AuthController(
        UserManager<LampUser> userManager,
        SignInManager<LampUser> signInManager,
        LampDbContext db,
        IAccessTokenService accessTokens,
        JwtAuthOptions options,
        IHostEnvironment environment,
        IRoleAssignmentService roleAssignments,
        ISecurityAuditService securityAudit,
        ICurriculumCatalogueService curriculumCatalogue,
        TimeProvider timeProvider,
        IPlatformNervousSystemBroker platformEvents,
        IEmailOutbox emailOutbox,
        EmailOptions emailOptions)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
        _accessTokens = accessTokens;
        _options = options;
        _environment = environment;
        _roleAssignments = roleAssignments;
        _securityAudit = securityAudit;
        _curriculumCatalogue = curriculumCatalogue;
        _timeProvider = timeProvider;
        _platformEvents = platformEvents;
        _emailOutbox = emailOutbox;
        _emailOptions = emailOptions;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(RegistrationResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var requestedRole = request.Role?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(requestedRole))
        {
            requestedRole = PlatformRoleCodes.Learner;
        }

        if (requestedRole != PlatformRoleCodes.Learner &&
            requestedRole != PlatformRoleCodes.ParentGuardian &&
            requestedRole != PlatformRoleCodes.Teacher &&
            requestedRole != PlatformRoleCodes.Tutor &&
            requestedRole != PlatformRoleCodes.Principal)
        {
            return BadRequest(new { code = "ROLE_NOT_PUBLICLY_REGISTERABLE", message = "This role cannot be requested through public registration." });
        }

        if (requestedRole != PlatformRoleCodes.Learner)
        {
            if (string.IsNullOrWhiteSpace(request.InstitutionName) &&
                requestedRole is PlatformRoleCodes.Teacher or PlatformRoleCodes.Principal)
            {
                ModelState.AddModelError(nameof(request.InstitutionName), "Institution name is required for this role.");
                return ValidationProblem(ModelState);
            }

            var existing = await _userManager.FindByEmailAsync(request.Email.Trim());
            if (existing is not null)
            {
                return Conflict(new { code = "EMAIL_ALREADY_REGISTERED", message = "An account already exists for this email address." });
            }

            var roleUser = new LampUser
            {
                UserName = request.Email.Trim(),
                Email = request.Email.Trim(),
                DisplayName = request.Name.Trim(),
                PlatformRole = requestedRole,
                AccountStatus = IdentityStatusCodes.PendingVerification,
                EmailConfirmed = false,
                Grade = requestedRole == PlatformRoleCodes.ParentGuardian ? "PARENT_GUARDIAN" : null,
                School = string.IsNullOrWhiteSpace(request.InstitutionName) ? null : request.InstitutionName.Trim(),
                Curriculum = "N/A",
                SubjectsJson = "[]",
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.UserRoleAssignments.Add(new UserRoleAssignmentEntity
            {
                UserId = roleUser.Id,
                RoleId = IdentityCatalog.RoleIdFor(PlatformRoleCodes.Learner),
                Status = IdentityStatusCodes.Active,
                LegacyRoleCode = "learner",
                EffectiveAtUtc = _timeProvider.GetUtcNow().UtcDateTime
            });

            var requestedAssignment = new UserRoleAssignmentEntity
            {
                UserId = roleUser.Id,
                RoleId = IdentityCatalog.RoleIdFor(requestedRole),
                Status = IdentityStatusCodes.PendingApproval,
                LegacyRoleCode = requestedRole,
                EffectiveAtUtc = _timeProvider.GetUtcNow().UtcDateTime
            };
            _db.UserRoleAssignments.Add(requestedAssignment);
            _db.RoleAssignmentApprovals.Add(new RoleAssignmentApprovalEntity
            {
                AssignmentId = requestedAssignment.AssignmentId,
                RequestedByUserId = roleUser.Id,
                Status = IdentityStatusCodes.PendingApproval,
                DecisionReason = $"PUBLIC_REGISTRATION role={requestedRole}; institution={request.InstitutionName?.Trim()}; phone={request.PhoneNumber?.Trim()}; relationship={request.Relationship?.Trim()}; learnerEmail={request.LinkedLearnerEmail?.Trim()}",
                RequestedAtUtc = DateTime.UtcNow
            });

            await IssueSecurityTokenAsync(roleUser, "email-verification", TimeSpan.FromHours(24), saveChanges: false);
            var roleResult = await _userManager.CreateAsync(roleUser, request.Password);
            if (!roleResult.Succeeded)
            {
                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }
                return ValidationProblem(ModelState);
            }

            await _db.SaveChangesAsync();
            await _securityAudit.RecordAsync(
                "account.registration",
                "SUCCEEDED",
                Request.Path.Value ?? "api/v1/auth/register",
                targetUserId: roleUser.Id);

            var roleMessage = requestedRole switch
            {
                PlatformRoleCodes.ParentGuardian => "Account created. Verify your email, then link a learner to activate your parent/guardian workspace.",
                PlatformRoleCodes.Teacher => "Account created. Verify your email. Your principal or school administrator must enroll you in an institution.",
                PlatformRoleCodes.Tutor => "Account created. Verify your email, sign in, then submit your tutor application for review.",
                PlatformRoleCodes.Principal => "Account created. Verify your email. A platform administrator must approve your institution workspace.",
                _ => "Account created. Verify your email."
            };

            return StatusCode(StatusCodes.Status201Created,
                new RegistrationResponse(roleUser.Id, roleUser.AccountNumber, roleMessage, true, "PENDING_ROLE_APPROVAL"));
        }

        if (request.Subjects is { Count: > 0 })
        {
            ModelState.AddModelError(nameof(request.Subjects), "Submit authoritative curriculum subject IDs; free-text subject names are not accepted.");
            return ValidationProblem(ModelState);
        }

        if (request.SubjectIds is null ||
            request.SubjectIds.Count > 20 ||
            request.SubjectIds.Any(subjectId => string.IsNullOrWhiteSpace(subjectId) || subjectId.Length > 180) ||
            request.SubjectIds.Distinct(StringComparer.Ordinal).Count() != request.SubjectIds.Count)
        {
            ModelState.AddModelError(nameof(request.SubjectIds), "Subject IDs must be distinct official catalogue IDs, with at most 20 selections.");
            return ValidationProblem(ModelState);
        }

        var countryCode = request.CountryCode?.Trim().ToUpperInvariant();
        var frameworkId = request.FrameworkId?.Trim();
        var localGradeLabel = request.Grade?.Trim();
        if (string.IsNullOrWhiteSpace(countryCode) ||
            string.IsNullOrWhiteSpace(frameworkId) ||
            string.IsNullOrWhiteSpace(localGradeLabel))
        {
            return BadRequest(new
            {
                code = "COUNTRY_AND_FRAMEWORK_REQUIRED",
                message = "Select the country where the learner attends school and the learner's actual curriculum framework, and provide a local grade or stage."
            });
        }

        var pathway = await _curriculumCatalogue.ValidatePathwayAsync(
            countryCode,
            frameworkId,
            request.StageId,
            localGradeLabel,
            request.AcademicYear,
            request.InstitutionId,
            HttpContext.RequestAborted);
        if (!pathway.IsValid)
        {
            return Conflict(new { code = pathway.ErrorCode, message = pathway.Message });
        }

        IReadOnlyList<CurriculumSubjectRecordEntity> selectedSubjects = Array.Empty<CurriculumSubjectRecordEntity>();
        var pathwayStatus = "PENDING_VERIFICATION";
        if (pathway.OfficialEnrollmentAvailable)
        {
            if (request.SubjectIds.Count == 0)
            {
                return Conflict(new
                {
                    code = "OFFICIAL_SUBJECTS_REQUIRED",
                    message = "Select the official subjects for the verified framework stage before completing learner registration."
                });
            }

            var selection = await _curriculumCatalogue.ValidateFrameworkSelectionAsync(
                pathway,
                request.AcademicYear,
                request.SubjectIds,
                request.InstitutionId,
                HttpContext.RequestAborted);
            if (!selection.IsValid)
            {
                return Conflict(new { code = selection.ErrorCode, message = selection.Message });
            }

            selectedSubjects = selection.Subjects;
            pathwayStatus = "PENDING_VERIFICATION";
        }
        else if (request.SubjectIds.Count > 0)
        {
            return Conflict(new
            {
                code = "CURRICULUM_NOT_VERIFIED",
                message = "This framework or stage is awaiting verification. No subject can be enrolled as official until its catalogue is approved."
            });
        }

        var user = new LampUser
        {
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            DisplayName = request.Name.Trim(),
            PlatformRole = "learner",
            AccountStatus = IdentityStatusCodes.PendingVerification,
            EmailConfirmed = false,
            Grade = localGradeLabel,
            School = request.School?.Trim(),
            Curriculum = pathway.Framework!.FrameworkCode,
            SubjectsJson = "[]",
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.UserRoleAssignments.Add(new UserRoleAssignmentEntity
        {
            UserId = user.Id,
            RoleId = IdentityCatalog.RoleIdFor(PlatformRoleCodes.Learner),
            Status = IdentityStatusCodes.Active,
            LegacyRoleCode = "learner",
            EffectiveAtUtc = _timeProvider.GetUtcNow().UtcDateTime
        });
        var enrollmentDate = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        _db.Set<LearnerCurriculumPathwayEntity>().Add(new LearnerCurriculumPathwayEntity
        {
            LearnerId = user.Id,
            CountryCode = pathway.Jurisdiction!.CountryCode,
            InstitutionId = request.InstitutionId,
            FrameworkId = pathway.Framework!.FrameworkId,
            StageId = pathway.Stage?.StageId,
            LocalGradeLabel = localGradeLabel,
            AcademicYear = request.AcademicYear,
            CurriculumVersion = pathway.Framework!.CurriculumVersion,
            Status = pathwayStatus,
            EffectiveFrom = enrollmentDate,
            CreatedAtUtc = _timeProvider.GetUtcNow().UtcDateTime
        });
        await IssueSecurityTokenAsync(user, "email-verification", TimeSpan.FromHours(24), saveChanges: false);

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }

            return ValidationProblem(ModelState);
        }

        if (selectedSubjects.Count > 0)
        {
            var subjectIds = selectedSubjects.Select(subject => subject.SubjectId).ToArray();
            var homeLanguage = selectedSubjects.FirstOrDefault(subject =>
                subject.LanguageLevel == "Home Language");
            var firstAdditional = selectedSubjects.FirstOrDefault(subject =>
                subject.LanguageLevel == "First Additional Language");

            var selection = new LearnerSubjectSelectionEntity
            {
                LearnerId = user.Id,
                CountryCode = countryCode,
                InstitutionId = request.InstitutionId,
                InstitutionName = request.School?.Trim(),
                FrameworkId = pathway.Framework!.FrameworkId,
                StageId = pathway.Stage?.StageId,
                AcademicPathway = "GENERAL",
                AcademicYear = request.AcademicYear,
                SubjectIdsJson = JsonSerializer.Serialize(subjectIds),
                HomeLanguageSubjectId = homeLanguage?.SubjectId,
                FirstAdditionalLanguageSubjectId = firstAdditional?.SubjectId,
                PreferredCommunicationLanguage = "English",
                Status = "LEARNER_SELECTED",
                EffectiveFrom = enrollmentDate,
                SubmittedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            };
            _db.LearnerSubjectSelections.Add(selection);
            _db.LearnerAcademicProfiles.Add(new LearnerAcademicProfileEntity
            {
                LearnerId = user.Id,
                CountryCode = countryCode,
                InstitutionId = request.InstitutionId,
                InstitutionName = request.School?.Trim(),
                InstitutionVerificationStatus = request.InstitutionId is null ? "NOT_VERIFIED" : "PENDING_VERIFICATION",
                FrameworkId = pathway.Framework!.FrameworkId,
                StageId = pathway.Stage?.StageId,
                AcademicPathway = "GENERAL",
                AcademicYear = request.AcademicYear,
                HomeLanguageSubjectId = homeLanguage?.SubjectId ?? string.Empty,
                FirstAdditionalLanguageSubjectId = firstAdditional?.SubjectId ?? string.Empty,
                PreferredCommunicationLanguage = "English",
                Status = "LEARNER_SELECTED",
                ActiveSelectionId = selection.SelectionId,
                EffectiveFrom = enrollmentDate,
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();
        }

        await _securityAudit.RecordAsync(
            "account.registration",
            "SUCCEEDED",
            Request.Path.Value ?? "api/v1/auth/register",
            targetUserId: user.Id);
        return StatusCode(StatusCodes.Status201Created,
            new RegistrationResponse(
                user.Id,
                user.AccountNumber,
                pathwayStatus == "ACTIVE"
                    ? "Registration received. Verify your email before signing in."
                    : "Registration received. Verify your email before signing in. Your curriculum pathway is awaiting verification; no official subject enrolments were created.",
                true,
                pathwayStatus));
    }

    private static bool TryParseGradeNumber(string? grade, out int gradeNumber)
    {
        gradeNumber = 0;
        if (string.IsNullOrWhiteSpace(grade))
        {
            return false;
        }

        var value = grade.Trim();
        if (value.StartsWith("Grade ", StringComparison.OrdinalIgnoreCase))
        {
            value = value["Grade ".Length..].Trim();
        }

        return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out gradeNumber) &&
               gradeNumber is >= 4 and <= 12;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var identifier = (request.Identifier ?? request.Email ?? string.Empty).Trim();
        if (identifier.Length == 0)
        {
            return Unauthorized(new { message = "Invalid account or password." });
        }

        var normalizedEmail = _userManager.NormalizeEmail(identifier);
        var normalizedAccountNumber = identifier.ToUpperInvariant();
        var matchingUsers = await _userManager.Users
            .Where(item =>
                item.NormalizedEmail == normalizedEmail ||
                item.AccountNumber == normalizedAccountNumber ||
                item.PhoneNumber == identifier)
            .Take(2)
            .ToListAsync();
        if (matchingUsers.Count != 1)
        {
            await _securityAudit.RecordAsync(
                "authentication.login",
                "DENIED",
                Request.Path.Value ?? "api/v1/auth/login",
                reason: "Invalid credentials or ambiguous account identifier.");
            return Unauthorized(new { message = "Invalid account or password." });
        }

        var user = matchingUsers[0];
        var passwordResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!passwordResult.Succeeded)
        {
            await _securityAudit.RecordAsync(
                "authentication.login",
                "DENIED",
                Request.Path.Value ?? "api/v1/auth/login",
                targetUserId: user.Id,
                reason: "Credentials were rejected.");
            return Unauthorized(new { message = "Invalid account or password." });
        }

        if (!user.EmailConfirmed ||
            user.AccountStatus != IdentityStatusCodes.Active ||
            await _userManager.IsLockedOutAsync(user))
        {
            await _securityAudit.RecordAsync(
                "authentication.login",
                "DENIED",
                Request.Path.Value ?? "api/v1/auth/login",
                targetUserId: user.Id,
                reason: "Account is not active or verified.");
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "This account is pending verification or unavailable." });
        }

        var workspaces = await _roleAssignments.GetAvailableWorkspacesAsync(user.Id, HttpContext.RequestAborted);
        if (workspaces.Count == 0)
        {
            await _securityAudit.RecordAsync(
                "authentication.login",
                "DENIED",
                Request.Path.Value ?? "api/v1/auth/login",
                targetUserId: user.Id,
                reason: "No active authorised workspace is available.");
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "No active authorised workspace is available for this account." });
        }

        var requiresEnrollment = workspaces.Any(workspace => workspace.RequiresMfa) && !user.TwoFactorEnabled;
        if (requiresEnrollment || user.TwoFactorEnabled)
        {
            var purpose = requiresEnrollment ? "mfa-enrollment" : "mfa-login";
            var challengeToken = await CreateMfaChallengeAsync(
                user,
                purpose,
                workspaces.FirstOrDefault(workspace => workspace.RequiresMfa)?.AssignmentId,
                request.RememberDevice);
            await _securityAudit.RecordAsync(
                requiresEnrollment ? "mfa.enrollment.required" : "mfa.challenge.issued",
                "SUCCEEDED",
                Request.Path.Value ?? "api/v1/auth/login",
                targetUserId: user.Id);
            return Accepted(new MfaChallengeResponse(challengeToken, requiresEnrollment));
        }

        return Ok(await CreateLoginSessionAsync(user, workspaces[0], workspaces, request.RememberDevice, null));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Refresh()
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        if (!Request.Cookies.TryGetValue(RefreshCookieName, out var presentedToken) ||
            string.IsNullOrWhiteSpace(presentedToken))
        {
            return NoContent();
        }

        var tokenHash = HashToken(presentedToken);
        var storedToken = await _db.RefreshTokens
            .SingleOrDefaultAsync(token => token.TokenHash == tokenHash);
        var now = _timeProvider.GetUtcNow().UtcDateTime;

        if (storedToken is null || storedToken.ExpiresAtUtc <= now)
        {
            ClearRefreshCookie();
            return Unauthorized(new { message = "The refresh session is invalid or expired." });
        }

        if (storedToken.RevokedAtUtc is not null)
        {
            await RevokeSessionAsync(storedToken.SessionId, now, "refresh-token-reuse");
            await _securityAudit.RecordAsync(
                "authentication.refresh",
                "DENIED",
                Request.Path.Value ?? "api/v1/auth/refresh",
                targetUserId: storedToken.UserId,
                reason: "A previously rotated refresh token was reused; the session was revoked.");
            ClearRefreshCookie();
            return Unauthorized(new { message = "The refresh session has already been used." });
        }

        storedToken.RevokedAtUtc = now;
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            _db.Entry(storedToken).State = EntityState.Detached;
            await RevokeSessionAsync(storedToken.SessionId, now, "refresh-token-reuse");
            await _securityAudit.RecordAsync(
                "authentication.refresh",
                "DENIED",
                Request.Path.Value ?? "api/v1/auth/refresh",
                targetUserId: storedToken.UserId,
                reason: "Concurrent refresh detected; the session was revoked.");
            ClearRefreshCookie();
            return Unauthorized(new { message = "The refresh session has already been used." });
        }

        var user = await _userManager.FindByIdAsync(storedToken.UserId);
        if (user is null ||
            !user.EmailConfirmed ||
            user.AccountStatus != IdentityStatusCodes.Active ||
            await _userManager.IsLockedOutAsync(user))
        {
            ClearRefreshCookie();
            return Unauthorized(new { message = "The account is unavailable." });
        }

        var workspaces = await _roleAssignments.GetAvailableWorkspacesAsync(user.Id, HttpContext.RequestAborted);
        var workspace = storedToken.RoleAssignmentId is null
            ? workspaces.FirstOrDefault()
            : workspaces.SingleOrDefault(item => item.AssignmentId == storedToken.RoleAssignmentId);
        if (workspace is null ||
            (workspace.RequiresMfa &&
             (storedToken.MfaVerifiedAtUtc is null || storedToken.MfaVerifiedAtUtc < now.AddHours(-8))))
        {
            ClearRefreshCookie();
            await _securityAudit.RecordAsync(
                "authentication.refresh",
                "DENIED",
                Request.Path.Value ?? "api/v1/auth/refresh",
                targetUserId: user.Id,
                reason: "The active role assignment or MFA verification is no longer valid.");
            return Unauthorized(new { message = "Sign in again to continue." });
        }

        return Ok(await CreateLoginSessionAsync(
            user,
            workspace,
            workspaces,
            storedToken.RememberDevice,
            storedToken.MfaVerifiedAtUtc,
            storedToken.SessionId));
    }

    [AllowAnonymous]
    [HttpPost("email-verification/request")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> RequestEmailVerification([FromBody] EmailVerificationRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is not null && !user.EmailConfirmed)
        {
            await IssueSecurityTokenAsync(user, "email-verification", TimeSpan.FromHours(24));
        }

        return Accepted(new { message = "If the account requires verification, instructions have been queued." });
    }

    [AllowAnonymous]
    [HttpPost("email-verification/confirm")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ConfirmEmailVerification([FromBody] SecurityTokenRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var now = DateTime.UtcNow;
        var tokenHash = HashToken(request.Token);
        var securityToken = await _db.AccountSecurityTokens
            .SingleOrDefaultAsync(token =>
                token.TokenHash == tokenHash &&
                token.Purpose == "email-verification" &&
                token.UsedAtUtc == null &&
                token.ExpiresAtUtc > now);

        if (securityToken is null)
        {
            return BadRequest(new { message = "The verification token is invalid or expired." });
        }

        var user = await _userManager.FindByIdAsync(securityToken.UserId);
        if (user is null)
        {
            return BadRequest(new { message = "The verification token is invalid or expired." });
        }

        securityToken.UsedAtUtc = now;
        user.EmailConfirmed = true;
        user.AccountStatus = IdentityStatusCodes.Active;
        await _emailOutbox.EnqueueAsync(new EmailEnqueueRequest(
            EmailOutboxService.IdempotencyKey("account.welcome", securityToken.TokenHash),
            EmailSenderKeys.NoReply,
            "account.welcome",
            "ESSENTIAL",
            new EmailTemplateData(user.Email ?? string.Empty, FirstName(user.DisplayName))),
            HttpContext.RequestAborted);
        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }

            return ValidationProblem(ModelState);
        }
        await _securityAudit.RecordAsync(
            "account.email_verification",
            "SUCCEEDED",
            Request.Path.Value ?? "api/v1/auth/email-verification/confirm",
            targetUserId: user.Id);
        return Ok(new { message = "Email verified successfully." });
    }

    [AllowAnonymous]
    [HttpPost("password-recovery/request")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> RequestPasswordRecovery([FromBody] EmailVerificationRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is not null)
        {
            await IssueSecurityTokenAsync(user, "password-reset", TimeSpan.FromMinutes(30));
        }

        return Accepted(new { message = "If the account exists, password recovery instructions have been queued." });
    }

    [AllowAnonymous]
    [HttpPost("password-recovery/confirm")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ConfirmPasswordRecovery([FromBody] PasswordRecoveryConfirmRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var now = DateTime.UtcNow;
        var tokenHash = HashToken(request.Token);
        var securityToken = await _db.AccountSecurityTokens
            .SingleOrDefaultAsync(token =>
                token.TokenHash == tokenHash &&
                token.Purpose == "password-reset" &&
                token.UsedAtUtc == null &&
                token.ExpiresAtUtc > now);

        if (securityToken is null)
        {
            return BadRequest(new { message = "The recovery token is invalid or expired." });
        }

        var user = await _userManager.FindByIdAsync(securityToken.UserId);
        if (user is null)
        {
            return BadRequest(new { message = "The recovery token is invalid or expired." });
        }

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        securityToken.UsedAtUtc = now;
        var activeRefreshTokens = await _db.RefreshTokens
            .Where(token => token.UserId == user.Id && token.RevokedAtUtc == null)
            .ToListAsync();
        foreach (var refreshToken in activeRefreshTokens)
        {
            refreshToken.RevokedAtUtc = now;
        }
        var activeSessions = await _db.UserSessions
            .Where(session => session.UserId == user.Id &&
                session.RevokedAtUtc == null &&
                session.Status == IdentityStatusCodes.Active)
            .ToListAsync();
        foreach (var session in activeSessions)
        {
            session.RevokedAtUtc = now;
            session.Status = IdentityStatusCodes.Revoked;
            session.RevocationReason = "password-reset";
        }
        await _emailOutbox.EnqueueAsync(new EmailEnqueueRequest(
            EmailOutboxService.IdempotencyKey("security.password-changed", securityToken.TokenHash),
            EmailSenderKeys.Security,
            "security.password-changed",
            "SECURITY",
            new EmailTemplateData(user.Email ?? string.Empty, FirstName(user.DisplayName))),
            HttpContext.RequestAborted);

        var result = await _userManager.ResetPasswordAsync(user, resetToken, request.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }
            return ValidationProblem(ModelState);
        }

        await _securityAudit.RecordAsync(
            "account.password_reset",
            "SUCCEEDED",
            Request.Path.Value ?? "api/v1/auth/password-recovery/confirm",
            targetUserId: user.Id);
        return Ok(new { message = "Password reset successfully." });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        if (Guid.TryParse(User.FindFirstValue("session_id"), out var sessionId))
        {
            await RevokeSessionAsync(sessionId, now, "logout");
        }

        if (Request.Cookies.TryGetValue(RefreshCookieName, out var presentedToken) &&
            !string.IsNullOrWhiteSpace(presentedToken))
        {
            var tokenHash = HashToken(presentedToken);
            var refreshToken = await _db.RefreshTokens
                .SingleOrDefaultAsync(token => token.TokenHash == tokenHash && token.RevokedAtUtc == null);
            if (refreshToken is not null)
            {
                refreshToken.RevokedAtUtc = now;
                await _db.SaveChangesAsync();
            }
        }

        ClearRefreshCookie();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _securityAudit.RecordAsync(
            "authentication.logout",
            "SUCCEEDED",
            Request.Path.Value ?? "api/v1/auth/logout",
            actorUserId: userId);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(AuthUserResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = userId is null ? null : await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Unauthorized();
        }
        var assignmentId = Guid.TryParse(User.FindFirstValue("role_assignment_id"), out var parsedAssignmentId)
            ? parsedAssignmentId
            : Guid.Empty;
        var workspaces = await _roleAssignments.GetAvailableWorkspacesAsync(user.Id, HttpContext.RequestAborted);
        var activeWorkspace = workspaces.SingleOrDefault(workspace => workspace.AssignmentId == assignmentId);
        return activeWorkspace is null
            ? Unauthorized()
            : Ok(ToUserResponse(user, activeWorkspace, workspaces));
    }

    [Authorize]
    [HttpPost("workspace/activate")]
    public async Task<IActionResult> ActivateWorkspace([FromBody] WorkspaceActivationRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = userId is null ? null : await _userManager.FindByIdAsync(userId);
        if (user is null || user.AccountStatus != IdentityStatusCodes.Active)
        {
            return Unauthorized();
        }

        var workspaces = await _roleAssignments.GetAvailableWorkspacesAsync(user.Id, HttpContext.RequestAborted);
        var workspace = workspaces.SingleOrDefault(item => item.AssignmentId == request.AssignmentId);
        if (workspace is null)
        {
            return Forbid();
        }

        var mfaVerifiedAtUtc = ParseMfaVerifiedAt();
        if (workspace.RequiresMfa &&
            (mfaVerifiedAtUtc is null || mfaVerifiedAtUtc < _timeProvider.GetUtcNow().UtcDateTime.AddHours(-8)))
        {
            var challengeToken = await CreateMfaChallengeAsync(user, "mfa-login", workspace.AssignmentId);
            return StatusCode(StatusCodes.Status428PreconditionRequired, new MfaChallengeResponse(challengeToken, false));
        }

        if (Request.Cookies.TryGetValue(RefreshCookieName, out var currentRefresh) &&
            !string.IsNullOrWhiteSpace(currentRefresh))
        {
            var currentHash = HashToken(currentRefresh);
            var currentToken = await _db.RefreshTokens.SingleOrDefaultAsync(token =>
                token.TokenHash == currentHash && token.RevokedAtUtc == null);
            if (currentToken is not null)
            {
                currentToken.RevokedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;
                var loginSession = await CreateLoginSessionAsync(
                    user,
                    workspace,
                    workspaces,
                    currentToken.RememberDevice,
                    mfaVerifiedAtUtc,
                    currentToken.SessionId);
                await _securityAudit.RecordAsync(
                    "workspace.switch",
                    "SUCCEEDED",
                    Request.Path.Value ?? "api/v1/auth/workspace/activate",
                    actorUserId: user.Id,
                    targetUserId: user.Id,
                    organisationId: workspace.OrganisationId,
                    resourceType: "role_assignment",
                    resourceId: workspace.AssignmentId.ToString("D"));
                return Ok(loginSession);
            }
        }

        var session = await CreateLoginSessionAsync(user, workspace, workspaces, false, mfaVerifiedAtUtc);
        await _securityAudit.RecordAsync(
            "workspace.switch",
            "SUCCEEDED",
            Request.Path.Value ?? "api/v1/auth/workspace/activate",
            actorUserId: user.Id,
            targetUserId: user.Id,
            organisationId: workspace.OrganisationId,
            resourceType: "role_assignment",
            resourceId: workspace.AssignmentId.ToString("D"));
        return Ok(session);
    }

    [AllowAnonymous]
    [HttpPost("mfa/enrollment/start")]
    public async Task<IActionResult> StartMfaEnrollment([FromBody] MfaChallengeRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var challenge = await FindMfaChallengeAsync(request.ChallengeToken, "mfa-enrollment");
        var user = challenge is null ? null : await _userManager.FindByIdAsync(challenge.UserId);
        if (user is null || user.AccountStatus != IdentityStatusCodes.Active)
        {
            return Unauthorized(new { message = "The MFA enrollment challenge is invalid or expired." });
        }

        var key = await _userManager.GetAuthenticatorKeyAsync(user);
        if (string.IsNullOrWhiteSpace(key))
        {
            var resetResult = await _userManager.ResetAuthenticatorKeyAsync(user);
            if (!resetResult.Succeeded)
            {
                return Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "Unable to initialize authenticator enrollment.");
            }
            key = await _userManager.GetAuthenticatorKeyAsync(user);
        }
        if (string.IsNullOrWhiteSpace(key))
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "Unable to initialize authenticator enrollment.");
        }

        var label = Uri.EscapeDataString(user.Email ?? user.Id);
        var issuer = Uri.EscapeDataString("Lamp of Wisdom");
        var uri = $"otpauth://totp/{issuer}:{label}?secret={key}&issuer={issuer}&digits=6";
        return Ok(new MfaEnrollmentStartResponse(key, uri));
    }

    [AllowAnonymous]
    [HttpPost("mfa/enrollment/confirm")]
    public async Task<IActionResult> ConfirmMfaEnrollment([FromBody] MfaConfirmationRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var challenge = await FindMfaChallengeAsync(request.ChallengeToken, "mfa-enrollment");
        var user = challenge is null ? null : await _userManager.FindByIdAsync(challenge.UserId);
        if (user is null ||
            !await _userManager.VerifyTwoFactorTokenAsync(
                user,
                TokenOptions.DefaultAuthenticatorProvider,
                NormalizeAuthenticatorCode(request.Code)))
        {
            await _securityAudit.RecordAsync(
                "mfa.enrollment",
                "DENIED",
                Request.Path.Value ?? "api/v1/auth/mfa/enrollment/confirm",
                targetUserId: user?.Id,
                reason: "Authenticator verification failed.");
            return Unauthorized(new { message = "The authenticator code is invalid." });
        }

        var enableResult = await _userManager.SetTwoFactorEnabledAsync(user, true);
        if (!enableResult.Succeeded)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "Unable to enable multi-factor authentication.");
        }

        challenge!.UsedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;
        var workspaces = await _roleAssignments.GetAvailableWorkspacesAsync(user.Id, HttpContext.RequestAborted);
        var selectedWorkspace = workspaces.FirstOrDefault();
        if (selectedWorkspace is null)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "No active authorised workspace is available." });
        }

        var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
        if (recoveryCodes is null)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "Recovery codes could not be generated.");
        }
        await _db.SaveChangesAsync();
        await _securityAudit.RecordAsync(
            "mfa.enrollment",
            "SUCCEEDED",
            Request.Path.Value ?? "api/v1/auth/mfa/enrollment/confirm",
            targetUserId: user.Id);
        var session = await CreateLoginSessionAsync(
            user,
            selectedWorkspace,
            workspaces,
            challenge.RememberDevice,
            _timeProvider.GetUtcNow().UtcDateTime);
        return Ok(new MfaEnrollmentCompletionResponse(session, recoveryCodes));
    }

    [AllowAnonymous]
    [HttpPost("mfa/verify")]
    public async Task<IActionResult> VerifyMfa([FromBody] MfaConfirmationRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var challenge = await FindMfaChallengeAsync(request.ChallengeToken, "mfa-login", "mfa-workspace");
        var user = challenge is null ? null : await _userManager.FindByIdAsync(challenge.UserId);
        if (user is null ||
            !user.TwoFactorEnabled ||
            user.AccountStatus != IdentityStatusCodes.Active)
        {
            return Unauthorized(new { message = "The MFA challenge is invalid or expired." });
        }

        var normalizedCode = NormalizeAuthenticatorCode(request.Code);
        var verified = await _userManager.VerifyTwoFactorTokenAsync(
            user,
            TokenOptions.DefaultAuthenticatorProvider,
            normalizedCode);
        if (!verified)
        {
            verified = (await _userManager.RedeemTwoFactorRecoveryCodeAsync(user, normalizedCode)).Succeeded;
        }
        if (!verified)
        {
            await _securityAudit.RecordAsync(
                "mfa.challenge",
                "DENIED",
                Request.Path.Value ?? "api/v1/auth/mfa/verify",
                targetUserId: user.Id,
                reason: "Authenticator or recovery code was rejected.");
            return Unauthorized(new { message = "The MFA code is invalid." });
        }

        challenge!.UsedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;
        await _db.SaveChangesAsync();
        var workspaces = await _roleAssignments.GetAvailableWorkspacesAsync(user.Id, HttpContext.RequestAborted);
        var selectedWorkspace = workspaces.FirstOrDefault(item => item.AssignmentId == challenge.RoleAssignmentId)
            ?? workspaces.FirstOrDefault();
        if (selectedWorkspace is null)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "No active authorised workspace is available." });
        }

        await _securityAudit.RecordAsync(
            "mfa.challenge",
            "SUCCEEDED",
            Request.Path.Value ?? "api/v1/auth/mfa/verify",
            targetUserId: user.Id);
        return Ok(await CreateLoginSessionAsync(
            user,
            selectedWorkspace,
            workspaces,
            challenge.RememberDevice,
            _timeProvider.GetUtcNow().UtcDateTime));
    }

    private async Task<string> CreateRefreshTokenAsync(
        LampUser user,
        RoleWorkspace workspace,
        UserSessionEntity session,
        DateTime? mfaVerifiedAtUtc)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        _db.RefreshTokens.Add(new RefreshTokenEntity
        {
            TokenHash = HashToken(token),
            UserId = user.Id,
            SessionId = session.SessionId,
            RoleAssignmentId = workspace.AssignmentId,
            RememberDevice = session.RememberDevice,
            MfaVerifiedAtUtc = mfaVerifiedAtUtc,
            CreatedAtUtc = now,
            ExpiresAtUtc = session.ExpiresAtUtc
        });
        await _db.SaveChangesAsync();
        return token;
    }

    private async Task RevokeSessionAsync(Guid sessionId, DateTime revokedAtUtc, string reason)
    {
        var session = await _db.UserSessions.SingleOrDefaultAsync(item => item.SessionId == sessionId);
        if (session is not null && session.RevokedAtUtc is null)
        {
            session.RevokedAtUtc = revokedAtUtc;
            session.Status = IdentityStatusCodes.Revoked;
            session.RevocationReason = reason;
        }

        var activeRefreshTokens = await _db.RefreshTokens
            .Where(token => token.SessionId == sessionId && token.RevokedAtUtc == null)
            .ToListAsync();
        foreach (var token in activeRefreshTokens)
        {
            token.RevokedAtUtc = revokedAtUtc;
        }

        await _db.SaveChangesAsync();
    }

    private async Task<LoginResponse> CreateLoginSessionAsync(
        LampUser user,
        RoleWorkspace workspace,
        IReadOnlyList<RoleWorkspace> workspaces,
        bool rememberDevice,
        DateTime? mfaVerifiedAtUtc,
        Guid? existingSessionId = null)
    {
        var assignment = await _roleAssignments.GetActiveAssignmentAsync(
            user.Id,
            workspace.AssignmentId,
            HttpContext.RequestAborted);
        if (assignment is null ||
            !await _roleAssignments.IsAssignmentCurrentAsync(
                user.Id,
                workspace.AssignmentId,
                workspace.RoleCode,
                mfaVerifiedAtUtc,
                HttpContext.RequestAborted))
        {
            throw new InvalidOperationException("The selected role assignment is no longer active.");
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        UserSessionEntity session;
        if (existingSessionId is null)
        {
            session = new UserSessionEntity
            {
                UserId = user.Id,
                RememberDevice = rememberDevice,
                CreatedAtUtc = now,
                ExpiresAtUtc = now.Add(rememberDevice
                    ? TimeSpan.FromDays(_options.RefreshTokenDays)
                    : TimeSpan.FromHours(12)),
                MfaVerifiedAtUtc = mfaVerifiedAtUtc
            };
            _db.UserSessions.Add(session);
        }
        else
        {
            session = await _db.UserSessions.SingleOrDefaultAsync(item =>
                item.SessionId == existingSessionId &&
                item.UserId == user.Id &&
                item.Status == IdentityStatusCodes.Active &&
                item.RevokedAtUtc == null &&
                item.ExpiresAtUtc > now)
                ?? throw new InvalidOperationException("The selected authentication session is no longer active.");
            rememberDevice = session.RememberDevice;
        }

        var accessToken = _accessTokens.Issue(user, assignment, workspace.RoleCode, session.SessionId, mfaVerifiedAtUtc);
        var refreshToken = await CreateRefreshTokenAsync(user, workspace, session, mfaVerifiedAtUtc);
        SetRefreshCookie(refreshToken, session.ExpiresAtUtc, rememberDevice);
        await _securityAudit.RecordAsync(
            "authentication.login",
            "SUCCEEDED",
            Request.Path.Value ?? "api/v1/auth/login",
            actorUserId: user.Id,
            targetUserId: user.Id,
            organisationId: workspace.OrganisationId,
            resourceType: "role_assignment",
            resourceId: workspace.AssignmentId.ToString("D"));
        return new LoginResponse(
            accessToken.Token,
            accessToken.ExpiresAtUtc,
            ToUserResponse(user, workspace, workspaces));
    }

    private async Task<string> CreateMfaChallengeAsync(
        LampUser user,
        string purpose,
        Guid? roleAssignmentId = null,
        bool rememberDevice = false)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var activeTokens = await _db.AccountSecurityTokens
            .Where(item => item.UserId == user.Id && item.Purpose == purpose && item.UsedAtUtc == null)
            .ToListAsync();
        foreach (var item in activeTokens)
        {
            item.UsedAtUtc = now;
        }

        _db.AccountSecurityTokens.Add(new AccountSecurityTokenEntity
        {
            TokenHash = HashToken(token),
            UserId = user.Id,
            RoleAssignmentId = roleAssignmentId,
            RememberDevice = rememberDevice,
            Purpose = purpose,
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddMinutes(10)
        });
        await _db.SaveChangesAsync();
        return token;
    }

    private Task<AccountSecurityTokenEntity?> FindMfaChallengeAsync(string token, params string[] purposes)
    {
        var hash = HashToken(token);
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        return _db.AccountSecurityTokens.SingleOrDefaultAsync(item =>
            item.TokenHash == hash &&
            purposes.Contains(item.Purpose) &&
            item.UsedAtUtc == null &&
            item.ExpiresAtUtc > now);
    }

    private DateTime? ParseMfaVerifiedAt()
    {
        var value = User.FindFirstValue("mfa_verified_at");
        return long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var timestamp)
            ? DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime
            : null;
    }

    private static string NormalizeAuthenticatorCode(string code) =>
        string.Concat(code.Where(char.IsDigit));

    private async Task IssueSecurityTokenAsync(
        LampUser user,
        string purpose,
        TimeSpan lifetime,
        bool saveChanges = true)
    {
        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(48));
        var now = DateTime.UtcNow;
        var expiresAt = now.Add(lifetime);
        var tokenHash = HashToken(token);
        var existingTokens = await _db.AccountSecurityTokens
            .Where(item =>
                item.UserId == user.Id &&
                item.Purpose == purpose &&
                item.UsedAtUtc == null)
            .ToListAsync();
        foreach (var existingToken in existingTokens)
        {
            existingToken.UsedAtUtc = now;
        }

        _db.AccountSecurityTokens.Add(new AccountSecurityTokenEntity
        {
            TokenHash = tokenHash,
            UserId = user.Id,
            Purpose = purpose,
            CreatedAtUtc = now,
            ExpiresAtUtc = expiresAt
        });
        var isVerification = purpose == "email-verification";
        var linkPath = isVerification ? "verify-email" : "reset-password";
        var actionUrl = $"{_emailOptions.PublicBaseUrl.TrimEnd('/')}/{linkPath}#token={Uri.EscapeDataString(token)}";
        await _emailOutbox.EnqueueAsync(new EmailEnqueueRequest(
            EmailOutboxService.IdempotencyKey(purpose, tokenHash),
            isVerification ? EmailSenderKeys.Accounts : EmailSenderKeys.Security,
            isVerification ? "account.email-verification" : "security.password-reset",
            isVerification ? "ESSENTIAL" : "SECURITY",
            new EmailTemplateData(
                user.Email ?? string.Empty,
                FirstName(user.DisplayName),
                actionUrl,
                $"This link expires in {FormatLifetime(lifetime)}.")),
            HttpContext.RequestAborted);
        _platformEvents.EnqueueEvent(
            purpose == "email-verification"
                ? "account.email-verification.requested"
                : "account.password-reset.requested",
            new
            {
                userId = user.Id,
                email = user.Email,
                purpose,
                expiresAtUtc = expiresAt
            },
            HttpContext.TraceIdentifier,
            aggregateId: user.Id);
        if (saveChanges)
        {
            await _db.SaveChangesAsync();
        }
    }

    private static string FirstName(string? displayName) =>
        string.IsNullOrWhiteSpace(displayName)
            ? "there"
            : displayName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];

    private static string FormatLifetime(TimeSpan lifetime)
    {
        if (lifetime.TotalDays >= 1)
        {
            return $"{(int)lifetime.TotalDays} day(s)";
        }

        if (lifetime.TotalHours >= 1)
        {
            return $"{(int)lifetime.TotalHours} hour(s)";
        }

        return $"{(int)Math.Ceiling(lifetime.TotalMinutes)} minute(s)";
    }

    private void SetRefreshCookie(string token, DateTime expiresAtUtc, bool rememberDevice) =>
        Response.Cookies.Append(
            RefreshCookieName,
            token,
            RefreshCookieOptions(expiresAtUtc, rememberDevice));

    private CookieOptions RefreshCookieOptions(DateTime expiresAtUtc, bool rememberDevice) => new()
    {
        HttpOnly = true,
        Secure = _environment.IsProduction() || HttpContext.Request.IsHttps,
        SameSite = _environment.IsProduction() ? SameSiteMode.None : SameSiteMode.Lax,
        Path = "/api/v1/auth",
        Expires = rememberDevice ? new DateTimeOffset(expiresAtUtc) : null,
        IsEssential = true
    };

    private void ClearRefreshCookie()
    {
        Response.Cookies.Delete(RefreshCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = _environment.IsProduction() || HttpContext.Request.IsHttps,
            SameSite = _environment.IsProduction() ? SameSiteMode.None : SameSiteMode.Lax,
            Path = "/api/v1/auth"
        });
    }

    private static string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private bool HasTrustedOrigin()
    {
        var origin = Request.Headers.Origin.ToString();
        return AllowedOrigins.Contains(origin) ||
               (_environment.IsDevelopment() &&
                origin is "http://localhost:5173" or "http://localhost:8080" or "http://127.0.0.1:5173");
    }

    private static AuthUserResponse ToUserResponse(
        LampUser user,
        RoleWorkspace activeWorkspace,
        IReadOnlyList<RoleWorkspace> workspaces) =>
        new(
            user.Id,
            user.DisplayName,
            user.Email ?? string.Empty,
            activeWorkspace.RoleCode,
            user.Grade,
            user.School,
            user.AccountNumber,
            activeWorkspace.AssignmentId,
            workspaces);
}

public sealed class RegisterRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.EmailAddress]
    [System.ComponentModel.DataAnnotations.StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(128, MinimumLength = 12)]
    public string Password { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.StringLength(40)]
    public string? Role { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(160)]
    public string? InstitutionName { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(40)]
    public string? PhoneNumber { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(40)]
    public string? Relationship { get; set; }

    [System.ComponentModel.DataAnnotations.EmailAddress]
    [System.ComponentModel.DataAnnotations.StringLength(256)]
    public string? LinkedLearnerEmail { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(100)]
    public string Grade { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.StringLength(160)]
    public string? School { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(100)]
    public string? Country { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(160)]
    public string? EducationSystem { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(100)]
    public string? Curriculum { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(2, MinimumLength = 2)]
    public string? CountryCode { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(100)]
    public string? FrameworkId { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(120)]
    public string? StageId { get; set; }

    [System.ComponentModel.DataAnnotations.Range(2000, 2100)]
    public int AcademicYear { get; set; } = DateTime.UtcNow.Year;

    public Guid? InstitutionId { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MaxLength(20)]
    public List<string> SubjectIds { get; set; } = new();

    [System.ComponentModel.DataAnnotations.MaxLength(20)]
    public List<string> Subjects { get; set; } = new();
}

public sealed class LoginRequest
{
    [System.ComponentModel.DataAnnotations.StringLength(256)]
    public string? Identifier { get; set; }

    [System.ComponentModel.DataAnnotations.EmailAddress]
    [System.ComponentModel.DataAnnotations.StringLength(256)]
    public string? Email { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    public string Password { get; set; } = string.Empty;

    public bool RememberDevice { get; set; }
}

public sealed record AuthUserResponse(
    string Id,
    string Name,
    string Email,
    string Role,
    string? Grade,
    string? School,
    string AccountNumber,
    Guid ActiveRoleAssignmentId,
    IReadOnlyList<RoleWorkspace> Workspaces);

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    AuthUserResponse User);

public sealed record RegistrationResponse(
    string UserId,
    string AccountNumber,
    string Message,
    bool EmailVerificationRequired,
    string CurriculumPathwayStatus);

public sealed record MfaChallengeResponse(string ChallengeToken, bool EnrollmentRequired);

public sealed record MfaEnrollmentStartResponse(string SharedKey, string AuthenticatorUri);

public sealed record MfaEnrollmentCompletionResponse(LoginResponse Session, IEnumerable<string> RecoveryCodes);

public class MfaChallengeRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    public string ChallengeToken { get; set; } = string.Empty;
}

public sealed class MfaConfirmationRequest : MfaChallengeRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(64, MinimumLength = 6)]
    public string Code { get; set; } = string.Empty;
}

public sealed class WorkspaceActivationRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    public Guid AssignmentId { get; set; }
}

public sealed class EmailVerificationRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.EmailAddress]
    public string Email { get; set; } = string.Empty;
}

public sealed class SecurityTokenRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    public string Token { get; set; } = string.Empty;
}

public sealed class PasswordRecoveryConfirmRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    public string Token { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(128, MinimumLength = 12)]
    public string NewPassword { get; set; } = string.Empty;
}
