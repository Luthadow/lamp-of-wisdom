using LampOfWisdom.Backend.Services;

namespace LampOfWisdom.Backend.Models;

public sealed record LibraryRentalBookDto(
    string BookId,
    string EditionIdentifier,
    string Title,
    string Author,
    string Publisher,
    string Isbn,
    string SubjectId,
    string SubjectName,
    int Grade,
    string Curriculum,
    int AcademicYear,
    string Language,
    string Description,
    string CoverImageUrl,
    int PageCount,
    long RentalPriceCents,
    long TaxIncludedCents,
    string Currency,
    int RentalDurationMonths,
    int InstallmentCount,
    bool PaymentPlanEligible,
    string CancellationTerms,
    string RefundTerms);

public sealed record LibraryRentalCartItemDto(
    string BookId,
    DateTimeOffset AddedAtUtc,
    LibraryRentalBookDto? Book,
    string? AvailabilityIssue = null);

public sealed record LibraryRentalCartDto(
    Guid CartId,
    DateTimeOffset UpdatedAtUtc,
    IReadOnlyList<LibraryRentalCartItemDto> Items,
    RentalCheckoutQuote? Quote);

public sealed record AddLibraryRentalCartItemRequest(string BookId);

public sealed record LibraryRentalPremiumOfferDto(
    string ProductId,
    string DisplayName,
    long PriceCents,
    string Currency,
    string BillingFrequency,
    int BillingDurationMonths,
    IReadOnlyList<string> Benefits,
    string Terms);

public sealed record CreateLibraryRentalOrderRequest
{
    public string IdempotencyKey { get; init; } = string.Empty;
    public string? PremiumProductId { get; init; }
    public bool AcceptedRentalTerms { get; init; }
    public string TermsVersion { get; init; } = string.Empty;
    public bool AcceptedCommercialTerms { get; init; }
    public string CommercialTermsVersion { get; init; } = string.Empty;
}

public sealed record LibraryRentalOrderDto(
    Guid OrderId,
    string Status,
    string Currency,
    long BookRentalValueCents,
    long BookTaxIncludedCents,
    long PremiumPriceCents,
    long FirstPaymentAmountCents,
    long SubsequentMonthlyAmountCents,
    long TotalContractualAmountCents,
    string TermsVersion,
    RentalCheckoutQuote? Quote,
    DateTimeOffset CreatedAtUtc,
    string PaymentStatus,
    bool PaymentActivationEnabled);

public sealed record LibraryRentalEntitlementDto(
    Guid EntitlementId,
    string BookId,
    string Title,
    string Status,
    DateTimeOffset StartsAtUtc,
    DateTimeOffset ExpiresAtUtc);

public sealed record SubmitLibraryBookRequest
{
    public string SubjectId { get; init; } = string.Empty;
    public string EditionIdentifier { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string Publisher { get; init; } = string.Empty;
    public string Isbn { get; init; } = string.Empty;
    public string Language { get; init; } = string.Empty;
    public int AcademicYearFrom { get; init; }
    public int AcademicYearTo { get; init; }
    public string Description { get; init; } = string.Empty;
    public string CoverImageUrl { get; init; } = string.Empty;
    public int PageCount { get; init; }
    public string PublisherLicenseReference { get; init; } = string.Empty;
    public DateTimeOffset PublisherLicenseExpiresAtUtc { get; init; }
    public string SourceDocument { get; init; } = string.Empty;
    public string SourceUrl { get; init; } = string.Empty;
    public string ContentStorageReference { get; init; } = string.Empty;
}

public sealed record SubmitLibraryRentalPriceRequest
{
    public long RentalPriceCents { get; init; }
    public long TaxIncludedCents { get; init; }
    public string Currency { get; init; } = "ZAR";
    public int RentalDurationMonths { get; init; }
    public int InstallmentCount { get; init; }
    public bool PaymentPlanEligible { get; init; }
    public string CancellationTerms { get; init; } = string.Empty;
    public string RefundTerms { get; init; } = string.Empty;
    public DateTimeOffset EffectiveFromUtc { get; init; }
    public DateTimeOffset EffectiveToUtc { get; init; }
}

public sealed record ReviewLibraryCatalogueRequest
{
    public bool Approve { get; init; }
    public string Notes { get; init; } = string.Empty;
}

public sealed record SubmitLibraryPremiumProductRequest
{
    public string ProductId { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public long PriceCents { get; init; }
    public string Currency { get; init; } = "ZAR";
    public string BillingFrequency { get; init; } = string.Empty;
    public int BillingDurationMonths { get; init; }
    public List<string> Benefits { get; init; } = [];
    public string Terms { get; init; } = string.Empty;
    public DateTimeOffset EffectiveFromUtc { get; init; }
    public DateTimeOffset EffectiveToUtc { get; init; }
}
