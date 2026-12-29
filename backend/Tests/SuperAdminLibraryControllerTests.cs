using LampOfWisdom.Backend.Controllers;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Tests;

public static class SuperAdminLibraryControllerTests
{
    public static async Task RunAllTestsAsync()
    {
        var now = DateTimeOffset.Parse("2026-12-29T12:00:00Z");
        var dbOptions = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"super-admin-library-{Guid.NewGuid():N}")
            .Options;
        await using var db = new LampDbContext(dbOptions);
        await db.Database.EnsureCreatedAsync();

        var activeBook = Edition("active-edition", "Approved Mathematics", "APPROVED_FOR_USE", now.AddYears(1));
        var pendingBook = Edition("pending-edition", "Pending English", "PENDING_REVIEW", now.AddYears(1));
        var expiredBook = Edition("expired-edition", "Expired Science", "APPROVED_FOR_USE", now.AddDays(-1));
        db.LibraryBookEditions.AddRange(activeBook, pendingBook, expiredBook);

        var activePrice = Price(activeBook.BookId, "APPROVED_FOR_USE", now.AddDays(-1), now.AddDays(30));
        db.LibraryRentalPrices.AddRange(
            activePrice,
            Price(pendingBook.BookId, "PENDING_REVIEW", now.AddDays(1), now.AddDays(30)),
            Price(expiredBook.BookId, "APPROVED_FOR_USE", now.AddDays(-30), now.AddDays(30)));
        db.LibraryPremiumProducts.Add(new LibraryPremiumProductEntity
        {
            PremiumProductId = "pending-offer",
            DisplayName = "Pending Offer",
            PriceCents = 1_000,
            Currency = "ZAR",
            BillingFrequency = "ONCE_OFF",
            BenefitsJson = "[\"Benefit\"]",
            Terms = "Terms",
            EffectiveFromUtc = now.AddDays(1),
            EffectiveToUtc = now.AddDays(30),
            Status = "PENDING_REVIEW",
            SubmittedByUserId = "admin",
            SubmittedAtUtc = now
        });

        var learner = new LampUser
        {
            Id = "library-learner",
            UserName = "library-learner@example.test",
            AccountStatus = IdentityStatusCodes.Active
        };
        var activeOrder = Order(learner.Id, "active-order", now);
        var expiredOrder = Order(learner.Id, "expired-order", now);
        var activeItem = OrderItem(activeOrder.OrderId, activeBook, activePrice.PriceId);
        var expiredPriceId = db.LibraryRentalPrices.Local.Single(item => item.BookId == expiredBook.BookId).PriceId;
        var expiredItem = OrderItem(expiredOrder.OrderId, expiredBook, expiredPriceId);
        db.Users.Add(learner);
        db.LibraryRentalOrders.AddRange(activeOrder, expiredOrder);
        db.LibraryRentalOrderItems.AddRange(activeItem, expiredItem);
        db.LibraryBookEntitlements.AddRange(
            new LibraryBookEntitlementEntity
            {
                LearnerId = learner.Id,
                BookId = activeBook.BookId,
                OrderItemId = activeItem.OrderItemId,
                Status = "ACTIVE",
                StartsAtUtc = now.AddDays(-1),
                ExpiresAtUtc = now.AddDays(10)
            },
            new LibraryBookEntitlementEntity
            {
                LearnerId = learner.Id,
                BookId = expiredBook.BookId,
                OrderItemId = expiredItem.OrderItemId,
                Status = "EXPIRED",
                StartsAtUtc = now.AddMonths(-2),
                ExpiresAtUtc = now.AddMonths(-1)
            });
        await db.SaveChangesAsync();

        var controller = new SuperAdminLibraryController(
            db,
            new FixedTimeProvider(now),
            Microsoft.Extensions.Options.Options.Create(new CommercialActivationSwitchesOptions()));

        var overviewAction = await controller.GetOverview(CancellationToken.None);
        var overview = (SuperAdminLibraryOverviewDto)((OkObjectResult)overviewAction).Value!;
        Assert(overview.TotalEditions == 3 &&
               overview.ApprovedEditions == 2 &&
               overview.PendingBookReviews == 1 &&
               overview.ExpiredPublisherLicences == 1 &&
               overview.PendingPriceReviews == 1 &&
               overview.CurrentApprovedPrices == 1 &&
               overview.PendingPremiumReviews == 1 &&
               overview.ActiveRentalEntitlements == 1 &&
               overview.ExpiredRentalEntitlements == 1 &&
               overview.UnactivatedOrders == 2 &&
               !overview.PaymentExecutionEnabled,
            $"Library overview must reflect persisted data. Got editions={overview.TotalEditions}, approved={overview.ApprovedEditions}, book reviews={overview.PendingBookReviews}, expired licences={overview.ExpiredPublisherLicences}, price reviews={overview.PendingPriceReviews}, current prices={overview.CurrentApprovedPrices}, premium reviews={overview.PendingPremiumReviews}, active rentals={overview.ActiveRentalEntitlements}, expired rentals={overview.ExpiredRentalEntitlements}, unactivated orders={overview.UnactivatedOrders}.");
        Assert(overview.ProtectedReaderStatus == "UNAVAILABLE" &&
               overview.PublisherOnboardingStatus == "NOT_IMPLEMENTED" &&
               overview.PublisherSettlementsStatus == "NOT_IMPLEMENTED",
            "Unavailable library capabilities must be reported explicitly.");

