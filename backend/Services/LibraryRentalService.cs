using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace LampOfWisdom.Backend.Services;

public sealed class LibraryRentalWorkflowException(int statusCode, string code, string message)
    : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Code { get; } = code;
}

public interface ILibraryRentalService
{
    CommercialCatalogueDto GetCommercialCatalogue();
    Task<UnifiedCommercialCartDto> GetUnifiedCartAsync(
        string learnerId,
        CancellationToken cancellationToken);
    Task<UnifiedCommercialCartDto> SelectCommercialPackageAsync(
        string learnerId,
        string? packageId,
        CancellationToken cancellationToken);
    Task<UnifiedCommercialCartDto> SetCommercialAddOnAsync(
        string learnerId,
        SetCommercialAddOnRequest request,
        CancellationToken cancellationToken);
    Task<UnifiedCommercialCartDto> RemoveCommercialAddOnAsync(
        string learnerId,
        string productId,
        string? subjectId,
        CancellationToken cancellationToken);
    Task<UnifiedCheckoutOrderDto> CreateUnifiedOrderAsync(
        string learnerId,
        UnifiedCheckoutOrderRequest request,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<LibraryRentalBookDto>> GetCatalogueAsync(
        string learnerId,
        int academicYear,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<LibraryRentalPremiumOfferDto>> GetPremiumOffersAsync(
        string learnerId,
        CancellationToken cancellationToken);
    Task<LibraryRentalCartDto> GetCartAsync(
        string learnerId,
        string? premiumProductId,
        CancellationToken cancellationToken);
    Task<LibraryRentalCartDto> AddToCartAsync(
        string learnerId,
        string bookId,
        CancellationToken cancellationToken);
    Task<LibraryRentalCartDto> RemoveFromCartAsync(
        string learnerId,
        string bookId,
        CancellationToken cancellationToken);
    Task<LibraryRentalOrderDto> CreateOrderAsync(
        string learnerId,
        CreateLibraryRentalOrderRequest request,
        CancellationToken cancellationToken);
    Task<LibraryRentalOrderDto> GetOrderAsync(
        string learnerId,
        Guid orderId,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<LibraryRentalEntitlementDto>> GetMyRentalsAsync(
        string learnerId,
        CancellationToken cancellationToken);
    Task EnsureReaderAccessAsync(
        string learnerId,
        string bookId,
        CancellationToken cancellationToken);
    Task<string> SubmitBookAsync(
        string submitterId,
        SubmitLibraryBookRequest request,
        CancellationToken cancellationToken);
    Task ReviewBookAsync(
        string reviewerId,
        string bookId,
        ReviewLibraryCatalogueRequest request,
        CancellationToken cancellationToken);
    Task<Guid> SubmitPriceAsync(
        string submitterId,
        string bookId,
        SubmitLibraryRentalPriceRequest request,
        CancellationToken cancellationToken);
    Task ReviewPriceAsync(
        string reviewerId,
        Guid priceId,
        ReviewLibraryCatalogueRequest request,
        CancellationToken cancellationToken);
    Task SubmitPremiumProductAsync(
        string submitterId,
        SubmitLibraryPremiumProductRequest request,
        CancellationToken cancellationToken);
    Task ReviewPremiumProductAsync(
        string reviewerId,
        string productId,
        ReviewLibraryCatalogueRequest request,
        CancellationToken cancellationToken);
}

public sealed class LibraryRentalService(
    LampDbContext db,
    ICurriculumCatalogueService curriculumCatalogue,
    TimeProvider timeProvider,
    IPlatformNervousSystemBroker platformEvents) : ILibraryRentalService
{
    public const string CurrentTermsVersion = "library-rental-v1";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };
    private const string UniqueCartLearnerIndex = "IX_library_rental_carts_LearnerId";
    private const string UniqueCartAddOnIndex = "IX_library_rental_cart_addons_CartId_ProductId_SubjectId";
    private const string UniqueOrderIdempotencyIndex = "IX_library_rental_orders_LearnerId_IdempotencyKey";

    public CommercialCatalogueDto GetCommercialCatalogue() =>
        new(
            CommercialCatalogue.Version,
            SalesEnabled: false,
            TaxPolicyConfigured: false,
            CommercialCatalogue.GetPackages(),
            CommercialCatalogue.GetAddOns());

    public async Task<UnifiedCommercialCartDto> GetUnifiedCartAsync(
        string learnerId,
        CancellationToken cancellationToken)
    {
        var academic = await GetAcademicContextAsync(
            learnerId,
            timeProvider.GetUtcNow().UtcDateTime.Year,
            cancellationToken);
        var cart = await db.LibraryRentalCarts
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.LearnerId == learnerId, cancellationToken);
        if (cart is null)
        {
            return new UnifiedCommercialCartDto(Guid.Empty, timeProvider.GetUtcNow(), null, [], [], null);
        }

        var bookCart = await GetCartAsync(learnerId, null, cancellationToken);
        var addOnEntities = await db.LibraryRentalCartAddOns
            .AsNoTracking()
            .Where(item => item.CartId == cart.CartId)
            .OrderBy(item => item.ProductId)
            .ThenBy(item => item.SubjectId)
            .ToListAsync(cancellationToken);
        var selections = addOnEntities
            .Select(item => new CommercialAddOnSelection(
                item.ProductId,
                string.IsNullOrEmpty(item.SubjectId) ? null : item.SubjectId,
                item.Quantity))
            .ToList();
        if (selections.Any(selection =>
                selection.SubjectId is not null &&
                !academic.Subjects.Any(subject => subject.SubjectId == selection.SubjectId)))
        {
            throw new LibraryRentalWorkflowException(
                StatusCodes.Status409Conflict,
                "COMMERCIAL_ADDON_SUBJECT_NO_LONGER_CONFIRMED",
                "A subject-specific add-on is no longer associated with a confirmed subject enrolment.");
        }
        var addOnLines = addOnEntities
            .Select(item =>
            {
                var product = CommercialCatalogue.FindAddOn(item.ProductId)
                    ?? throw new LibraryRentalWorkflowException(
                        StatusCodes.Status409Conflict,
                        "COMMERCIAL_CATALOGUE_CHANGED",
                        "A selected add-on is no longer in the approved catalogue.");
                return new CommercialAddOnCartLineDto(
                    product.ProductId,
                    string.IsNullOrEmpty(item.SubjectId) ? null : item.SubjectId,
                    item.Quantity,
                    product.DisplayName,
                    product.PriceCents,
                    checked(product.PriceCents * item.Quantity),
                    product.BillingType,
                    checked(product.EntitlementQuantity * item.Quantity),
                    product.DurationMinutes,
                    product.TermsStatus);
            })
            .ToList();

        var hasBooks = bookCart.Items.Count > 0;
        var allBooksAvailable = bookCart.Items.All(item => item.Book is not null);
        var hasPurchases = cart.SelectedPackageId is not null || addOnEntities.Count > 0 || hasBooks;
        UnifiedCheckoutQuote? quote = null;
        if (hasPurchases && allBooksAvailable)
        {
            quote = UnifiedCheckoutCalculator.Calculate(
                cart.SelectedPackageId,
                selections,
                hasBooks ? bookCart.Quote : null,
                DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime),
                "ZAR");
        }

        return new UnifiedCommercialCartDto(
            cart.CartId,
            cart.UpdatedAtUtc,
            cart.SelectedPackageId,
            bookCart.Items,
            addOnLines,
            quote);
    }

    public async Task<UnifiedCommercialCartDto> SelectCommercialPackageAsync(
        string learnerId,
        string? packageId,
        CancellationToken cancellationToken)
    {
        _ = await GetAcademicContextAsync(
            learnerId,
            timeProvider.GetUtcNow().UtcDateTime.Year,
            cancellationToken);
        if (!string.IsNullOrWhiteSpace(packageId) &&
            CommercialCatalogue.FindPackage(packageId) is null)
        {
            throw Invalid("The selected package is not in the approved commercial catalogue.");
        }

        var cart = await GetOrCreateCartAsync(learnerId, cancellationToken);
        cart.SelectedPackageId = string.IsNullOrWhiteSpace(packageId)
            ? null
            : CommercialCatalogue.FindPackage(packageId)!.PackageId;
        cart.UpdatedAtUtc = timeProvider.GetUtcNow();
        await db.SaveChangesAsync(cancellationToken);
        return await GetUnifiedCartAsync(learnerId, cancellationToken);
    }

