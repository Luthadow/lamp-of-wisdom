using System.Security.Claims;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Authorize(Policy = "PlatformOwner")]
[Route("api/v1/admin/email")]
public sealed class AdminEmailOperationsController : ControllerBase
{
    private readonly LampDbContext _db;
    private readonly ISecurityAuditService _audit;
    private readonly EmailOptions _options;
    private readonly EmailWorkerState _workerState;
    private readonly TimeProvider _timeProvider;

    public AdminEmailOperationsController(
        LampDbContext db,
        ISecurityAuditService audit,
        IOptions<EmailOptions> options,
        EmailWorkerState workerState,
        TimeProvider timeProvider)
    {
        _db = db;
        _audit = audit;
        _options = options.Value;
        _workerState = workerState;
        _timeProvider = timeProvider;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var counts = await _db.EmailOutbox
            .AsNoTracking()
            .GroupBy(item => item.Status)
            .Select(group => new { status = group.Key, count = group.LongCount() })
            .ToDictionaryAsync(item => item.status, item => item.count, cancellationToken);

        var oldestQueuedAtUtc = await _db.EmailOutbox
            .AsNoTracking()
            .Where(item =>
                item.Status == EmailDeliveryStatuses.Queued ||
                item.Status == EmailDeliveryStatuses.Processing ||
                item.Status == EmailDeliveryStatuses.RetryPending)
            .MinAsync(item => (DateTime?)item.CreatedAtUtc, cancellationToken);

        var averageDeliveryLatencyMs = await _db.EmailDeliveryAttempts
            .AsNoTracking()
            .Where(item => item.Status == EmailDeliveryStatuses.Sent && item.DurationMilliseconds != null)
            .AverageAsync(item => (double?)item.DurationMilliseconds, cancellationToken);

        return Ok(new
        {
            enabled = _options.Enabled,
            worker = new
            {
                enabled = _workerState.IsEnabled,
                processing = _workerState.IsProcessing,
                lastPollAtUtc = _workerState.LastPollAtUtc,
                lastSuccessfulDeliveryAtUtc = _workerState.LastSuccessfulDeliveryAtUtc
            },
            smtpConnectivity = "NOT_TESTED",
            senders = _options.GetSenderStatuses(),
            statuses = counts,
            oldestQueuedAgeSeconds = oldestQueuedAtUtc is null
                ? (double?)null
                : Math.Max(0, (_timeProvider.GetUtcNow().UtcDateTime - oldestQueuedAtUtc.Value).TotalSeconds),
            averageDeliveryLatencyMilliseconds = averageDeliveryLatencyMs
        });
    }

    [HttpGet("deliveries")]
    public async Task<IActionResult> GetDeliveries(
        [FromQuery] string? status,
        [FromQuery] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > 100)
        {
            return BadRequest(new { message = "Limit must be between 1 and 100." });
        }

        var query = _db.EmailOutbox.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = status.Trim().ToUpperInvariant();
            if (!AllowedStatuses.Contains(normalizedStatus))
            {
                return BadRequest(new { message = "Email delivery status is invalid." });
            }

            query = query.Where(item => item.Status == normalizedStatus);
        }

        var items = await query
            .OrderByDescending(item => item.CreatedAtUtc)
            .Take(limit)
            .Select(item => new
            {
                item.EmailId,
                item.SenderKey,
                item.TemplateKey,
                item.TemplateVersion,
                item.Category,
                item.Status,
                item.AttemptCount,
                item.CreatedAtUtc,
                item.LastAttemptAtUtc,
                item.SentAtUtc,
                item.LastErrorType
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("{emailId}/attempts")]
    public async Task<IActionResult> GetAttempts(string emailId, CancellationToken cancellationToken)
    {
        var exists = await _db.EmailOutbox
            .AsNoTracking()
            .AnyAsync(item => item.EmailId == emailId, cancellationToken);
        if (!exists)
        {
            return NotFound();
        }

        var attempts = await _db.EmailDeliveryAttempts
            .AsNoTracking()
            .Where(item => item.EmailId == emailId)
            .OrderBy(item => item.AttemptNumber)
            .Select(item => new
            {
                item.AttemptNumber,
                item.Status,
                item.StartedAtUtc,
                item.CompletedAtUtc,
                item.DurationMilliseconds,
                item.ErrorType
            })
            .ToListAsync(cancellationToken);

        return Ok(attempts);
    }

    [HttpPost("{emailId}/retry")]
    public async Task<IActionResult> Retry(string emailId, CancellationToken cancellationToken)
    {
        var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(actorId))
        {
            return Forbid();
        }

        var strategy = _db.Database.CreateExecutionStrategy();
        IActionResult result = StatusCode(StatusCodes.Status500InternalServerError);
        await strategy.ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
            var email = await _db.EmailOutbox
                .SingleOrDefaultAsync(item => item.EmailId == emailId, cancellationToken);
            if (email is null)
            {
                result = NotFound();
                return;
            }

            if (email.Status is not (EmailDeliveryStatuses.Failed or EmailDeliveryStatuses.DeadLetter))
            {
                result = Conflict(new { message = "Only failed or dead-lettered emails can be retried." });
                return;
            }

            email.Status = EmailDeliveryStatuses.Queued;
            email.AttemptCount = 0;
            email.NextAttemptAtUtc = _timeProvider.GetUtcNow().UtcDateTime;
            email.LeaseOwner = null;
            email.LeaseExpiresAtUtc = null;
            email.LastErrorType = null;
            email.SentAtUtc = null;
            await _audit.RecordAsync(
                "email.delivery.retry",
                "SUCCEEDED",
                HttpContext.Request.Path.Value ?? "admin/email",
                actorUserId: actorId,
                reason: $"Retried failed email delivery {emailId}.",
                resourceType: "email_outbox",
                resourceId: emailId,
                cancellationToken: cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            result = Accepted(new { emailId, status = EmailDeliveryStatuses.Queued });
        });

        return result;
    }

    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.Ordinal)
    {
        EmailDeliveryStatuses.Queued,
        EmailDeliveryStatuses.Processing,
        EmailDeliveryStatuses.Sent,
        EmailDeliveryStatuses.Failed,
        EmailDeliveryStatuses.RetryPending,
        EmailDeliveryStatuses.Cancelled,
        EmailDeliveryStatuses.DeadLetter
    };
}
