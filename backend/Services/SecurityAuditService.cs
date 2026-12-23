using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;

namespace LampOfWisdom.Backend.Services;

public interface ISecurityAuditService
{
    Task RecordAsync(
        string action,
        string result,
        string sourceContext,
        string? actorUserId = null,
        string? targetUserId = null,
        string? reason = null,
        Guid? organisationId = null,
        string? resourceType = null,
        string? resourceId = null,
        CancellationToken cancellationToken = default);
}

public sealed class SecurityAuditService : ISecurityAuditService
{
    private readonly LampDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly TimeProvider _timeProvider;

    public SecurityAuditService(
        LampDbContext db,
        IHttpContextAccessor httpContextAccessor,
        TimeProvider timeProvider)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
        _timeProvider = timeProvider;
    }

    public async Task RecordAsync(
        string action,
        string result,
        string sourceContext,
        string? actorUserId = null,
        string? targetUserId = null,
        string? reason = null,
        Guid? organisationId = null,
        string? resourceType = null,
        string? resourceId = null,
        CancellationToken cancellationToken = default)
    {
        var context = _httpContextAccessor.HttpContext;
        var eventRecord = new SecurityAuditEventEntity
        {
            OccurredAtUtc = _timeProvider.GetUtcNow().UtcDateTime,
            ActorUserId = actorUserId,
            TargetUserId = targetUserId,
            Action = action,
            Result = result,
            CorrelationId = context?.TraceIdentifier ?? Guid.NewGuid().ToString("N"),
            SourceContext = string.IsNullOrWhiteSpace(sourceContext)
                ? context?.Request.Path.Value ?? "unknown"
                : sourceContext,
            OrganisationId = organisationId,
            ResourceType = resourceType,
            ResourceId = resourceId,
            Reason = reason
        };
        _db.SecurityAuditEvents.Add(eventRecord);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
