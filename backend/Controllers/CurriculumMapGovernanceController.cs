using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/admin/curriculum/maps")]
[Authorize(Policy = "PlatformOwner")]
public sealed class CurriculumMapGovernanceController : ControllerBase
{
    private readonly ICurriculumMapGovernanceService _service;

    public CurriculumMapGovernanceController(ICurriculumMapGovernanceService service)
    {
        _service = service;
    }

    [HttpGet("subjects")]
    [ProducesResponseType(typeof(IReadOnlyList<CurriculumMapSubjectOptionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetApprovedSubjects(CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _service.GetApprovedSubjectsAsync(cancellationToken),
            StatusCodes.Status200OK);
    }

    [HttpGet("coverage")]
    [ProducesResponseType(typeof(IReadOnlyList<CurriculumMapCoverageDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCoverage(CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _service.GetCoverageAsync(cancellationToken),
            StatusCodes.Status200OK);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CurriculumMapSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery] string? status, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _service.ListAsync(status, cancellationToken),
            StatusCodes.Status200OK);
    }

    [HttpGet("{learningMapId:guid}")]
    [ProducesResponseType(typeof(CurriculumMapDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid learningMapId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            async () => await _service.GetAsync(learningMapId, cancellationToken)
                ?? throw new CurriculumMapGovernanceException(404, "CURRICULUM_MAP_NOT_FOUND", "The curriculum map was not found."),
            StatusCodes.Status200OK);
    }

    [HttpPost("extract")]
    [ProducesResponseType(typeof(CurriculumMapDetailDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> ExtractDraft(
        [FromBody] CurriculumMapExtractionRequest request,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _service.ExtractDraftAsync(User.GetAuthenticatedUserId() ?? string.Empty, request, cancellationToken),
            StatusCodes.Status201Created);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CurriculumMapDetailDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> ImportDraft(
        [FromBody] CurriculumMapImportRequest request,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _service.ImportDraftAsync(User.GetAuthenticatedUserId() ?? string.Empty, request, cancellationToken),
            StatusCodes.Status201Created);
    }

    [HttpPut("{learningMapId:guid}")]
    [ProducesResponseType(typeof(CurriculumMapDetailDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateDraft(
        Guid learningMapId,
        [FromBody] CurriculumMapImportRequest request,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _service.UpdateDraftAsync(User.GetAuthenticatedUserId() ?? string.Empty, learningMapId, request, cancellationToken),
            StatusCodes.Status200OK);
    }

    [HttpPost("{learningMapId:guid}/submit")]
    [ProducesResponseType(typeof(CurriculumMapDetailDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Submit(Guid learningMapId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _service.SubmitAsync(User.GetAuthenticatedUserId() ?? string.Empty, learningMapId, cancellationToken),
            StatusCodes.Status200OK);
    }

    [HttpPost("{learningMapId:guid}/review")]
    [ProducesResponseType(typeof(CurriculumMapDetailDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Review(
        Guid learningMapId,
        [FromBody] CurriculumMapReviewRequest request,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _service.ReviewAsync(User.GetAuthenticatedUserId() ?? string.Empty, learningMapId, request, cancellationToken),
            StatusCodes.Status200OK);
    }

    private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> action, int successStatusCode)
    {
        try
        {
            var result = await action();
            if (successStatusCode == StatusCodes.Status201Created && result is CurriculumMapDetailDto detail)
            {
                return CreatedAtAction(nameof(Get), new { learningMapId = detail.LearningMapId }, detail);
            }
            return StatusCode(successStatusCode, result);
        }
        catch (CurriculumMapGovernanceException exception)
        {
            return StatusCode(exception.StatusCode, new
            {
                code = exception.Code,
                message = exception.Message
            });
        }
    }
}
