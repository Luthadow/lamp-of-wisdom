using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;

namespace LampOfWisdom.Backend.Services;

public interface IPayFastService
{
    PayFastRedactedSummary GetSanitizedConfigurationSummary();
    string GenerateSignature(IDictionary<string, string> parameters);
    PaymentInitiationResult InitiatePayment(PaymentInitiationRequest request);
    ItnVerificationResult ProcessItnNotification(IDictionary<string, string> itnData);
    CommercialGateCheckResult ValidateCommercialGate(string switchKey);
    IEnumerable<PaymentTransactionRecord> GetTransactionRecords();
    PaymentTransactionRecord? GetTransactionById(string transactionId);
    IEnumerable<AddOnCatalogueItemDto> GetAddOnCatalogue();
    CartCalculationResultDto CalculateCart(CartCalculationRequestDto request);
    CartCalculationResultDto GetApprovedCustomPremiumReferenceCart();
    CartCalculationResultDto SaveCustomerCart(string learnerId, CartCalculationRequestDto request);
    CartCalculationResultDto? GetCustomerCart(string learnerId);
    LaunchGateDetailsDto GetLaunchGateDetails();
    PreflightCheckResultDto RunPreflightChecks();
    LaunchGateDetailsDto SignOffRequirement(string requirementKey, bool approved, string ownerId);
}
