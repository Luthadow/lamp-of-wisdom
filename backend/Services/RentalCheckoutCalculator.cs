namespace LampOfWisdom.Backend.Services;

public enum PremiumBillingFrequency
{
    Monthly,
    OnceOff
}

public sealed record RentalBookPricingSnapshot(
    string BookId,
    string EditionId,
    long RentalPriceCents,
    string Currency,
    int RentalDurationMonths,
    int InstallmentCount,
    DateTimeOffset PriceEffectiveFromUtc,
    DateTimeOffset PriceEffectiveToUtc,
    DateTimeOffset PublisherLicenseExpiresAtUtc,
    bool IsAvailable,
    bool PublisherRightsVerified,
    bool AcademicMatchConfirmed,
    bool PaymentPlanEligible,
    long TaxIncludedCents = 0);

public sealed record PremiumPricingSnapshot(
    string ProductId,
    string DisplayName,
    string Currency,
    long PriceCents,
    PremiumBillingFrequency BillingFrequency,
    int BillingDurationMonths,
    IReadOnlyList<string> Benefits,
    bool IsEligible,
    string Terms = "",
    DateTimeOffset? EffectiveFromUtc = null,
    DateTimeOffset? EffectiveToUtc = null);

public sealed record RentalInstallment(int Number, DateOnly DueDate, long AmountCents);

public sealed record RentalBookQuote(
    string BookId,
    string EditionId,
    string Currency,
    long RentalPriceCents,
    long TaxIncludedCents,
    int RentalDurationMonths,
    int InstallmentCount,
    IReadOnlyList<RentalInstallment> Installments);

public sealed record CheckoutPaymentMonth(int Number, DateOnly DueDate, long AmountCents);

public sealed record RentalCheckoutQuote(
    string Currency,
    int SelectedBookCount,
    IReadOnlyList<RentalBookQuote> Books,
    long BookRentalValueCents,
    long IncludedBookTaxCents,
    long CombinedMonthlyBookInstallmentCents,
    bool PremiumSelected,
    bool PremiumAlreadyActive,
    string? PremiumProductId,
    string? PremiumDisplayName,
    PremiumBillingFrequency? PremiumBillingFrequency,
    long PremiumPriceCents,
    long PremiumFirstPaymentCents,
    long PremiumMonthlyChargeCents,
    IReadOnlyList<string> PremiumBenefits,
    long FirstPaymentAmountCents,
    long SubsequentMonthlyAmountCents,
    long TotalContractualAmountCents,
    IReadOnlyList<CheckoutPaymentMonth> PaymentSchedule);

public static class RentalCheckoutCalculator
{
    public static RentalCheckoutQuote Calculate(
        IReadOnlyCollection<RentalBookPricingSnapshot> books,
        DateOnly firstPaymentDate,
        DateTimeOffset evaluatedAtUtc,
        PremiumPricingSnapshot? premium = null,
        bool learnerHasActivePremium = false)
    {
        ArgumentNullException.ThrowIfNull(books);
        if (books.Count is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(books), "A checkout must contain between 1 and 100 books.");
        }

        var bookIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var quotes = new List<RentalBookQuote>(books.Count);
        string? currency = null;
        long rentalValue = 0;
        long includedTax = 0;

        foreach (var book in books)
        {
            ValidateBook(book, evaluatedAtUtc);
            if (!bookIds.Add(book.BookId.Trim()))
            {
                throw new ArgumentException("A book edition can appear only once in a rental checkout.", nameof(books));
            }
            if (currency is not null && !currency.Equals(book.Currency, StringComparison.Ordinal))
            {
                throw new ArgumentException("All books in a checkout must use the same currency.", nameof(books));
            }
            currency ??= book.Currency;

            var installments = CreateInstallments(
                book.RentalPriceCents,
                book.InstallmentCount,
                firstPaymentDate);
            quotes.Add(new RentalBookQuote(
                book.BookId,
                book.EditionId,
                book.Currency,
                book.RentalPriceCents,
                book.TaxIncludedCents,
                book.RentalDurationMonths,
                book.InstallmentCount,
                installments));
            rentalValue = checked(rentalValue + book.RentalPriceCents);
            includedTax = checked(includedTax + book.TaxIncludedCents);
        }

        var selectedPremium = premium is not null;
        if (premium is not null)
        {
            ValidatePremium(premium);
            if (!currency!.Equals(premium.Currency, StringComparison.Ordinal))
            {
                throw new ArgumentException("Premium and book rental charges must use the same currency.", nameof(premium));
            }
        }

        var premiumAlreadyActive = selectedPremium && learnerHasActivePremium;
        var premiumCharge = premiumAlreadyActive ? 0 : premium?.PriceCents ?? 0;
        var premiumFirstPayment = premium is { BillingFrequency: PremiumBillingFrequency.OnceOff }
            ? premiumCharge
            : 0;
        var premiumMonthlyCharge = premium is { BillingFrequency: PremiumBillingFrequency.Monthly }
            ? premiumCharge
            : 0;
        var paymentMonthCount = Math.Max(
            quotes.Max(book => book.InstallmentCount),
            premiumMonthlyCharge > 0 ? premium!.BillingDurationMonths : 0);
        var paymentSchedule = new List<CheckoutPaymentMonth>(paymentMonthCount);

