using LampOfWisdom.Backend.Services;

namespace LampOfWisdom.Backend.Models;

public sealed record CommercialCatalogueDto(
    string Version,
    bool SalesEnabled,
    bool TaxPolicyConfigured,
    IReadOnlyList<CommercialPackage> Packages,
    IReadOnlyList<CommercialAddOn> AddOns);

public sealed record CommercialAddOnCartLineDto(
    string ProductId,
    string? SubjectId,
    int Quantity,
    string DisplayName,
    long UnitPriceCents,
    long LineTotalCents,
    string BillingType,
    int EntitlementQuantity,
    int? DurationMinutes,
    string TermsStatus);

public sealed record UnifiedCommercialCartDto(
    Guid CartId,
    DateTimeOffset UpdatedAtUtc,
    string? SelectedPackageId,
    IReadOnlyList<LibraryRentalCartItemDto> Books,
    IReadOnlyList<CommercialAddOnCartLineDto> AddOns,
    UnifiedCheckoutQuote? Quote);

public sealed record SelectCommercialPackageRequest(string? PackageId);

public sealed record SetCommercialAddOnRequest(
    string ProductId,
    string? SubjectId,
    int Quantity);

public sealed record UnifiedCheckoutOrderRequest(
    string IdempotencyKey,
    bool AcceptedTerms,
    string TermsVersion);

public sealed record UnifiedCheckoutOrderDto(
    Guid OrderId,
    string Status,
    string Currency,
    long FirstPaymentAmountCents,
    long SubsequentMonthlyAmountCents,
    long TotalContractualAmountCents,
    long ProjectedScheduleTotalCents,
    string TermsVersion,
    UnifiedCheckoutQuote Quote,
    DateTimeOffset CreatedAtUtc,
    string PaymentStatus,
    bool PaymentActivationEnabled);
