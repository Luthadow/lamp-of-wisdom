using LampOfWisdom.Backend.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Services;

public sealed class PlatformEventDispatcher : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly PlatformEventDispatcherOptions _options;
    private readonly ILogger<PlatformEventDispatcher> _logger;
    private readonly string _leaseOwner = $"{Environment.MachineName}:{Environment.ProcessId}:{Guid.NewGuid():N}";
    private bool _warnedMissingConsumers;

    public PlatformEventDispatcher(
        IServiceScopeFactory scopeFactory,
        IOptions<PlatformEventDispatcherOptions> options,
        ILogger<PlatformEventDispatcher> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("Platform event dispatcher is disabled by configuration.");
            return;
        }

        if (_options.PollIntervalSeconds < 1 ||
            _options.BatchSize is < 1 or > 500 ||
            _options.MaxConcurrency is < 1 or > 100 ||
            _options.MaxAttempts < 1 ||
            _options.LeaseDurationSeconds < 30)
        {
            throw new InvalidOperationException("Platform event dispatcher settings are outside their allowed ranges.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var processedCount = await DispatchBatchAsync(stoppingToken);
                if (processedCount > 0)
                {
                    continue;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    "Platform event dispatcher batch failed with {ExceptionType}.",
                    exception.GetType().Name);
            }

            await Task.Delay(TimeSpan.FromSeconds(_options.PollIntervalSeconds), stoppingToken);
        }
    }

    private async Task<int> DispatchBatchAsync(CancellationToken cancellationToken)
    {
        List<OutboxEventEntity> claimed;
        Dictionary<string, string[]> consumerNamesByType;

        await using (var scope = _scopeFactory.CreateAsyncScope())
        {
            var services = scope.ServiceProvider;
            var db = services.GetRequiredService<LampDbContext>();
            if (!db.Database.IsNpgsql())
            {
                throw new InvalidOperationException("The platform event dispatcher requires PostgreSQL.");
            }

            consumerNamesByType = services.GetServices<IPlatformEventConsumer>()
                .GroupBy(consumer => consumer.EventType, StringComparer.Ordinal)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(consumer => consumer.ConsumerName).ToArray(),
                    StringComparer.Ordinal);
            if (consumerNamesByType.Count == 0)
            {
                if (!_warnedMissingConsumers)
                {
                    _logger.LogWarning("Platform event dispatcher is enabled but no event consumers are registered.");
                    _warnedMissingConsumers = true;
                }

                return 0;
            }

            if (consumerNamesByType.Any(group =>
                    group.Value.Any(string.IsNullOrWhiteSpace) ||
                    group.Value.Distinct(StringComparer.Ordinal).Count() != group.Value.Length))
            {
                throw new InvalidOperationException("Platform event consumers must have unique, non-empty names per event type.");
            }

            claimed = await ClaimBatchAsync(
                db,
                consumerNamesByType.Keys.ToArray(),
                cancellationToken);
        }

        await Parallel.ForEachAsync(
            claimed,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = _options.MaxConcurrency,
                CancellationToken = cancellationToken
            },
            async (message, token) =>
            {
                using var processingTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
                var leaseRenewal = KeepLeaseAliveAsync(
                    message.EventId,
                    processingTokenSource,
                    processingTokenSource.Token);
                try
                {
                    foreach (var consumerName in consumerNamesByType[message.EventType])
                    {
                        await ProcessConsumerAsync(message, consumerName, processingTokenSource.Token);
                    }

                    await MarkProcessedAsync(message.EventId, token);
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    await ReleaseLeaseAsync(message.EventId);
                    throw;
                }
                catch (Exception exception)
                {
                    await RecordFailureAsync(message, exception, token);
                }
                finally
                {
                    processingTokenSource.Cancel();
                    await leaseRenewal;
                }
            });

        return claimed.Count;
    }

    private async Task<List<OutboxEventEntity>> ClaimBatchAsync(
        LampDbContext db,
        string[] eventTypes,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            var claimed = await db.OutboxEvents
                .FromSqlInterpolated($"""
                    SELECT * FROM platform_outbox_events
                    WHERE "EventType" = ANY ({eventTypes})
                    AND (
                      (("Status" = 'PENDING' OR "Status" = 'RETRYING')
                        AND "NextAttemptAtUtc" <= {now}
                        AND "RetryCount" < {_options.MaxAttempts})
                      OR ("Status" = 'PROCESSING' AND "LeaseExpiresAtUtc" <= {now})
                    )
                    AND (
                      "AggregateId" IS NULL
                      OR "AggregateSequence" IS NULL
                      OR NOT EXISTS (
                        SELECT 1 FROM platform_outbox_events earlier
                        WHERE earlier."AggregateId" = platform_outbox_events."AggregateId"
                          AND earlier."AggregateSequence" < platform_outbox_events."AggregateSequence"
                          AND earlier."Status" <> 'PROCESSED'
                      )
                    )
                    ORDER BY "NextAttemptAtUtc", "CreatedAtUtc", "EventId"
                    LIMIT {Math.Min(_options.BatchSize, _options.MaxConcurrency)}
                    FOR UPDATE SKIP LOCKED
                    """)
                .ToListAsync(cancellationToken);

            foreach (var item in claimed)
            {
                if (item.RetryCount >= _options.MaxAttempts)
                {
                    item.Status = OutboxEventStatuses.DeadLettered;
                    item.LastError = "Worker lease expired after the maximum processing attempts.";
                    item.LeaseOwner = null;
                    item.LeaseExpiresAtUtc = null;
                    continue;
                }

                item.Status = OutboxEventStatuses.Processing;
                item.LeaseOwner = _leaseOwner;
                item.LeaseExpiresAtUtc = now.AddSeconds(_options.LeaseDurationSeconds);
                item.RetryCount++;
            }

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return claimed.Where(item => item.Status == OutboxEventStatuses.Processing).ToList();
        });
    }

    private async Task ProcessConsumerAsync(
        OutboxEventEntity message,
        string consumerName,
        CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<LampDbContext>();
        var consumer = services.GetServices<IPlatformEventConsumer>()
            .Single(item => item.EventType == message.EventType && item.ConsumerName == consumerName);

        if (consumer.Mode == PlatformEventConsumerMode.ExternalIdempotent)
        {
            var receiptExists = await db.InboxReceipts.AnyAsync(
                receipt => receipt.EventId == message.EventId && receipt.ConsumerName == consumerName,
                cancellationToken);
            if (receiptExists)
            {
                return;
            }

            await consumer.HandleAsync(ToEnvelope(message), cancellationToken);
            db.InboxReceipts.Add(CreateReceipt(message, consumerName));
            await db.SaveChangesAsync(cancellationToken);
            return;
        }

        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            var receiptExists = await db.InboxReceipts.AnyAsync(
                receipt => receipt.EventId == message.EventId && receipt.ConsumerName == consumerName,
                cancellationToken);
            if (receiptExists)
            {
                await transaction.CommitAsync(cancellationToken);
                return;
            }

            await consumer.HandleAsync(ToEnvelope(message), cancellationToken);
            db.InboxReceipts.Add(CreateReceipt(message, consumerName));
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        });
    }

    private async Task MarkProcessedAsync(string eventId, CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<LampDbContext>();
        var item = await db.OutboxEvents.SingleOrDefaultAsync(
            candidate => candidate.EventId == eventId && candidate.LeaseOwner == _leaseOwner,
            cancellationToken);
        if (item is null)
        {
            return;
        }

        item.Status = OutboxEventStatuses.Processed;
        item.Processed = true;
        item.ProcessedAtUtc = DateTime.UtcNow;
        item.LeaseOwner = null;
        item.LeaseExpiresAtUtc = null;
        item.LastError = null;
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task RecordFailureAsync(
        OutboxEventEntity message,
        Exception exception,
        CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<LampDbContext>();
        var item = await db.OutboxEvents.SingleOrDefaultAsync(
            candidate => candidate.EventId == message.EventId && candidate.LeaseOwner == _leaseOwner,
            cancellationToken);
        if (item is null)
        {
            return;
        }

        item.LastError = exception.GetType().Name;
        item.LeaseOwner = null;
        item.LeaseExpiresAtUtc = null;
        if (item.RetryCount >= _options.MaxAttempts)
        {
            item.Status = OutboxEventStatuses.DeadLettered;
        }
        else
        {
            item.Status = OutboxEventStatuses.Retrying;
            item.NextAttemptAtUtc = DateTime.UtcNow.Add(GetRetryDelay(item.RetryCount));
        }

        await db.SaveChangesAsync(cancellationToken);
        _logger.LogWarning(
            "Platform event {EventId} ({EventType}) failed for consumer processing with {ExceptionType}; state is {Status}.",
            item.EventId,
            item.EventType,
            exception.GetType().Name,
            item.Status);
    }

    private async Task KeepLeaseAliveAsync(
        string eventId,
        CancellationTokenSource processingTokenSource,
        CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromSeconds(Math.Max(5, _options.LeaseDurationSeconds / 3));
        using var timer = new PeriodicTimer(interval);
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<LampDbContext>();
                var now = DateTime.UtcNow;
                var renewed = await db.OutboxEvents
                    .Where(item =>
                        item.EventId == eventId &&
                        item.LeaseOwner == _leaseOwner &&
                        item.Status == OutboxEventStatuses.Processing)
                    .ExecuteUpdateAsync(update => update
                        .SetProperty(item => item.LeaseExpiresAtUtc, now.AddSeconds(_options.LeaseDurationSeconds)),
                        stoppingToken);
                if (renewed == 0)
                {
                    _logger.LogWarning("Lease for platform event {EventId} was lost.", eventId);
                    processingTokenSource.Cancel();
                    return;
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            _logger.LogWarning(
                "Lease renewal for platform event {EventId} failed with {ExceptionType}; cancelling its consumer.",
                eventId,
                exception.GetType().Name);
            processingTokenSource.Cancel();
        }
    }

    private async Task ReleaseLeaseAsync(string eventId)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<LampDbContext>();
        var item = await db.OutboxEvents.SingleOrDefaultAsync(
            candidate => candidate.EventId == eventId && candidate.LeaseOwner == _leaseOwner,
            CancellationToken.None);
        if (item is null)
        {
            return;
        }

        item.Status = item.RetryCount >= _options.MaxAttempts
            ? OutboxEventStatuses.DeadLettered
            : OutboxEventStatuses.Retrying;
        item.NextAttemptAtUtc = DateTime.UtcNow;
        item.LeaseOwner = null;
        item.LeaseExpiresAtUtc = null;
        await db.SaveChangesAsync(CancellationToken.None);
    }

    private static TimeSpan GetRetryDelay(int attempt)
    {
        var exponentialSeconds = Math.Min(3600, Math.Pow(2, Math.Min(attempt, 11)));
        var jitteredSeconds = exponentialSeconds * (0.5 + Random.Shared.NextDouble());
        return TimeSpan.FromSeconds(jitteredSeconds);
    }

    private static PlatformEventEnvelope ToEnvelope(OutboxEventEntity message) =>
        new(
            message.EventId,
            message.EventType,
            message.SchemaVersion,
            message.CorrelationId,
            message.CausationId,
            message.AggregateId,
            message.AggregateSequence,
            message.PayloadJson);

    private static InboxReceiptEntity CreateReceipt(OutboxEventEntity message, string consumerName) =>
        new()
        {
            EventId = message.EventId,
            ConsumerName = consumerName,
            EventType = message.EventType,
            Status = "PROCESSED",
            ReceivedAtUtc = DateTime.UtcNow,
            ProcessedAtUtc = DateTime.UtcNow
        };
}
