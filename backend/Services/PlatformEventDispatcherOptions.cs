namespace LampOfWisdom.Backend.Services;

public sealed class PlatformEventDispatcherOptions
{
    public bool Enabled { get; set; }
    public int PollIntervalSeconds { get; set; } = 2;
    public int BatchSize { get; set; } = 25;
    public int MaxConcurrency { get; set; } = 4;
    public int MaxAttempts { get; set; } = 8;
    public int LeaseDurationSeconds { get; set; } = 300;
}

public sealed record PlatformEventEnvelope(
    string EventId,
    string EventType,
    int SchemaVersion,
    string CorrelationId,
    string? CausationId,
    string? AggregateId,
    long? AggregateSequence,
    string PayloadJson);

public enum PlatformEventConsumerMode
{
    TransactionalDatabase,
    ExternalIdempotent
}

public interface IPlatformEventConsumer
{
    string ConsumerName { get; }
    string EventType { get; }
    PlatformEventConsumerMode Mode { get; }

    // External consumers must use EventId as the provider idempotency key.
    Task HandleAsync(PlatformEventEnvelope message, CancellationToken cancellationToken);
}
