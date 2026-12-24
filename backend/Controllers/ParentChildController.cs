using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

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
[Authorize]
[Route("api/v1/parent")]
public class ParentChildController : ControllerBase
{
    private readonly LampDbContext _db;
    private readonly UserManager<LampUser> _users;
    private readonly IPlatformNervousSystemBroker _platformEvents;

    public ParentChildController(
        LampDbContext db,
        UserManager<LampUser> users,
        IPlatformNervousSystemBroker platformEvents)
    {
        _db = db;
        _users = users;
        _platformEvents = platformEvents;
    }

    /// <summary>Parent linking is unavailable until identity verification and durable relationship storage are configured.</summary>
    [HttpPost("link/request")]
    public async Task<IActionResult> RequestLink([FromBody] ParentLinkRequestDto request)
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(parentId) ||
            !string.Equals(parentId, request.ParentId, StringComparison.Ordinal))
        {
            return Forbid();
        }

        var learner = await FindLearnerByAccountNumberAsync(request.LearnerAccountNumber);
        if (learner is null || learner.PlatformRole != "learner")
        {
            return NotFound();
        }

        var activeOrPending = await _db.ParentLearnerLinks
            .AnyAsync(link =>
                link.ParentId == parentId &&
                link.LearnerId == learner.Id &&
                link.Status != "REVOKED");
        if (activeOrPending)
        {
            return Conflict(new { message = "A pending or active relationship already exists." });
        }

        var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        var link = new ParentLearnerLinkEntity
        {
            ParentId = parentId,
            LearnerId = learner.Id,
            OtpCodeHash = HashOtp(otp),
            Status = "PENDING_VERIFICATION"
        };
        _db.ParentLearnerLinks.Add(link);
        _platformEvents.EnqueueEvent(
            "guardian.link-verification.requested",
            new
            {
                linkId = link.LinkId,
                parentId,
                learnerId = learner.Id
            },
            HttpContext.TraceIdentifier,
            aggregateId: link.LinkId,
            aggregateSequence: 1);
        await _db.SaveChangesAsync();

        return Accepted(new
        {
            relationshipId = link.LinkId,
            status = link.Status,
            message = "Link requested. The learner must verify the OTP."
        });
    }

    /// <summary>Parent linking is unavailable until identity verification and durable relationship storage are configured.</summary>
    [HttpPost("link/verify")]
    public async Task<IActionResult> VerifyLink([FromBody] ParentLinkVerifyDto request)
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(parentId) ||
            !string.Equals(parentId, request.ParentId, StringComparison.Ordinal))
        {
            return Forbid();
        }

        var learner = await FindLearnerByAccountNumberAsync(request.LearnerAccountNumber);
        if (learner is null)
        {
            return NotFound();
        }

        var link = await _db.ParentLearnerLinks
            .SingleOrDefaultAsync(item =>
                item.ParentId == parentId &&
                item.LearnerId == learner.Id &&
                item.Status == "PENDING_VERIFICATION");
        if (link is null ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(link.OtpCodeHash),
                Encoding.UTF8.GetBytes(HashOtp(request.OtpCode))))
        {
            return BadRequest(new { message = "The verification code is invalid." });
        }

        link.Status = "ACTIVE";
        link.VerifiedAtUtc = DateTime.UtcNow;
        var parentRoleId = IdentityCatalog.RoleIdFor(PlatformRoleCodes.ParentGuardian);
        if (!await _db.UserRoleAssignments.AnyAsync(assignment =>
                assignment.UserId == parentId &&
                assignment.RoleId == parentRoleId &&
                assignment.Status == IdentityStatusCodes.Active &&
                assignment.OrganisationId == null &&
                assignment.OrganisationUnitId == null))
        {
            var roleAssignment = new UserRoleAssignmentEntity
            {
                UserId = parentId,
                RoleId = parentRoleId,
                Status = IdentityStatusCodes.Active,
                AssignedByUserId = parentId,
                EffectiveAtUtc = DateTime.UtcNow
            };
            _db.UserRoleAssignments.Add(roleAssignment);
            _db.RoleAssignmentHistory.Add(new RoleAssignmentHistoryEntity
            {
                AssignmentId = roleAssignment.AssignmentId,
                ActorUserId = parentId,
                Action = "VERIFIED",
                Reason = "Guardian role activated after learner relationship verification.",
                CorrelationId = HttpContext.TraceIdentifier
            });
        }
        _db.SecurityAuditEvents.Add(new SecurityAuditEventEntity
        {
            ActorUserId = parentId,
            TargetUserId = learner.Id,
            Action = "guardian.relationship.verified",
            Result = "SUCCEEDED",
            CorrelationId = HttpContext.TraceIdentifier,
            SourceContext = Request.Path.Value ?? "api/v1/parent/link/verify",
            ResourceType = "parent_learner_link",
            ResourceId = link.LinkId
        });
        await _db.SaveChangesAsync();
        return Ok(new
        {
            relationshipId = link.LinkId,
            status = link.Status,
            learnerId = learner.Id
        });
    }

    /// <summary>Relationship management is unavailable until durable relationship storage is configured.</summary>
    [HttpPost("link/revoke")]
    public async Task<IActionResult> RevokeLink([FromBody] ParentLinkRequestDto request)
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(parentId) ||
            !string.Equals(parentId, request.ParentId, StringComparison.Ordinal))
        {
            return Forbid();
        }

        var links = await _db.ParentLearnerLinks
            .Where(item => item.ParentId == parentId && item.Status != "REVOKED")
            .ToListAsync();
        var learner = await FindLearnerByAccountNumberAsync(request.LearnerAccountNumber);
        var link = learner is null
            ? null
            : links.SingleOrDefault(item => item.LearnerId == learner.Id);
        if (link is null)
        {
            return NotFound();
        }

        link.Status = "REVOKED";
        link.RevokedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(new { relationshipId = link.LinkId, status = link.Status });
    }

    /// <summary>Linked children are unavailable until identity verification and durable relationship storage are configured.</summary>
    [HttpGet("children/{parentId}")]
    [Authorize(Roles = PlatformRoleCodes.ParentGuardian)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetLinkedChildren(string parentId)
    {
        var callerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(callerId) ||
            (!User.IsInRole(PlatformRoleCodes.PlatformOwner) && !string.Equals(callerId, parentId, StringComparison.Ordinal)))
        {
            return Forbid();
        }

        var links = await _db.ParentLearnerLinks
            .Where(item => item.ParentId == parentId && item.Status == "ACTIVE")
            .ToListAsync();
        var learners = new List<ParentLinkRelationshipDto>();
        foreach (var link in links)
        {
            var learner = await _users.FindByIdAsync(link.LearnerId);
            if (learner is not null)
            {
                learners.Add(new ParentLinkRelationshipDto
                {
                    RelationshipId = link.LinkId,
                    ParentId = link.ParentId,
                    LearnerAccountNumber = learner.AccountNumber,
                    LearnerName = learner.DisplayName,
                    Grade = learner.Grade ?? string.Empty,
                    School = learner.School ?? string.Empty,
                    Status = link.Status,
                    LinkedAtUtc = link.VerifiedAtUtc ?? link.CreatedAtUtc
                });
            }
        }
        return Ok(learners);
    }

    private static string HashOtp(string otp) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));

    private async Task<LampUser?> FindLearnerByAccountNumberAsync(string accountNumber)
    {
        var normalizedNumber = accountNumber.Trim().ToUpperInvariant();
        return await _users.Users.SingleOrDefaultAsync(user =>
            user.AccountNumber == normalizedNumber || user.Id == accountNumber.Trim());
    }
}
