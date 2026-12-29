namespace LampOfWisdom.Backend.Data;

public sealed class LibraryBookEditionEntity
{
    public string BookId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string EditionIdentifier { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public int AcademicYearFrom { get; set; }
    public int AcademicYearTo { get; set; }
    public string Description { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public string PublisherLicenseReference { get; set; } = string.Empty;
    public DateTimeOffset PublisherLicenseExpiresAtUtc { get; set; }
    public string SourceDocument { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string ContentStorageReference { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDING_REVIEW";
    public string SubmittedByUserId { get; set; } = string.Empty;
    public DateTimeOffset SubmittedAtUtc { get; set; }
    public string? RightsReviewedByUserId { get; set; }
    public DateTimeOffset? RightsReviewedAtUtc { get; set; }
    public string RightsReviewNotes { get; set; } = string.Empty;
}

public sealed class LibraryRentalPriceEntity
{
    public Guid PriceId { get; set; } = Guid.NewGuid();
    public string BookId { get; set; } = string.Empty;
    public long RentalPriceCents { get; set; }
    public long TaxIncludedCents { get; set; }
    public string Currency { get; set; } = "ZAR";
    public int RentalDurationMonths { get; set; }
    public int InstallmentCount { get; set; }
    public bool PaymentPlanEligible { get; set; }
    public string CancellationTerms { get; set; } = string.Empty;
    public string RefundTerms { get; set; } = string.Empty;
    public DateTimeOffset EffectiveFromUtc { get; set; }
    public DateTimeOffset EffectiveToUtc { get; set; }
    public string Status { get; set; } = "PENDING_REVIEW";
    public string SubmittedByUserId { get; set; } = string.Empty;
    public DateTimeOffset SubmittedAtUtc { get; set; }
    public string? ApprovedByUserId { get; set; }
    public DateTimeOffset? ApprovedAtUtc { get; set; }
    public string ReviewNotes { get; set; } = string.Empty;
}

public sealed class LibraryPremiumProductEntity
{
    public string PremiumProductId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public long PriceCents { get; set; }
    public string Currency { get; set; } = "ZAR";
    public string BillingFrequency { get; set; } = "MONTHLY";
    public int BillingDurationMonths { get; set; }
    public string BenefitsJson { get; set; } = "[]";
    public string Terms { get; set; } = string.Empty;
    public DateTimeOffset EffectiveFromUtc { get; set; }
    public DateTimeOffset EffectiveToUtc { get; set; }
    public string Status { get; set; } = "PENDING_REVIEW";
    public string SubmittedByUserId { get; set; } = string.Empty;
    public DateTimeOffset SubmittedAtUtc { get; set; }
    public string? ApprovedByUserId { get; set; }
    public DateTimeOffset? ApprovedAtUtc { get; set; }
    public string ReviewNotes { get; set; } = string.Empty;
}

public sealed class LibraryPremiumSubscriptionEntity
{
    public Guid SubscriptionId { get; set; } = Guid.NewGuid();
    public string LearnerId { get; set; } = string.Empty;
    public string PremiumProductId { get; set; } = string.Empty;
    public Guid RentalOrderId { get; set; }
    public string Status { get; set; } = "PENDING_PAYMENT";
    public DateTimeOffset StartsAtUtc { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
}

public sealed class LibraryRentalCartEntity
{
    public Guid CartId { get; set; } = Guid.NewGuid();
    public string LearnerId { get; set; } = string.Empty;
    public string? SelectedPackageId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}

public sealed class LibraryRentalCartItemEntity
{
    public Guid CartItemId { get; set; } = Guid.NewGuid();
    public Guid CartId { get; set; }
    public string BookId { get; set; } = string.Empty;
    public DateTimeOffset AddedAtUtc { get; set; }
}

public sealed class LibraryRentalCartAddOnEntity
{
    public Guid CartAddOnId { get; set; } = Guid.NewGuid();
    public Guid CartId { get; set; }
    public string ProductId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}

public sealed class LibraryRentalOrderEntity
{
    public Guid OrderId { get; set; } = Guid.NewGuid();
    public string LearnerId { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
    public string RequestFingerprint { get; set; } = string.Empty;
    public string Status { get; set; } = "PAYMENT_NOT_ACTIVATED";
    public string Currency { get; set; } = "ZAR";
    public long BookRentalValueCents { get; set; }
    public long BookTaxIncludedCents { get; set; }
    public long PremiumPriceCents { get; set; }
    public long FirstPaymentAmountCents { get; set; }
    public long SubsequentMonthlyAmountCents { get; set; }
    public long TotalContractualAmountCents { get; set; }
    public long ProjectedScheduleTotalCents { get; set; }
    public string UnifiedQuoteSnapshotJson { get; set; } = "{}";
    public string PremiumSnapshotJson { get; set; } = "{}";
    public string QuoteSnapshotJson { get; set; } = "{}";
    public string PaymentScheduleJson { get; set; } = "[]";
    public string AcceptedTermsVersion { get; set; } = string.Empty;
    public DateTimeOffset AcceptedTermsAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}

public sealed class LibraryCommercialOrderLineEntity
{
    public Guid OrderLineId { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public string ProductType { get; set; } = string.Empty;
    public string ProductId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string DisplayNameSnapshot { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int EntitlementQuantity { get; set; }
    public long UnitPriceCents { get; set; }
    public long LineTotalCents { get; set; }
    public string Currency { get; set; } = "ZAR";
    public string BillingType { get; set; } = string.Empty;
    public int? DurationMinutes { get; set; }
    public string TermsStatusSnapshot { get; set; } = string.Empty;
    public string ProductSnapshotJson { get; set; } = "{}";
}

public sealed class CommercialEntitlementEntity
{
    public Guid EntitlementId { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public Guid OrderLineId { get; set; }
    public string LearnerId { get; set; } = string.Empty;
    public string EntitlementType { get; set; } = string.Empty;
    public string ProductId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDING_PAYMENT";
    public int GrantedQuantity { get; set; }
    public int ConsumedQuantity { get; set; }
    public DateTimeOffset? StartsAtUtc { get; set; }
    public DateTimeOffset? ExpiresAtUtc { get; set; }
    public DateTimeOffset? ActivatedAtUtc { get; set; }
    public DateTimeOffset? RevokedAtUtc { get; set; }
}

public sealed class LibraryRentalOrderItemEntity
{
    public Guid OrderItemId { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public string BookId { get; set; } = string.Empty;
    public Guid PriceId { get; set; }
    public string TitleSnapshot { get; set; } = string.Empty;
    public string EditionSnapshot { get; set; } = string.Empty;
    public string PublisherSnapshot { get; set; } = string.Empty;
    public string LicenseReferenceSnapshot { get; set; } = string.Empty;
    public DateTimeOffset LicenseExpiresAtUtcSnapshot { get; set; }
    public long RentalPriceCents { get; set; }
    public long TaxIncludedCents { get; set; }
    public string Currency { get; set; } = "ZAR";
    public int RentalDurationMonths { get; set; }
    public int InstallmentCount { get; set; }
    public string CancellationTermsSnapshot { get; set; } = string.Empty;
    public string RefundTermsSnapshot { get; set; } = string.Empty;
}

public sealed class LibraryRentalInstallmentEntity
{
    public Guid InstallmentId { get; set; } = Guid.NewGuid();
    public Guid OrderItemId { get; set; }
    public int Number { get; set; }
    public DateOnly DueDate { get; set; }
    public long AmountCents { get; set; }
    public string Status { get; set; } = "SCHEDULED";
}

public sealed class LibraryPaymentAttemptEntity
{
    public Guid PaymentAttemptId { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public int AttemptNumber { get; set; }
    public string Provider { get; set; } = "NONE";
    public string Status { get; set; } = "BLOCKED";
    public string Currency { get; set; } = "ZAR";
    public long ExpectedAmountCents { get; set; }
    public string? ProviderReference { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
}

public sealed class LibraryPaymentEventEntity
{
    public Guid PaymentEventId { get; set; } = Guid.NewGuid();
    public string Provider { get; set; } = string.Empty;
    public string ProviderEventId { get; set; } = string.Empty;
    public Guid PaymentAttemptId { get; set; }
    public string ProviderStatus { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public long AmountCents { get; set; }
    public bool SignatureVerified { get; set; }
    public string PayloadSha256 { get; set; } = string.Empty;
    public DateTimeOffset ReceivedAtUtc { get; set; }
    public DateTimeOffset? ProcessedAtUtc { get; set; }
}

public sealed class LibraryBookEntitlementEntity
{
    public Guid EntitlementId { get; set; } = Guid.NewGuid();
    public string LearnerId { get; set; } = string.Empty;
    public string BookId { get; set; } = string.Empty;
    public Guid OrderItemId { get; set; }
    public string Status { get; set; } = "PENDING_PAYMENT";
    public DateTimeOffset StartsAtUtc { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? GrantedAtUtc { get; set; }
}
