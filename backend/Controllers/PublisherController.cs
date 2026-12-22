using LampOfWisdom.Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/publisher")]
public class PublisherController : ControllerBase
{
    /// <summary>Publisher uploads are unavailable until asset storage and publisher authorization are configured.</summary>
    [HttpPost("upload")]
    [Authorize(Roles = "publisher")]
    [ProducesResponseType(typeof(BookItemDto), StatusCodes.Status200OK)]
    public IActionResult UploadBook([FromBody] BookUploadRequestDto request)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Publisher uploads are unavailable until asset storage and publisher authorization are configured."
        });
    }

    /// <summary>Publisher review is unavailable until durable moderation storage is configured.</summary>
    [HttpPost("review/approve")]
    [Authorize(Policy = "PlatformOwner")]
    [ProducesResponseType(typeof(BookItemDto), StatusCodes.Status200OK)]
    public IActionResult ApproveBook([FromQuery] string bookId, [FromQuery] decimal? finalPriceZAR = null)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Publisher review is unavailable until durable moderation storage is configured."
        });
    }

    /// <summary>Book publication is unavailable until durable moderation and catalogue storage are configured.</summary>
    [HttpPost("publish")]
    [Authorize(Policy = "PlatformOwner")]
    [ProducesResponseType(typeof(BookItemDto), StatusCodes.Status200OK)]
    public IActionResult PublishBook([FromQuery] string bookId)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Book publication is unavailable until durable moderation and catalogue storage are configured."
        });
    }
}