        var catalogueAction = await controller.GetCatalogue(
            "APPROVED_FOR_USE",
            "mathematics",
            100,
            CancellationToken.None);
        var catalogue = (SuperAdminLibraryCatalogueDto)((OkObjectResult)catalogueAction).Value!;
        Assert(catalogue.ReturnedCount == 1 &&
               catalogue.Editions.Single().BookId == activeBook.BookId &&
               catalogue.Editions.Single().CurrentRentalPriceCents == activePrice.RentalPriceCents,
            "Catalogue filtering must return database editions and current approved prices.");

        var invalidFilter = await controller.GetCatalogue("PUBLISHED", null, 100, CancellationToken.None);
        Assert(invalidFilter is BadRequestObjectResult,
            "Unknown catalogue status filters must be rejected rather than silently returning an empty list.");

        Console.WriteLine("All Super Admin library tests passed.");
    }

    private static LibraryBookEditionEntity Edition(
        string bookId,
        string title,
        string status,
        DateTimeOffset licenceExpiresAtUtc) =>
        new()
        {
            BookId = bookId,
            SubjectId = "caps-subject",
            EditionIdentifier = $"{bookId}-2026",
            Title = title,
            Author = "Test Author",
            Publisher = "Test Publisher",
            Isbn = $"97800000000{bookId.Length:00}",
            Language = "English",
            AcademicYearFrom = 2026,
            AcademicYearTo = 2027,
            Description = "Test edition",
            PublisherLicenseReference = $"license-{bookId}",
            PublisherLicenseExpiresAtUtc = licenceExpiresAtUtc,
            SourceDocument = "Publisher record",
            SourceUrl = "https://publisher.example.test/licence",
            ContentStorageReference = $"private/{bookId}",
            Status = status,
            SubmittedByUserId = "catalogue-submitter",
            SubmittedAtUtc = DateTimeOffset.Parse("2026-12-28T12:00:00Z")
        };

    private static LibraryRentalPriceEntity Price(
        string bookId,
        string status,
        DateTimeOffset startsAtUtc,
        DateTimeOffset endsAtUtc) =>
        new()
        {
            BookId = bookId,
            RentalPriceCents = 15_000,
            TaxIncludedCents = 0,
            Currency = "ZAR",
            RentalDurationMonths = 6,
            InstallmentCount = 11,
            PaymentPlanEligible = true,
            CancellationTerms = "Cancellation terms.",
            RefundTerms = "Refund terms.",
            EffectiveFromUtc = startsAtUtc,
            EffectiveToUtc = endsAtUtc,
            Status = status,
            SubmittedByUserId = "price-submitter",
            SubmittedAtUtc = startsAtUtc
        };

    private static LibraryRentalOrderEntity Order(string learnerId, string idempotencyKey, DateTimeOffset now) =>
        new()
        {
            LearnerId = learnerId,
            IdempotencyKey = idempotencyKey,
            RequestFingerprint = new string('a', 64),
            Status = "PAYMENT_NOT_ACTIVATED",
            Currency = "ZAR",
            AcceptedTermsVersion = "test",
            AcceptedTermsAtUtc = now,
            CreatedAtUtc = now
        };

    private static LibraryRentalOrderItemEntity OrderItem(
        Guid orderId,
        LibraryBookEditionEntity edition,
        Guid priceId) =>
        new()
        {
            OrderId = orderId,
            BookId = edition.BookId,
            PriceId = priceId,
            TitleSnapshot = edition.Title,
            EditionSnapshot = edition.EditionIdentifier,
            PublisherSnapshot = edition.Publisher,
            LicenseReferenceSnapshot = edition.PublisherLicenseReference,
            LicenseExpiresAtUtcSnapshot = edition.PublisherLicenseExpiresAtUtc,
            RentalPriceCents = 15_000,
            TaxIncludedCents = 0,
            Currency = "ZAR",
            RentalDurationMonths = 6,
            InstallmentCount = 11,
            CancellationTermsSnapshot = "Cancellation terms.",
            RefundTermsSnapshot = "Refund terms."
        };

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
