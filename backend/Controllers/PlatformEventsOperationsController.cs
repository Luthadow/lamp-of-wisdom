using System.Security.Claims;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Authorize(Policy = "PlatformOwner")]
[Route("api/v1/admin/platform-events")]
public sealed class PlatformEventsOperationsController : ControllerBase
{
    private readonly LampDbContext _db;
    private readonly ISecurityAuditService _audit;
    private readonly TimeProvider _timeProvider;

    public PlatformEventsOperationsController(
        LampDbContext db,
        ISecurityAuditService audit,
        TimeProvider timeProvider)
    {
        _db = db;
        _audit = audit;
        _timeProvider = timeProvider;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var statusCounts = await _db.OutboxEvents
            .AsNoTracking()
            .GroupBy(item => item.Status)
            .Select(group => new { status = group.Key, count = group.LongCount() })
            .ToDictionaryAsync(item => item.status, item => item.count, cancellationToken);

        var oldestPendingAtUtc = await _db.OutboxEvents
            .AsNoTracking()
            .Where(item =>
                item.Status == OutboxEventStatuses.Pending ||
                item.Status == OutboxEventStatuses.Retrying ||
                item.Status == OutboxEventStatuses.Processing)
            .MinAsync(item => (DateTime?)item.CreatedAtUtc, cancellationToken);

        var attemptsInProgress = await _db.OutboxEvents
            .AsNoTracking()
            .Where(item =>
                item.Status == OutboxEventStatuses.Retrying ||
                item.Status == OutboxEventStatuses.DeadLettered)
            .SumAsync(item => (long?)item.RetryCount, cancellationToken) ?? 0;

        return Ok(new
        {
            statuses = statusCounts,
            oldestUnprocessedEventAgeSeconds = oldestPendingAtUtc is null
                ? (double?)null
                : Math.Max(0, (_timeProvider.GetUtcNow().UtcDateTime - oldestPendingAtUtc.Value).TotalSeconds),
            retryAttemptsForRetryingOrDeadLettered = attemptsInProgress
        });
    }

    [HttpGet("dead-lettered")]
    public async Task<IActionResult> GetDeadLettered(
        [FromQuery] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > 100)
        {
            return BadRequest(new { message = "Limit must be between 1 and 100." });
        }

        var items = await _db.OutboxEvents
            .AsNoTracking()
            .Where(item => item.Status == OutboxEventStatuses.DeadLettered)
            .OrderBy(item => item.CreatedAtUtc)
            .Take(limit)
            .Select(item => new
            {
                item.EventId,
                item.EventType,
                item.SchemaVersion,
                item.CorrelationId,
                item.RetryCount,
                item.CreatedAtUtc,
                item.LastError
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpPost("{eventId}/retry")]
    public async Task<IActionResult> RetryDeadLettered(
        string eventId,
        CancellationToken cancellationToken)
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
            var item = await _db.OutboxEvents
                .SingleOrDefaultAsync(candidate => candidate.EventId == eventId, cancellationToken);
            if (item is null)
            {
                result = NotFound();
                return;
            }

            if (item.Status != OutboxEventStatuses.DeadLettered)
            {
                result = Conflict(new { message = "Only dead-lettered events can be retried." });
                return;
            }

            var affectedRows = await _db.OutboxEvents
                .Where(candidate =>
                    candidate.EventId == eventId &&
                    candidate.Status == OutboxEventStatuses.DeadLettered)
                .ExecuteUpdateAsync(update => update
                    .SetProperty(candidate => candidate.Status, OutboxEventStatuses.Pending)
                    .SetProperty(candidate => candidate.Processed, false)
                    .SetProperty(candidate => candidate.RetryCount, 0)
                    .SetProperty(candidate => candidate.NextAttemptAtUtc, _timeProvider.GetUtcNow().UtcDateTime)
                    .SetProperty(candidate => candidate.LeaseOwner, (string?)null)
                    .SetProperty(candidate => candidate.LeaseExpiresAtUtc, (DateTime?)null)
                    .SetProperty(candidate => candidate.LastError, (string?)null)
                    .SetProperty(candidate => candidate.ProcessedAtUtc, (DateTime?)null),
                    cancellationToken);
            if (affectedRows != 1)
            {
                result = Conflict(new { message = "The event state changed; refresh and try again." });
                return;
            }

            await _audit.RecordAsync(
                "platform_event.retry",
                "SUCCEEDED",
                HttpContext.Request.Path.Value ?? "platform-events",
                actorUserId: actorId,
                reason: $"Retried dead-lettered event {eventId}.",
                resourceType: "platform_outbox_event",
                resourceId: eventId,
                cancellationToken: cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            result = Accepted(new { eventId, status = OutboxEventStatuses.Pending });
        });

        return result;
    }
}
