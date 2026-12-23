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
    public DbSet<TutorApplicationEntity> TutorApplications => Set<TutorApplicationEntity>();
    public DbSet<TutorApplicationReviewEntity> TutorApplicationReviews => Set<TutorApplicationReviewEntity>();
    public DbSet<OutboxEventEntity> OutboxEvents => Set<OutboxEventEntity>();
    public DbSet<PlatformNotificationEntity> PlatformNotifications => Set<PlatformNotificationEntity>();
    public DbSet<InboxReceiptEntity> InboxReceipts => Set<InboxReceiptEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<AccountSecurityTokenEntity> AccountSecurityTokens => Set<AccountSecurityTokenEntity>();
    public DbSet<ParentLearnerLinkEntity> ParentLearnerLinks => Set<ParentLearnerLinkEntity>();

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

        modelBuilder.Entity<AccountSecurityTokenEntity>(entity =>
        {
            entity.ToTable("account_security_tokens");
            entity.HasKey(e => e.TokenHash);
            entity.Property(e => e.TokenHash).HasMaxLength(64);
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.Purpose).HasMaxLength(32);
            entity.HasIndex(e => new { e.UserId, e.Purpose, e.ExpiresAtUtc });
        });

        modelBuilder.Entity<ParentLearnerLinkEntity>(entity =>
        {
            entity.ToTable("parent_learner_links");
            entity.HasKey(e => e.LinkId);
            entity.Property(e => e.ParentId).IsRequired();
            entity.Property(e => e.LearnerId).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(32);
            entity.HasIndex(e => new { e.ParentId, e.Status });
            entity.HasIndex(e => new { e.LearnerId, e.Status });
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

        modelBuilder.Entity<TutorApplicationEntity>(entity =>
        {
            entity.ToTable("tutor_applications", table =>
            {
                table.HasCheckConstraint(
                    "ck_tutor_applications_status",
                    "\"Status\" IN ('DRAFT', 'SUBMITTED', 'UNDER_REVIEW', 'VERIFICATION_PENDING', 'MORE_INFORMATION_REQUIRED', 'APPROVED', 'REJECTED')");
                table.HasCheckConstraint("ck_tutor_applications_experience_years", "\"ExperienceYears\" BETWEEN 0 AND 60");
                table.HasCheckConstraint(
                    "ck_tutor_applications_verification_status",
                    "\"IdentityVerificationStatus\" IN ('PENDING', 'VERIFIED', 'FAILED') AND \"QualificationVerificationStatus\" IN ('PENDING', 'VERIFIED', 'FAILED') AND \"SafeguardingVerificationStatus\" IN ('PENDING', 'VERIFIED', 'FAILED')");
                table.HasCheckConstraint("ck_tutor_applications_revision", "\"Revision\" >= 1");
            });
            entity.HasKey(e => e.ApplicationId);
            entity.Property(e => e.UserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.Revision).IsConcurrencyToken();
            entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
            entity.Property(e => e.PhoneNumber).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Country).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Region).HasMaxLength(120).IsRequired();
            entity.Property(e => e.PreferredLanguage).HasMaxLength(80).IsRequired();
            entity.Property(e => e.QualificationsText).HasMaxLength(4000).IsRequired();
            entity.Property(e => e.SubjectsJson).IsRequired();
            entity.Property(e => e.GradeLevelsJson).IsRequired();
            entity.Property(e => e.CurriculaJson).IsRequired();
            entity.Property(e => e.TeachingLanguagesJson).IsRequired();
            entity.Property(e => e.TeachingStyle).HasMaxLength(500).IsRequired();
            entity.Property(e => e.ProfessionalIntroduction).HasMaxLength(4000).IsRequired();
            entity.Property(e => e.IntroductionVideoUrl).HasMaxLength(2048);
            entity.Property(e => e.IdentityVerificationStatus).HasMaxLength(32).IsRequired();
            entity.Property(e => e.QualificationVerificationStatus).HasMaxLength(32).IsRequired();
            entity.Property(e => e.SafeguardingVerificationStatus).HasMaxLength(32).IsRequired();
            entity.HasIndex(e => e.UserId).IsUnique().HasDatabaseName("ux_tutor_applications_user");
            entity.HasIndex(e => new { e.Status, e.SubmittedAtUtc }).HasDatabaseName("idx_tutor_applications_review_queue");
            entity.HasOne<LampUser>()
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TutorApplicationReviewEntity>(entity =>
        {
            entity.ToTable("tutor_application_reviews");
            entity.HasKey(e => e.ReviewId);
            entity.Property(e => e.ReviewedByUserId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.PreviousStatus).HasMaxLength(32).IsRequired();
            entity.Property(e => e.Decision).HasMaxLength(32).IsRequired();
            entity.Property(e => e.IdentityVerificationStatus).HasMaxLength(32).IsRequired();
            entity.Property(e => e.QualificationVerificationStatus).HasMaxLength(32).IsRequired();
            entity.Property(e => e.SafeguardingVerificationStatus).HasMaxLength(32).IsRequired();
            entity.Property(e => e.Notes).HasMaxLength(2000).IsRequired();
            entity.Property(e => e.CorrelationId).HasMaxLength(128).IsRequired();
            entity.HasIndex(e => new { e.ApplicationId, e.CreatedAtUtc }).HasDatabaseName("idx_tutor_application_reviews_history");
            entity.HasOne<TutorApplicationEntity>()
                .WithMany()
                .HasForeignKey(e => e.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>()
                .WithMany()
                .HasForeignKey(e => e.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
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

public class AccountSecurityTokenEntity
{
    public string TokenHash { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddHours(24);
    public DateTime? UsedAtUtc { get; set; }
}

public class ParentLearnerLinkEntity
{
    public string LinkId { get; set; } = Guid.NewGuid().ToString("N");
    public string ParentId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string OtpCodeHash { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDING_VERIFICATION";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? VerifiedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
}
