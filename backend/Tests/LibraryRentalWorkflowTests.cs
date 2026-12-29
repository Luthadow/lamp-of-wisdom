using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace LampOfWisdom.Backend.Tests;

public static class LibraryRentalWorkflowTests
{
    public static async Task RunAllTestsAsync()
    {
        await PersistsOwnedCartAndExactCheckoutSnapshotAsync();
        await UnifiedCheckoutCombinesIndependentPurchaseLinesAsync();
        await PersistsPackageOnlyOrderWithoutActivationAsync();
        await RejectsOrdersOwnedByAnotherLearnerAsync();
        await RejectsEnrolmentsFromAnotherSchoolAsync();
        await BlocksBookApprovalWithoutVerifiedContentAsync();
        Console.WriteLine("Library rental workflow tests passed.");
    }

    private static async Task BlocksBookApprovalWithoutVerifiedContentAsync()
    {
        var now = new DateTimeOffset(2026, 12, 29, 12, 0, 0, TimeSpan.Zero);
        await using var db = CreateDatabase();
        var book = new LibraryBookEditionEntity
        {
            BookId = "pending-book",
            SubjectId = "caps-math-10",
            EditionIdentifier = "pending-book-2026",
            Title = "Pending title",
            Author = "Author",
            Publisher = "Publisher",
            Isbn = "9780000000000",
            Language = "English",
            AcademicYearFrom = 2026,
            AcademicYearTo = 2027,
            PublisherLicenseReference = "license-reference",
            PublisherLicenseExpiresAtUtc = now.AddYears(1),
            SourceDocument = "Licence record",
            SourceUrl = "https://publisher.example.test/licence",
            ContentStorageReference = "private/reference",
            Status = "PENDING_REVIEW",
            SubmittedByUserId = "submitter",
            SubmittedAtUtc = now
        };
        db.LibraryBookEditions.Add(book);
        await db.SaveChangesAsync();
        var service = CreateService(db, new FixedTimeProvider(now));

        await ExpectWorkflowErrorAsync(
            () => service.ReviewBookAsync(
                "reviewer",
                book.BookId,
                new ReviewLibraryCatalogueRequest { Approve = true, Notes = "Rights reviewed" },
                CancellationToken.None),
            StatusCodes.Status503ServiceUnavailable);
        Assert(book.Status == "PENDING_REVIEW" &&
               await db.SecurityAuditEvents.AnyAsync(item =>
                   item.Action == "library.book.review" &&
                   item.Result == "BLOCKED" &&
                   item.ResourceId == book.BookId),
            "Book approval must remain blocked and the attempt must be audited until protected assets can be verified.");

        await service.ReviewBookAsync(
            "reviewer",
            book.BookId,
            new ReviewLibraryCatalogueRequest { Approve = false, Notes = "Licence evidence needs correction." },
            CancellationToken.None);
        Assert(book.Status == "REJECTED" &&
               await db.SecurityAuditEvents.AnyAsync(item =>
                   item.Action == "library.book.review" &&
                   item.Result == "REJECTED" &&
                   item.ResourceId == book.BookId),
            "A rejection must persist together with its audit event.");
    }

