using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

public class ParentLinkRequestDto
{
    public string ParentId { get; set; } = string.Empty;
    public string LearnerAccountNumber { get; set; } = string.Empty;
}

public class ParentLinkVerifyDto
{
    public string ParentId { get; set; } = string.Empty;
    public string LearnerAccountNumber { get; set; } = string.Empty;
    public string OtpCode { get; set; } = string.Empty;
}

public class ParentLinkRelationshipDto
{
    public string RelationshipId { get; set; } = string.Empty;
    public string ParentId { get; set; } = string.Empty;
    public string LearnerAccountNumber { get; set; } = string.Empty;
    public string LearnerName { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string School { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVE"; // PENDING_VERIFICATION, ACTIVE, REVOKED
    public DateTime LinkedAtUtc { get; set; } = DateTime.UtcNow;
}

[ApiController]
[Authorize(Roles = "parent")]
[Route("api/v1/parent")]
public class ParentChildController : ControllerBase
{
    /// <summary>Parent linking is unavailable until identity verification and durable relationship storage are configured.</summary>
    [HttpPost("link/request")]
    public IActionResult RequestLink([FromBody] ParentLinkRequestDto request)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Parent linking is unavailable until identity verification and durable relationship storage are configured."
        });
    }

    /// <summary>Parent linking is unavailable until identity verification and durable relationship storage are configured.</summary>
    [HttpPost("link/verify")]
    public IActionResult VerifyLink([FromBody] ParentLinkVerifyDto request)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Parent linking is unavailable until identity verification and durable relationship storage are configured."
        });
    }

    /// <summary>Relationship management is unavailable until durable relationship storage is configured.</summary>
    [HttpPost("link/revoke")]
    public IActionResult RevokeLink([FromBody] ParentLinkRequestDto request)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Parent relationship management is unavailable until durable relationship storage is configured."
        });
    }

    /// <summary>Linked children are unavailable until identity verification and durable relationship storage are configured.</summary>
    [HttpGet("children/{parentId}")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetLinkedChildren(string parentId)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Linked children are unavailable until identity verification and durable relationship storage are configured."
        });
    }
}
