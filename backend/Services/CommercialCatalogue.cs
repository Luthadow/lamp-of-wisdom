namespace LampOfWisdom.Backend.Services;

public sealed record CommercialPackage(
    string PackageId,
    string DisplayName,
    long MonthlyPriceCents,
    IReadOnlyList<string> IncludedFeatures,
    int IncludedAssessmentSetsPerSubject,
    int IncludedVoiceMinutes);

public sealed record CommercialAddOn(
    string ProductId,
    string DisplayName,
    string Description,
    long PriceCents,
    string BillingType,
    int EntitlementQuantity,
    int? DurationMinutes,
    bool RequiresSubject,
    string TermsStatus);

public static class CommercialCatalogue
{
    public const string Version = "lamp-commercial-v1";

    private static readonly CommercialPackage[] Packages =
    [
        new(
            "essential",
            "Lamp Essential",
            14_900,
            ["curriculum_support", "study_rooms", "mastery_tracking"],
            IncludedAssessmentSetsPerSubject: 3,
            IncludedVoiceMinutes: 0),
        new(
            "plus",
            "Lamp Plus",
            24_900,
            ["curriculum_support", "study_rooms", "mastery_tracking", "ralph", "melisa", "photo_solver", "aps", "career_guidance"],
            IncludedAssessmentSetsPerSubject: 3,
            IncludedVoiceMinutes: 0),
        new(
            "premium",
            "Lamp Premium",
            34_900,
            ["curriculum_support", "study_rooms", "mastery_tracking", "ralph", "melisa", "photo_solver", "aps", "career_guidance", "livekit_classroom"],
            IncludedAssessmentSetsPerSubject: 3,
            IncludedVoiceMinutes: 30)
    ];

    private static readonly CommercialAddOn[] AddOns =
    [
        new(
            "question_paper_bundle",
            "Additional question-paper bundle",
            "Two additional question papers for one confirmed subject.",
            3_000,
            "ONE_OFF",
            EntitlementQuantity: 2,
            DurationMinutes: null,
            RequiresSubject: true,
            TermsStatus: "PENDING_APPROVAL"),
        new(
            "live_tutoring_lesson",
            "Live tutoring lesson",
            "One 60-minute lesson entitlement; tutor assignment and booking are separate.",
            2_000,
            "ONE_OFF",
            EntitlementQuantity: 1,
            DurationMinutes: 60,
            RequiresSubject: false,
            TermsStatus: "PENDING_APPROVAL")
    ];

    public static IReadOnlyList<CommercialPackage> GetPackages() => Packages;

    public static IReadOnlyList<CommercialAddOn> GetAddOns() => AddOns;

    public static CommercialPackage? FindPackage(string? packageId) =>
        string.IsNullOrWhiteSpace(packageId)
            ? null
            : Packages.SingleOrDefault(item => item.PackageId.Equals(packageId.Trim(), StringComparison.OrdinalIgnoreCase));

    public static CommercialAddOn? FindAddOn(string? productId) =>
        string.IsNullOrWhiteSpace(productId)
            ? null
            : AddOns.SingleOrDefault(item => item.ProductId.Equals(productId.Trim(), StringComparison.OrdinalIgnoreCase));
}

public sealed record CommercialAddOnSelection(
    string ProductId,
    string? SubjectId,
    int Quantity);

public sealed record CommercialCheckoutLine(
    string ProductId,
    string DisplayName,
    string? SubjectId,
    int Quantity,
    int EntitlementQuantity,
    int? DurationMinutes,
    long UnitPriceCents,
    long LineTotalCents,
    string BillingType);

public sealed record UnifiedPaymentMonth(
    int Number,
    DateOnly DueDate,
    long BookAmountCents,
    long PackageAmountCents,
    long OneOffAddOnsCents,
    long AmountCents);

public sealed record UnifiedCheckoutQuote(
    string Currency,
    string CatalogueVersion,
    string? PackageId,
    string? PackageName,
    long PackageMonthlyChargeCents,
    IReadOnlyList<string> PackageFeatures,
    int IncludedAssessmentSetsPerSubject,
    int IncludedVoiceMinutes,
    IReadOnlyList<CommercialCheckoutLine> AddOns,
    long OneOffAddOnTotalCents,
    RentalCheckoutQuote? Books,
    long BookRentalValueCents,
    long FirstPaymentAmountCents,
    long SubsequentMonthlyAmountCents,
    long TotalContractualAmountCents,
    bool HasUnboundedMonthlySubscription,
    long ProjectedScheduleTotalCents,
    bool TaxPolicyConfigured,
    IReadOnlyList<UnifiedPaymentMonth> PaymentSchedule);