    private static async Task PersistsOwnedCartAndExactCheckoutSnapshotAsync()
    {
        var now = new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
        await using var db = CreateDatabase();
        var timeProvider = new FixedTimeProvider(now);
        SeedAcademicContext(db, "learner-1", now);
        SeedBook(db, "math-edition", "caps-math-10", 15_000, now);
        SeedBook(db, "science-edition", "caps-math-10", 22_000, now);
        SeedBook(db, "english-edition", "caps-math-10", 11_000, now);
        db.LibraryPremiumProducts.Add(new LibraryPremiumProductEntity
        {
            PremiumProductId = "premium-monthly",
            DisplayName = "Lamp Premium",
            PriceCents = 2_500,
            Currency = "ZAR",
            BillingFrequency = "MONTHLY",
            BillingDurationMonths = 3,
            BenefitsJson = "[\"Extra study tools\"]",
            Terms = "Three monthly charges.",
            EffectiveFromUtc = now.AddDays(-1),
            EffectiveToUtc = now.AddYears(1),
            Status = "APPROVED_FOR_USE",
            SubmittedByUserId = "catalogue-admin",
            SubmittedAtUtc = now.AddDays(-2),
            ApprovedByUserId = "catalogue-reviewer",
            ApprovedAtUtc = now.AddDays(-1)
        });
        db.LibraryPremiumSubscriptions.Add(new LibraryPremiumSubscriptionEntity
        {
            LearnerId = "learner-1",
            PremiumProductId = "premium-monthly",
            RentalOrderId = Guid.NewGuid(),
            Status = "ACTIVE",
            StartsAtUtc = now.AddMonths(-1),
            ExpiresAtUtc = now.AddMonths(2)
        });
        await db.SaveChangesAsync();

        var service = CreateService(db, timeProvider);
        var cart = await service.AddToCartAsync("learner-1", "math-edition", CancellationToken.None);
        cart = await service.AddToCartAsync("learner-1", "science-edition", CancellationToken.None);
        var cartQuote = cart.Quote ?? throw new InvalidOperationException("A valid two-book cart must include its server quote.");
        Assert(cart.Items.Count == 2 && cartQuote.BookRentalValueCents == 37_000,
            "The persistent cart must keep both individually priced editions.");
        Assert(cartQuote.CombinedMonthlyBookInstallmentCents == 3_364 &&
               cartQuote.PaymentSchedule.Sum(item => item.AmountCents) == 37_000,
            "Combined installments must reconcile to the combined book total.");

        var request = new CreateLibraryRentalOrderRequest
        {
            IdempotencyKey = "rental-order-test-001",
            PremiumProductId = "premium-monthly",
            AcceptedRentalTerms = true,
            TermsVersion = LibraryRentalService.CurrentTermsVersion
        };
        var order = await service.CreateOrderAsync("learner-1", request, CancellationToken.None);
        var orderQuote = order.Quote ?? throw new InvalidOperationException("A book checkout must retain its rental quote.");
        Assert(orderQuote.PremiumAlreadyActive &&
               order.PremiumPriceCents == 0 &&
               order.TotalContractualAmountCents == 37_000,
            "An active Premium subscriber must not be charged again.");
        Assert(order.Status == "PAYMENT_NOT_ACTIVATED" &&
               !order.PaymentActivationEnabled &&
               await db.LibraryBookEntitlements.CountAsync() == 0,
            "A blocked payment checkout must not grant rental entitlements.");
        Assert(await db.LibraryRentalInstallments.CountAsync() == 22 &&
               await db.LibraryRentalInstallments.SumAsync(item => item.AmountCents) == 37_000,
            "Each rental's schedule must persist atomically and reconcile exactly.");

        var retry = await service.CreateOrderAsync("learner-1", request with { IdempotencyKey = " rental-order-test-001 " }, CancellationToken.None);
        Assert(order.OrderId == retry.OrderId && await db.LibraryRentalOrders.CountAsync() == 1,
            "A retry with the same normalized idempotency key must return the existing order.");

        await service.AddToCartAsync("learner-1", "english-edition", CancellationToken.None);
        await ExpectWorkflowErrorAsync(
            () => service.CreateOrderAsync("learner-1", request, CancellationToken.None),
            StatusCodes.Status409Conflict);
    }

    private static async Task RejectsOrdersOwnedByAnotherLearnerAsync()
    {
        var now = new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
        await using var db = CreateDatabase();
        var timeProvider = new FixedTimeProvider(now);
        SeedAcademicContext(db, "learner-1", now);
        SeedBook(db, "math-edition", "caps-math-10", 15_000, now);
        await db.SaveChangesAsync();
        var service = CreateService(db, timeProvider);
        await service.AddToCartAsync("learner-1", "math-edition", CancellationToken.None);
        var order = await service.CreateOrderAsync(
            "learner-1",
            new CreateLibraryRentalOrderRequest
            {
                IdempotencyKey = "rental-order-owner-01",
                AcceptedRentalTerms = true,
                TermsVersion = LibraryRentalService.CurrentTermsVersion
            },
            CancellationToken.None);

        await ExpectWorkflowErrorAsync(
            () => service.GetOrderAsync("learner-2", order.OrderId, CancellationToken.None),
            StatusCodes.Status404NotFound);
    }

