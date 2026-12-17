using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;

namespace LampOfWisdom.Backend.Services;

public interface IAiCostGovernanceService
{
    void UpdateExchangeRate(decimal newRate);
    (decimal CostZAR, string PricingSource, string Provider) CalculateCost(string modelId, int inputTokens, int outputTokens, decimal audioMinutes = 0m, int imageRequests = 0);

    Task<ReservationResultDto> ReserveBudgetAsync(string learnerId, string modelId, int estimatedInputTokens = 200, int estimatedMaxOutputTokens = 150, string tier = "plus", LampDbContext? dbContext = null);
    ReservationResultDto ReserveBudget(string learnerId, string modelId, int estimatedInputTokens = 200, int estimatedMaxOutputTokens = 150, string tier = "plus");

    Task<(AiUsageRecordDto Record, decimal LearnerTotalSpendZAR, string BudgetStatus, bool IsBlocked)> ReconcileReservationAsync(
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
        string tier = "plus",
        LampDbContext? dbContext = null);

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

    Task<AiCompletionResponseDto?> CheckIdempotencyAsync(string learnerId, string idempotencyKey, LampDbContext? dbContext = null);
    AiCompletionResponseDto? CheckIdempotency(string learnerId, string idempotencyKey);

    Task CacheIdempotentResponseAsync(string learnerId, string idempotencyKey, AiCompletionResponseDto response, LampDbContext? dbContext = null);
    void CacheIdempotentResponse(string learnerId, string idempotencyKey, AiCompletionResponseDto response);

    Task<string> RecordReconciliationExceptionAsync(string requestId, string learnerId, string modelId, string errorMessage, LampDbContext? dbContext = null);
    string RecordReconciliationException(string requestId, string learnerId, string modelId, string errorMessage);

    Task<int> CleanupOrphanedReservationsAsync(TimeSpan maxAge, LampDbContext? dbContext = null);
    int CleanupOrphanedReservations(TimeSpan maxAge);

    decimal GetLearnerTotalCost(string learnerId);
    IEnumerable<AiUsageRecordDto> GetUsageRecords();
}
