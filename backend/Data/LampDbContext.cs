using LampOfWisdom.Backend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Data;

public class LampDbContext : IdentityDbContext<LampUser>
{
    public LampDbContext(DbContextOptions<LampDbContext> options) : base(options)
    {
    }

    public DbSet<AiBudgetAccountEntity> AiBudgetAccounts => Set<AiBudgetAccountEntity>();
    public DbSet<AiUsageRecordEntity> AiUsageRecords => Set<AiUsageRecordEntity>();
    public DbSet<AiBudgetReservationEntity> AiBudgetReservations => Set<AiBudgetReservationEntity>();
    public DbSet<AiIdempotencyRecordEntity> AiIdempotencyRecords => Set<AiIdempotencyRecordEntity>();
    public DbSet<AiReconciliationExceptionEntity> AiReconciliationExceptions => Set<AiReconciliationExceptionEntity>();
    public DbSet<SavedCartEntity> SavedCarts => Set<SavedCartEntity>();
    public DbSet<TutorQualificationEntity> TutorQualifications => Set<TutorQualificationEntity>();
    public DbSet<OutboxEventEntity> OutboxEvents => Set<OutboxEventEntity>();
    public DbSet<PlatformNotificationEntity> PlatformNotifications => Set<PlatformNotificationEntity>();
    public DbSet<InboxReceiptEntity> InboxReceipts => Set<InboxReceiptEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RefreshTokenEntity>(entity =>
        {
            entity.ToTable("refresh_tokens");
            entity.HasKey(e => e.TokenHash);
            entity.Property(e => e.TokenHash).HasMaxLength(64);
            entity.Property(e => e.UserId).IsRequired();
            entity.HasIndex(e => new { e.UserId, e.ExpiresAtUtc });
        });

        // 0. AI Budget Accounts Entity Configuration (NUMERIC 12,6 Precision)
        modelBuilder.Entity<AiBudgetAccountEntity>(entity =>
        {
            entity.ToTable("ai_budget_accounts");
            entity.HasKey(e => e.LearnerId);
            entity.Property(e => e.HardLimitZAR).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.SettledSpendZAR).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.PendingExposureZAR).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.AvailableBalanceZAR).HasColumnType("decimal(12, 6)");
        });

        // 1. AI Usage Records Entity Configuration (NUMERIC 12,6 Precision)
        modelBuilder.Entity<AiUsageRecordEntity>(entity =>
        {
            entity.ToTable("ai_usage_records");
            entity.HasKey(e => e.RequestId);
            entity.Property(e => e.CalculatedCostZAR).HasColumnType("decimal(12, 6)");
            entity.HasIndex(e => new { e.LearnerId, e.TimestampUtc }).HasDatabaseName("idx_usage_learner_ts");
        });

        // 2. AI Budget Reservations Entity Configuration (NUMERIC 12,6 Precision)
        modelBuilder.Entity<AiBudgetReservationEntity>(entity =>
        {
            entity.ToTable("ai_budget_reservations");
            entity.HasKey(e => e.ReservationId);
            entity.Property(e => e.EstimatedCostZAR).HasColumnType("decimal(12, 6)");
            entity.HasIndex(e => new { e.LearnerId, e.Status }).HasDatabaseName("idx_res_learner_status");
        });

        // 3. AI Idempotency Records Entity Configuration (Composite Key: LearnerId + IdempotencyKey)
        modelBuilder.Entity<AiIdempotencyRecordEntity>(entity =>
        {
            entity.ToTable("ai_idempotency_records");
            entity.HasKey(e => new { e.LearnerId, e.IdempotencyKey });
            entity.HasIndex(e => e.IdempotencyKey).HasDatabaseName("idx_idemp_key");
        });

        // 4. AI Reconciliation Exceptions Entity Configuration
        modelBuilder.Entity<AiReconciliationExceptionEntity>(entity =>
        {
            entity.ToTable("ai_reconciliation_exceptions");
            entity.HasKey(e => e.ExceptionId);
            entity.HasIndex(e => e.RequestId).HasDatabaseName("idx_exc_request_id");
        });

        // 5. Persistent Customer Cart Entity Configuration
        modelBuilder.Entity<SavedCartEntity>(entity =>
        {
            entity.ToTable("saved_carts");
            entity.HasKey(e => e.LearnerId);
            entity.Property(e => e.FinalMonthlyPriceZAR).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.VatZAR).HasColumnType("decimal(12, 6)");
        });

        // 6. Tutor Qualification Entity Configuration
        modelBuilder.Entity<TutorQualificationEntity>(entity =>
        {
            entity.ToTable("tutor_qualifications");
            entity.HasKey(e => e.QualificationId);
            entity.Property(e => e.ScorePercentage).HasColumnType("decimal(12, 6)");
        });

        // 7. Outbox Events Entity Configuration
        modelBuilder.Entity<OutboxEventEntity>(entity =>
        {
            entity.ToTable("platform_outbox_events");
            entity.HasKey(e => e.EventId);
            entity.HasIndex(e => new { e.Processed, e.CreatedAtUtc }).HasDatabaseName("idx_outbox_unprocessed");
        });

        // 8. Platform Notifications Entity Configuration
        modelBuilder.Entity<PlatformNotificationEntity>(entity =>
        {
            entity.ToTable("platform_notifications");
            entity.HasKey(e => e.NotificationId);
            entity.HasIndex(e => new { e.RecipientId, e.IsRead }).HasDatabaseName("idx_notif_recipient");
        });

        // 9. Inbox Receipts Entity Configuration (Idempotency Protection)
        modelBuilder.Entity<InboxReceiptEntity>(entity =>
        {
            entity.ToTable("platform_inbox_receipts");
            entity.HasKey(e => new { e.EventId, e.ConsumerName });
            entity.HasIndex(e => e.EventId).HasDatabaseName("idx_inbox_event_id");
        });
    }
}