    private static async Task UnifiedCheckoutCombinesIndependentPurchaseLinesAsync()
    {
        var now = new DateTimeOffset(2026, 12, 29, 12, 0, 0, TimeSpan.Zero);
        await using var db = CreateDatabase();
        var timeProvider = new FixedTimeProvider(now);
        SeedAcademicContext(db, "learner-1", now);
        SeedBook(db, "math-edition", "caps-math-10", 15_000, now);
        await db.SaveChangesAsync();
        var service = CreateService(db, timeProvider);

        await service.SelectCommercialPackageAsync("learner-1", "essential", CancellationToken.None);
        await service.AddToCartAsync("learner-1", "math-edition", CancellationToken.None);
        await service.SetCommercialAddOnAsync(
            "learner-1",
            new SetCommercialAddOnRequest("question_paper_bundle", "caps-math-10", 1),
            CancellationToken.None);
        await service.SetCommercialAddOnAsync(
            "learner-1",
            new SetCommercialAddOnRequest("live_tutoring_lesson", null, 1),
            CancellationToken.None);

        var cart = await service.GetUnifiedCartAsync("learner-1", CancellationToken.None);
        var quote = cart.Quote ?? throw new InvalidOperationException("A valid unified cart must include its server quote.");
        Assert(quote.FirstPaymentAmountCents == 21_264 &&
               quote.SubsequentMonthlyAmountCents == 16_264 &&
               quote.BookRentalValueCents == 15_000 &&
               quote.OneOffAddOnTotalCents == 5_000,
            "Essential, two one-off add-ons, and the first R150 book instalment must calculate to R212.64.");
        Assert(quote.AddOns.Single(item => item.ProductId == "question_paper_bundle").EntitlementQuantity == 2 &&
               quote.AddOns.Single(item => item.ProductId == "question_paper_bundle").SubjectId == "caps-math-10" &&
               quote.AddOns.Single(item => item.ProductId == "live_tutoring_lesson").DurationMinutes == 60,
            "Each add-on must retain its own subject, quantity, and lesson duration.");
        Assert(quote.HasUnboundedMonthlySubscription &&
               quote.TotalContractualAmountCents == 0 &&
               !quote.TaxPolicyConfigured,
            "An unbounded monthly package and unresolved tax policy must not be presented as a fixed contractual total.");

        var checkoutRequest = new UnifiedCheckoutOrderRequest(
            "unified-cart-order-001",
            AcceptedTerms: true,
            TermsVersion: CommercialCatalogue.Version);
        var order = await service.CreateUnifiedOrderAsync("learner-1", checkoutRequest, CancellationToken.None);
        Assert(order.FirstPaymentAmountCents == 21_264 &&
               order.Status == "PAYMENT_NOT_ACTIVATED" &&
               !order.PaymentActivationEnabled,
            "The order must preserve the server quote while refusing to initiate real payment.");
        Assert(await db.LibraryCommercialOrderLines.CountAsync() == 3 &&
               await db.CommercialEntitlements.CountAsync(item => item.Status == "PENDING_PAYMENT") == 3 &&
               await db.LibraryBookEntitlements.CountAsync() == 0,
            "Package, paper, tutoring, and book purchases must remain separate and unpaid entitlements must not activate.");
        Assert(await db.OutboxEvents.CountAsync(item => item.EventType == "commerce.checkout.created") == 1,
            "Checkout creation must be durably communicated through the platform outbox.");

        var retry = await service.CreateUnifiedOrderAsync("learner-1", checkoutRequest, CancellationToken.None);
        Assert(order.OrderId == retry.OrderId &&
               await db.LibraryRentalOrders.CountAsync() == 1 &&
               await db.OutboxEvents.CountAsync(item => item.EventType == "commerce.checkout.created") == 1,
            "A repeated checkout request must return the existing order without duplicate lines or events.");
    }

