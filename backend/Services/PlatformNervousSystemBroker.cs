using System.Text.Json;
using LampOfWisdom.Backend.Data;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Services;

public interface IPlatformNervousSystemBroker
{
    Task PublishEventAsync(string eventType, object payload, string correlationId);
    Task SendNotificationAsync(string recipientId, string category, string title, string description, string? relatedEntityId = null);
}

public class PlatformNervousSystemBroker : IPlatformNervousSystemBroker
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PlatformNervousSystemBroker> _logger;

    public PlatformNervousSystemBroker(IServiceProvider serviceProvider, ILogger<PlatformNervousSystemBroker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task PublishEventAsync(string eventType, object payload, string correlationId)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<LampDbContext>();

            var outbox = new OutboxEventEntity
            {
                EventId = Guid.NewGuid().ToString(),
                EventType = eventType,
                CorrelationId = correlationId,
                PayloadJson = JsonSerializer.Serialize(payload),
                Processed = true, // Immediate transactional delivery for staging
                CreatedAtUtc = DateTime.UtcNow,
                ProcessedAtUtc = DateTime.UtcNow
            };

            db.OutboxEvents.Add(outbox);
            await db.SaveChangesAsync();
            _logger.LogInformation("PlatformNervousSystem published event {EventType} with correlation {CorrelationId}", eventType, correlationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish outbox event {EventType}", eventType);
        }
    }

    public async Task SendNotificationAsync(string recipientId, string category, string title, string description, string? relatedEntityId = null)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<LampDbContext>();

            var notif = new PlatformNotificationEntity
            {
                NotificationId = Guid.NewGuid().ToString(),
                RecipientId = recipientId,
                Category = category,
                Title = title,
                Description = description,
                RelatedEntityId = relatedEntityId,
                IsRead = false,
                CreatedAtUtc = DateTime.UtcNow
            };

            db.PlatformNotifications.Add(notif);
            await db.SaveChangesAsync();
            _logger.LogInformation("Persistent notification dispatched to recipient {RecipientId}: {Title}", recipientId, title);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to dispatch notification to {RecipientId}", recipientId);
        }
    }
}
