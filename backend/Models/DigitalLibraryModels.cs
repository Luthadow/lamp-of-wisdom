namespace LampOfWisdom.Backend.Models;

public enum BookUploadState
{
    DRAFT,
    UPLOADED,
    QUARANTINED,
    VALIDATING,
    PROCESSING,
    PROCESSING_FAILED,
    RIGHTS_VERIFICATION,
    READY_FOR_REVIEW,
    CONTENT_REVIEW,
    APPROVED,
    PUBLISHED,
    REJECTED,
    SUSPENDED,
    WITHDRAWN,
    LICENCE_EXPIRED
}

public class BookPricingDto
{
    public decimal IndividualPriceZAR { get; set; }
    public string Currency { get; set; } = "ZAR";
    public int AccessDurationMonths { get; set; } = 12;
    public decimal? PromotionalPriceZAR { get; set; }
    public decimal? OriginalPriceZAR { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal PublisherRoyaltyPercentage { get; set; } = 70.00m;
    public decimal TaxPercentage { get; set; } = 15.00m; // 15% SA VAT
    public bool IsRefundable { get; set; } = true;
    public string TerritoryRestriction { get; set; } = "Global";
    public string AvailabilityStatus { get; set; } = "AVAILABLE";
}

public class BookItemDto
{
    public string BookId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string Curriculum { get; set; } = string.Empty;
    public BookPricingDto Pricing { get; set; } = new();
    public string CoverImageUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public bool IsDownloadablePdf { get; set; } = false;
    public string UploadState { get; set; } = BookUploadState.PUBLISHED.ToString();
    public DateTime PublishedAtUtc { get; set; } = DateTime.UtcNow;
}

public class BookUploadRequestDto
{
    public string PublisherId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public string Subject { get; set; } = "Mathematics";
    public string Grade { get; set; } = "Grade 12";
    public string Curriculum { get; set; } = "CAPS";
    public decimal ProposedPriceZAR { get; set; } = 150.00m;
    public int AccessDurationMonths { get; set; } = 12;
    public string Description { get; set; } = string.Empty;
    public string FileChecksum { get; set; } = string.Empty;
}

public class BookEntitlementDto
{
    public string EntitlementId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string BookId { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public decimal AmountPaidZAR { get; set; }
    public string Currency { get; set; } = "ZAR";
    public string AccessSource { get; set; } = "PURCHASE"; // PURCHASE, INSTITUTION_SPONSORSHIP, PROMOTION
    public DateTime StartDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiryDateUtc { get; set; } = DateTime.UtcNow.AddMonths(12);
    public string EntitlementStatus { get; set; } = "ACTIVE";
}

public class BookCheckoutRequestDto
{
    public string LearnerId { get; set; } = string.Empty;
    public List<string> BookIds { get; set; } = new();
    public string PaymentMethod { get; set; } = "PayFast_Sandboxed";
}

public class BookCheckoutResultDto
{
    public string TransactionId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public decimal TotalAmountZAR { get; set; }
    public decimal VatAmountZAR { get; set; }
    public List<BookEntitlementDto> Entitlements { get; set; } = new();
    public DateTime TransactionDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "COMPLETED";
}