    private static async Task PersistsPackageOnlyOrderWithoutActivationAsync()
    {
        var now = new DateTimeOffset(2026, 12, 29, 12, 0, 0, TimeSpan.Zero);
        await using var db = CreateDatabase();
        var timeProvider = new FixedTimeProvider(now);
        SeedAcademicContext(db, "learner-1", now);
        await db.SaveChangesAsync();
        var service = CreateService(db, timeProvider);

        var cart = await service.SelectCommercialPackageAsync("learner-1", "plus", CancellationToken.None);
        var quote = cart.Quote ?? throw new InvalidOperationException("A package-only cart must include a server quote.");
        Assert(quote.FirstPaymentAmountCents == 24_900 &&
               quote.SubsequentMonthlyAmountCents == 24_900 &&
               cart.Books.Count == 0,
            "A package-only cart must quote monthly charges without requiring a book.");

        var order = await service.CreateUnifiedOrderAsync(
            "learner-1",
            new UnifiedCheckoutOrderRequest(
                "package-only-order-001",
                AcceptedTerms: true,
                TermsVersion: CommercialCatalogue.Version),
            CancellationToken.None);
        Assert(order.FirstPaymentAmountCents == 24_900 &&
               order.Status == "PAYMENT_NOT_ACTIVATED" &&
               await db.LibraryRentalOrderItems.CountAsync() == 0 &&
               await db.CommercialEntitlements.CountAsync(item =>
                   item.ProductId == "plus" && item.Status == "PENDING_PAYMENT") == 1 &&
               await db.LibraryBookEntitlements.CountAsync() == 0,
            "A package-only order must persist a separate pending entitlement and grant no access.");
    }

    private static async Task RejectsEnrolmentsFromAnotherSchoolAsync()
    {
        var now = new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
        await using var db = CreateDatabase();
        var timeProvider = new FixedTimeProvider(now);
        SeedAcademicContext(db, "learner-1", now);
        await db.SaveChangesAsync();
        var enrollment = await db.LearnerSubjectEnrollments.SingleAsync();
        enrollment.InstitutionId = Guid.NewGuid();
        await db.SaveChangesAsync();
        var service = CreateService(db, timeProvider);

        await ExpectWorkflowErrorAsync(
            () => service.GetCatalogueAsync("learner-1", now.UtcDateTime.Year, CancellationToken.None),
            StatusCodes.Status409Conflict);
    }

    private static LibraryRentalService CreateService(LampDbContext db, TimeProvider timeProvider) =>
        new(
            db,
            new CurriculumCatalogueService(db, timeProvider),
            timeProvider,
            new PlatformNervousSystemBroker(db, NullLogger<PlatformNervousSystemBroker>.Instance));

