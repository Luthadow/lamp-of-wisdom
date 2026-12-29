using Microsoft.EntityFrameworkCore;
using LampOfWisdom.Backend.Models;

namespace LampOfWisdom.Backend.Data;

public static class LibraryRentalModelConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LibraryBookEditionEntity>(entity =>
        {
            entity.ToTable("library_book_editions");
            entity.HasKey(item => item.BookId);
            entity.Property(item => item.BookId).HasMaxLength(180).IsRequired();
            entity.Property(item => item.SubjectId).HasMaxLength(180).IsRequired();
            entity.Property(item => item.EditionIdentifier).HasMaxLength(180).IsRequired();
            entity.Property(item => item.Title).HasMaxLength(300).IsRequired();
            entity.Property(item => item.Author).HasMaxLength(300).IsRequired();
            entity.Property(item => item.Publisher).HasMaxLength(240).IsRequired();
            entity.Property(item => item.Isbn).HasMaxLength(32).IsRequired();
            entity.Property(item => item.Language).HasMaxLength(80).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(4000).IsRequired();
            entity.Property(item => item.CoverImageUrl).HasMaxLength(2048).IsRequired();
            entity.Property(item => item.PublisherLicenseReference).HasMaxLength(500).IsRequired();
            entity.Property(item => item.SourceDocument).HasMaxLength(500).IsRequired();
            entity.Property(item => item.SourceUrl).HasMaxLength(2048).IsRequired();
            entity.Property(item => item.ContentStorageReference).HasMaxLength(500).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(32).IsRequired().IsConcurrencyToken();
            entity.Property(item => item.SubmittedByUserId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.RightsReviewedByUserId).HasMaxLength(450);
            entity.Property(item => item.RightsReviewNotes).HasMaxLength(2000).IsRequired();
            entity.HasOne<CurriculumSubjectRecordEntity>()
                .WithMany()
                .HasForeignKey(item => item.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany()
                .HasForeignKey(item => item.SubmittedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany()
                .HasForeignKey(item => item.RightsReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.SubjectId, item.Status, item.AcademicYearFrom, item.AcademicYearTo });
            entity.HasIndex(item => new { item.Isbn, item.EditionIdentifier }).IsUnique();
        });

        modelBuilder.Entity<LibraryRentalPriceEntity>(entity =>
        {
            entity.ToTable("library_rental_prices", table =>
            {
                table.HasCheckConstraint("ck_library_price_positive", "\"RentalPriceCents\" > 0");
                table.HasCheckConstraint(
                    "ck_library_price_tax",
                    "\"TaxIncludedCents\" >= 0 AND \"TaxIncludedCents\" <= \"RentalPriceCents\"");
                table.HasCheckConstraint(
                    "ck_library_price_terms",
                    "\"RentalDurationMonths\" BETWEEN 1 AND 120 AND \"InstallmentCount\" BETWEEN 1 AND 120");
            });
            entity.HasKey(item => item.PriceId);
            entity.Property(item => item.Currency).HasMaxLength(3).IsRequired();
            entity.Property(item => item.CancellationTerms).HasMaxLength(2000).IsRequired();
            entity.Property(item => item.RefundTerms).HasMaxLength(2000).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(32).IsRequired().IsConcurrencyToken();
            entity.Property(item => item.SubmittedByUserId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.ApprovedByUserId).HasMaxLength(450);
            entity.Property(item => item.ReviewNotes).HasMaxLength(2000).IsRequired();
            entity.HasOne<LibraryBookEditionEntity>()
                .WithMany()
                .HasForeignKey(item => item.BookId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany()
                .HasForeignKey(item => item.SubmittedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany()
                .HasForeignKey(item => item.ApprovedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.BookId, item.Status, item.EffectiveFromUtc, item.EffectiveToUtc });
        });

        modelBuilder.Entity<LibraryPremiumProductEntity>(entity =>
        {
            entity.ToTable("library_premium_products");
            entity.HasKey(item => item.PremiumProductId);
            entity.Property(item => item.PremiumProductId).HasMaxLength(120).IsRequired();
            entity.Property(item => item.DisplayName).HasMaxLength(180).IsRequired();
            entity.Property(item => item.Currency).HasMaxLength(3).IsRequired();
            entity.Property(item => item.BillingFrequency).HasMaxLength(24).IsRequired();
            entity.Property(item => item.BenefitsJson).HasColumnType("jsonb").IsRequired();
            entity.Property(item => item.Terms).HasMaxLength(2000).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(32).IsRequired().IsConcurrencyToken();
            entity.Property(item => item.SubmittedByUserId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.ApprovedByUserId).HasMaxLength(450);
            entity.Property(item => item.ReviewNotes).HasMaxLength(2000).IsRequired();
            entity.HasOne<LampUser>().WithMany()
                .HasForeignKey(item => item.SubmittedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany()
                .HasForeignKey(item => item.ApprovedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.Status, item.EffectiveFromUtc, item.EffectiveToUtc });
        });

        modelBuilder.Entity<LibraryPremiumSubscriptionEntity>(entity =>
        {
            entity.ToTable("library_premium_subscriptions");
            entity.HasKey(item => item.SubscriptionId);
            entity.Property(item => item.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(24).IsRequired().IsConcurrencyToken();
            entity.HasOne<LibraryPremiumProductEntity>()
                .WithMany()
                .HasForeignKey(item => item.PremiumProductId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LibraryRentalOrderEntity>()
                .WithMany()
                .HasForeignKey(item => item.RentalOrderId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>().WithMany()
                .HasForeignKey(item => item.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.LearnerId, item.Status, item.ExpiresAtUtc });
        });

        modelBuilder.Entity<LibraryRentalCartEntity>(entity =>
        {
            entity.ToTable("library_rental_carts");
            entity.HasKey(item => item.CartId);
            entity.Property(item => item.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.SelectedPackageId).HasMaxLength(32);
            entity.HasOne<LampUser>().WithMany()
                .HasForeignKey(item => item.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => item.LearnerId).IsUnique();
        });

        modelBuilder.Entity<LibraryRentalCartItemEntity>(entity =>
        {
            entity.ToTable("library_rental_cart_items");
            entity.HasKey(item => item.CartItemId);
            entity.HasOne<LibraryRentalCartEntity>()
                .WithMany()
                .HasForeignKey(item => item.CartId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<LibraryBookEditionEntity>()
                .WithMany()
                .HasForeignKey(item => item.BookId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.CartId, item.BookId }).IsUnique();
        });

        modelBuilder.Entity<LibraryRentalCartAddOnEntity>(entity =>
        {
            entity.ToTable("library_rental_cart_addons", table =>
            {
                table.HasCheckConstraint(
                    "ck_library_cart_addon_quantity",
                    "\"Quantity\" BETWEEN 1 AND 100");
            });
            entity.HasKey(item => item.CartAddOnId);
            entity.Property(item => item.ProductId).HasMaxLength(80).IsRequired();
            entity.Property(item => item.SubjectId).HasMaxLength(180).IsRequired();
            entity.HasOne<LibraryRentalCartEntity>()
                .WithMany()
                .HasForeignKey(item => item.CartId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(item => new { item.CartId, item.ProductId, item.SubjectId })
                .IsUnique()
                .HasDatabaseName("IX_library_rental_cart_addons_CartId_ProductId_SubjectId");
        });

        modelBuilder.Entity<LibraryRentalOrderEntity>(entity =>
        {
            entity.ToTable("library_rental_orders", table =>
                table.HasCheckConstraint(
                    "ck_library_order_amounts",
                    "\"BookRentalValueCents\" >= 0 AND \"BookTaxIncludedCents\" >= 0 AND \"PremiumPriceCents\" >= 0 AND \"FirstPaymentAmountCents\" >= 0 AND \"SubsequentMonthlyAmountCents\" >= 0 AND \"TotalContractualAmountCents\" >= 0 AND \"ProjectedScheduleTotalCents\" >= 0"));
            entity.HasKey(item => item.OrderId);
            entity.Property(item => item.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.IdempotencyKey).HasMaxLength(100).IsRequired();
            entity.Property(item => item.RequestFingerprint).HasMaxLength(64).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(32).IsRequired().IsConcurrencyToken();
            entity.Property(item => item.Currency).HasMaxLength(3).IsRequired();
            entity.Property(item => item.UnifiedQuoteSnapshotJson)
                .HasColumnType("jsonb")
                .HasDefaultValueSql("'{}'::jsonb")
                .IsRequired();
            entity.Property(item => item.PremiumSnapshotJson).HasColumnType("jsonb").IsRequired();
            entity.Property(item => item.QuoteSnapshotJson).HasColumnType("jsonb").IsRequired();
            entity.Property(item => item.PaymentScheduleJson).HasColumnType("jsonb").IsRequired();
            entity.Property(item => item.AcceptedTermsVersion).HasMaxLength(80).IsRequired();
            entity.HasOne<LampUser>().WithMany()
                .HasForeignKey(item => item.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.LearnerId, item.IdempotencyKey })
                .IsUnique()
                .HasDatabaseName("IX_library_rental_orders_LearnerId_IdempotencyKey");
            entity.HasIndex(item => new { item.LearnerId, item.CreatedAtUtc });
        });

        modelBuilder.Entity<LibraryCommercialOrderLineEntity>(entity =>
        {
            entity.ToTable("library_commercial_order_lines", table =>
            {
                table.HasCheckConstraint("ck_commercial_order_line_quantity", "\"Quantity\" BETWEEN 1 AND 100");
                table.HasCheckConstraint("ck_commercial_order_line_entitlement", "\"EntitlementQuantity\" >= 0");
                table.HasCheckConstraint("ck_commercial_order_line_amount", "\"UnitPriceCents\" > 0 AND \"LineTotalCents\" > 0");
            });
            entity.HasKey(item => item.OrderLineId);
            entity.Property(item => item.ProductType).HasMaxLength(24).IsRequired();
            entity.Property(item => item.ProductId).HasMaxLength(80).IsRequired();
            entity.Property(item => item.SubjectId).HasMaxLength(180).IsRequired();
            entity.Property(item => item.DisplayNameSnapshot).HasMaxLength(180).IsRequired();
            entity.Property(item => item.Currency).HasMaxLength(3).IsRequired();
            entity.Property(item => item.BillingType).HasMaxLength(24).IsRequired();
            entity.Property(item => item.TermsStatusSnapshot).HasMaxLength(40).IsRequired();
            entity.Property(item => item.ProductSnapshotJson).HasColumnType("jsonb").IsRequired();
            entity.HasOne<LibraryRentalOrderEntity>()
                .WithMany()
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(item => new { item.OrderId, item.ProductType, item.ProductId, item.SubjectId })
                .IsUnique();
        });

        modelBuilder.Entity<CommercialEntitlementEntity>(entity =>
        {
            entity.ToTable("commercial_entitlements", table =>
            {
                table.HasCheckConstraint(
                    "ck_commercial_entitlement_quantities",
                    "\"GrantedQuantity\" >= 0 AND \"ConsumedQuantity\" >= 0 AND \"ConsumedQuantity\" <= \"GrantedQuantity\"");
                table.HasCheckConstraint(
                    "ck_commercial_entitlement_status",
                    "\"Status\" IN ('PENDING_PAYMENT', 'ACTIVE', 'REVOKED', 'EXPIRED')");
            });
            entity.HasKey(item => item.EntitlementId);
            entity.Property(item => item.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.EntitlementType).HasMaxLength(40).IsRequired();
            entity.Property(item => item.ProductId).HasMaxLength(80).IsRequired();
            entity.Property(item => item.SubjectId).HasMaxLength(180).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(24).IsRequired().IsConcurrencyToken();
            entity.HasOne<LibraryRentalOrderEntity>()
                .WithMany()
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LibraryCommercialOrderLineEntity>()
                .WithMany()
                .HasForeignKey(item => item.OrderLineId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LampUser>()
                .WithMany()
                .HasForeignKey(item => item.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => item.OrderLineId).IsUnique();
            entity.HasIndex(item => new { item.LearnerId, item.EntitlementType, item.Status, item.ExpiresAtUtc });
        });

        modelBuilder.Entity<LibraryRentalOrderItemEntity>(entity =>
        {
            entity.ToTable("library_rental_order_items");
            entity.HasKey(item => item.OrderItemId);
            entity.Property(item => item.BookId).HasMaxLength(180).IsRequired();
            entity.Property(item => item.TitleSnapshot).HasMaxLength(300).IsRequired();
            entity.Property(item => item.EditionSnapshot).HasMaxLength(180).IsRequired();
            entity.Property(item => item.PublisherSnapshot).HasMaxLength(240).IsRequired();
            entity.Property(item => item.LicenseReferenceSnapshot).HasMaxLength(500).IsRequired();
            entity.Property(item => item.Currency).HasMaxLength(3).IsRequired();
            entity.Property(item => item.CancellationTermsSnapshot).HasMaxLength(2000).IsRequired();
            entity.Property(item => item.RefundTermsSnapshot).HasMaxLength(2000).IsRequired();
            entity.HasOne<LibraryRentalOrderEntity>()
                .WithMany()
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<LibraryBookEditionEntity>()
                .WithMany()
                .HasForeignKey(item => item.BookId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LibraryRentalPriceEntity>()
                .WithMany()
                .HasForeignKey(item => item.PriceId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.OrderId, item.BookId }).IsUnique();
        });

        modelBuilder.Entity<LibraryRentalInstallmentEntity>(entity =>
        {
            entity.ToTable("library_rental_installments", table =>
            {
                table.HasCheckConstraint("ck_library_installment_number", "\"Number\" BETWEEN 1 AND 120");
                table.HasCheckConstraint("ck_library_installment_amount", "\"AmountCents\" >= 0");
            });
            entity.HasKey(item => item.InstallmentId);
            entity.Property(item => item.Status).HasMaxLength(24).IsRequired();
            entity.HasOne<LibraryRentalOrderItemEntity>()
                .WithMany()
                .HasForeignKey(item => item.OrderItemId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(item => new { item.OrderItemId, item.Number }).IsUnique();
        });

        modelBuilder.Entity<LibraryPaymentAttemptEntity>(entity =>
        {
            entity.ToTable("library_payment_attempts");
            entity.HasKey(item => item.PaymentAttemptId);
            entity.Property(item => item.Provider).HasMaxLength(40).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(32).IsRequired().IsConcurrencyToken();
            entity.Property(item => item.Currency).HasMaxLength(3).IsRequired();
            entity.Property(item => item.ProviderReference).HasMaxLength(180);
            entity.HasOne<LibraryRentalOrderEntity>()
                .WithMany()
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.OrderId, item.AttemptNumber }).IsUnique();
            entity.HasIndex(item => item.ProviderReference).IsUnique();
        });

        modelBuilder.Entity<LibraryPaymentEventEntity>(entity =>
        {
            entity.ToTable("library_payment_events");
            entity.HasKey(item => item.PaymentEventId);
            entity.Property(item => item.Provider).HasMaxLength(40).IsRequired();
            entity.Property(item => item.ProviderEventId).HasMaxLength(180).IsRequired();
            entity.Property(item => item.ProviderStatus).HasMaxLength(32).IsRequired();
            entity.Property(item => item.Currency).HasMaxLength(3).IsRequired();
            entity.Property(item => item.PayloadSha256).HasMaxLength(64).IsRequired();
            entity.HasOne<LibraryPaymentAttemptEntity>()
                .WithMany()
                .HasForeignKey(item => item.PaymentAttemptId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => new { item.Provider, item.ProviderEventId }).IsUnique();
        });

        modelBuilder.Entity<LibraryBookEntitlementEntity>(entity =>
        {
            entity.ToTable("library_book_entitlements");
            entity.HasKey(item => item.EntitlementId);
            entity.Property(item => item.LearnerId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.BookId).HasMaxLength(180).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(24).IsRequired().IsConcurrencyToken();
            entity.HasOne<LampUser>().WithMany()
                .HasForeignKey(item => item.LearnerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LibraryRentalOrderItemEntity>()
                .WithMany()
                .HasForeignKey(item => item.OrderItemId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<LibraryBookEditionEntity>()
                .WithMany()
                .HasForeignKey(item => item.BookId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(item => item.OrderItemId).IsUnique();
            entity.HasIndex(item => new { item.LearnerId, item.BookId, item.Status, item.ExpiresAtUtc });
        });
    }
}
