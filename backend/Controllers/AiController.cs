using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using LampOfWisdom.Backend.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/ai")]
public class AiController : ControllerBase
{
    private readonly IOpenAiService _openAiService;
    private readonly IAiCostGovernanceService _costGovernance;
    private readonly ICurriculumCatalogueService _curriculumCatalogue;
    private readonly ILogger<AiController> _logger;

    public AiController(
        IOpenAiService openAiService,
        IAiCostGovernanceService costGovernance,
        ICurriculumCatalogueService curriculumCatalogue,
        ILogger<AiController> logger)
    {
        _openAiService = openAiService;
        _costGovernance = costGovernance;
        _curriculumCatalogue = curriculumCatalogue;
        _logger = logger;
    }

    /// <summary>
    /// Returns sanitized AI configuration summary (No raw credentials exposed).
    /// </summary>
    [HttpGet("config")]
    [ProducesResponseType(typeof(AiRedactedSummary), StatusCodes.Status200OK)]
    public IActionResult GetConfig()
    {
        var summary = _openAiService.GetRedactedSummary();
        return Ok(summary);
    }

    /// <summary>
    /// Executes controlled OpenAI completion with ZAR cost governance, idempotency, and budget cap checks.
    /// </summary>
    [HttpPost("completion")]
    [ProducesResponseType(typeof(AiCompletionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AiCompletionResponseDto), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(AiCompletionResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GenerateCompletion([FromBody] AiCompletionRequestDto request)
    {
        if (!User.HasUserId(request.LearnerId))
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return BadRequest(new AiCompletionResponseDto { Success = false, Error = "Prompt cannot be empty." });
        }

        if (request.SubjectId is not null || request.CanonicalSubjectId is not null || request.AcademicYear is not null)
        {
            var verifiedSubject = await ResolveLearnerSubjectAsync(
                request.LearnerId,
                request.SubjectId,
                request.CanonicalSubjectId,
                request.AcademicYear,
                HttpContext.RequestAborted);
            if (verifiedSubject is null)
            {
                return Forbid();
            }

            request.VerifiedSubjectContext = verifiedSubject;
            request.SystemPromptOverride = null;
        }

        // 1. Durable Client Idempotency Check
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            var cached = _costGovernance.CheckIdempotency(request.LearnerId, request.IdempotencyKey);
            if (cached != null)
            {
                cached.IsDuplicate = true;
                return Ok(cached);
            }
        }

        // 2. Atomic Upfront Budget Reservation
        var targetModel = !string.IsNullOrWhiteSpace(request.Model) ? request.Model : "gpt-4o-mini";
        var reservation = _costGovernance.ReserveBudget(
            learnerId: request.LearnerId,
            modelId: targetModel,
            estimatedInputTokens: Math.Max(20, request.Prompt.Length / 4),
            estimatedMaxOutputTokens: request.MaxTokens,
            tier: "plus"
        );

        if (!reservation.Allowed)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new AiCompletionResponseDto
            {
                Success = false,
                Error = reservation.Reason,
                BudgetStatus = reservation.BudgetStatus
            });
        }

        // 3. LLM API Execution & Reconciliation
        var response = await _openAiService.GenerateControlledCompletionAsync(request, reservation.ReservationId);

        if (!response.Success)
        {
            return BadRequest(response);
        }

