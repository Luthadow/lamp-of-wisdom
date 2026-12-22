using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

public class PaperModerationRequestDto
{
    public string PaperId { get; set; } = string.Empty;
    public string ModeratorId { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}

public class PaperGenerationRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string Curriculum { get; set; } = string.Empty;
    public int Duration { get; set; }
    public int TotalMarks { get; set; }
    public List<string> Topics { get; set; } = new();
    public string Difficulty { get; set; } = string.Empty;
    public string ExamType { get; set; } = string.Empty;
    public string? LearnerId { get; set; }
}

[ApiController]
[Route("api/v1/academic/paper")]
public class PaperModerationController : ControllerBase
{
    [HttpPost("generate")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GeneratePaper([FromBody] PaperGenerationRequestDto request) => NotAvailable();

    [HttpPost("approve")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult ApprovePaper([FromBody] PaperModerationRequestDto request) => NotAvailable();

    [HttpPost("publish")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult PublishPaper([FromBody] PaperModerationRequestDto request) => NotAvailable();

    [HttpGet("{paperId}/status")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetStatus(string paperId) => NotAvailable();

    [HttpGet("{paperId}")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetPaperDetails(string paperId) => NotAvailable();

    private ObjectResult NotAvailable() =>
        StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Question-paper generation and moderation are unavailable until connected to verified AI generation and durable paper storage."
        });
}
