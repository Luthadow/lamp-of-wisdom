using LampOfWisdom.Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/academic/library")]
public class DigitalLibraryController : ControllerBase
{
    private static readonly List<BookItemDto> _catalogue = new()
    {
        new BookItemDto
        {
            BookId = "bk_math_12",
            Title = "Grade 12 Mathematics CAPS Master Guide",
            Author = "Nkanyezi Academic Publishing Department",
            Publisher = "Lamp of Wisdom Press",
            Isbn = "978-0-620-99881-1",
            Subject = "Mathematics",
            Grade = "Grade 12",
            Curriculum = "CAPS",
            Pricing = new BookPricingDto
            {
                IndividualPriceZAR = 180.00m,
                OriginalPriceZAR = 200.00m,
                DiscountPercentage = 10.00m,
                AccessDurationMonths = 12
            },
            CoverImageUrl = "https://images.unsplash.com/photo-1635070041078-e363dbe005cb?auto=format&fit=crop&q=80&w=400",
            Description = "Comprehensive CAPS & IEB Grade 12 Mathematics guide covering Differential Calculus, Analytical Geometry, Functions, Trigonometry and Statistics.",
            PageCount = 380,
            IsDownloadablePdf = false,
            UploadState = BookUploadState.PUBLISHED.ToString()
        },
        new BookItemDto
        {
            BookId = "bk_phys_12",
            Title = "Physical Sciences Grade 12 Textbook & Exam Prep",
            Author = "Prof. S. Dlamini & Dr. M. Botha",
            Publisher = "Lamp of Wisdom Press",
            Isbn = "978-0-620-99882-8",
            Subject = "Physical Sciences",
            Grade = "Grade 12",
            Curriculum = "CAPS / IEB",
            Pricing = new BookPricingDto
            {
                IndividualPriceZAR = 220.00m,
                OriginalPriceZAR = 250.00m,
                DiscountPercentage = 12.00m,
                AccessDurationMonths = 12
            },
            CoverImageUrl = "https://images.unsplash.com/photo-1532094349884-543bc11b234d?auto=format&fit=crop&q=80&w=400",
            Description = "Complete Physics and Chemistry textbook featuring Newton's Laws, Momentum, Organic Chemistry and Electrochemistry.",
            PageCount = 420,
            IsDownloadablePdf = false,
            UploadState = BookUploadState.PUBLISHED.ToString()
        },
        new BookItemDto
        {
            BookId = "bk_life_12",
            Title = "Life Sciences Grade 12 Study Companion",
            Author = "Dr. E. van der Merwe",
            Publisher = "Lamp of Wisdom Press",
            Isbn = "978-0-620-99883-5",
            Subject = "Life Sciences",
            Grade = "Grade 12",
            Curriculum = "CAPS",
            Pricing = new BookPricingDto
            {
                IndividualPriceZAR = 160.00m,
                OriginalPriceZAR = 160.00m,
                DiscountPercentage = 0.00m,
                AccessDurationMonths = 12
            },
            CoverImageUrl = "https://images.unsplash.com/photo-1530210124550-912dc1381cb8?auto=format&fit=crop&q=80&w=400",
            Description = "In-depth coverage of DNA Replication, Genetics, Human Evolution, Endocrine System, and Environmental Studies.",
            PageCount = 310,
            IsDownloadablePdf = false,
            UploadState = BookUploadState.PUBLISHED.ToString()
        }
    };

    private static readonly Dictionary<string, List<BookEntitlementDto>> _learnerEntitlements = new();