public class AiBudgetAccountEntity
{
    public string LearnerId { get; set; } = string.Empty;
    public string Tier { get; set; } = "plus";
    public decimal HardLimitZAR { get; set; } = 25.00m; // NUMERIC(12,6) PostgreSQL Precision
    public decimal SettledSpendZAR { get; set; } // NUMERIC(12,6) PostgreSQL Precision
    public decimal PendingExposureZAR { get; set; } // NUMERIC(12,6) PostgreSQL Precision
    public decimal AvailableBalanceZAR { get; set; } = 25.00m; // NUMERIC(12,6) PostgreSQL Precision
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class AiUsageRecordEntity
{
    public string RequestId { get; set; } = string.Empty;
    public string? IdempotencyKey { get; set; }
    public string ServiceName { get; set; } = "AI_TUTOR";
    public string LearnerId { get; set; } = string.Empty;
    public string Provider { get; set; } = "OpenAI";
    public string ModelId { get; set; } = "gpt-4o-mini";
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public decimal CalculatedCostZAR { get; set; } // NUMERIC(12,6) PostgreSQL Precision
    public string Currency { get; set; } = "ZAR";
    public string PricingSource { get; set; } = "OpenAI Official Pricing";
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public bool Success { get; set; }
    public bool IsRetry { get; set; }
    public string ExecutionState { get; set; } = "SUCCEEDED";
}

public class AiBudgetReservationEntity
{
    public string ReservationId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string ModelId { get; set; } = string.Empty;
    public decimal EstimatedCostZAR { get; set; } // NUMERIC(12,6) PostgreSQL Precision
    public string Tier { get; set; } = "plus";
    public string Status { get; set; } = "PENDING";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class AiIdempotencyRecordEntity
{
    public string LearnerId { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
    public string RequestPayloadHash { get; set; } = string.Empty;
    public string ResponseBodyJson { get; set; } = string.Empty;
    public string Status { get; set; } = "COMPLETED";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddDays(1);
}

public class AiReconciliationExceptionEntity
{
    public string ExceptionId { get; set; } = string.Empty;
    public string RequestId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string ModelId { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public string Status { get; set; } = "RECONCILIATION_REQUIRED";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class SavedCartEntity
{
    public string LearnerId { get; set; } = string.Empty;
    public string PlanId { get; set; } = "plus";
    public string CartJson { get; set; } = string.Empty;
    public decimal FinalMonthlyPriceZAR { get; set; }
    public decimal VatZAR { get; set; }
    public bool IsAnnualBilling { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class TutorQualificationEntity
{
    public string QualificationId { get; set; } = string.Empty;
    public string TutorId { get; set; } = string.Empty;
    public string Country { get; set; } = "South Africa";
    public string Curriculum { get; set; } = "CAPS";
    public string Grade { get; set; } = "Grade 12";
    public string Subject { get; set; } = "Mathematics";
    public string TeachingLanguage { get; set; } = "English";
    public decimal ScorePercentage { get; set; }
    public string QualificationStatus { get; set; } = "QUALIFIED";
    public bool IsEligibleToTeach { get; set; }
    public DateTime QualifiedAtUtc { get; set; } = DateTime.UtcNow;
}

public class OutboxEventEntity
{
    public string EventId { get; set; } = Guid.NewGuid().ToString();
    public string EventType { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public bool Processed { get; set; } = false;
    public int RetryCount { get; set; } = 0;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAtUtc { get; set; }
}

public class PlatformNotificationEntity
{
    public string NotificationId { get; set; } = Guid.NewGuid().ToString();
    public string RecipientId { get; set; } = string.Empty;
    public string Category { get; set; } = "ACADEMIC";
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? RelatedEntityId { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class InboxReceiptEntity
{
    public string EventId { get; set; } = string.Empty;
    public string ConsumerName { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Status { get; set; } = "PROCESSED";
    public DateTime ReceivedAtUtc { get; set; } = DateTime.UtcNow;
}