        // Cache response for idempotency if key provided
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            _costGovernance.CacheIdempotentResponse(request.LearnerId, request.IdempotencyKey, response);
        }

        return Ok(response);
    }

    /// <summary>
    /// Processes Photo Solver vision scan using base64 image payload.
    /// </summary>
    [HttpPost("photosolver")]
    [ProducesResponseType(typeof(PhotoSolverResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PhotoSolverResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ProcessPhotoSolver([FromBody] PhotoSolverRequestDto request)
    {
        if (!User.HasUserId(request.LearnerId))
        {
            return Forbid();
        }

        if (request.Mode is not ("DIRECT_ANSWER" or "GUIDED_LEARNING" or "PRACTICE"))
        {
            return BadRequest(new PhotoSolverResponseDto { Success = false, Error = "Unsupported Photo Solver mode." });
        }

        var verifiedSubject = await ResolveLearnerSubjectAsync(
            request.LearnerId,
            request.SubjectId,
            request.CanonicalSubjectId,
            request.AcademicYear,
            HttpContext.RequestAborted);
        if (verifiedSubject is null)
        {
            return Forbid();
        }

        request.VerifiedSubjectContext = verifiedSubject;
        request.SubjectContext = verifiedSubject.SubjectName;

        var reservation = _costGovernance.ReserveBudget(request.LearnerId, "gpt-4o", 250, 150, "plus");
        if (!reservation.Allowed)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new PhotoSolverResponseDto { Success = false, Error = reservation.Reason });
        }

        var response = await _openAiService.ProcessPhotoSolverScanAsync(request, reservation.ReservationId);
        if (!response.Success)
        {
            return BadRequest(response);
        }

        return Ok(response);
    }

    private async Task<LearnerOfficialSubjectDto?> ResolveLearnerSubjectAsync(
        string learnerId,
        string? subjectId,
        string? canonicalSubjectId,
        int? academicYear,
        CancellationToken cancellationToken)
    {
        if (!User.IsInRole(PlatformRoleCodes.Learner) ||
            !User.HasUserId(learnerId) ||
            string.IsNullOrWhiteSpace(subjectId) ||
            string.IsNullOrWhiteSpace(canonicalSubjectId) ||
            academicYear != DateTime.UtcNow.Year)
        {
            return null;
        }

        var subjects = await _curriculumCatalogue.GetLearnerOfficialSubjectRecordsAsync(
            learnerId,
            academicYear.Value,
            cancellationToken);

        return subjects.SingleOrDefault(subject =>
            subject.SubjectId == subjectId &&
            subject.CanonicalSubjectId == canonicalSubjectId);
    }

    /// <summary>
    /// Transcribes spoken audio (Speech-to-Text via whisper-1).
    /// </summary>
    [HttpPost("speech-to-text")]
    [ProducesResponseType(typeof(AudioTranscriptionResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> TranscribeAudio([FromBody] AudioTranscriptionRequestDto request)
    {
        if (!User.HasUserId(request.LearnerId))
        {
            return Forbid();
        }

        var result = await _openAiService.TranscribeAudioAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// Synthesizes text to spoken audio (Text-to-Speech via tts-1).
    /// </summary>
    [HttpPost("text-to-speech")]
    [ProducesResponseType(typeof(AudioSynthesisResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> SynthesizeAudio([FromBody] AudioSynthesisRequestDto request)
    {
        if (!User.HasUserId(request.LearnerId))
        {
            return Forbid();
        }

        var result = await _openAiService.SynthesizeAudioAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// Admin cleanup trigger for orphaned pending reservations older than 15 minutes.
    /// </summary>
    [HttpPost("cleanup-reservations")]
    [Authorize(Policy = "PlatformOwner")]
    public IActionResult CleanupOrphanedReservations([FromQuery] int maxAgeMinutes = 15)
    {
        var expiredCount = _costGovernance.CleanupOrphanedReservations(TimeSpan.FromMinutes(maxAgeMinutes));
        return Ok(new { success = true, expiredCount, maxAgeMinutes });
    }

    /// <summary>
    /// Queries recorded AI usage records.
    /// </summary>
    [HttpGet("usage")]
    [ProducesResponseType(typeof(IEnumerable<AiUsageRecordDto>), StatusCodes.Status200OK)]
    public IActionResult GetUsageRecords()
    {
        var records = _costGovernance.GetUsageRecords();
        if (User.IsInRole(PlatformRoleCodes.PlatformOwner))
        {
            return Ok(records);
        }

        var callerId = User.GetAuthenticatedUserId();
        return callerId is null
            ? Unauthorized()
            : Ok(records.Where(record => record.LearnerId == callerId));
    }
}