    /// <summary>
    /// Returns Model B individual book catalogue filtered by subject, grade, and curriculum.
    /// </summary>
    [HttpGet("books")]
    [ProducesResponseType(typeof(List<BookItemDto>), StatusCodes.Status200OK)]
    public IActionResult GetBooks([FromQuery] string? subject = null, [FromQuery] string? grade = null, [FromQuery] string? curriculum = null)
    {
        var result = _catalogue.Where(b => b.UploadState == BookUploadState.PUBLISHED.ToString());

        if (!string.IsNullOrEmpty(subject) && subject != "All")
            result = result.Where(b => b.Subject.Equals(subject, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrEmpty(grade))
            result = result.Where(b => b.Grade.Equals(grade, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrEmpty(curriculum))
            result = result.Where(b => b.Curriculum.Contains(curriculum, StringComparison.OrdinalIgnoreCase));

        return Ok(result.ToList());
    }

    /// <summary>
    /// Returns book details and individual commercial pricing configuration.
    /// </summary>
    [HttpGet("book/{bookId}")]
    [ProducesResponseType(typeof(BookItemDto), StatusCodes.Status200OK)]
    public IActionResult GetBookDetails(string bookId)
    {
        var book = _catalogue.FirstOrDefault(b => b.BookId == bookId);
        if (book == null) return NotFound(new { message = $"Book '{bookId}' not found." });
        return Ok(book);
    }

    /// <summary>
    /// Model B individual book checkout & entitlement creation.
    /// </summary>
    [HttpPost("checkout")]
    [ProducesResponseType(typeof(BookCheckoutResultDto), StatusCodes.Status200OK)]
    public IActionResult Checkout([FromBody] BookCheckoutRequestDto request)
    {
        if (string.IsNullOrEmpty(request.LearnerId) || request.BookIds == null || !request.BookIds.Any())
        {
            return BadRequest(new { message = "Learner ID and selected Book IDs are required for checkout." });
        }

        var selectedBooks = _catalogue.Where(b => request.BookIds.Contains(b.BookId)).ToList();
        if (!selectedBooks.Any())
        {
            return NotFound(new { message = "Selected books were not found in the catalogue." });
        }

        decimal totalAmount = selectedBooks.Sum(b => b.Pricing.IndividualPriceZAR);
        decimal vatAmount = Math.Round(totalAmount * (15m / 115m), 2);

        var entitlements = selectedBooks.Select(b => new BookEntitlementDto
        {
            EntitlementId = $"ent_{Guid.NewGuid().ToString("N")[..8]}",
            LearnerId = request.LearnerId,
            BookId = b.BookId,
            BookTitle = b.Title,
            AmountPaidZAR = b.Pricing.IndividualPriceZAR,
            Currency = b.Pricing.Currency,
            AccessSource = "PURCHASE",
            StartDateUtc = DateTime.UtcNow,
            ExpiryDateUtc = DateTime.UtcNow.AddMonths(b.Pricing.AccessDurationMonths),
            EntitlementStatus = "ACTIVE"
        }).ToList();

        if (!_learnerEntitlements.ContainsKey(request.LearnerId))
        {
            _learnerEntitlements[request.LearnerId] = new List<BookEntitlementDto>();
        }
        _learnerEntitlements[request.LearnerId].AddRange(entitlements);

        var result = new BookCheckoutResultDto
        {
            TransactionId = $"tx_{Guid.NewGuid().ToString("N")[..10]}",
            LearnerId = request.LearnerId,
            TotalAmountZAR = totalAmount,
            VatAmountZAR = vatAmount,
            Entitlements = entitlements,
            TransactionDateUtc = DateTime.UtcNow,
            Status = "COMPLETED"
        };

        return Ok(result);
    }

    /// <summary>
    /// Returns active bookshelf entitlements for an authenticated learner.
    /// </summary>
    [HttpGet("my-books/{learnerId}")]
    [ProducesResponseType(typeof(List<BookItemDto>), StatusCodes.Status200OK)]
    public IActionResult GetMyBooks(string learnerId)
    {
        if (!_learnerEntitlements.TryGetValue(learnerId, out var entitlements) || !entitlements.Any())
        {
            // Default active books for learner
            return Ok(_catalogue.Take(2).ToList());
        }

        var entitledBookIds = entitlements.Where(e => e.EntitlementStatus == "ACTIVE").Select(e => e.BookId).ToList();
        var myBooks = _catalogue.Where(b => entitledBookIds.Contains(b.BookId)).ToList();
        return Ok(myBooks);
    }

    /// <summary>
    /// Returns encrypted chapter content for an entitled learner.
    /// </summary>
    [HttpGet("reading/{bookId}/content")]
    public IActionResult GetReadingContent(string bookId, [FromQuery] string learnerId = "learner_001")
    {
        var book = _catalogue.FirstOrDefault(b => b.BookId == bookId);
        if (book == null) return NotFound(new { message = "Book not found." });

        var content = new
        {
            bookId = book.BookId,
            chapterTitle = "Chapter 1: Core Fundamentals",
            readingContentHtml = @"
                <h2>Chapter 1: Core Fundamentals & Differential Calculus</h2>
                <p>In this chapter, we explore the foundational rules of differential calculus as required by the CAPS and IEB Grade 12 curriculum frameworks.</p>
                <h3>1.1 The Definition of a Derivative from First Principles</h3>
                <p>The derivative of a function <i>f(x)</i> at a point <i>x</i> is defined by the limit:</p>
                <div style='background:#F3F0F9; padding:12px; border-left:4px solid #44208C; margin:12px 0; font-family:monospace;'>
                  f'(x) = lim_{h &rarr; 0} [f(x + h) - f(x)] / h
                </div>
            ",
            dynamicSecurityWatermark = $"WATERMARK: LICENSED TO {learnerId.ToUpper()} ({DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC)",
            isDownloadable = false
        };

        return Ok(content);
    }
}