    private static void SeedAcademicContext(LampDbContext db, string learnerId, DateTimeOffset now)
    {
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        const string subjectId = "caps-math-10";
        var institutionId = Guid.NewGuid();
        db.Set<CurriculumJurisdictionEntity>().Add(
            CurriculumRegistrySeed.Jurisdictions.Single(item => item.CountryCode == "ZA"));
        db.CurriculumSubjectRecords.Add(new CurriculumSubjectRecordEntity
        {
            SubjectId = subjectId,
            CanonicalSubjectId = "mathematics",
            FrameworkId = "caps-sa",
            StageId = "caps-grade-10",
            Country = "South Africa",
            EducationSystem = "South African National Curriculum Statement (NCS)",
            Curriculum = "CAPS",
            CurriculumVersion = "CAPS-2026",
            PolicyVersion = "CAPS-2026",
            Grade = 10,
            Phase = "FET",
            SubjectName = "Mathematics",
            IsSelectable = true,
            SourceAuthority = "Department of Basic Education",
            SourceDocument = "CAPS Mathematics",
            SourceUrl = "https://www.education.gov.za/",
            VerificationStatus = "APPROVED_FOR_USE",
            EffectiveFrom = today.AddYears(-1),
            ApprovedForSelection = true
        });
        db.LearnerAcademicProfiles.Add(new LearnerAcademicProfileEntity
        {
            LearnerId = learnerId,
            CountryCode = "ZA",
            InstitutionId = institutionId,
            InstitutionVerificationStatus = "VERIFIED",
            FrameworkId = "caps-sa",
            StageId = "caps-grade-10",
            AcademicYear = now.UtcDateTime.Year,
            PreferredCommunicationLanguage = "English",
            Status = "OFFICIALLY_ENROLLED",
            EffectiveFrom = today.AddMonths(-1)
        });
        db.LearnerSubjectEnrollments.Add(new LearnerSubjectEnrollmentEntity
        {
            LearnerId = learnerId,
            SubjectId = subjectId,
            InstitutionId = institutionId,
            AcademicYear = now.UtcDateTime.Year,
            Status = "ACTIVE",
            EffectiveFrom = today.AddMonths(-1)
        });
    }

    private static void SeedBook(
        LampDbContext db,
        string bookId,
        string subjectId,
        long priceCents,
        DateTimeOffset now)
    {
        db.LibraryBookEditions.Add(new LibraryBookEditionEntity
        {
            BookId = bookId,
            SubjectId = subjectId,
            EditionIdentifier = $"{bookId}-2026",
            Title = bookId,
            Author = "Author",
            Publisher = "Publisher",
            Isbn = bookId switch
            {
                "math-edition" => "9780000000001",
                "science-edition" => "9780000000002",
                _ => "9780000000003"
            },
            Language = "English",
            AcademicYearFrom = now.UtcDateTime.Year,
            AcademicYearTo = now.UtcDateTime.Year + 1,
            Description = "Verified edition for workflow testing.",
            CoverImageUrl = string.Empty,
            PageCount = 100,
            PublisherLicenseReference = $"license-{bookId}",
            PublisherLicenseExpiresAtUtc = now.AddYears(1),
            SourceDocument = "Publisher licence record",
            SourceUrl = "https://publisher.example/",
            ContentStorageReference = $"private/{bookId}",
            Status = "APPROVED_FOR_USE",
            SubmittedByUserId = "catalogue-admin",
            SubmittedAtUtc = now.AddDays(-2),
            RightsReviewedByUserId = "rights-reviewer",
            RightsReviewedAtUtc = now.AddDays(-1)
        });
        db.LibraryRentalPrices.Add(new LibraryRentalPriceEntity
        {
            BookId = bookId,
            RentalPriceCents = priceCents,
            Currency = "ZAR",
            RentalDurationMonths = 6,
            InstallmentCount = 11,
            PaymentPlanEligible = true,
            CancellationTerms = "Cancellation terms.",
            RefundTerms = "Refund terms.",
            EffectiveFromUtc = now.AddDays(-1),
            EffectiveToUtc = now.AddYears(1),
            Status = "APPROVED_FOR_USE",
            SubmittedByUserId = "price-admin",
            SubmittedAtUtc = now.AddDays(-2),
            ApprovedByUserId = "price-reviewer",
            ApprovedAtUtc = now.AddDays(-1)
        });
    }

    private static async Task ExpectWorkflowErrorAsync(Func<Task> action, int statusCode)
    {
        try
        {
            await action();
        }
        catch (LibraryRentalWorkflowException exception) when (exception.StatusCode == statusCode)
        {
            return;
        }
        throw new InvalidOperationException($"Expected library workflow error status {statusCode}.");
    }

    private static LampDbContext CreateDatabase() =>
        new(new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"library-rental-{Guid.NewGuid():N}")
            .Options);

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
