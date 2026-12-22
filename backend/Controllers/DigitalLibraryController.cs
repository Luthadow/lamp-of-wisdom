using LampOfWisdom.Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/digital-library")]
public class DigitalLibraryController : ControllerBase
{
    [HttpGet("books")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetBooks([FromQuery] string? subject = null, [FromQuery] string? grade = null, [FromQuery] string? curriculum = null) =>
        NotAvailable();

    [HttpGet("book/{bookId}")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetBookDetails(string bookId) => NotAvailable();

    [HttpPost("checkout")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult Checkout([FromBody] BookCheckoutRequestDto request) => NotAvailable();

    [HttpGet("my-books/{learnerId}")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetMyBooks(string learnerId) => NotAvailable();

    [HttpGet("reading/{bookId}/content")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetReadingContent(string bookId, [FromQuery] string? learnerId = null) => NotAvailable();

    private ObjectResult NotAvailable() =>
        StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Digital Library catalogue, entitlements, checkout, and content are unavailable until backed by durable catalogue storage and verified payment entitlements."
        });
}
