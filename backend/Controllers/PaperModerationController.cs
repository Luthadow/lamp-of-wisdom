using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/academic/paper")]
public sealed class PaperModerationController : ControllerBase
{
    private const string EducatorRoles =
        PlatformRoleCodes.Teacher + "," +
        PlatformRoleCodes.Principal + "," +
        PlatformRoleCodes.SchoolAdministrator;
    private const string AssessmentRoles =
        EducatorRoles + "," + PlatformRoleCodes.Learner;

    private readonly IAssessmentWorkflowService _assessmentWorkflow;

    public PaperModerationController(IAssessmentWorkflowService assessmentWorkflow)
    {
        _assessmentWorkflow = assessmentWorkflow;
    }

    [HttpGet("institutions")]
    [Authorize(Roles = EducatorRoles)]
    [ProducesResponseType(typeof(IReadOnlyList<AssessmentInstitutionOptionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInstitutions(CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var institutions = await _assessmentWorkflow.GetEducatorInstitutionsAsync(
                RequireActorId(),
                cancellationToken);
            return Ok(institutions);
        });
    }

    [HttpGet("maps")]
    [Authorize(Roles = EducatorRoles)]
    [ProducesResponseType(typeof(IReadOnlyList<AssessmentMapOptionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAvailableMaps(
        [FromQuery] Guid institutionId,
        [FromQuery] int academicYear,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var maps = await _assessmentWorkflow.GetAvailableMapsAsync(
                RequireActorId(),
                institutionId,
                academicYear,
                cancellationToken);
            return Ok(maps);
        });
    }

    [HttpGet("moderation/queue")]
    [Authorize(Roles = EducatorRoles)]
    [ProducesResponseType(typeof(IReadOnlyList<AssessmentPaperDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetModerationQueue(CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var papers = await _assessmentWorkflow.ListForModerationAsync(
                RequireActorId(),
                cancellationToken);
            return Ok(papers);
        });
    }

    [HttpPost("generate")]
    [Authorize(Roles = EducatorRoles)]
    [ProducesResponseType(typeof(AssessmentPaperDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> GeneratePaper(
        [FromBody] PaperGenerationRequestDto request,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var actorId = RequireActorId();
            var paper = await _assessmentWorkflow.GenerateAsync(actorId, request, cancellationToken);
            return CreatedAtAction(nameof(GetPaperDetails), new { paperId = paper.PaperId }, paper);
        });
    }

    [HttpPost("approve")]
    [Authorize(Roles = EducatorRoles)]
    [ProducesResponseType(typeof(AssessmentPaperDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ApprovePaper(
        [FromBody] PaperModerationRequestDto request,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var actorId = RequireActorId();
            var paper = await _assessmentWorkflow.ApproveAsync(actorId, request.PaperId, request.Notes, cancellationToken);
            return Ok(paper);
        });
    }

    [HttpPost("publish")]
    [Authorize(Roles = EducatorRoles)]
    [ProducesResponseType(typeof(AssessmentPaperDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> PublishPaper(
        [FromBody] PaperModerationRequestDto request,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var actorId = RequireActorId();
            var paper = await _assessmentWorkflow.PublishAsync(actorId, request.PaperId, cancellationToken);
            return Ok(paper);
        });
    }

    [HttpGet("subject/{subjectId}")]
    [Authorize(Roles = AssessmentRoles)]
    [ProducesResponseType(typeof(IReadOnlyList<AssessmentPaperDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListForSubject(string subjectId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var actorId = RequireActorId();
            var papers = await _assessmentWorkflow.ListForSubjectAsync(
                actorId,
                IsEducator(),
                subjectId,
                cancellationToken);
            return Ok(papers);
        });
    }

    [HttpGet("{paperId:guid}/status")]
    [Authorize(Roles = AssessmentRoles)]
    public async Task<IActionResult> GetStatus(Guid paperId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var paper = await _assessmentWorkflow.GetPaperAsync(
                RequireActorId(),
                IsEducator(),
                paperId,
                cancellationToken);
            return paper is null
                ? NotFound(new { code = "ASSESSMENT_NOT_FOUND", message = "The requested assessment was not found." })
                : Ok(new { paper.PaperId, paper.Status, paper.PublishedAtUtc });
        });
    }

    [HttpGet("{paperId:guid}")]
    [Authorize(Roles = AssessmentRoles)]
    [ProducesResponseType(typeof(AssessmentPaperDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaperDetails(Guid paperId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var paper = await _assessmentWorkflow.GetPaperAsync(
                RequireActorId(),
                IsEducator(),
                paperId,
                cancellationToken);
            return paper is null ? NotFound() : Ok(paper);
        });
    }

    [HttpPost("{paperId:guid}/attempts")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [ProducesResponseType(typeof(AssessmentAttemptDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> StartAttempt(Guid paperId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var attempt = await _assessmentWorkflow.StartAttemptAsync(
                RequireActorId(),
                paperId,
                cancellationToken);
            return Created($"/api/v1/academic/paper/attempts/{attempt.AttemptId}", attempt);
        });
    }

    [HttpGet("attempts/{attemptId:guid}")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [ProducesResponseType(typeof(AssessmentAttemptDetailsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAttempt(Guid attemptId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var attempt = await _assessmentWorkflow.GetAttemptAsync(
                RequireActorId(),
                attemptId,
                cancellationToken);
            return Ok(attempt);
        });
    }

    [HttpGet("{paperId:guid}/attempts")]
    [Authorize(Roles = EducatorRoles)]
    [ProducesResponseType(typeof(IReadOnlyList<AssessmentAttemptReviewDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListAttemptsForReview(Guid paperId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var attempts = await _assessmentWorkflow.ListAttemptsForReviewAsync(
                RequireActorId(),
                paperId,
                cancellationToken);
            return Ok(attempts);
        });
    }

    [HttpPost("attempts/{attemptId:guid}/questions/{questionId}/suggest-marking")]
    [Authorize(Roles = EducatorRoles)]
    [ProducesResponseType(typeof(AssessmentAiMarkingProposalDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> SuggestMarking(
        Guid attemptId,
        string questionId,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var proposal = await _assessmentWorkflow.SuggestMarkingAsync(
                RequireActorId(),
                attemptId,
                questionId,
                cancellationToken);
            return Ok(proposal);
        });
    }

    [HttpPut("attempts/{attemptId:guid}/answers")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [ProducesResponseType(typeof(AssessmentAttemptDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> SaveAttemptAnswers(
        Guid attemptId,
        [FromBody] SubmitAssessmentAttemptRequestDto request,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var attempt = await _assessmentWorkflow.SaveAttemptAnswersAsync(
                RequireActorId(),
                attemptId,
                request,
                cancellationToken);
            return Ok(attempt);
        });
    }

    [HttpPost("attempts/{attemptId:guid}/submit")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [ProducesResponseType(typeof(AssessmentAttemptResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> SubmitAttempt(
        Guid attemptId,
        [FromBody] SubmitAssessmentAttemptRequestDto request,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var result = await _assessmentWorkflow.SubmitAttemptAsync(
                RequireActorId(),
                attemptId,
                request,
                cancellationToken);
            return Ok(result);
        });
    }

    [HttpPost("attempts/{attemptId:guid}/review")]
    [Authorize(Roles = EducatorRoles)]
    [ProducesResponseType(typeof(AssessmentAttemptDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ReviewAttempt(
        Guid attemptId,
        [FromBody] ReviewAssessmentAttemptRequestDto request,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var attempt = await _assessmentWorkflow.ReviewAttemptAsync(
                RequireActorId(),
                attemptId,
                request,
                cancellationToken);
            return Ok(attempt);
        });
    }

    [HttpGet("{paperId:guid}/documents/{documentType}")]
    [Authorize(Roles = AssessmentRoles)]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDocument(
        Guid paperId,
        string documentType,
        [FromQuery] Guid? attemptId,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var document = await _assessmentWorkflow.GetDocumentAsync(
                RequireActorId(),
                IsEducator(),
                paperId,
                attemptId,
                documentType,
                cancellationToken);
            if (document is null)
            {
                return NotFound();
            }
            Response.Headers["X-Document-SHA256"] = document.Sha256;
            return File(document.Content, document.ContentType, document.FileName);
        });
    }

    [HttpGet("{paperId:guid}/memorandum")]
    [Authorize(Roles = AssessmentRoles)]
    [ProducesResponseType(typeof(AssessmentMemorandumDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMemorandum(
        Guid paperId,
        [FromQuery] Guid? attemptId,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(async () =>
        {
            var memorandum = await _assessmentWorkflow.GetMemorandumAsync(
                RequireActorId(),
                IsEducator(),
                paperId,
                attemptId,
                cancellationToken);
            return memorandum is null ? NotFound() : Ok(memorandum);
        });
    }

    private bool IsEducator() =>
        User.IsInRole(PlatformRoleCodes.Teacher) ||
        User.IsInRole(PlatformRoleCodes.Principal) ||
        User.IsInRole(PlatformRoleCodes.SchoolAdministrator);

    private string RequireActorId() =>
        User.GetAuthenticatedUserId() ??
        throw new AssessmentWorkflowException(
            StatusCodes.Status401Unauthorized,
            "AUTHENTICATION_REQUIRED",
            "Authentication is required.");

    private async Task<IActionResult> ExecuteAsync(Func<Task<IActionResult>> action)
    {
        try
        {
            return await action();
        }
        catch (AssessmentWorkflowException exception)
        {
            return StatusCode(exception.StatusCode, new { code = exception.Code, message = exception.Message });
        }
    }
}
