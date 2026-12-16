namespace LampOfWisdom.Backend.Models;

public class CommercialActivationSwitchesOptions
{
    public const string SectionName = "CommercialActivationSwitches";

    public bool SubscriptionPaymentActivation { get; set; } = false;
    public bool RecurringBillingActivation { get; set; } = false;
    public bool AddOnPurchaseActivation { get; set; } = false;
    public bool TutorPayoutActivation { get; set; } = false;
    public bool BankTransferActivation { get; set; } = false;

    public bool AreAllBlocked =>
        !SubscriptionPaymentActivation &&
        !RecurringBillingActivation &&
        !AddOnPurchaseActivation &&
        !TutorPayoutActivation &&
        !BankTransferActivation;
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