    public async Task<UnifiedCheckoutOrderDto> CreateUnifiedOrderAsync(
        string learnerId,
        UnifiedCheckoutOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (request is null ||
            !request.AcceptedTerms ||
            !string.Equals(request.TermsVersion, CommercialCatalogue.Version, StringComparison.Ordinal))
        {
            throw Invalid("Explicit acceptance of the current commercial checkout terms is required.");
        }

        var order = await CreateOrderAsync(
            learnerId,
            new CreateLibraryRentalOrderRequest
            {
                IdempotencyKey = request.IdempotencyKey,
                AcceptedRentalTerms = true,
                TermsVersion = CurrentTermsVersion,
                AcceptedCommercialTerms = true,
                CommercialTermsVersion = CommercialCatalogue.Version
            },
            cancellationToken);
        var entity = await db.LibraryRentalOrders
            .AsNoTracking()
            .SingleAsync(item => item.OrderId == order.OrderId, cancellationToken);
        var quote = JsonSerializer.Deserialize<UnifiedCheckoutQuote>(
            entity.UnifiedQuoteSnapshotJson,
            JsonOptions);
        if (quote is null)
        {
            throw new LibraryRentalWorkflowException(
                StatusCodes.Status500InternalServerError,
                "COMMERCIAL_ORDER_SNAPSHOT_INVALID",
                "The stored unified checkout snapshot could not be read.");
        }

        return new UnifiedCheckoutOrderDto(
            entity.OrderId,
            entity.Status,
            entity.Currency,
            entity.FirstPaymentAmountCents,
            entity.SubsequentMonthlyAmountCents,
            entity.TotalContractualAmountCents,
            entity.ProjectedScheduleTotalCents,
            entity.AcceptedTermsVersion,
            quote,
            entity.CreatedAtUtc,
            "PAYMENT_NOT_ACTIVATED",
            PaymentActivationEnabled: false);
    }

