namespace LampOfWisdom.Backend.Models;

public class CommercialActivationSwitchesOptions
{
    public const string SectionName = "CommercialActivationSwitches";

    public bool MasterActivationEnabled { get; set; } = false;
    public bool SubscriptionPaymentActivation { get; set; } = false;
    public bool RecurringBillingActivation { get; set; } = false;
    public bool AddOnPurchaseActivation { get; set; } = false;
    public bool TutorPayoutActivation { get; set; } = false;
    public bool BankTransferActivation { get; set; } = false;

    public bool AreAllBlocked =>
        !MasterActivationEnabled ||
        (!SubscriptionPaymentActivation &&
         !RecurringBillingActivation &&
         !AddOnPurchaseActivation &&
         !TutorPayoutActivation &&
         !BankTransferActivation);
}

public class PaymentInitiationRequest
{
    public string LearnerId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string ItemDescription { get; set; } = string.Empty;
    public decimal AmountZAR { get; set; }
    public string ReturnUrl { get; set; } = "https://lampofwisdom.edu.za/payment/success";
    public string CancelUrl { get; set; } = "https://lampofwisdom.edu.za/payment/cancel";
    public string NotifyUrl { get; set; } = "https://lampofwisdom.edu.za/api/v1/payments/payfast/itn";
}

public class PaymentInitiationResult
{
    public bool IsPermitted { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string? ProcessUrl { get; set; }
    public Dictionary<string, string>? FormFields { get; set; }
    public string? TransactionId { get; set; }
}

public class ItnVerificationResult
{
    public bool IsValid { get; set; }
    public bool SignatureMatched { get; set; }
    public bool MerchantIdMatched { get; set; }
    public bool AmountMatched { get; set; }
    public bool IsDuplicate { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string PayFastPaymentId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string FailureReason { get; set; } = string.Empty;
    public PaymentTransactionRecord? PersistedTransaction { get; set; }
}

public class PaymentTransactionRecord
{
    public string TransactionId { get; set; } = string.Empty;
    public string PayFastPaymentId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal AmountGrossZAR { get; set; }
    public decimal VatZAR { get; set; }
    public decimal PaymentFeeZAR { get; set; }
    public decimal NetContributionZAR { get; set; }
    public string PaymentState { get; set; } = "CREATED"; // CREATED, SETTLED, FAILED, REFUNDED
    public string Environment { get; set; } = "sandbox";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
    public string SignatureHash { get; set; } = string.Empty;
}

public class CommercialGateCheckResult
{
    public bool IsPermitted { get; set; }
    public string SwitchKey { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public bool AllSwitchesBlocked { get; set; }
}

public class AddOnCatalogueItemDto
{
    public string ServiceKey { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public decimal UnitPriceZAR { get; set; }
    public string UnitLabel { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool RestrictedOnEssential { get; set; }
}

public class CartItemDto
{
    public string ServiceKey { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPriceZAR { get; set; }
    public decimal LineTotalZAR { get; set; }
}

public class CartCalculationRequestDto
{
    public string PlanId { get; set; } = "plus"; // essential, plus, premium, custom_premium
    public string LearnerId { get; set; } = "learner_001";
    public List<CartItemDto> AddOns { get; set; } = new();
    public bool IsAnnualBilling { get; set; } = false;
}

public class CartCalculationResultDto
{
    public string PlanId { get; set; } = "plus";
    public string PlanName { get; set; } = "Lamp Plus";
    public decimal BasePlanPriceZAR { get; set; }
    public int IncludedVoiceMinutes { get; set; }
    public decimal AddOnSubtotalZAR { get; set; }
    public decimal GrossTotalZAR { get; set; }
    public decimal AnnualDiscountZAR { get; set; }
    public decimal FinalMonthlyPriceZAR { get; set; }
    public decimal VatZAR { get; set; }
    public decimal NetPriceZAR { get; set; }
    public bool IsEssentialRestricted { get; set; }
    public string RestrictionReason { get; set; } = string.Empty;
    public List<CartItemDto> CalculatedLineItems { get; set; } = new();
}

public class LaunchGateDetailsDto
{
    public string Status { get; set; } = "BLOCKED";
    public Dictionary<string, bool> Switches { get; set; } = new();
    public List<LaunchRequirementDto> Requirements { get; set; } = new();
}

public class LaunchRequirementDto
{
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public bool SignedOff { get; set; }
    public string SignedOffBy { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}

public class PreflightCheckResultDto
{
    public bool Success { get; set; }
    public List<PreflightCheckItemDto> Checks { get; set; } = new();
}

public class PreflightCheckItemDto
{
    public string ServiceName { get; set; } = string.Empty;
    public string Status { get; set; } = "NOT_VERIFIED";
    public int LatencyMs { get; set; }
    public string Details { get; set; } = string.Empty;
}

