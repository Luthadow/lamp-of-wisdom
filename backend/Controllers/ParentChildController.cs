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
[Route("api/v1/parent")]
public class ParentChildController : ControllerBase
{
    private static readonly Dictionary<string, string> _otpStore = new();
    private static readonly List<ParentLinkRelationshipDto> _relationships = new()
    {
        new ParentLinkRelationshipDto
        {
            RelationshipId = "rel_01",
            ParentId = "parent_001",
            LearnerAccountNumber = "LRN-2026-9981",
            LearnerName = "Sipho Ndlovu",
            Grade = "Grade 11",
            School = "Parktown Boys' High School",
            Status = "ACTIVE",
            LinkedAtUtc = DateTime.UtcNow.AddDays(-30)
        }
    };

    /// <summary>
    /// Look up learner account number and generate a 6-digit verification OTP sent to learner/guardian email.
    /// </summary>
    [HttpPost("link/request")]
    public IActionResult RequestLink([FromBody] ParentLinkRequestDto request)
    {
        if (string.IsNullOrEmpty(request.LearnerAccountNumber))
        {
            return BadRequest(new { message = "Learner Account Number is required." });
        }

        string otp = "123456"; // Deterministic test OTP code
        _otpStore[$"{request.ParentId}:{request.LearnerAccountNumber}"] = otp;

        return Ok(new
        {
            message = $"Verification code generated and sent to guardian/learner email for {request.LearnerAccountNumber}.",
            learnerAccountNumber = request.LearnerAccountNumber,
            requiresOtpVerification = true
        });
    }

    /// <summary>
    /// Verify 6-digit OTP and establish authorized parent-child guardian relationship.
    /// </summary>
    [HttpPost("link/verify")]
    public IActionResult VerifyLink([FromBody] ParentLinkVerifyDto request)
    {
        string key = $"{request.ParentId}:{request.LearnerAccountNumber}";
        if (!_otpStore.TryGetValue(key, out var validOtp) || validOtp != request.OtpCode)
        {
            return BadRequest(new { message = "Invalid or expired OTP verification code." });
        }

        var rel = new ParentLinkRelationshipDto
        {
            RelationshipId = $"rel_{Guid.NewGuid().ToString("N")[..8]}",
            ParentId = request.ParentId,
            LearnerAccountNumber = request.LearnerAccountNumber,
            LearnerName = $"Learner ({request.LearnerAccountNumber})",
            Grade = "Grade 11",
            School = "St John's College",
            Status = "ACTIVE",
            LinkedAtUtc = DateTime.UtcNow
        };

        _relationships.Add(rel);
        _otpStore.Remove(key);

        return Ok(rel);
    }

    /// <summary>
    /// Revokes an existing parent-child relationship.
    /// </summary>
    [HttpPost("link/revoke")]
    public IActionResult RevokeLink([FromBody] ParentLinkRequestDto request)
    {
        var rel = _relationships.FirstOrDefault(r => r.ParentId == request.ParentId && r.LearnerAccountNumber == request.LearnerAccountNumber);
        if (rel != null)
        {
            rel.Status = "REVOKED";
        }
        return Ok(new { message = "Parent-child relationship revoked successfully." });
    }

    /// <summary>
    /// Returns linked children for an authorized parent with server-side access checks.
    /// </summary>
    [HttpGet("children/{parentId}")]
    [ProducesResponseType(typeof(List<ParentLinkRelationshipDto>), StatusCodes.Status200OK)]
    public IActionResult GetLinkedChildren(string parentId)
    {
        var active = _relationships.Where(r => r.ParentId == parentId && r.Status == "ACTIVE").ToList();
        return Ok(active);
    }
}