        for (var monthIndex = 0; monthIndex < paymentMonthCount; monthIndex++)
        {
            var bookAmount = quotes
                .Where(book => monthIndex < book.Installments.Count)
                .Sum(book => book.Installments[monthIndex].AmountCents);
            var premiumAmount = monthIndex == 0 ? premiumFirstPayment : 0;
            if (monthIndex < (premiumMonthlyCharge > 0 ? premium!.BillingDurationMonths : 0))
            {
                premiumAmount = checked(premiumAmount + premiumMonthlyCharge);
            }
            paymentSchedule.Add(new CheckoutPaymentMonth(
                monthIndex + 1,
                firstPaymentDate.AddMonths(monthIndex),
                checked(bookAmount + premiumAmount)));
        }

        var combinedMonthlyBooks = quotes.Sum(book => book.Installments[0].AmountCents);
        var firstPayment = paymentSchedule[0].AmountCents;
        var subsequentMonthlyAmount = paymentSchedule.Count > 1
            ? paymentSchedule[1].AmountCents
            : 0;
        var totalContractual = paymentSchedule.Sum(month => month.AmountCents);

        return new RentalCheckoutQuote(
            currency!,
            quotes.Count,
            quotes,
            rentalValue,
            includedTax,
            combinedMonthlyBooks,
            selectedPremium,
            premiumAlreadyActive,
            premium?.ProductId,
            premium?.DisplayName,
            premium?.BillingFrequency,
            premiumCharge,
            premiumFirstPayment,
            premiumMonthlyCharge,
            premium?.Benefits ?? [],
            firstPayment,
            subsequentMonthlyAmount,
            totalContractual,
            paymentSchedule);
    }

    private static IReadOnlyList<RentalInstallment> CreateInstallments(
        long priceCents,
        int installmentCount,
        DateOnly firstPaymentDate)
    {
        var installmentBase = priceCents / installmentCount;
        var remainder = priceCents % installmentCount;
        var roundedMonthly = remainder * 2 >= installmentCount
            ? checked(installmentBase + 1)
            : installmentBase;
        var recurringAmount = installmentCount == 1
            ? 0
            : Math.Min(roundedMonthly, priceCents / (installmentCount - 1));
        var finalAmount = installmentCount == 1
            ? priceCents
            : priceCents - checked(recurringAmount * (installmentCount - 1));

        var installments = new List<RentalInstallment>(installmentCount);
        for (var index = 0; index < installmentCount; index++)
        {
            installments.Add(new RentalInstallment(
                index + 1,
                firstPaymentDate.AddMonths(index),
                index == installmentCount - 1 ? finalAmount : recurringAmount));
        }
        return installments;
    }

    private static void ValidateBook(RentalBookPricingSnapshot book, DateTimeOffset evaluatedAtUtc)
    {
        if (book is null ||
            string.IsNullOrWhiteSpace(book.BookId) ||
            string.IsNullOrWhiteSpace(book.EditionId) ||
            !IsCurrencyCode(book.Currency) ||
            book.RentalPriceCents <= 0 ||
            book.TaxIncludedCents < 0 ||
            book.TaxIncludedCents > book.RentalPriceCents ||
            book.RentalDurationMonths is < 1 or > 120 ||
            book.InstallmentCount is < 1 or > 120 ||
            book.PriceEffectiveFromUtc > evaluatedAtUtc ||
            book.PriceEffectiveToUtc < evaluatedAtUtc ||
            book.PriceEffectiveToUtc < book.PriceEffectiveFromUtc ||
            book.PublisherLicenseExpiresAtUtc <= evaluatedAtUtc ||
            !book.IsAvailable ||
            !book.PublisherRightsVerified ||
            !book.AcademicMatchConfirmed ||
            !book.PaymentPlanEligible)
        {
            throw new ArgumentException(
                "Every rental must have an effective approved price, a valid publisher licence, a confirmed academic match, availability, and an eligible payment plan.",
                nameof(book));
        }
    }

    private static void ValidatePremium(PremiumPricingSnapshot premium)
    {
        if (string.IsNullOrWhiteSpace(premium.ProductId) ||
            string.IsNullOrWhiteSpace(premium.DisplayName) ||
            !IsCurrencyCode(premium.Currency) ||
            premium.PriceCents <= 0 ||
            !premium.IsEligible ||
            premium.BillingFrequency is not (PremiumBillingFrequency.Monthly or PremiumBillingFrequency.OnceOff) ||
            premium.Benefits is null ||
            premium.Benefits.Count == 0 ||
            premium.Benefits.Any(string.IsNullOrWhiteSpace) ||
            (premium.BillingFrequency == PremiumBillingFrequency.Monthly &&
             premium.BillingDurationMonths is < 1 or > 120) ||
            (premium.BillingFrequency == PremiumBillingFrequency.OnceOff &&
             premium.BillingDurationMonths != 0))
        {
            throw new ArgumentException(
                "Premium requires an eligible, priced product with an explicit billing term and benefits.",
                nameof(premium));
        }
    }

    private static bool IsCurrencyCode(string? currency) =>
        currency is { Length: 3 } &&
        currency.All(character => character is >= 'A' and <= 'Z');
}
