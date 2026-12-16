using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/ai")]
public class AiController : ControllerBase
{
    private readonly IOpenAiService _openAiService;
    private readonly IAiCostGovernanceService _costGovernance;
    private readonly ILogger<AiController> _logger;

    public AiController(
        IOpenAiService openAiService,
        IAiCostGovernanceService costGovernance,
        ILogger<AiController> logger)
    {
        _openAiService = openAiService;
        _costGovernance = costGovernance;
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
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return BadRequest(new AiCompletionResponseDto { Success = false, Error = "Prompt cannot be empty." });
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
    /// Queries recorded AI usage records.
    /// </summary>
    [HttpGet("usage")]
    [ProducesResponseType(typeof(IEnumerable<AiUsageRecordDto>), StatusCodes.Status200OK)]
    public IActionResult GetUsageRecords()
    {
        var records = _costGovernance.GetUsageRecords();
        return Ok(records);
    }
}