public static class UnifiedCheckoutCalculator
{
    public static UnifiedCheckoutQuote Calculate(
        string? packageId,
        IReadOnlyCollection<CommercialAddOnSelection> addOnSelections,
        RentalCheckoutQuote? books,
        DateOnly firstPaymentDate,
        string currency)
    {
        ArgumentNullException.ThrowIfNull(addOnSelections);
        if (string.IsNullOrWhiteSpace(currency) ||
            currency.Length != 3 ||
            currency.Any(character => character is < 'A' or > 'Z'))
        {
            throw new ArgumentException("A valid ISO currency code is required.", nameof(currency));
        }

        var package = CommercialCatalogue.FindPackage(packageId);
        if (!string.IsNullOrWhiteSpace(packageId) && package is null)
        {
            throw new ArgumentException("The selected package is not in the approved commercial catalogue.", nameof(packageId));
        }

        var seenAddOns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var lines = new List<CommercialCheckoutLine>(addOnSelections.Count);
        long oneOffTotal = 0;
        foreach (var selection in addOnSelections)
        {
            var product = CommercialCatalogue.FindAddOn(selection.ProductId);
            if (product is null ||
                selection.Quantity is < 1 or > 100 ||
                (product.RequiresSubject != !string.IsNullOrWhiteSpace(selection.SubjectId)) ||
                !seenAddOns.Add($"{product.ProductId}:{selection.SubjectId?.Trim() ?? string.Empty}"))
            {
                throw new ArgumentException("An add-on selection is invalid or duplicated.", nameof(addOnSelections));
            }

            var lineTotal = checked(product.PriceCents * selection.Quantity);
            oneOffTotal = checked(oneOffTotal + lineTotal);
            lines.Add(new CommercialCheckoutLine(
                product.ProductId,
                product.DisplayName,
                selection.SubjectId?.Trim(),
                selection.Quantity,
                checked(product.EntitlementQuantity * selection.Quantity),
                product.DurationMinutes,
                product.PriceCents,
                lineTotal,
                product.BillingType));
        }

        if (books is not null && !books.Currency.Equals(currency, StringComparison.Ordinal))
        {
            throw new ArgumentException("Books and commercial products must use the same currency.", nameof(books));
        }

        var bookMonths = books?.PaymentSchedule.Count ?? 0;
        var projectionMonths = Math.Max(bookMonths, 1);
        var schedule = new List<UnifiedPaymentMonth>(projectionMonths);
        for (var index = 0; index < projectionMonths; index++)
        {
            var bookAmount = books is not null && index < books.PaymentSchedule.Count
                ? books.PaymentSchedule[index].AmountCents
                : 0;
            var packageAmount = package?.MonthlyPriceCents ?? 0;
            var addOnAmount = index == 0 ? oneOffTotal : 0;
            schedule.Add(new UnifiedPaymentMonth(
                index + 1,
                firstPaymentDate.AddMonths(index),
                bookAmount,
                packageAmount,
                addOnAmount,
                checked(checked(bookAmount + packageAmount) + addOnAmount)));
        }

        var firstPayment = schedule[0].AmountCents;
        var subsequentPayment = checked(
            (books is not null && books.PaymentSchedule.Count > 1
                ? books.PaymentSchedule[1].AmountCents
                : 0) +
            (package?.MonthlyPriceCents ?? 0));
        var bookValue = books?.BookRentalValueCents ?? 0;
        var totalContractual = package is null
            ? checked((books?.TotalContractualAmountCents ?? 0) + oneOffTotal)
            : 0;
        return new UnifiedCheckoutQuote(
            currency,
            CommercialCatalogue.Version,
            package?.PackageId,
            package?.DisplayName,
            package?.MonthlyPriceCents ?? 0,
            package?.IncludedFeatures ?? [],
            package?.IncludedAssessmentSetsPerSubject ?? 0,
            package?.IncludedVoiceMinutes ?? 0,
            lines,
            oneOffTotal,
            books,
            bookValue,
            firstPayment,
            subsequentPayment,
            totalContractual,
            package is not null,
            schedule.Sum(item => item.AmountCents),
            TaxPolicyConfigured: false,
            schedule);
    }
}
