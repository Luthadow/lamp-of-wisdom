using LampOfWisdom.Backend.Services;

namespace LampOfWisdom.Backend.Tests;

public static class RentalCheckoutCalculatorTests
{
    public static void RunAllTests()
    {
        CalculatesExactElevenPaymentSchedulesAndAggregation();
        CalculatesUnifiedPackageAndOneOffAddOnTotals();
        AddsPremiumAccordingToItsOwnBillingTerm();
        DoesNotChargeAnExistingPremiumSubscriber();
        RejectsUnverifiedOrExpiredRentalOffers();
        RejectsDuplicateEditionsAndMixedCurrencies();
        Console.WriteLine("Rental checkout calculator tests passed.");
    }

    private static void CalculatesExactElevenPaymentSchedulesAndAggregation()
    {
        var start = new DateOnly(2027, 1, 31);
        var evaluated = new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
        var quote = RentalCheckoutCalculator.Calculate(
        [
            Book("math", 15_000, rentalDurationMonths: 6),
            Book("science", 22_000),
            Book("english", 11_000)
        ], start, evaluated);

        if (quote.SelectedBookCount != 3 ||
            quote.BookRentalValueCents != 48_000 ||
            quote.CombinedMonthlyBookInstallmentCents != 4_364 ||
            quote.TotalContractualAmountCents != 48_000 ||
            quote.Books[0].RentalDurationMonths != 6 ||
            quote.Books[0].Installments.Count != 11 ||
            quote.Books[0].Installments.Take(10).Any(item => item.AmountCents != 1_364) ||
            quote.Books[0].Installments[10].AmountCents != 1_360 ||
            quote.PaymentSchedule[1].DueDate != new DateOnly(2027, 2, 28) ||
            quote.PaymentSchedule[^1].AmountCents != 4_360 ||
            quote.PaymentSchedule.Sum(item => item.AmountCents) != 48_000 ||
            quote.Books.Sum(book => book.Installments.Sum(item => item.AmountCents)) != 48_000)
        {
            throw new InvalidOperationException("Eleven-payment schedule or cart aggregation did not reconcile in integer cents.");
        }
    }

    private static void CalculatesUnifiedPackageAndOneOffAddOnTotals()
    {
        var packageWithAddOns = UnifiedCheckoutCalculator.Calculate(
            "essential",
            [
                new CommercialAddOnSelection("question_paper_bundle", "math", 1),
                new CommercialAddOnSelection("live_tutoring_lesson", null, 1)
            ],
            null,
            new DateOnly(2027, 1, 1),
            "ZAR");
        if (packageWithAddOns.FirstPaymentAmountCents != 19_900 ||
            packageWithAddOns.SubsequentMonthlyAmountCents != 14_900 ||
            packageWithAddOns.OneOffAddOnTotalCents != 5_000 ||
            packageWithAddOns.PaymentSchedule[0].AmountCents != 19_900 ||
            packageWithAddOns.TotalContractualAmountCents != 0 ||
            !packageWithAddOns.HasUnboundedMonthlySubscription)
        {
            throw new InvalidOperationException("The package and once-off add-ons must be combined only in the first payment.");
        }

        var addOnsOnly = UnifiedCheckoutCalculator.Calculate(
            null,
            [new CommercialAddOnSelection("live_tutoring_lesson", null, 2)],
            null,
            new DateOnly(2027, 1, 1),
            "ZAR");
        if (addOnsOnly.FirstPaymentAmountCents != 4_000 ||
            addOnsOnly.SubsequentMonthlyAmountCents != 0 ||
            addOnsOnly.TotalContractualAmountCents != 4_000)
        {
            throw new InvalidOperationException("Add-on-only checkout must be charged once without introducing a recurring amount.");
        }
    }

    private static void AddsPremiumAccordingToItsOwnBillingTerm()
    {
        var books = new[] { Book("math", 15_000) };
        var start = new DateOnly(2027, 1, 15);
        var evaluated = new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
        var monthly = Premium(PremiumBillingFrequency.Monthly, 2_500, billingDurationMonths: 3);
        var monthlyQuote = RentalCheckoutCalculator.Calculate(books, start, evaluated, monthly);
        if (monthlyQuote.FirstPaymentAmountCents != 3_864 ||
            monthlyQuote.SubsequentMonthlyAmountCents != 3_864 ||
            monthlyQuote.TotalContractualAmountCents != 22_500 ||
            monthlyQuote.PaymentSchedule.Count != 11 ||
            monthlyQuote.PaymentSchedule[3].AmountCents != 1_364)
        {
            throw new InvalidOperationException("Monthly Premium was not charged separately for its own configured term.");
        }

        var onceOff = Premium(PremiumBillingFrequency.OnceOff, 9_999, billingDurationMonths: 0);
        var onceOffQuote = RentalCheckoutCalculator.Calculate(books, start, evaluated, onceOff);
        if (onceOffQuote.PremiumFirstPaymentCents != 9_999 ||
            onceOffQuote.FirstPaymentAmountCents != 11_363 ||
            onceOffQuote.SubsequentMonthlyAmountCents != 1_364 ||
            onceOffQuote.TotalContractualAmountCents != 24_999)
        {
            throw new InvalidOperationException("Once-off Premium was not limited to the first payment.");
        }
    }

