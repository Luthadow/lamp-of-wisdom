using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;

namespace LampOfWisdom.Backend.Services;

public interface IAiCostGovernanceService
{
    void UpdateExchangeRate(decimal newRate);
    (decimal CostZAR, string PricingSource, string Provider) CalculateCost(string modelId, int inputTokens, int outputTokens, decimal audioMinutes = 0m, int imageRequests = 0);
    ReservationResultDto ReserveBudget(string learnerId, string modelId, int estimatedInputTokens = 200, int estimatedMaxOutputTokens = 150, string tier = "plus");
    (AiUsageRecordDto Record, decimal LearnerTotalSpendZAR, string BudgetStatus, bool IsBlocked) ReconcileReservation(
        string? reservationId,
        string requestId,
        string? idempotencyKey,
        string serviceName,
        string learnerId,
        string provider,
        string modelId,
        int inputTokens,
        int outputTokens,
        bool success = true,
        string executionState = "SUCCEEDED",
        string tier = "plus");

    AiCompletionResponseDto? CheckIdempotency(string learnerId, string idempotencyKey);
    void CacheIdempotentResponse(string learnerId, string idempotencyKey, AiCompletionResponseDto response);
    string RecordReconciliationException(string requestId, string learnerId, string modelId, string errorMessage);
    int CleanupOrphanedReservations(TimeSpan maxAge);
    decimal GetLearnerTotalCost(string learnerId);
    IEnumerable<AiUsageRecordDto> GetUsageRecords();
}
