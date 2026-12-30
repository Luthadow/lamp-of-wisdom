using System.Diagnostics;
using System.Security.Claims;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Reflection;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Authorize(Policy = "PlatformOwner")]
[Route("api/v1/admin")]
public class SuperAdminEnterpriseController : ControllerBase
{
    private readonly IPayFastService _payFastService;
    private readonly IHostEnvironment _environment;
    private readonly UserManager<LampUser> _users;
    private readonly LampDbContext _db;
    private readonly ISecurityAuditService _audit;
    private readonly TimeProvider _timeProvider;
    private readonly CommercialActivationSwitchesOptions _commercialSwitches;

    public SuperAdminEnterpriseController(
        IPayFastService payFastService,
        IHostEnvironment environment,
        UserManager<LampUser> users,
        LampDbContext db,
        ISecurityAuditService audit,
        TimeProvider timeProvider,
        IOptions<CommercialActivationSwitchesOptions> commercialSwitches)
    {
        _payFastService = payFastService;
        _environment = environment;
        _users = users;
        _db = db;
        _audit = audit;
        _timeProvider = timeProvider;
        _commercialSwitches = commercialSwitches.Value;
    }

    [HttpGet("overview")]
    [ProducesResponseType(typeof(EnterpriseOverviewDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEnterpriseOverview(CancellationToken cancellationToken)
    {
        var timer = Stopwatch.StartNew();
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var aiUsageSince = now.AddDays(-30);

        var totalUsers = await _db.Users.LongCountAsync(cancellationToken);
        var activeUsers = await _db.Users.LongCountAsync(
            user => user.AccountStatus == IdentityStatusCodes.Active,
            cancellationToken);
        var activeInstitutions = await (
            from institution in _db.Institutions
            join organisation in _db.Organisations
                on institution.OrganisationId equals organisation.OrganisationId
            where organisation.Status == IdentityStatusCodes.Active
            select institution.InstitutionId)
            .LongCountAsync(cancellationToken);
        var liveClassrooms = await _db.ClassroomSessions.LongCountAsync(
            session => session.Status == ClassroomSessionStatuses.Live,
            cancellationToken);
        var aiRequests = await _db.AiUsageRecords.LongCountAsync(
            record => record.TimestampUtc >= aiUsageSince,
            cancellationToken);
        var failedAiRequests = await _db.AiUsageRecords.LongCountAsync(
            record => record.TimestampUtc >= aiUsageSince && !record.Success,
            cancellationToken);
        var aiSpendZar = await _db.AiUsageRecords
            .Where(record => record.TimestampUtc >= aiUsageSince && record.Success)
            .SumAsync(record => (decimal?)record.CalculatedCostZAR, cancellationToken) ?? 0m;
        var outboxBacklog = await _db.OutboxEvents.LongCountAsync(
            item => item.Status == OutboxEventStatuses.Pending ||
                    item.Status == OutboxEventStatuses.Retrying ||
                    item.Status == OutboxEventStatuses.Processing,
            cancellationToken);
        var deadLetteredEvents = await _db.OutboxEvents.LongCountAsync(
            item => item.Status == OutboxEventStatuses.DeadLettered,
            cancellationToken);
        timer.Stop();

        return Ok(new EnterpriseOverviewDto
        {
            AsOfUtc = _timeProvider.GetUtcNow(),
            TotalUsers = totalUsers,
            ActiveUsers = activeUsers,
            ActiveInstitutions = activeInstitutions,
            LiveClassrooms = liveClassrooms,
            AiRequestsLast30Days = aiRequests,
            FailedAiRequestsLast30Days = failedAiRequests,
            AiSpendZarLast30Days = aiSpendZar,
            OutboxBacklog = outboxBacklog,
            DeadLetteredEvents = deadLetteredEvents,
            DatabaseStatus = "HEALTHY",
            DatabaseQueryLatencyMs = timer.ElapsedMilliseconds,
            CommercialSwitches = new CommercialSwitchStatusDto
            {
                SubscriptionPaymentActivation = _commercialSwitches.SubscriptionPaymentActivation,
                RecurringBillingActivation = _commercialSwitches.RecurringBillingActivation,
                AddOnPurchaseActivation = _commercialSwitches.AddOnPurchaseActivation,
                TutorPayoutActivation = _commercialSwitches.TutorPayoutActivation,
                BankTransferActivation = _commercialSwitches.BankTransferActivation
            }
        });
    }

    [HttpGet("institutions")]
    [ProducesResponseType(typeof(SuperAdminInstitutionDirectoryDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInstitutions(
        [FromQuery] string? search,
        [FromQuery] int limit = 50,
        [FromQuery] int offset = 0,
        CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > 100)
        {
            return BadRequest(new { message = "Limit must be between 1 and 100." });
        }
        if (offset is < 0 or > 100_000)
        {
            return BadRequest(new { message = "Offset must be between 0 and 100000." });
        }
        if (search is not null && search.Trim().Length > 120)
        {
            return BadRequest(new { message = "Search must not exceed 120 characters." });
        }

        var query = _db.Institutions
            .AsNoTracking()
            .Join(
                _db.Organisations.AsNoTracking(),
                institution => institution.OrganisationId,
                organisation => organisation.OrganisationId,
                (institution, organisation) => new { Institution = institution, Organisation = organisation });
        var normalizedSearch = search?.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            query = query.Where(item =>
                item.Organisation.Name.ToLower().Contains(normalizedSearch) ||
                item.Institution.InstitutionType.ToLower().Contains(normalizedSearch) ||
                item.Organisation.Status.ToLower().Contains(normalizedSearch));
        }

        var totalCount = await query.LongCountAsync(cancellationToken);
        var institutions = await query
            .OrderBy(item => item.Organisation.Name)
            .ThenBy(item => item.Institution.InstitutionId)
            .Skip(offset)
            .Take(limit)
            .Select(item => new
            {
                item.Institution.InstitutionId,
                item.Organisation.Name,
                item.Institution.InstitutionType,
                item.Institution.RegistrationNumber,
                item.Organisation.Status
            })
            .ToListAsync(cancellationToken);
        var institutionIds = institutions.Select(item => item.InstitutionId).ToArray();
        var learnerCounts = await _db.LearnerSubjectEnrollments
            .AsNoTracking()
            .Where(item =>
                item.InstitutionId.HasValue &&
                institutionIds.Contains(item.InstitutionId.Value) &&
                item.Status == "ACTIVE")
            .GroupBy(item => item.InstitutionId)
            .Select(group => new
            {
                InstitutionId = group.Key!.Value,
                LearnerCount = group.Select(item => item.LearnerId).Distinct().LongCount()
            })
            .ToDictionaryAsync(item => item.InstitutionId, item => item.LearnerCount, cancellationToken);
        var records = institutions.Select(item => new SuperAdminInstitutionRecordDto(
            item.InstitutionId,
            item.Name,
            item.InstitutionType,
            item.RegistrationNumber,
            item.Status,
            learnerCounts.GetValueOrDefault(item.InstitutionId)));

        return Ok(new SuperAdminInstitutionDirectoryDto(
            _timeProvider.GetUtcNow(),
            offset,
            limit,
            totalCount,
            records.ToArray()));
    }

    /// <summary>
    /// Returns backend-reported health telemetry; unimplemented dependency checks are marked unverified.
    /// </summary>
    [HttpGet("health")]
    [ProducesResponseType(typeof(EnterpriseHealthResponseDto), StatusCodes.Status200OK)]
    public IActionResult GetEnterpriseHealth()
    {
        var preflight = _payFastService.RunPreflightChecks();
        var response = new EnterpriseHealthResponseDto
        {
            OverallStatus = preflight.Success ? "HEALTHY" : "DEGRADED",
            Timestamp = DateTime.UtcNow.ToString("O"),
            Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "unknown",
            Environment = _environment.EnvironmentName,
            Subsystems = preflight.Checks
        };
        return Ok(response);
    }

    /// <summary>
    /// Returns explicit verification status for each production dependency.
    /// </summary>
    [HttpPost("preflight")]
    [ProducesResponseType(typeof(PreflightCheckResultDto), StatusCodes.Status200OK)]
    public IActionResult RunPreflightDiagnostics()
    {
        var result = _payFastService.RunPreflightChecks();

        return Ok(result);
    }

    /// <summary>
    /// Returns commercial launch gate status and requirement sign-offs.
    /// </summary>
    [HttpGet("launch-gate")]
    [ProducesResponseType(typeof(LaunchGateDetailsDto), StatusCodes.Status200OK)]
    public IActionResult GetLaunchGate()
    {
        var details = _payFastService.GetLaunchGateDetails();
        return Ok(details);
    }

    /// <summary>
    /// Launch-gate approvals are unavailable until backed by a durable audit workflow.
    /// </summary>
    [HttpPost("launch-gate/signoff")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult SignOffLaunchRequirement([FromQuery] string requirementKey, [FromQuery] bool approved, [FromQuery] string ownerId = "Platform Owner")
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Launch-gate approvals are disabled until they are backed by a durable audit workflow."
        });
    }

    /// <summary>
    /// Executive actions are unavailable until their operations and audit trail are implemented.
    /// </summary>
    [HttpPost("execute-action")]
    [ProducesResponseType(StatusCodes.Status501NotImplemented)]
    public IActionResult ExecuteExecutiveAction([FromBody] ExecutiveActionRequestDto request)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = "Executive actions are unavailable until their operations and audit trail are implemented."
        });
    }

    /// <summary>
    /// Returns recent durable security events without exposing request payloads or credentials.
    /// </summary>
    [HttpGet("audit-logs")]
    [ProducesResponseType(typeof(IReadOnlyList<SystemAuditLogEntryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAuditLogs(
        [FromQuery] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > 100)
        {
            return BadRequest(new { message = "Limit must be between 1 and 100." });
        }

        var records = await _db.SecurityAuditEvents
            .AsNoTracking()
            .OrderByDescending(item => item.OccurredAtUtc)
            .ThenByDescending(item => item.EventId)
            .Take(limit)
            .Select(item => new
            {
                item.EventId,
                item.ActorUserId,
                item.TargetUserId,
                item.Action,
                item.Result,
                item.SourceContext,
                item.Reason,
                item.ResourceType,
                item.ResourceId,
                item.CorrelationId,
                item.OccurredAtUtc
            })
            .ToListAsync(cancellationToken);

        return Ok(records.Select(item => new SystemAuditLogEntryDto
        {
            AuditId = item.EventId.ToString("D"),
            ActorId = item.ActorUserId ?? string.Empty,
            TargetUserId = item.TargetUserId,
            Action = item.Action,
            Result = item.Result,
            Module = item.SourceContext,
            Details = item.Reason ?? string.Empty,
            ResourceType = item.ResourceType,
            ResourceId = item.ResourceId,
            CorrelationId = item.CorrelationId,
            Timestamp = item.OccurredAtUtc
        }));
    }

    [HttpPost("identity/users/{userId}/suspend")]
    [ProducesResponseType(typeof(AccountGovernanceResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> SuspendUser(
        string userId,
        [FromBody] AccountSuspensionDto request,
        CancellationToken cancellationToken)
    {
        var reason = request?.Reason?.Trim();
        if (string.IsNullOrWhiteSpace(reason))
        {
            return BadRequest(new { message = "A suspension reason is required." });
        }

        var user = await _users.FindByIdAsync(userId);
        if (user is null)
        {
            return NotFound();
        }

        var actorUserId = GetActorUserId();
        if (actorUserId is null)
        {
            return Forbid();
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var result = await _users.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(error => error.Description) });
        }

        await _audit.RecordAsync(
            "identity.user.suspend",
            "SUCCEEDED",
            Request.Path.Value ?? "api/v1/admin/identity/users/suspend",
            actorUserId,
            user.Id,
            reason,
            resourceType: "user",
            resourceId: user.Id,
            cancellationToken: cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Ok(new AccountGovernanceResultDto
        {
            UserId = user.Id,
            Status = "SUSPENDED",
            Reason = reason
        });
    }

    [HttpGet("identity/users")]
    [ProducesResponseType(typeof(SuperAdminUserDirectoryDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? search,
        [FromQuery] int limit = 50,
        [FromQuery] int offset = 0,
        CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > 100)
        {
            return BadRequest(new { message = "Limit must be between 1 and 100." });
        }
        if (offset is < 0 or > 100_000)
        {
            return BadRequest(new { message = "Offset must be between 0 and 100000." });
        }
        if (search is not null && search.Trim().Length > 120)
        {
            return BadRequest(new { message = "Search must not exceed 120 characters." });
        }

        var query = _db.Users.AsNoTracking();
        var normalizedSearch = search?.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            query = query.Where(user =>
                user.DisplayName.ToLower().Contains(normalizedSearch) ||
                (user.Email != null && user.Email.ToLower().Contains(normalizedSearch)) ||
                user.PlatformRole.ToLower().Contains(normalizedSearch) ||
                user.AccountStatus.ToLower().Contains(normalizedSearch));
        }

        var totalCount = await query.LongCountAsync(cancellationToken);
        var users = await query
            .OrderBy(user => user.DisplayName)
            .ThenBy(user => user.Id)
            .Skip(offset)
            .Take(limit)
            .Select(user => new SuperAdminUserRecordDto(
                user.Id,
                user.DisplayName,
                user.Email,
                user.PlatformRole,
                user.AccountStatus,
                user.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Ok(new SuperAdminUserDirectoryDto(
            _timeProvider.GetUtcNow(),
            offset,
            limit,
            totalCount,
            users));
    }

    [HttpPost("identity/users/{userId}/reinstate")]
    [ProducesResponseType(typeof(AccountGovernanceResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ReinstateUser(
        string userId,
        [FromQuery] string? reason,
        CancellationToken cancellationToken)
    {
        var auditReason = string.IsNullOrWhiteSpace(reason)
            ? "Reinstated by platform owner."
            : reason.Trim();
        if (auditReason.Length > 500)
        {
            return BadRequest(new { message = "Reason must not exceed 500 characters." });
        }

        var user = await _users.FindByIdAsync(userId);
        if (user is null)
        {
            return NotFound();
        }

        var actorUserId = GetActorUserId();
        if (actorUserId is null)
        {
            return Forbid();
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var result = await _users.SetLockoutEndDateAsync(user, null);
        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(error => error.Description) });
        }

        await _audit.RecordAsync(
            "identity.user.reinstate",
            "SUCCEEDED",
            Request.Path.Value ?? "api/v1/admin/identity/users/reinstate",
            actorUserId,
            user.Id,
            auditReason,
            resourceType: "user",
            resourceId: user.Id,
            cancellationToken: cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Ok(new AccountGovernanceResultDto
        {
            UserId = user.Id,
            Status = "ACTIVE",
            Reason = auditReason
        });
    }

    private string? GetActorUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ??
        User.FindFirstValue("sub");
}

public sealed class EnterpriseOverviewDto
{
    public DateTimeOffset AsOfUtc { get; set; }
    public long TotalUsers { get; set; }
    public long ActiveUsers { get; set; }
    public long ActiveInstitutions { get; set; }
    public long LiveClassrooms { get; set; }
    public long AiRequestsLast30Days { get; set; }
    public long FailedAiRequestsLast30Days { get; set; }
    public decimal AiSpendZarLast30Days { get; set; }
    public long OutboxBacklog { get; set; }
    public long DeadLetteredEvents { get; set; }
    public string DatabaseStatus { get; set; } = "UNKNOWN";
    public long DatabaseQueryLatencyMs { get; set; }
    public CommercialSwitchStatusDto CommercialSwitches { get; set; } = new();
}

public sealed record SuperAdminInstitutionDirectoryDto(
    DateTimeOffset AsOfUtc,
    int Offset,
    int Limit,
    long TotalCount,
    IReadOnlyList<SuperAdminInstitutionRecordDto> Institutions);

public sealed record SuperAdminInstitutionRecordDto(
    Guid InstitutionId,
    string Name,
    string InstitutionType,
    string? RegistrationNumber,
    string Status,
    long LearnersWithActiveSubjectEnrollments);

public sealed record SuperAdminUserDirectoryDto(
    DateTimeOffset AsOfUtc,
    int Offset,
    int Limit,
    long TotalCount,
    IReadOnlyList<SuperAdminUserRecordDto> Users);

public sealed record SuperAdminUserRecordDto(
    string UserId,
    string DisplayName,
    string? Email,
    string PlatformRole,
    string AccountStatus,
    DateTime CreatedAtUtc);

public sealed class CommercialSwitchStatusDto
{
    public bool SubscriptionPaymentActivation { get; set; }
    public bool RecurringBillingActivation { get; set; }
    public bool AddOnPurchaseActivation { get; set; }
    public bool TutorPayoutActivation { get; set; }
    public bool BankTransferActivation { get; set; }
}

public class EnterpriseHealthResponseDto
{
    public string OverallStatus { get; set; } = "UNKNOWN";
    public string Timestamp { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty;
    public List<PreflightCheckItemDto> Subsystems { get; set; } = new();
}

public class ExecutiveActionRequestDto
{
    public string ActionName { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string OwnerId { get; set; } = "Platform Owner";
}

public class ExecutiveActionExecutionResultDto
{
    public string ActionId { get; set; } = string.Empty;
    public string ActionName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string InitiatingAdministrator { get; set; } = string.Empty;
    public string StartTimestamp { get; set; } = string.Empty;
    public string CompletionTimestamp { get; set; } = string.Empty;
    public string AuditReference { get; set; } = string.Empty;
}

public class SystemAuditLogEntryDto
{
    public string AuditId { get; set; } = string.Empty;
    public string ActorId { get; set; } = string.Empty;
    public string? TargetUserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string? ResourceType { get; set; }
    public string? ResourceId { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

public class AccountSuspensionDto
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(500)]
    public string? Reason { get; set; }
}

public class AccountGovernanceResultDto
{
    public string UserId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Reason { get; set; }
}
