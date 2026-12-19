using LampOfWisdom.Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/publisher")]
public class PublisherController : ControllerBase
{
    private static readonly List<BookItemDto> _uploadedBooks = new();

    /// <summary>
    /// Publisher upload endpoint for submitting book assets, metadata, and individual pricing.
    /// </summary>
    [HttpPost("upload")]
    [ProducesResponseType(typeof(BookItemDto), StatusCodes.Status200OK)]
    public IActionResult UploadBook([FromBody] BookUploadRequestDto request)
    {
        if (string.IsNullOrEmpty(request.Title) || string.IsNullOrEmpty(request.PublisherId))
        {
            return BadRequest(new { message = "Title and Publisher ID are required." });
        }

        var newBook = new BookItemDto
        {
            BookId = $"bk_pub_{Guid.NewGuid().ToString("N")[..8]}",
            Title = request.Title,
            Author = request.Author,
            Publisher = request.PublisherId,
            Isbn = request.Isbn,
            Subject = request.Subject,
            Grade = request.Grade,
            Curriculum = request.Curriculum,
            Pricing = new BookPricingDto
            {
                IndividualPriceZAR = request.ProposedPriceZAR,
                OriginalPriceZAR = request.ProposedPriceZAR,
                AccessDurationMonths = request.AccessDurationMonths
            },
            Description = request.Description,
            UploadState = BookUploadState.READY_FOR_REVIEW.ToString(),
            PublishedAtUtc = DateTime.UtcNow
        };

        _uploadedBooks.Add(newBook);
        return Ok(newBook);
    }

    /// <summary>
    /// Admin review endpoint to approve or publish uploaded books.
    /// </summary>
    [HttpPost("review/approve")]
    [ProducesResponseType(typeof(BookItemDto), StatusCodes.Status200OK)]
    public IActionResult ApproveBook([FromQuery] string bookId, [FromQuery] decimal? finalPriceZAR = null)
    {
        var book = _uploadedBooks.FirstOrDefault(b => b.BookId == bookId);
        if (book == null) return NotFound(new { message = "Book not found in review queue." });

        book.UploadState = BookUploadState.APPROVED.ToString();
        if (finalPriceZAR.HasValue)
        {
            book.Pricing.IndividualPriceZAR = finalPriceZAR.Value;
        }

        return Ok(book);
    }

    /// <summary>
    /// Admin publication endpoint to publish an approved book to the live Model B catalogue.
    /// </summary>
    [HttpPost("publish")]
    [ProducesResponseType(typeof(BookItemDto), StatusCodes.Status200OK)]
    public IActionResult PublishBook([FromQuery] string bookId)
    {
        var book = _uploadedBooks.FirstOrDefault(b => b.BookId == bookId);
        if (book == null) return NotFound(new { message = "Book not found." });

        if (book.UploadState != BookUploadState.APPROVED.ToString())
        {
            return BadRequest(new { message = "Book must be APPROVED prior to publication." });
        }

        book.UploadState = BookUploadState.PUBLISHED.ToString();
        book.PublishedAtUtc = DateTime.UtcNow;
        return Ok(book);
    }
}
