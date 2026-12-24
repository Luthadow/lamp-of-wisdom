using System.Text.Json;
using LampOfWisdom.Backend.Data;

namespace LampOfWisdom.Backend.Services;

public interface IPlatformNervousSystemBroker
{
    void EnqueueEvent(
        string eventType,
        object payload,
        string correlationId,
        string? aggregateId = null,
        long? aggregateSequence = null,
        string? causationId = null,
        int schemaVersion = 1);
    Task PublishEventAsync(string eventType, object payload, string correlationId);
    Task SendNotificationAsync(string recipientId, string category, string title, string description, string? relatedEntityId = null);
}

public class PlatformNervousSystemBroker : IPlatformNervousSystemBroker
{
    private readonly LampDbContext _db;
    private readonly ILogger<PlatformNervousSystemBroker> _logger;

    public PlatformNervousSystemBroker(LampDbContext db, ILogger<PlatformNervousSystemBroker> logger)
    {
        _db = db;
        _logger = logger;
    }

    public void EnqueueEvent(
        string eventType,
        object payload,
        string correlationId,
        string? aggregateId = null,
        long? aggregateSequence = null,
        string? causationId = null,
        int schemaVersion = 1)
    {
        if (string.IsNullOrWhiteSpace(eventType) || eventType.Length > 200)
        {
            throw new ArgumentException("Event type must contain 1 to 200 characters.", nameof(eventType));
        }

        if (string.IsNullOrWhiteSpace(correlationId) || correlationId.Length > 128)
        {
            throw new ArgumentException("Correlation ID must contain 1 to 128 characters.", nameof(correlationId));
        }

        if (schemaVersion < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(schemaVersion), "Event schema version must be positive.");
        }

        if (aggregateSequence is not null && string.IsNullOrWhiteSpace(aggregateId))
        {
            throw new ArgumentException("An aggregate ID is required when an aggregate sequence is supplied.", nameof(aggregateId));
        }

        _db.OutboxEvents.Add(new OutboxEventEntity
        {
            EventId = Guid.NewGuid().ToString("N"),
            EventType = eventType,
            CorrelationId = correlationId,
            CausationId = causationId,
            AggregateId = aggregateId,
            AggregateSequence = aggregateSequence,
            SchemaVersion = schemaVersion,
            PayloadJson = JsonSerializer.Serialize(payload),
            Status = OutboxEventStatuses.Pending,
            Processed = false,
            CreatedAtUtc = DateTime.UtcNow,
            NextAttemptAtUtc = DateTime.UtcNow
        });
    }

    public async Task PublishEventAsync(string eventType, object payload, string correlationId)
    {
        try
        {
            EnqueueEvent(eventType, payload, correlationId);
            await _db.SaveChangesAsync();
            _logger.LogInformation("PlatformNervousSystem published event {EventType} with correlation {CorrelationId}", eventType, correlationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish outbox event {EventType}", eventType);
            throw;
        }
    }

    public async Task SendNotificationAsync(string recipientId, string category, string title, string description, string? relatedEntityId = null)
    {
        try
        {
            var notif = new PlatformNotificationEntity
            {
                NotificationId = Guid.NewGuid().ToString(),
                RecipientId = recipientId,
                Category = category,
                Title = title,
                Description = description,
                RelatedEntityId = relatedEntityId,
                IsRead = false,
                CreatedAtUtc = DateTime.UtcNow,
                DeliveryStatus = "PENDING"
            };

            _db.PlatformNotifications.Add(notif);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Persistent notification queued for recipient {RecipientId}: {Title}", recipientId, title);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to dispatch notification to {RecipientId}", recipientId);
            throw;
        }
    }
}
