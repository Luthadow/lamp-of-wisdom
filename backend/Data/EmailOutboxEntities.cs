namespace LampOfWisdom.Backend.Data;

public sealed class EmailOutboxEntity
{
    public string EmailId { get; set; } = Guid.NewGuid().ToString("N");
    public string IdempotencyKey { get; set; } = string.Empty;
    public string SenderKey { get; set; } = string.Empty;
    public string TemplateKey { get; set; } = string.Empty;
    public int TemplateVersion { get; set; } = 1;
    public string Category { get; set; } = string.Empty;
    public string ProtectedPayload { get; set; } = string.Empty;
    public string Status { get; set; } = EmailDeliveryStatuses.Queued;
    public int AttemptCount { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime NextAttemptAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? LastAttemptAtUtc { get; set; }
    public DateTime? SentAtUtc { get; set; }
    public string? LeaseOwner { get; set; }
    public DateTime? LeaseExpiresAtUtc { get; set; }
    public string? LastErrorType { get; set; }
}

public sealed class EmailDeliveryAttemptEntity
{
    public long AttemptId { get; set; }
    public string EmailId { get; set; } = string.Empty;
    public int AttemptNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public int? DurationMilliseconds { get; set; }
    public string? ErrorType { get; set; }
}

public static class EmailDeliveryStatuses
{
    public const string Queued = "QUEUED";
    public const string Processing = "PROCESSING";
    public const string Sent = "SENT";
    public const string Failed = "FAILED";
    public const string RetryPending = "RETRY_PENDING";
    public const string Cancelled = "CANCELLED";
    public const string DeadLetter = "DEAD_LETTER";
}