    public async Task<UnifiedCommercialCartDto> SetCommercialAddOnAsync(
        string learnerId,
        SetCommercialAddOnRequest request,
        CancellationToken cancellationToken)
    {
        if (request is null)
        {
            throw Invalid("A commercial add-on selection is required.");
        }
        var product = CommercialCatalogue.FindAddOn(request.ProductId)
            ?? throw Invalid("The selected add-on is not in the approved commercial catalogue.");
        if (request.Quantity is < 0 or > 100 ||
            (product.RequiresSubject && string.IsNullOrWhiteSpace(request.SubjectId)))
        {
            throw Invalid("The add-on quantity or required subject is invalid.");
        }

        var academic = await GetAcademicContextAsync(
            learnerId,
            timeProvider.GetUtcNow().UtcDateTime.Year,
            cancellationToken);
        var subjectId = request.SubjectId?.Trim() ?? string.Empty;
        if (subjectId.Length > 180 ||
            (subjectId.Length > 0 && !academic.Subjects.Any(subject => subject.SubjectId == subjectId)))
        {
            throw new LibraryRentalWorkflowException(
                StatusCodes.Status403Forbidden,
                "CONFIRMED_SUBJECT_REQUIRED",
                "A subject-specific add-on requires an officially confirmed subject enrolment.");
        }

        var cart = await GetOrCreateCartAsync(learnerId, cancellationToken);
        var line = await db.LibraryRentalCartAddOns.SingleOrDefaultAsync(
            item => item.CartId == cart.CartId &&
                    item.ProductId == product.ProductId &&
                    item.SubjectId == subjectId,
            cancellationToken);
        if (request.Quantity == 0)
        {
            if (line is not null)
            {
                db.LibraryRentalCartAddOns.Remove(line);
            }
        }
        else if (line is null)
        {
            db.LibraryRentalCartAddOns.Add(new LibraryRentalCartAddOnEntity
            {
                CartId = cart.CartId,
                ProductId = product.ProductId,
                SubjectId = subjectId,
                Quantity = request.Quantity,
                UpdatedAtUtc = timeProvider.GetUtcNow()
            });
        }
        else
        {
            line.Quantity = request.Quantity;
            line.UpdatedAtUtc = timeProvider.GetUtcNow();
        }
        cart.UpdatedAtUtc = timeProvider.GetUtcNow();
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception, UniqueCartAddOnIndex))
        {
            throw Conflict("This add-on selection was changed concurrently. Reload the cart and try again.");
        }

        return await GetUnifiedCartAsync(learnerId, cancellationToken);
    }

    public async Task<UnifiedCommercialCartDto> RemoveCommercialAddOnAsync(
        string learnerId,
        string productId,
        string? subjectId,
        CancellationToken cancellationToken)
    {
        _ = await GetAcademicContextAsync(
            learnerId,
            timeProvider.GetUtcNow().UtcDateTime.Year,
            cancellationToken);
        var cart = await db.LibraryRentalCarts
            .SingleOrDefaultAsync(item => item.LearnerId == learnerId, cancellationToken);
        if (cart is not null)
        {
            var normalizedSubjectId = subjectId?.Trim() ?? string.Empty;
            var line = await db.LibraryRentalCartAddOns.SingleOrDefaultAsync(
                item => item.CartId == cart.CartId &&
                        item.ProductId == productId &&
                        item.SubjectId == normalizedSubjectId,
                cancellationToken);
            if (line is not null)
            {
                db.LibraryRentalCartAddOns.Remove(line);
                cart.UpdatedAtUtc = timeProvider.GetUtcNow();
                await db.SaveChangesAsync(cancellationToken);
            }
        }
        return await GetUnifiedCartAsync(learnerId, cancellationToken);
    }

    public async Task<IReadOnlyList<LibraryRentalBookDto>> GetCatalogueAsync(
        string learnerId,
        int academicYear,
        CancellationToken cancellationToken)
    {
        var academic = await GetAcademicContextAsync(learnerId, academicYear, cancellationToken);
        var books = await db.LibraryBookEditions
            .AsNoTracking()
            .Where(item =>
                item.Status == "APPROVED_FOR_USE" &&
                item.AcademicYearFrom <= academicYear &&
                item.AcademicYearTo >= academicYear &&
                item.PublisherLicenseExpiresAtUtc > timeProvider.GetUtcNow() &&
                academic.Subjects.Select(subject => subject.SubjectId).Contains(item.SubjectId) &&
                item.Language.ToLower() == academic.Profile.PreferredCommunicationLanguage.ToLower())
            .OrderBy(item => item.Title)
            .ToListAsync(cancellationToken);

        var result = new List<LibraryRentalBookDto>();
        foreach (var book in books)
        {
            var prices = await GetCurrentApprovedPricesAsync(book.BookId, cancellationToken);
            if (prices.Count == 1 && prices[0].PaymentPlanEligible)
            {
                result.Add(ToBookDto(book, prices[0], academic.Subjects.Single(subject => subject.SubjectId == book.SubjectId)));
            }
        }
        return result;
    }

    public async Task<IReadOnlyList<LibraryRentalPremiumOfferDto>> GetPremiumOffersAsync(
        string learnerId,
        CancellationToken cancellationToken)
    {
        _ = await GetAcademicContextAsync(
            learnerId,
            timeProvider.GetUtcNow().UtcDateTime.Year,
            cancellationToken);
        var now = timeProvider.GetUtcNow();
        var products = await db.LibraryPremiumProducts
            .AsNoTracking()
            .Where(item =>
                item.Status == "APPROVED_FOR_USE" &&
                item.EffectiveFromUtc <= now &&
                item.EffectiveToUtc >= now)
            .OrderBy(item => item.DisplayName)
            .ToListAsync(cancellationToken);

        var activeProductIds = await db.LibraryPremiumSubscriptions
            .AsNoTracking()
            .Where(item =>
                item.LearnerId == learnerId &&
                item.Status == "ACTIVE" &&
                item.StartsAtUtc <= now &&
                item.ExpiresAtUtc > now)
            .Select(item => item.PremiumProductId)
            .ToListAsync(cancellationToken);
        return products
            .Where(item => !activeProductIds.Contains(item.PremiumProductId, StringComparer.Ordinal))
            .Select(item => new LibraryRentalPremiumOfferDto(
                item.PremiumProductId,
                item.DisplayName,
                item.PriceCents,
                item.Currency,
                item.BillingFrequency,
                item.BillingDurationMonths,
                DeserializeBenefits(item.BenefitsJson),
                item.Terms))
            .ToList();
    }

    public async Task<LibraryRentalCartDto> GetCartAsync(
        string learnerId,
        string? premiumProductId,
        CancellationToken cancellationToken)
    {
        var academic = await GetAcademicContextAsync(
            learnerId,
            timeProvider.GetUtcNow().UtcDateTime.Year,
            cancellationToken);
        var cart = await db.LibraryRentalCarts
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.LearnerId == learnerId, cancellationToken);
        if (cart is null)
        {
            return new LibraryRentalCartDto(Guid.Empty, timeProvider.GetUtcNow(), [], null);
        }

        var cartItems = await db.LibraryRentalCartItems
            .AsNoTracking()
            .Where(item => item.CartId == cart.CartId)
            .OrderBy(item => item.AddedAtUtc)
            .ToListAsync(cancellationToken);
        var items = new List<LibraryRentalCartItemDto>(cartItems.Count);
        var snapshots = new List<RentalBookPricingSnapshot>(cartItems.Count);
        foreach (var cartItem in cartItems)
        {
            try
            {
                var offer = await GetEligibleOfferAsync(cartItem.BookId, academic, cancellationToken);
                items.Add(new LibraryRentalCartItemDto(
                    cartItem.BookId,
                    cartItem.AddedAtUtc,
                    offer.BookDto));
                snapshots.Add(offer.Snapshot);
            }
            catch (LibraryRentalWorkflowException exception) when (exception.StatusCode is 403 or 404 or 409)
            {
                items.Add(new LibraryRentalCartItemDto(
                    cartItem.BookId,
                    cartItem.AddedAtUtc,
                    null,
                    exception.Message));
            }
        }

        RentalCheckoutQuote? quote = null;
        if (items.Count > 0 && items.All(item => item.Book is not null))
        {
            var premium = premiumProductId is null
                ? null
                : await GetEligiblePremiumAsync(learnerId, premiumProductId, cancellationToken);
            var hasActivePremium = premium is not null &&
                await HasActivePremiumAsync(learnerId, premium.ProductId, cancellationToken);
            quote = RentalCheckoutCalculator.Calculate(
                snapshots,
                DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime),
                timeProvider.GetUtcNow(),
                premium,
                hasActivePremium);
        }
        return new LibraryRentalCartDto(cart.CartId, cart.UpdatedAtUtc, items, quote);
    }

    public async Task<LibraryRentalCartDto> AddToCartAsync(
        string learnerId,
        string bookId,
        CancellationToken cancellationToken)
    {
        var academic = await GetAcademicContextAsync(
            learnerId,
            timeProvider.GetUtcNow().UtcDateTime.Year,
            cancellationToken);
        _ = await GetEligibleOfferAsync(bookId, academic, cancellationToken);
        var now = timeProvider.GetUtcNow();
        var cart = await db.LibraryRentalCarts.SingleOrDefaultAsync(
            item => item.LearnerId == learnerId,
            cancellationToken);
        if (cart is null)
        {
            cart = new LibraryRentalCartEntity
            {
                LearnerId = learnerId,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };
            db.LibraryRentalCarts.Add(cart);
            try
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (IsUniqueViolation(exception, UniqueCartLearnerIndex))
            {
                db.ChangeTracker.Clear();
                cart = await db.LibraryRentalCarts.SingleAsync(
                    item => item.LearnerId == learnerId,
                    cancellationToken);
            }
        }

        var existing = await db.LibraryRentalCartItems
            .SingleOrDefaultAsync(
                item => item.CartId == cart.CartId && item.BookId == bookId,
                cancellationToken);
        if (existing is null)
        {
            var itemCount = await db.LibraryRentalCartItems.CountAsync(
                item => item.CartId == cart.CartId,
                cancellationToken);
            if (itemCount >= 100)
            {
                throw Conflict("A rental cart can contain at most 100 book editions.");
            }
            db.LibraryRentalCartItems.Add(new LibraryRentalCartItemEntity
            {
                CartId = cart.CartId,
                BookId = bookId,
                AddedAtUtc = now
            });
            cart.UpdatedAtUtc = now;
            await db.SaveChangesAsync(cancellationToken);
        }
        return await GetCartAsync(learnerId, null, cancellationToken);
    }

    public async Task<LibraryRentalCartDto> RemoveFromCartAsync(
        string learnerId,
        string bookId,
        CancellationToken cancellationToken)
    {
        _ = await GetAcademicContextAsync(
            learnerId,
            timeProvider.GetUtcNow().UtcDateTime.Year,
            cancellationToken);
        var cart = await db.LibraryRentalCarts
            .SingleOrDefaultAsync(item => item.LearnerId == learnerId, cancellationToken);
        if (cart is not null)
        {
            var item = await db.LibraryRentalCartItems
                .SingleOrDefaultAsync(
                    candidate => candidate.CartId == cart.CartId && candidate.BookId == bookId,
                    cancellationToken);
            if (item is not null)
            {
                db.LibraryRentalCartItems.Remove(item);
                cart.UpdatedAtUtc = timeProvider.GetUtcNow();
                await db.SaveChangesAsync(cancellationToken);
            }
        }
        return await GetCartAsync(learnerId, null, cancellationToken);
    }

    public async Task<LibraryRentalOrderDto> CreateOrderAsync(
        string learnerId,
        CreateLibraryRentalOrderRequest request,
        CancellationToken cancellationToken)
    {
        ValidateCheckoutRequest(request);
        var idempotencyKey = request.IdempotencyKey.Trim();
        var academic = await GetAcademicContextAsync(
            learnerId,
            timeProvider.GetUtcNow().UtcDateTime.Year,
            cancellationToken);
        var cart = await db.LibraryRentalCarts
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.LearnerId == learnerId, cancellationToken)
            ?? throw Conflict("The rental cart is empty.");
        var cartItems = await db.LibraryRentalCartItems
            .AsNoTracking()
            .Where(item => item.CartId == cart.CartId)
            .OrderBy(item => item.BookId)
            .ToListAsync(cancellationToken);
        var addOnEntities = await db.LibraryRentalCartAddOns
            .AsNoTracking()
            .Where(item => item.CartId == cart.CartId)
            .OrderBy(item => item.ProductId)
            .ThenBy(item => item.SubjectId)
            .ToListAsync(cancellationToken);
        var addOnSelections = addOnEntities
            .Select(item => new CommercialAddOnSelection(
                item.ProductId,
                string.IsNullOrEmpty(item.SubjectId) ? null : item.SubjectId,
                item.Quantity))
            .ToList();
        var hasCommercialSelections = cart.SelectedPackageId is not null || addOnEntities.Count > 0;
        if (cartItems.Count == 0 && !hasCommercialSelections && request.PremiumProductId is null)
        {
            throw Conflict("The unified checkout cart is empty.");
        }
        if (hasCommercialSelections &&
            (!request.AcceptedCommercialTerms ||
             !string.Equals(
                 request.CommercialTermsVersion,
                 CommercialCatalogue.Version,
                 StringComparison.Ordinal)))
        {
            throw Invalid("Explicit acceptance of the current commercial checkout terms is required.");
        }
        if (addOnSelections.Any(selection =>
                selection.SubjectId is not null &&
                !academic.Subjects.Any(subject => subject.SubjectId == selection.SubjectId)))
        {
            throw new LibraryRentalWorkflowException(
                StatusCodes.Status409Conflict,
                "COMMERCIAL_ADDON_SUBJECT_NO_LONGER_CONFIRMED",
                "A subject-specific add-on is no longer associated with a confirmed subject enrolment.");
        }

        var offers = new List<EligibleBookOffer>(cartItems.Count);
        foreach (var item in cartItems)
        {
            offers.Add(await GetEligibleOfferAsync(item.BookId, academic, cancellationToken));
        }
        var premiumProduct = request.PremiumProductId is null
            ? null
            : await GetEligiblePremiumAsync(learnerId, request.PremiumProductId, cancellationToken);
        var premiumActive = premiumProduct is not null &&
            await HasActivePremiumAsync(learnerId, premiumProduct.ProductId, cancellationToken);
        var now = timeProvider.GetUtcNow();
        RentalCheckoutQuote? quote = offers.Count == 0
            ? null
            : RentalCheckoutCalculator.Calculate(
                offers.Select(item => item.Snapshot).ToList(),
                DateOnly.FromDateTime(now.UtcDateTime),
                now,
                premiumProduct,
                premiumActive);
        if (quote is null && premiumProduct is not null)
        {
            throw Conflict("Premium cannot be added without an eligible book rental.");
        }
        var unifiedQuote = UnifiedCheckoutCalculator.Calculate(
            cart.SelectedPackageId,
            addOnSelections,
            quote,
            DateOnly.FromDateTime(now.UtcDateTime),
            "ZAR");
        var fingerprint = ComputeFingerprint(
            cartItems.Select(item => item.BookId),
            offers.Select(item => item.Price.PriceId),
            request.PremiumProductId,
            request.TermsVersion,
            cart.SelectedPackageId,
            addOnSelections,
            request.CommercialTermsVersion);
        var existing = await db.LibraryRentalOrders
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.LearnerId == learnerId && item.IdempotencyKey == idempotencyKey,
                cancellationToken);
        if (existing is not null)
        {
            if (!string.Equals(existing.RequestFingerprint, fingerprint, StringComparison.Ordinal))
            {
                throw Conflict("This checkout key was already used for a different rental cart or terms selection.");
            }
            return ToOrderDto(existing);
        }

        var order = new LibraryRentalOrderEntity
        {
            LearnerId = learnerId,
            IdempotencyKey = idempotencyKey,
            RequestFingerprint = fingerprint,
            Status = "PAYMENT_NOT_ACTIVATED",
            Currency = unifiedQuote.Currency,
            BookRentalValueCents = quote?.BookRentalValueCents ?? 0,
            BookTaxIncludedCents = quote?.IncludedBookTaxCents ?? 0,
            PremiumPriceCents = quote?.PremiumPriceCents ?? 0,
            FirstPaymentAmountCents = unifiedQuote.FirstPaymentAmountCents,
            SubsequentMonthlyAmountCents = unifiedQuote.SubsequentMonthlyAmountCents,
            TotalContractualAmountCents = unifiedQuote.TotalContractualAmountCents,
            ProjectedScheduleTotalCents = unifiedQuote.ProjectedScheduleTotalCents,
            UnifiedQuoteSnapshotJson = JsonSerializer.Serialize(unifiedQuote, JsonOptions),
            PremiumSnapshotJson = JsonSerializer.Serialize(
                premiumProduct is null ? null : new
                {
                    premiumProduct.ProductId,
                    premiumProduct.DisplayName,
                    ListPriceCents = premiumProduct.PriceCents,
                    ChargedPriceCents = quote?.PremiumPriceCents ?? 0,
                    premiumProduct.Currency,
                    premiumProduct.BillingFrequency,
                    premiumProduct.BillingDurationMonths,
                    premiumProduct.Benefits,
                    premiumProduct.Terms,
                    premiumProduct.EffectiveFromUtc,
                    premiumProduct.EffectiveToUtc,
                    PremiumAlreadyActive = quote?.PremiumAlreadyActive ?? false
                },
                JsonOptions),
            QuoteSnapshotJson = JsonSerializer.Serialize(quote, JsonOptions),
            PaymentScheduleJson = JsonSerializer.Serialize(unifiedQuote.PaymentSchedule, JsonOptions),
            AcceptedTermsVersion = hasCommercialSelections
                ? request.CommercialTermsVersion.Trim()
                : request.TermsVersion.Trim(),
            AcceptedTermsAtUtc = now,
            CreatedAtUtc = now
        };
        db.LibraryRentalOrders.Add(order);

        foreach (var offer in offers)
        {
            var bookQuote = quote?.Books.Single(item => item.BookId == offer.Book.BookId)
                ?? throw new InvalidOperationException("A validated book offer must have a matching rental quote.");
            var orderItem = new LibraryRentalOrderItemEntity
            {
                OrderId = order.OrderId,
                BookId = offer.Book.BookId,
                PriceId = offer.Price.PriceId,
                TitleSnapshot = offer.Book.Title,
                EditionSnapshot = offer.Book.EditionIdentifier,
                PublisherSnapshot = offer.Book.Publisher,
                LicenseReferenceSnapshot = offer.Book.PublisherLicenseReference,
                LicenseExpiresAtUtcSnapshot = offer.Book.PublisherLicenseExpiresAtUtc,
                RentalPriceCents = offer.Price.RentalPriceCents,
                TaxIncludedCents = offer.Price.TaxIncludedCents,
                Currency = offer.Price.Currency,
                RentalDurationMonths = offer.Price.RentalDurationMonths,
                InstallmentCount = offer.Price.InstallmentCount,
                CancellationTermsSnapshot = offer.Price.CancellationTerms,
                RefundTermsSnapshot = offer.Price.RefundTerms
            };
            db.LibraryRentalOrderItems.Add(orderItem);
            foreach (var installment in bookQuote.Installments)
            {
                db.LibraryRentalInstallments.Add(new LibraryRentalInstallmentEntity
                {
                    OrderItemId = orderItem.OrderItemId,
                    Number = installment.Number,
                    DueDate = installment.DueDate,
                    AmountCents = installment.AmountCents
                });
            }
        }

        AddCommercialOrderLines(order, learnerId, cart.SelectedPackageId, addOnSelections, unifiedQuote);

        var blockedAttempt = new LibraryPaymentAttemptEntity
        {
            OrderId = order.OrderId,
            AttemptNumber = 1,
            Provider = "NONE",
            Status = "BLOCKED",
            Currency = unifiedQuote.Currency,
            ExpectedAmountCents = unifiedQuote.FirstPaymentAmountCents,
            CreatedAtUtc = now
        };
        db.LibraryPaymentAttempts.Add(blockedAttempt);

        platformEvents.EnqueueEvent(
            "commerce.checkout.created",
            new
            {
                orderId = order.OrderId,
                learnerId,
                packageId = cart.SelectedPackageId,
                bookCount = offers.Count,
                addOnCount = addOnSelections.Count,
                currency = unifiedQuote.Currency,
                firstPaymentAmountCents = unifiedQuote.FirstPaymentAmountCents,
                paymentState = "NOT_ACTIVATED"
            },
            order.OrderId.ToString("N"),
            aggregateId: $"commerce-order:{order.OrderId:N}",
            aggregateSequence: 1);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception, UniqueOrderIdempotencyIndex))
        {
            db.ChangeTracker.Clear();
            var duplicate = await db.LibraryRentalOrders
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    item => item.LearnerId == learnerId && item.IdempotencyKey == idempotencyKey,
                    cancellationToken);
            if (duplicate is null)
            {
                throw;
            }
            if (!string.Equals(duplicate.RequestFingerprint, fingerprint, StringComparison.Ordinal))
            {
                throw Conflict("This checkout key was already used for a different rental cart or terms selection.");
            }
            return ToOrderDto(duplicate);
        }

        return ToOrderDto(order);
    }

    public async Task<LibraryRentalOrderDto> GetOrderAsync(
        string learnerId,
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var order = await db.LibraryRentalOrders
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.OrderId == orderId && item.LearnerId == learnerId,
                cancellationToken)
            ?? throw NotFound();
        return ToOrderDto(order);
    }

    public async Task<IReadOnlyList<LibraryRentalEntitlementDto>> GetMyRentalsAsync(
        string learnerId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var rentals =
            from entitlement in db.LibraryBookEntitlements.AsNoTracking()
            join book in db.LibraryBookEditions.AsNoTracking()
                on entitlement.BookId equals book.BookId
            where entitlement.LearnerId == learnerId &&
                  entitlement.Status == "ACTIVE" &&
                  entitlement.StartsAtUtc <= now &&
                  entitlement.ExpiresAtUtc > now &&
                  book.PublisherLicenseExpiresAtUtc > now
            orderby entitlement.ExpiresAtUtc
            select new LibraryRentalEntitlementDto(
                entitlement.EntitlementId,
                entitlement.BookId,
                book.Title,
                entitlement.Status,
                entitlement.StartsAtUtc,
                entitlement.ExpiresAtUtc);
        return await rentals.ToListAsync(cancellationToken);
    }

    public async Task EnsureReaderAccessAsync(
        string learnerId,
        string bookId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var hasAccess = await db.LibraryBookEntitlements
            .AsNoTracking()
            .Join(
                db.LibraryBookEditions.AsNoTracking(),
                entitlement => entitlement.BookId,
                book => book.BookId,
                (entitlement, book) => new { entitlement, book })
            .AnyAsync(item =>
                item.entitlement.LearnerId == learnerId &&
                item.entitlement.BookId == bookId &&
                item.entitlement.Status == "ACTIVE" &&
                item.entitlement.StartsAtUtc <= now &&
                item.entitlement.ExpiresAtUtc > now &&
                item.book.PublisherLicenseExpiresAtUtc > now &&
                item.book.Status == "APPROVED_FOR_USE",
                cancellationToken);
        if (!hasAccess)
        {
            throw new LibraryRentalWorkflowException(
                StatusCodes.Status403Forbidden,
                "ACTIVE_RENTAL_REQUIRED",
                "An active, paid rental entitlement and current publisher licence are required.");
        }

        throw new LibraryRentalWorkflowException(
            StatusCodes.Status503ServiceUnavailable,
            "LIBRARY_CONTENT_PROVIDER_UNAVAILABLE",
            "No approved protected-content provider is configured. No book content or storage reference was returned.");
    }

    public async Task<string> SubmitBookAsync(
        string submitterId,
        SubmitLibraryBookRequest request,
        CancellationToken cancellationToken)
    {
        ValidateBookSubmission(request, timeProvider.GetUtcNow());
        var subject = await db.CurriculumSubjectRecords
            .AsNoTracking()
            .SingleOrDefaultAsync(item =>
                item.SubjectId == request.SubjectId &&
                item.ApprovedForSelection &&
                item.VerificationStatus == "APPROVED_FOR_USE",
                cancellationToken);
        if (subject is null)
        {
            throw Conflict("The book must map to an officially approved subject record.");
        }

        var bookId = Guid.NewGuid().ToString("N");
        db.LibraryBookEditions.Add(new LibraryBookEditionEntity
        {
            BookId = bookId,
            SubjectId = subject.SubjectId,
            EditionIdentifier = request.EditionIdentifier.Trim(),
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            Publisher = request.Publisher.Trim(),
            Isbn = request.Isbn.Trim(),
            Language = request.Language.Trim(),
            AcademicYearFrom = request.AcademicYearFrom,
            AcademicYearTo = request.AcademicYearTo,
            Description = request.Description?.Trim() ?? string.Empty,
            CoverImageUrl = request.CoverImageUrl?.Trim() ?? string.Empty,
            PageCount = request.PageCount,
            PublisherLicenseReference = request.PublisherLicenseReference.Trim(),
            PublisherLicenseExpiresAtUtc = request.PublisherLicenseExpiresAtUtc,
            SourceDocument = request.SourceDocument.Trim(),
            SourceUrl = request.SourceUrl.Trim(),
            ContentStorageReference = request.ContentStorageReference.Trim(),
            SubmittedByUserId = submitterId,
            SubmittedAtUtc = timeProvider.GetUtcNow()
        });
        AddLibraryAuditEvent(
            "library.book.submit",
            "SUCCEEDED",
            submitterId,
            "Book edition submitted for review.",
            "LIBRARY_BOOK_EDITION",
            bookId);
        await db.SaveChangesAsync(cancellationToken);
        return bookId;
    }

    public async Task ReviewBookAsync(
        string reviewerId,
        string bookId,
        ReviewLibraryCatalogueRequest request,
        CancellationToken cancellationToken)
    {
        ValidateReview(request);
        var book = await db.LibraryBookEditions
            .SingleOrDefaultAsync(item => item.BookId == bookId, cancellationToken)
            ?? throw NotFound();
        EnsureIndependentReviewer(book.SubmittedByUserId, reviewerId);
        if (book.Status != "PENDING_REVIEW")
        {
            throw Conflict("Only a pending book edition can be reviewed.");
        }
        if (request.Approve)
        {
            var reason = "Approval is blocked until protected content storage and file verification are configured.";
            AddLibraryAuditEvent(
                "library.book.review",
                "BLOCKED",
                reviewerId,
                reason,
                "LIBRARY_BOOK_EDITION",
                book.BookId);
            await db.SaveChangesAsync(cancellationToken);
            throw new LibraryRentalWorkflowException(
                StatusCodes.Status503ServiceUnavailable,
                "LIBRARY_CONTENT_PROVIDER_UNAVAILABLE",
                reason);
        }
        book.Status = "REJECTED";
        book.RightsReviewedByUserId = reviewerId;
        book.RightsReviewedAtUtc = timeProvider.GetUtcNow();
        book.RightsReviewNotes = request.Notes.Trim();
        AddLibraryAuditEvent(
            "library.book.review",
            "REJECTED",
            reviewerId,
            request.Notes.Trim(),
            "LIBRARY_BOOK_EDITION",
            book.BookId);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Guid> SubmitPriceAsync(
        string submitterId,
        string bookId,
        SubmitLibraryRentalPriceRequest request,
        CancellationToken cancellationToken)
    {
        ValidatePriceSubmission(request);
        var book = await db.LibraryBookEditions
            .AsNoTracking()
            .SingleOrDefaultAsync(item =>
                item.BookId == bookId &&
                item.Status == "APPROVED_FOR_USE" &&
                item.PublisherLicenseExpiresAtUtc > timeProvider.GetUtcNow(),
                cancellationToken)
            ?? throw NotFound();
        var price = new LibraryRentalPriceEntity
        {
            BookId = book.BookId,
            RentalPriceCents = request.RentalPriceCents,
            TaxIncludedCents = request.TaxIncludedCents,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            RentalDurationMonths = request.RentalDurationMonths,
            InstallmentCount = request.InstallmentCount,
            PaymentPlanEligible = request.PaymentPlanEligible,
            CancellationTerms = request.CancellationTerms.Trim(),
            RefundTerms = request.RefundTerms.Trim(),
            EffectiveFromUtc = request.EffectiveFromUtc,
            EffectiveToUtc = request.EffectiveToUtc,
            SubmittedByUserId = submitterId,
            SubmittedAtUtc = timeProvider.GetUtcNow()
        };
        db.LibraryRentalPrices.Add(price);
        AddLibraryAuditEvent(
            "library.price.submit",
            "SUCCEEDED",
            submitterId,
            "Rental price submitted for review.",
            "LIBRARY_RENTAL_PRICE",
            price.PriceId.ToString("D"));
        await db.SaveChangesAsync(cancellationToken);
        return price.PriceId;
    }

    public async Task ReviewPriceAsync(
        string reviewerId,
        Guid priceId,
        ReviewLibraryCatalogueRequest request,
        CancellationToken cancellationToken)
    {
        ValidateReview(request);
        var price = await db.LibraryRentalPrices
            .SingleOrDefaultAsync(item => item.PriceId == priceId, cancellationToken)
            ?? throw NotFound();
        EnsureIndependentReviewer(price.SubmittedByUserId, reviewerId);
        if (price.Status != "PENDING_REVIEW")
        {
            throw Conflict("Only a pending rental price can be reviewed.");
        }
        if (request.Approve)
        {
            var hasOverlap = await db.LibraryRentalPrices.AnyAsync(item =>
                item.PriceId != price.PriceId &&
                item.BookId == price.BookId &&
                item.Status == "APPROVED_FOR_USE" &&
                item.EffectiveFromUtc <= price.EffectiveToUtc &&
                item.EffectiveToUtc >= price.EffectiveFromUtc,
                cancellationToken);
            if (hasOverlap)
            {
                throw Conflict("An approved price already covers part of this effective period.");
            }
        }
        price.Status = request.Approve ? "APPROVED_FOR_USE" : "REJECTED";
        price.ApprovedByUserId = reviewerId;
        price.ApprovedAtUtc = timeProvider.GetUtcNow();
        price.ReviewNotes = request.Notes.Trim();
        AddLibraryAuditEvent(
            "library.price.review",
            request.Approve ? "APPROVED" : "REJECTED",
            reviewerId,
            request.Notes.Trim(),
            "LIBRARY_RENTAL_PRICE",
            price.PriceId.ToString("D"));
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SubmitPremiumProductAsync(
        string submitterId,
        SubmitLibraryPremiumProductRequest request,
        CancellationToken cancellationToken)
    {
        ValidatePremiumSubmission(request);
        var product = new LibraryPremiumProductEntity
        {
            PremiumProductId = request.ProductId.Trim(),
            DisplayName = request.DisplayName.Trim(),
            PriceCents = request.PriceCents,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            BillingFrequency = request.BillingFrequency.Trim().ToUpperInvariant(),
            BillingDurationMonths = request.BillingDurationMonths,
            BenefitsJson = JsonSerializer.Serialize(request.Benefits.Select(item => item.Trim()), JsonOptions),
            Terms = request.Terms.Trim(),
            EffectiveFromUtc = request.EffectiveFromUtc,
            EffectiveToUtc = request.EffectiveToUtc,
            SubmittedByUserId = submitterId,
            SubmittedAtUtc = timeProvider.GetUtcNow()
        };
        db.LibraryPremiumProducts.Add(product);
        AddLibraryAuditEvent(
            "library.premium_product.submit",
            "SUCCEEDED",
            submitterId,
            "Premium product submitted for review.",
            "LIBRARY_PREMIUM_PRODUCT",
            product.PremiumProductId);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ReviewPremiumProductAsync(
        string reviewerId,
        string productId,
        ReviewLibraryCatalogueRequest request,
        CancellationToken cancellationToken)
    {
        ValidateReview(request);
        var product = await db.LibraryPremiumProducts
            .SingleOrDefaultAsync(item => item.PremiumProductId == productId, cancellationToken)
            ?? throw NotFound();
        EnsureIndependentReviewer(product.SubmittedByUserId, reviewerId);
        if (product.Status != "PENDING_REVIEW")
        {
            throw Conflict("Only a pending Premium product can be reviewed.");
        }
        product.Status = request.Approve ? "APPROVED_FOR_USE" : "REJECTED";
        product.ApprovedByUserId = reviewerId;
        product.ApprovedAtUtc = timeProvider.GetUtcNow();
        product.ReviewNotes = request.Notes.Trim();
        AddLibraryAuditEvent(
            "library.premium_product.review",
            request.Approve ? "APPROVED" : "REJECTED",
            reviewerId,
            request.Notes.Trim(),
            "LIBRARY_PREMIUM_PRODUCT",
            product.PremiumProductId);
        await db.SaveChangesAsync(cancellationToken);
    }

    private void AddLibraryAuditEvent(
        string action,
        string result,
        string actorUserId,
        string reason,
        string resourceType,
        string resourceId)
    {
        db.SecurityAuditEvents.Add(new SecurityAuditEventEntity
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            ActorUserId = actorUserId,
            Action = action,
            Result = result,
            CorrelationId = Guid.NewGuid().ToString("N"),
            SourceContext = "library.catalogue",
            ResourceType = resourceType,
            ResourceId = resourceId,
            Reason = reason
        });
    }

    private async Task<AcademicContext> GetAcademicContextAsync(
        string learnerId,
        int academicYear,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(learnerId) || academicYear is < 2020 or > 2100)
        {
            throw Invalid("A valid learner and academic year are required.");
        }
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var profile = await db.LearnerAcademicProfiles
            .AsNoTracking()
            .SingleOrDefaultAsync(item =>
                item.LearnerId == learnerId &&
                item.AcademicYear == academicYear &&
                item.Status == "OFFICIALLY_ENROLLED" &&
                item.InstitutionId != null &&
                item.InstitutionVerificationStatus == "VERIFIED" &&
                item.EffectiveFrom <= today &&
                (item.EffectiveTo == null || item.EffectiveTo >= today),
                cancellationToken);
        if (profile is null)
        {
            throw new LibraryRentalWorkflowException(
                StatusCodes.Status409Conflict,
                "CONFIRMED_ACADEMIC_PROFILE_REQUIRED",
                "Library rentals require an officially enrolled learner profile with a verified school and active academic year.");
        }

        var jurisdiction = await db.Set<CurriculumJurisdictionEntity>()
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.CountryCode == profile.CountryCode, cancellationToken);
        if (jurisdiction is null || jurisdiction.VerificationStatus != "COUNTRY_IDENTITY_VERIFIED")
        {
            throw new LibraryRentalWorkflowException(
                StatusCodes.Status409Conflict,
                "VERIFIED_COUNTRY_REQUIRED",
                "The learner's country must match a verified curriculum jurisdiction.");
        }

        var subjects = await curriculumCatalogue.GetLearnerOfficialSubjectRecordsAsync(
            learnerId,
            academicYear,
            cancellationToken);
        var schoolSubjectIds = await db.LearnerSubjectEnrollments
            .AsNoTracking()
            .Where(item =>
                item.LearnerId == learnerId &&
                item.AcademicYear == academicYear &&
                item.InstitutionId == profile.InstitutionId &&
                item.Status == "ACTIVE" &&
                item.EffectiveFrom <= today &&
                (item.EffectiveTo == null || item.EffectiveTo >= today))
            .Select(item => item.SubjectId)
            .ToListAsync(cancellationToken);
        var schoolSubjectSet = schoolSubjectIds.ToHashSet(StringComparer.Ordinal);
        subjects = subjects
            .Where(subject => schoolSubjectSet.Contains(subject.SubjectId))
            .ToList();
        if (subjects.Count == 0)
        {
            throw new LibraryRentalWorkflowException(
                StatusCodes.Status409Conflict,
                "CONFIRMED_SUBJECTS_REQUIRED",
                "Library rentals require officially confirmed subject enrolments.");
        }
        return new AcademicContext(profile, jurisdiction.CountryName, subjects);
    }

    private async Task<EligibleBookOffer> GetEligibleOfferAsync(
        string bookId,
        AcademicContext academic,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(bookId))
        {
            throw Invalid("A book edition ID is required.");
        }
        var book = await db.LibraryBookEditions
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.BookId == bookId, cancellationToken)
            ?? throw NotFound();
        var subject = academic.Subjects.SingleOrDefault(item => item.SubjectId == book.SubjectId);
        var now = timeProvider.GetUtcNow();
        if (book.Status != "APPROVED_FOR_USE" ||
            subject is null ||
            !book.Language.Equals(academic.Profile.PreferredCommunicationLanguage, StringComparison.OrdinalIgnoreCase) ||
            subject.AcademicYear != academic.Profile.AcademicYear ||
            !subject.Country.Equals(academic.CountryName, StringComparison.OrdinalIgnoreCase) ||
            subject.FrameworkId != academic.Profile.FrameworkId ||
            (academic.Profile.StageId is not null && subject.StageId != academic.Profile.StageId) ||
            string.IsNullOrWhiteSpace(subject.Curriculum) ||
            academic.Profile.InstitutionVerificationStatus != "VERIFIED" ||
            book.AcademicYearFrom > academic.Profile.AcademicYear ||
            book.AcademicYearTo < academic.Profile.AcademicYear)
        {
            throw Forbidden(
                "This edition does not match the learner's verified school, curriculum, grade, academic year, language, and officially confirmed subjects.");
        }
        if (book.PublisherLicenseExpiresAtUtc <= now)
        {
            throw Conflict("The publisher licence for this edition has expired.");
        }

        var prices = await GetCurrentApprovedPricesAsync(bookId, cancellationToken);
        if (prices.Count == 0)
        {
            throw Conflict("No approved rental price is effective for this edition.");
        }
        if (prices.Count > 1)
        {
            throw new LibraryRentalWorkflowException(
                StatusCodes.Status500InternalServerError,
                "OVERLAPPING_APPROVED_PRICES",
                "More than one approved price is effective for this edition. Checkout is blocked until pricing governance resolves the conflict.");
        }
        var price = prices[0];
        if (book.PublisherLicenseExpiresAtUtc <= now.AddMonths(price.RentalDurationMonths))
        {
            throw Conflict("The publisher licence expires before the full rental term would end.");
        }
        if (!price.PaymentPlanEligible)
        {
            throw Conflict("This edition is not eligible for its configured installment payment plan.");
        }
        var snapshot = new RentalBookPricingSnapshot(
            book.BookId,
            book.EditionIdentifier,
            price.RentalPriceCents,
            price.Currency,
            price.RentalDurationMonths,
            price.InstallmentCount,
            price.EffectiveFromUtc,
            price.EffectiveToUtc,
            book.PublisherLicenseExpiresAtUtc,
            IsAvailable: true,
            PublisherRightsVerified: book.RightsReviewedAtUtc is not null &&
                book.Status == "APPROVED_FOR_USE",
            AcademicMatchConfirmed: true,
            PaymentPlanEligible: price.PaymentPlanEligible,
            price.TaxIncludedCents);
        var bookDto = ToBookDto(book, price, subject);
        return new EligibleBookOffer(book, price, subject, snapshot, bookDto);
    }

    private async Task<List<LibraryRentalPriceEntity>> GetCurrentApprovedPricesAsync(
        string bookId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        return await db.LibraryRentalPrices
            .AsNoTracking()
            .Where(item =>
                item.BookId == bookId &&
                item.Status == "APPROVED_FOR_USE" &&
                item.EffectiveFromUtc <= now &&
                item.EffectiveToUtc >= now)
            .OrderBy(item => item.EffectiveFromUtc)
            .ToListAsync(cancellationToken);
    }

    private async Task<LibraryRentalCartEntity> GetOrCreateCartAsync(
        string learnerId,
        CancellationToken cancellationToken)
    {
        var cart = await db.LibraryRentalCarts.SingleOrDefaultAsync(
            item => item.LearnerId == learnerId,
            cancellationToken);
        if (cart is not null)
        {
            return cart;
        }

        cart = new LibraryRentalCartEntity
        {
            LearnerId = learnerId,
            CreatedAtUtc = timeProvider.GetUtcNow(),
            UpdatedAtUtc = timeProvider.GetUtcNow()
        };
        db.LibraryRentalCarts.Add(cart);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return cart;
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception, UniqueCartLearnerIndex))
        {
            db.ChangeTracker.Clear();
            return await db.LibraryRentalCarts.SingleAsync(
                item => item.LearnerId == learnerId,
                cancellationToken);
        }
    }

    private void AddCommercialOrderLines(
        LibraryRentalOrderEntity order,
        string learnerId,
        string? packageId,
        IReadOnlyCollection<CommercialAddOnSelection> selections,
        UnifiedCheckoutQuote quote)
    {
        var package = CommercialCatalogue.FindPackage(packageId);
        if (package is not null)
        {
            var snapshot = JsonSerializer.Serialize(new
            {
                CommercialCatalogue.Version,
                package.PackageId,
                package.DisplayName,
                package.MonthlyPriceCents,
                package.IncludedFeatures,
                package.IncludedAssessmentSetsPerSubject,
                AssessmentAllowanceResetPolicy = "UNCONFIGURED",
                package.IncludedVoiceMinutes,
                TermsStatus = "PENDING_APPROVAL"
            }, JsonOptions);
            var line = new LibraryCommercialOrderLineEntity
            {
                OrderId = order.OrderId,
                ProductType = "PACKAGE",
                ProductId = package.PackageId,
                DisplayNameSnapshot = package.DisplayName,
                Quantity = 1,
                EntitlementQuantity = 1,
                UnitPriceCents = package.MonthlyPriceCents,
                LineTotalCents = package.MonthlyPriceCents,
                Currency = quote.Currency,
                BillingType = "MONTHLY",
                TermsStatusSnapshot = "PENDING_APPROVAL",
                ProductSnapshotJson = snapshot
            };
            db.LibraryCommercialOrderLines.Add(line);
            db.CommercialEntitlements.Add(new CommercialEntitlementEntity
            {
                OrderId = order.OrderId,
                OrderLineId = line.OrderLineId,
                LearnerId = learnerId,
                EntitlementType = "PACKAGE",
                ProductId = package.PackageId,
                Status = "PENDING_PAYMENT",
                GrantedQuantity = 1
            });
        }

        foreach (var selection in selections)
        {
            var product = CommercialCatalogue.FindAddOn(selection.ProductId)
                ?? throw new LibraryRentalWorkflowException(
                    StatusCodes.Status409Conflict,
                    "COMMERCIAL_CATALOGUE_CHANGED",
                    "A selected add-on is no longer in the approved catalogue.");
            var lineQuote = quote.AddOns.Single(item =>
                item.ProductId == product.ProductId &&
                item.SubjectId == selection.SubjectId);
            var snapshot = JsonSerializer.Serialize(new
            {
                CommercialCatalogue.Version,
                Product = product,
                selection.SubjectId,
                selection.Quantity,
                lineQuote.EntitlementQuantity,
                TermsStatus = product.TermsStatus
            }, JsonOptions);
            var line = new LibraryCommercialOrderLineEntity
            {
                OrderId = order.OrderId,
                ProductType = "ADD_ON",
                ProductId = product.ProductId,
                SubjectId = selection.SubjectId ?? string.Empty,
                DisplayNameSnapshot = product.DisplayName,
                Quantity = selection.Quantity,
                EntitlementQuantity = lineQuote.EntitlementQuantity,
                UnitPriceCents = product.PriceCents,
                LineTotalCents = lineQuote.LineTotalCents,
                Currency = quote.Currency,
                BillingType = product.BillingType,
                DurationMinutes = product.DurationMinutes,
                TermsStatusSnapshot = product.TermsStatus,
                ProductSnapshotJson = snapshot
            };
            db.LibraryCommercialOrderLines.Add(line);
            db.CommercialEntitlements.Add(new CommercialEntitlementEntity
            {
                OrderId = order.OrderId,
                OrderLineId = line.OrderLineId,
                LearnerId = learnerId,
                EntitlementType = product.ProductId == "question_paper_bundle"
                    ? "ASSESSMENT_PAPERS"
                    : "TUTORING_LESSON",
                ProductId = product.ProductId,
                SubjectId = selection.SubjectId ?? string.Empty,
                Status = "PENDING_PAYMENT",
                GrantedQuantity = lineQuote.EntitlementQuantity
            });
        }
    }

    private async Task<PremiumPricingSnapshot> GetEligiblePremiumAsync(
        string learnerId,
        string productId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var product = await db.LibraryPremiumProducts
            .AsNoTracking()
            .SingleOrDefaultAsync(item =>
                item.PremiumProductId == productId &&
                item.Status == "APPROVED_FOR_USE" &&
                item.EffectiveFromUtc <= now &&
                item.EffectiveToUtc >= now,
                cancellationToken)
            ?? throw NotFound();
        return new PremiumPricingSnapshot(
            product.PremiumProductId,
            product.DisplayName,
            product.Currency,
            product.PriceCents,
            product.BillingFrequency == "MONTHLY"
                ? PremiumBillingFrequency.Monthly
                : product.BillingFrequency == "ONCE_OFF"
                    ? PremiumBillingFrequency.OnceOff
                    : (PremiumBillingFrequency)(-1),
            product.BillingDurationMonths,
            DeserializeBenefits(product.BenefitsJson),
            IsEligible: true,
            product.Terms,
            product.EffectiveFromUtc,
            product.EffectiveToUtc);
    }

    private async Task<bool> HasActivePremiumAsync(
        string learnerId,
        string productId,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        return await db.LibraryPremiumSubscriptions
            .AsNoTracking()
            .AnyAsync(item =>
                item.LearnerId == learnerId &&
                item.PremiumProductId == productId &&
                item.Status == "ACTIVE" &&
                item.StartsAtUtc <= now &&
                item.ExpiresAtUtc > now,
                cancellationToken);
    }

    private static LibraryRentalBookDto ToBookDto(
        LibraryBookEditionEntity book,
        LibraryRentalPriceEntity price,
        LearnerOfficialSubjectDto subject) =>
        new(
            book.BookId,
            book.EditionIdentifier,
            book.Title,
            book.Author,
            book.Publisher,
            book.Isbn,
            subject.SubjectId,
            subject.SubjectName,
            subject.Grade,
            subject.Curriculum,
            subject.AcademicYear,
            book.Language,
            book.Description,
            book.CoverImageUrl,
            book.PageCount,
            price.RentalPriceCents,
            price.TaxIncludedCents,
            price.Currency,
            price.RentalDurationMonths,
            price.InstallmentCount,
            price.PaymentPlanEligible,
            price.CancellationTerms,
            price.RefundTerms);

    private static LibraryRentalOrderDto ToOrderDto(LibraryRentalOrderEntity order)
    {
        var quote = JsonSerializer.Deserialize<RentalCheckoutQuote>(order.QuoteSnapshotJson, JsonOptions);
        if (quote is null && order.BookRentalValueCents > 0)
        {
            throw new LibraryRentalWorkflowException(
                StatusCodes.Status500InternalServerError,
                "LIBRARY_ORDER_SNAPSHOT_INVALID",
                "The stored checkout snapshot could not be read.");
        }
        return new LibraryRentalOrderDto(
            order.OrderId,
            order.Status,
            order.Currency,
            order.BookRentalValueCents,
            order.BookTaxIncludedCents,
            order.PremiumPriceCents,
            order.FirstPaymentAmountCents,
            order.SubsequentMonthlyAmountCents,
            order.TotalContractualAmountCents,
            order.AcceptedTermsVersion,
            quote,
            order.CreatedAtUtc,
            "PAYMENT_NOT_ACTIVATED",
            PaymentActivationEnabled: false);
    }

    private static IReadOnlyList<string> DeserializeBenefits(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<List<string>>(json, JsonOptions) ?? [];
        }
        catch (JsonException)
        {
            throw new LibraryRentalWorkflowException(
                StatusCodes.Status500InternalServerError,
                "PREMIUM_BENEFITS_INVALID",
                "The approved Premium benefits record is invalid.");
        }
    }

    private static void ValidateCheckoutRequest(CreateLibraryRentalOrderRequest request)
    {
        if (request is null ||
            string.IsNullOrWhiteSpace(request.IdempotencyKey) ||
            request.IdempotencyKey.Trim().Length is < 8 or > 100 ||
            !request.AcceptedRentalTerms ||
            !string.Equals(request.TermsVersion, CurrentTermsVersion, StringComparison.Ordinal))
        {
            throw Invalid("A unique checkout key and explicit acceptance of the current rental terms are required.");
        }
    }

    private static void ValidateBookSubmission(
        SubmitLibraryBookRequest request,
        DateTimeOffset now)
    {
        if (request is null ||
            string.IsNullOrWhiteSpace(request.SubjectId) ||
            string.IsNullOrWhiteSpace(request.EditionIdentifier) ||
            request.EditionIdentifier.Trim().Length > 180 ||
            string.IsNullOrWhiteSpace(request.Title) ||
            request.Title.Trim().Length > 300 ||
            string.IsNullOrWhiteSpace(request.Author) ||
            request.Author.Trim().Length > 300 ||
            string.IsNullOrWhiteSpace(request.Publisher) ||
            request.Publisher.Trim().Length > 240 ||
            string.IsNullOrWhiteSpace(request.Isbn) ||
            request.Isbn.Trim().Length > 32 ||
            string.IsNullOrWhiteSpace(request.Language) ||
            request.Language.Trim().Length > 80 ||
            request.AcademicYearFrom is < 2020 or > 2100 ||
            request.AcademicYearTo < request.AcademicYearFrom ||
            request.AcademicYearTo > 2100 ||
            request.Description?.Length > 4000 ||
            request.CoverImageUrl?.Length > 2048 ||
            request.PageCount is < 1 or > 10000 ||
            string.IsNullOrWhiteSpace(request.PublisherLicenseReference) ||
            request.PublisherLicenseReference.Trim().Length > 500 ||
            request.PublisherLicenseExpiresAtUtc <= now ||
            string.IsNullOrWhiteSpace(request.SourceDocument) ||
            request.SourceDocument.Trim().Length > 500 ||
            !Uri.TryCreate(request.SourceUrl, UriKind.Absolute, out var sourceUrl) ||
            sourceUrl.Scheme != Uri.UriSchemeHttps ||
            string.IsNullOrWhiteSpace(request.ContentStorageReference) ||
            request.ContentStorageReference.Trim().Length > 500 ||
            Uri.TryCreate(request.ContentStorageReference, UriKind.Absolute, out _))
        {
            throw Invalid("Book edition metadata, provenance, rights reference, academic years, and private content reference are required.");
        }
    }

    private void ValidatePriceSubmission(SubmitLibraryRentalPriceRequest request)
    {
        if (request is null ||
            request.RentalPriceCents <= 0 ||
            request.TaxIncludedCents < 0 ||
            request.TaxIncludedCents > request.RentalPriceCents ||
            !string.Equals(request.Currency?.Trim(), "ZAR", StringComparison.Ordinal) ||
            request.RentalDurationMonths is < 1 or > 120 ||
            request.InstallmentCount is < 1 or > 120 ||
            !request.PaymentPlanEligible ||
            string.IsNullOrWhiteSpace(request.CancellationTerms) ||
            request.CancellationTerms.Trim().Length > 2000 ||
            string.IsNullOrWhiteSpace(request.RefundTerms) ||
            request.RefundTerms.Trim().Length > 2000 ||
            request.EffectiveFromUtc < timeProvider.GetUtcNow() ||
            request.EffectiveToUtc <= request.EffectiveFromUtc)
        {
            throw Invalid("A rental price requires valid ZAR cents, separate rental and payment terms, disclosure text, and future effective dates.");
        }
    }

    private void ValidatePremiumSubmission(SubmitLibraryPremiumProductRequest request)
    {
        if (request is null ||
            string.IsNullOrWhiteSpace(request.ProductId) ||
            request.ProductId.Trim().Length > 120 ||
            string.IsNullOrWhiteSpace(request.DisplayName) ||
            request.DisplayName.Trim().Length > 180 ||
            request.PriceCents <= 0 ||
            !string.Equals(request.Currency?.Trim(), "ZAR", StringComparison.Ordinal) ||
            request.BillingFrequency is not ("MONTHLY" or "ONCE_OFF") ||
            (request.BillingFrequency == "MONTHLY" && request.BillingDurationMonths is < 1 or > 120) ||
            (request.BillingFrequency == "ONCE_OFF" && request.BillingDurationMonths != 0) ||
            request.Benefits is null ||
            request.Benefits.Count is < 1 or > 30 ||
            request.Benefits.Any(item => string.IsNullOrWhiteSpace(item) || item.Trim().Length > 300) ||
            string.IsNullOrWhiteSpace(request.Terms) ||
            request.Terms.Trim().Length > 2000 ||
            request.EffectiveFromUtc < timeProvider.GetUtcNow() ||
            request.EffectiveToUtc <= request.EffectiveFromUtc)
        {
            throw Invalid("Premium needs separately approved pricing, billing frequency, term, benefits, and effective dates.");
        }
    }

    private static void ValidateReview(ReviewLibraryCatalogueRequest request)
    {
        if (request is null ||
            string.IsNullOrWhiteSpace(request.Notes) ||
            request.Notes.Trim().Length > 2000)
        {
            throw Invalid("Review notes are required and must be 2,000 characters or fewer.");
        }
    }

    private static void EnsureIndependentReviewer(string submitterId, string reviewerId)
    {
        if (string.Equals(submitterId, reviewerId, StringComparison.Ordinal))
        {
            throw Forbidden("The submitter cannot approve their own catalogue or pricing record.");
        }
    }

    private static string ComputeFingerprint(
        IEnumerable<string> bookIds,
        IEnumerable<Guid> priceIds,
        string? premiumProductId,
        string termsVersion,
        string? packageId = null,
        IEnumerable<CommercialAddOnSelection>? addOnSelections = null,
        string? commercialTermsVersion = null)
    {
        var value = string.Join(
            "|",
            bookIds.Order(StringComparer.Ordinal).Select(item => $"book:{item}")
                .Concat(priceIds.Order().Select(item => $"price:{item:N}"))
                .Append($"premium:{premiumProductId ?? string.Empty}")
                .Append($"package:{packageId ?? string.Empty}")
                .Concat((addOnSelections ?? [])
                    .OrderBy(item => item.ProductId, StringComparer.Ordinal)
                    .ThenBy(item => item.SubjectId, StringComparer.Ordinal)
                    .Select(item => $"addon:{item.ProductId}:{item.SubjectId ?? string.Empty}:{item.Quantity}"))
                .Append($"terms:{termsVersion}")
                .Append($"commercial-terms:{commercialTermsVersion ?? string.Empty}")
                .Append($"catalogue:{CommercialCatalogue.Version}"));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
    }

    private static bool IsUniqueViolation(DbUpdateException exception, string constraintName) =>
        exception.InnerException is PostgresException postgres &&
        postgres.SqlState == PostgresErrorCodes.UniqueViolation &&
        postgres.ConstraintName == constraintName;

    private static LibraryRentalWorkflowException Invalid(string message) =>
        new(StatusCodes.Status400BadRequest, "INVALID_LIBRARY_RENTAL_REQUEST", message);

    private static LibraryRentalWorkflowException NotFound() =>
        new(StatusCodes.Status404NotFound, "LIBRARY_RENTAL_NOT_FOUND", "The requested library rental record was not found.");

    private static LibraryRentalWorkflowException Conflict(string message) =>
        new(StatusCodes.Status409Conflict, "LIBRARY_RENTAL_CONFLICT", message);

    private static LibraryRentalWorkflowException Forbidden(string message) =>
        new(StatusCodes.Status403Forbidden, "LIBRARY_RENTAL_FORBIDDEN", message);

    private sealed record AcademicContext(
        LearnerAcademicProfileEntity Profile,
        string CountryName,
        IReadOnlyList<LearnerOfficialSubjectDto> Subjects);

    private sealed record EligibleBookOffer(
        LibraryBookEditionEntity Book,
        LibraryRentalPriceEntity Price,
        LearnerOfficialSubjectDto Subject,
        RentalBookPricingSnapshot Snapshot,
        LibraryRentalBookDto BookDto);
}