    private static void DoesNotChargeAnExistingPremiumSubscriber()
    {
        var quote = RentalCheckoutCalculator.Calculate(
            [Book("math", 15_000)],
            new DateOnly(2027, 1, 1),
            new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero),
            Premium(PremiumBillingFrequency.Monthly, 2_500, billingDurationMonths: 3),
            learnerHasActivePremium: true);

        if (!quote.PremiumSelected ||
            !quote.PremiumAlreadyActive ||
            quote.PremiumPriceCents != 0 ||
            quote.TotalContractualAmountCents != 15_000)
        {
            throw new InvalidOperationException("An active Premium subscriber was charged again.");
        }
    }

    private static void RejectsUnverifiedOrExpiredRentalOffers()
    {
        var now = new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
        AssertRejected(Book("unavailable", 15_000) with { IsAvailable = false }, now);
        AssertRejected(Book("unverified", 15_000) with { PublisherRightsVerified = false }, now);
        AssertRejected(Book("unmatched", 15_000) with { AcademicMatchConfirmed = false }, now);
        AssertRejected(Book("expired", 15_000) with { PublisherLicenseExpiresAtUtc = now }, now);
        AssertRejected(Book("stale-price", 15_000) with { PriceEffectiveToUtc = now.AddTicks(-1) }, now);
        AssertRejectedPremium(
            Premium(PremiumBillingFrequency.Monthly, 2_500, billingDurationMonths: 3) with
            {
                BillingFrequency = (PremiumBillingFrequency)99
            },
            now);
    }

    private static void RejectsDuplicateEditionsAndMixedCurrencies()
    {
        var now = new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
        var duplicate = Book("same", 15_000);
        AssertRejected([duplicate, duplicate with { EditionId = "different-edition" }], now);
        AssertRejected(
            [Book("zar", 15_000), Book("usd", 15_000) with { Currency = "USD" }],
            now);
    }

    private static void AssertRejected(RentalBookPricingSnapshot book, DateTimeOffset now)
    {
        try
        {
            _ = RentalCheckoutCalculator.Calculate(
                [book],
                new DateOnly(2027, 1, 1),
                now);
        }
        catch (ArgumentException)
        {
            return;
        }
        throw new InvalidOperationException($"Invalid rental offer {book.BookId} was accepted.");
    }

    private static void AssertRejected(
        IReadOnlyCollection<RentalBookPricingSnapshot> books,
        DateTimeOffset now)
    {
        try
        {
            _ = RentalCheckoutCalculator.Calculate(
                books,
                new DateOnly(2027, 1, 1),
                now);
        }
        catch (ArgumentException)
        {
            return;
        }
        throw new InvalidOperationException("Invalid rental offers were accepted.");
    }

    private static void AssertRejectedPremium(PremiumPricingSnapshot premium, DateTimeOffset now)
    {
        try
        {
            _ = RentalCheckoutCalculator.Calculate(
                [Book("math", 15_000)],
                new DateOnly(2027, 1, 1),
                now,
                premium);
        }
        catch (ArgumentException)
        {
            return;
        }
        throw new InvalidOperationException("An invalid Premium billing frequency was accepted.");
    }

    private static RentalBookPricingSnapshot Book(string id, long priceCents, int rentalDurationMonths = 12)
    {
        var starts = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        return new RentalBookPricingSnapshot(
            id,
            $"{id}-edition-1",
            priceCents,
            "ZAR",
            rentalDurationMonths,
            11,
            starts,
            starts.AddYears(2),
            starts.AddYears(2),
            IsAvailable: true,
            PublisherRightsVerified: true,
            AcademicMatchConfirmed: true,
            PaymentPlanEligible: true);
    }

    private static PremiumPricingSnapshot Premium(
        PremiumBillingFrequency frequency,
        long priceCents,
        int billingDurationMonths) =>
        new(
            "lamp-premium",
            "Lamp Premium",
            "ZAR",
            priceCents,
            frequency,
            billingDurationMonths,
            ["Premium study tools", "Additional learning support"],
            IsEligible: true);
}
