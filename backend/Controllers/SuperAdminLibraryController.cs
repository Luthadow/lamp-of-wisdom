using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Authorize(Policy = "PlatformOwner")]
[Route("api/v1/admin/library")]
public sealed class SuperAdminLibraryController(
    LampDbContext db,
    TimeProvider timeProvider,
    IOptions<CommercialActivationSwitchesOptions> commercialSwitches) : ControllerBase
{
    private static readonly string[] CatalogueStatuses =
    [
        "PENDING_REVIEW",
        "APPROVED_FOR_USE",
        "REJECTED",
        "SUSPENDED",
        "WITHDRAWN",
        "LICENCE_EXPIRED"
    ];

    [HttpGet("overview")]
    [ProducesResponseType(typeof(SuperAdminLibraryOverviewDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOverview(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var editionStatuses = await db.LibraryBookEditions
            .AsNoTracking()
            .GroupBy(item => item.Status)
            .Select(group => new { Status = group.Key, Count = group.LongCount() })
            .ToDictionaryAsync(item => item.Status, item => item.Count, cancellationToken);
        var priceStatuses = await db.LibraryRentalPrices
            .AsNoTracking()
            .GroupBy(item => item.Status)
            .Select(group => new { Status = group.Key, Count = group.LongCount() })
            .ToDictionaryAsync(item => item.Status, item => item.Count, cancellationToken);
        var premiumStatuses = await db.LibraryPremiumProducts
            .AsNoTracking()
            .GroupBy(item => item.Status)
            .Select(group => new { Status = group.Key, Count = group.LongCount() })
            .ToDictionaryAsync(item => item.Status, item => item.Count, cancellationToken);
        var activeRentals = await db.LibraryBookEntitlements
            .AsNoTracking()
            .Join(
                db.LibraryBookEditions.AsNoTracking(),
                entitlement => entitlement.BookId,
                edition => edition.BookId,
                (entitlement, edition) => new { entitlement, edition })
            .LongCountAsync(item =>
                item.entitlement.Status == "ACTIVE" &&
                item.entitlement.StartsAtUtc <= now &&
                item.entitlement.ExpiresAtUtc > now &&
                item.edition.Status == "APPROVED_FOR_USE" &&
                item.edition.PublisherLicenseExpiresAtUtc > now,
                cancellationToken);
        var currentApprovedPrices = await db.LibraryRentalPrices
            .AsNoTracking()
            .Join(
                db.LibraryBookEditions.AsNoTracking(),
                price => price.BookId,
                edition => edition.BookId,
                (price, edition) => new { price, edition })
            .LongCountAsync(item =>
                item.price.Status == "APPROVED_FOR_USE" &&
                item.price.EffectiveFromUtc <= now &&
                item.price.EffectiveToUtc >= now &&
                item.edition.Status == "APPROVED_FOR_USE" &&
                item.edition.PublisherLicenseExpiresAtUtc > now,
                cancellationToken);
        var expiredRentals = await db.LibraryBookEntitlements
            .AsNoTracking()
            .LongCountAsync(
                item => item.Status == "EXPIRED" || item.ExpiresAtUtc <= now,
                cancellationToken);
        var unactivatedOrders = await db.LibraryRentalOrders
            .AsNoTracking()
            .LongCountAsync(item => item.Status == "PAYMENT_NOT_ACTIVATED", cancellationToken);
        var switches = commercialSwitches.Value;

        return Ok(new SuperAdminLibraryOverviewDto(
            now,
            editionStatuses.Values.Sum(),
            Count(editionStatuses, "APPROVED_FOR_USE"),
            Count(editionStatuses, "PENDING_REVIEW"),
            Count(editionStatuses, "REJECTED"),
            await db.LibraryBookEditions.LongCountAsync(
                item => item.Status == "APPROVED_FOR_USE" && item.PublisherLicenseExpiresAtUtc <= now,
                cancellationToken),
            Count(priceStatuses, "PENDING_REVIEW"),
                currentApprovedPrices,
            Count(premiumStatuses, "PENDING_REVIEW"),
            activeRentals,
            expiredRentals,
            unactivatedOrders,
            PaymentExecutionEnabled: false,
            ProtectedReaderStatus: "UNAVAILABLE",
            PublisherOnboardingStatus: "NOT_IMPLEMENTED",
            PublisherSettlementsStatus: "NOT_IMPLEMENTED",
            CommercialSwitches: new SuperAdminLibrarySwitchesDto(
                switches.SubscriptionPaymentActivation,
                switches.RecurringBillingActivation,
                switches.AddOnPurchaseActivation,
                switches.TutorPayoutActivation,
                switches.BankTransferActivation)));
    }

    [HttpGet("catalogue")]
    [ProducesResponseType(typeof(SuperAdminLibraryCatalogueDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCatalogue(
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] int limit = 100,
        CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > 100)
        {
            return BadRequest(new { message = "Limit must be between 1 and 100." });
        }
        if (search is not null && search.Trim().Length > 120)
        {
            return BadRequest(new { message = "Search must not exceed 120 characters." });
        }

        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? null : status.Trim().ToUpperInvariant();
        if (normalizedStatus is not null && !CatalogueStatuses.Contains(normalizedStatus, StringComparer.Ordinal))
        {
            return BadRequest(new { message = "The requested catalogue status is not supported." });
        }

        var now = timeProvider.GetUtcNow();
        var query = db.LibraryBookEditions.AsNoTracking().AsQueryable();
        if (normalizedStatus is not null)
        {
            query = query.Where(item => item.Status == normalizedStatus);
        }
        var normalizedSearch = search?.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            query = query.Where(item =>
                item.Title.ToLower().Contains(normalizedSearch) ||
                item.Publisher.ToLower().Contains(normalizedSearch) ||
                item.Isbn.ToLower().Contains(normalizedSearch) ||
                item.BookId.ToLower().Contains(normalizedSearch));
        }

        var editions = await query
            .OrderBy(item => item.Title)
            .ThenBy(item => item.EditionIdentifier)
            .Take(limit)
            .Select(item => new
            {
                item.BookId,
                item.Title,
                item.EditionIdentifier,
                item.Author,
                item.Publisher,
                item.Isbn,
                item.SubjectId,
                item.Language,
                item.AcademicYearFrom,
                item.AcademicYearTo,
                item.PublisherLicenseExpiresAtUtc,
                item.Status,
                item.SubmittedAtUtc
            })
            .ToListAsync(cancellationToken);

        var bookIds = editions
            .Where(item =>
                item.Status == "APPROVED_FOR_USE" &&
                item.PublisherLicenseExpiresAtUtc > now)
            .Select(item => item.BookId)
            .ToArray();
        var currentPrices = await db.LibraryRentalPrices
            .AsNoTracking()
            .Where(item =>
                bookIds.Contains(item.BookId) &&
                item.Status == "APPROVED_FOR_USE" &&
                item.EffectiveFromUtc <= now &&
                item.EffectiveToUtc >= now)
            .OrderByDescending(item => item.EffectiveFromUtc)
            .Select(item => new
            {
                item.BookId,
                item.RentalPriceCents,
                item.Currency,
                item.EffectiveFromUtc
            })
            .ToListAsync(cancellationToken);
        var priceByBook = currentPrices
            .GroupBy(item => item.BookId, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);

        var books = editions.Select(item =>
        {
            priceByBook.TryGetValue(item.BookId, out var price);
            return new SuperAdminLibraryEditionDto(
                item.BookId,
                item.Title,
                item.EditionIdentifier,
                item.Author,
                item.Publisher,
                item.Isbn,
                item.SubjectId,
                item.Language,
                item.AcademicYearFrom,
                item.AcademicYearTo,
                item.PublisherLicenseExpiresAtUtc,
                item.Status,
                item.SubmittedAtUtc,
                price?.RentalPriceCents,
                price?.Currency);
        }).ToArray();

        return Ok(new SuperAdminLibraryCatalogueDto(now, books.Length, limit, books));
    }

    private static long Count(IReadOnlyDictionary<string, long> counts, string status) =>
        counts.TryGetValue(status, out var count) ? count : 0;
}

public sealed record SuperAdminLibraryOverviewDto(
    DateTimeOffset AsOfUtc,
    long TotalEditions,
    long ApprovedEditions,
    long PendingBookReviews,
    long RejectedEditions,
    long ExpiredPublisherLicences,
    long PendingPriceReviews,
    long CurrentApprovedPrices,
    long PendingPremiumReviews,
    long ActiveRentalEntitlements,
    long ExpiredRentalEntitlements,
    long UnactivatedOrders,
    bool PaymentExecutionEnabled,
    string ProtectedReaderStatus,
    string PublisherOnboardingStatus,
    string PublisherSettlementsStatus,
    SuperAdminLibrarySwitchesDto CommercialSwitches);

public sealed record SuperAdminLibrarySwitchesDto(
    bool SubscriptionPaymentActivation,
    bool RecurringBillingActivation,
    bool AddOnPurchaseActivation,
    bool TutorPayoutActivation,
    bool BankTransferActivation);

public sealed record SuperAdminLibraryCatalogueDto(
    DateTimeOffset AsOfUtc,
    int ReturnedCount,
    int Limit,
    IReadOnlyList<SuperAdminLibraryEditionDto> Editions);

public sealed record SuperAdminLibraryEditionDto(
    string BookId,
    string Title,
    string EditionIdentifier,
    string Author,
    string Publisher,
    string Isbn,
    string SubjectId,
    string Language,
    int AcademicYearFrom,
    int AcademicYearTo,
    DateTimeOffset PublisherLicenseExpiresAtUtc,
    string Status,
    DateTimeOffset SubmittedAtUtc,
    long? CurrentRentalPriceCents,
    string? CurrentRentalPriceCurrency);
