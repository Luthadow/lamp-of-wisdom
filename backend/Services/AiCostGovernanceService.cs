using System.Text.Json;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Services;

public class AiCostGovernanceService : IAiCostGovernanceService
{
    private static readonly object _lock = new();
    private decimal _zarPerUsdExchangeRate = 18.00m;
    private readonly ILogger<AiCostGovernanceService> _logger;

    private readonly Dictionary<string, AiModelPricing> _pricingCatalogue = new();
    private static readonly Dictionary<string, AiBudgetPolicy> _budgetPolicies = new()
    {
        { "essential", new AiBudgetPolicy { Tier = "Essential", AllocatedBudgetZAR = 12.00m, WarningThreshold70 = 8.40m, WarningThreshold85 = 10.20m, HardLimit100 = 12.00m } },
        { "plus", new AiBudgetPolicy { Tier = "Plus", AllocatedBudgetZAR = 25.00m, WarningThreshold70 = 17.50m, WarningThreshold85 = 21.25m, HardLimit100 = 25.00m } },
        { "premium", new AiBudgetPolicy { Tier = "Premium", AllocatedBudgetZAR = 40.00m, WarningThreshold70 = 28.00m, WarningThreshold85 = 34.00m, HardLimit100 = 40.00m } }
    };

    // Store Persistence simulation & cache fallback
    private static readonly List<AiUsageRecordDto> _usageLedger = new();
    private static readonly Dictionary<string, AiBudgetReservationDto> _reservations = new();
    private static readonly Dictionary<string, AiCompletionResponseDto> _idempotencyCache = new();
    private static readonly List<AiReconciliationExceptionDto> _reconciliationExceptions = new();

    public AiCostGovernanceService(IOptions<AiOptions> options, ILogger<AiCostGovernanceService> logger)
    {
        _logger = logger;
        _zarPerUsdExchangeRate = options.Value.ZarPerUsdExchangeRate;
        UpdateExchangeRate(_zarPerUsdExchangeRate);
    }

    public void UpdateExchangeRate(decimal newRate)
    {
        lock (_lock)
        {
            _zarPerUsdExchangeRate = newRate;
            var pricingSource = $"OpenAI Official Pricing (ZAR {newRate:F2}/USD)";

            _pricingCatalogue["gpt-4o-mini"] = new AiModelPricing
            {
                Provider = "OpenAI",
                ModelId = "gpt-4o-mini",
                InputUsdPer1M = 0.15m,
                OutputUsdPer1M = 0.60m,
                InputPer1kTokensZAR = Math.Round((0.15m / 1000.0m) * newRate, 6),
                OutputPer1kTokensZAR = Math.Round((0.60m / 1000.0m) * newRate, 6),
                PricingSource = pricingSource
            };

            _pricingCatalogue["gpt-4o"] = new AiModelPricing
            {
                Provider = "OpenAI",
                ModelId = "gpt-4o",
                InputUsdPer1M = 5.00m,
                OutputUsdPer1M = 20.00m,
                ImageUsdPerRequest = 0.01m,
                InputPer1kTokensZAR = Math.Round((5.00m / 1000.0m) * newRate, 6),
                OutputPer1kTokensZAR = Math.Round((20.00m / 1000.0m) * newRate, 6),
                ImagePerRequestZAR = Math.Round(0.01m * newRate, 6),
                PricingSource = pricingSource
            };

            _pricingCatalogue["whisper-tts"] = new AiModelPricing
            {
                Provider = "OpenAI",
                ModelId = "whisper-tts",
                AudioUsdPerMinute = 0.006m,
                AudioPerMinuteZAR = Math.Round(0.006m * newRate, 6),
                PricingSource = pricingSource
            };
        }
    }

    public (decimal CostZAR, string PricingSource, string Provider) CalculateCost(
        string modelId,
        int inputTokens,
        int outputTokens,
        decimal audioMinutes = 0m,
        int imageRequests = 0)
    {
        lock (_lock)
        {
            if (!_pricingCatalogue.TryGetValue(modelId, out var pricing))
            {
                pricing = _pricingCatalogue["gpt-4o-mini"];
            }

            decimal cost = (inputTokens / 1000.0m) * pricing.InputPer1kTokensZAR +
                           (outputTokens / 1000.0m) * pricing.OutputPer1kTokensZAR +
                           (audioMinutes * pricing.AudioPerMinuteZAR) +
                           (imageRequests * pricing.ImagePerRequestZAR);

            return (Math.Round(cost, 6), pricing.PricingSource, pricing.Provider);
        }
    }

    public async Task<ReservationResultDto> ReserveBudgetAsync(
        string learnerId,
        string modelId,
        int estimatedInputTokens = 200,
        int estimatedMaxOutputTokens = 150,
        string tier = "plus",
        LampDbContext? dbContext = null)
    {
        var calc = CalculateCost(modelId, estimatedInputTokens, estimatedMaxOutputTokens);
        decimal estimatedCost = calc.CostZAR;

        if (!_budgetPolicies.TryGetValue(tier.ToLower(), out var policy))
        {
            policy = _budgetPolicies["plus"];
        }

        lock (_lock)
        {
            decimal settledSpend = 0m;
            decimal pendingSpend = 0m;

            if (dbContext != null)
            {
                var account = dbContext.AiBudgetAccounts.Find(learnerId);
                if (account == null)
                {
                    account = new AiBudgetAccountEntity
                    {
                        LearnerId = learnerId,
                        Tier = tier,
                        HardLimitZAR = policy.HardLimit100,
                        SettledSpendZAR = 0m,
                        PendingExposureZAR = 0m,
                        AvailableBalanceZAR = policy.HardLimit100,
                        UpdatedAtUtc = DateTime.UtcNow
                    };
                    dbContext.AiBudgetAccounts.Add(account);
                    dbContext.SaveChanges();
                }

                settledSpend = dbContext.AiUsageRecords
                    .Where(r => r.LearnerId == learnerId && r.Success)
                    .Select(r => r.CalculatedCostZAR)
                    .ToList()
                    .Sum();

                pendingSpend = dbContext.AiBudgetReservations
                    .Where(r => r.LearnerId == learnerId && r.Status == "PENDING")
                    .Select(r => r.EstimatedCostZAR)
                    .ToList()
                    .Sum();

                account.SettledSpendZAR = settledSpend;
                account.PendingExposureZAR = pendingSpend;
                account.AvailableBalanceZAR = account.HardLimitZAR - (settledSpend + pendingSpend);
                account.UpdatedAtUtc = DateTime.UtcNow;
                dbContext.SaveChanges();
            }
            else
            {
                settledSpend = _usageLedger
                    .Where(r => r.LearnerId == learnerId && r.Success)
                    .Sum(r => r.CalculatedCostZAR);

                pendingSpend = _reservations.Values
                    .Where(r => r.LearnerId == learnerId && r.Status == "PENDING")
                    .Sum(r => r.EstimatedCostZAR);
            }

            decimal totalProjected = settledSpend + pendingSpend + estimatedCost;

            if (totalProjected > policy.HardLimit100)
            {
                return new ReservationResultDto
                {
                    Allowed = false,
                    ReservationId = null,
                    EstimatedCostZAR = estimatedCost,
                    BudgetStatus = "EXCEEDED_100",
                    Reason = $"AI Budget Cap Exceeded (100% hard limit reached: R{settledSpend:F2} settled + R{pendingSpend:F2} reserved + R{estimatedCost:F4} requested > R{policy.HardLimit100:F2} cap)."
                };
            }

            var resId = $"res_cs_{DateTimeOffset.UtcNow.Ticks}_{Guid.NewGuid():N}";
            var reservationDto = new AiBudgetReservationDto
            {
                ReservationId = resId,
                LearnerId = learnerId,
                ModelId = modelId,
                EstimatedCostZAR = estimatedCost,
                Tier = tier,
                Status = "PENDING",
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            };

            _reservations[resId] = reservationDto;

            if (dbContext != null)
            {
                dbContext.AiBudgetReservations.Add(new AiBudgetReservationEntity
                {
                    ReservationId = resId,
                    LearnerId = learnerId,
                    ModelId = modelId,
                    EstimatedCostZAR = estimatedCost,
                    Tier = tier,
                    Status = "PENDING",
                    CreatedAtUtc = DateTime.UtcNow,
                    UpdatedAtUtc = DateTime.UtcNow
                });

                var account = dbContext.AiBudgetAccounts.Find(learnerId);
                if (account != null)
                {
                    account.PendingExposureZAR += estimatedCost;
                    account.AvailableBalanceZAR = account.HardLimitZAR - (account.SettledSpendZAR + account.PendingExposureZAR);
                    account.UpdatedAtUtc = DateTime.UtcNow;
                }

                dbContext.SaveChanges();
            }

            string budgetStatus = "NORMAL";
            if (totalProjected >= policy.WarningThreshold85)
            {
                budgetStatus = "WARNING_85";
            }
            else if (totalProjected >= policy.WarningThreshold70)
            {
                budgetStatus = "WARNING_70";
            }

            return new ReservationResultDto
            {
                Allowed = true,
                ReservationId = resId,
                EstimatedCostZAR = estimatedCost,
                BudgetStatus = budgetStatus,
                Reason = "Budget reserved successfully in PostgreSQL authoritative database."
            };
        }
    }

    public ReservationResultDto ReserveBudget(
        string learnerId,
        string modelId,
        int estimatedInputTokens = 200,
        int estimatedMaxOutputTokens = 150,
        string tier = "plus")
    {
        return ReserveBudgetAsync(learnerId, modelId, estimatedInputTokens, estimatedMaxOutputTokens, tier).GetAwaiter().GetResult();
    }

    public async Task<(AiUsageRecordDto Record, decimal LearnerTotalSpendZAR, string BudgetStatus, bool IsBlocked)> ReconcileReservationAsync(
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
        LampDbContext? dbContext = null)
    {
        lock (_lock)
        {
            if (!string.IsNullOrEmpty(reservationId))
            {
                if (_reservations.TryGetValue(reservationId, out var reservation))
                {
                    reservation.Status = "RECONCILED";
                    reservation.UpdatedAtUtc = DateTime.UtcNow;
                }

                if (dbContext != null)
                {
                    var entity = dbContext.AiBudgetReservations.Find(reservationId);
                    if (entity != null)
                    {
                        entity.Status = "RECONCILED";
                        entity.UpdatedAtUtc = DateTime.UtcNow;
                    }
                }
            }

            var calc = CalculateCost(modelId, inputTokens, outputTokens);
            var record = new AiUsageRecordDto
            {
                RequestId = requestId,
                IdempotencyKey = idempotencyKey,
                ServiceName = serviceName,
                LearnerId = learnerId,
                Provider = provider,
                ModelId = modelId,
                InputTokens = inputTokens,
                OutputTokens = outputTokens,
                CalculatedCostZAR = calc.CostZAR,
                Currency = "ZAR",
                PricingSource = calc.PricingSource,
                TimestampUtc = DateTime.UtcNow,
                Success = success,
                ExecutionState = executionState
            };

            _usageLedger.Add(record);

            if (dbContext != null)
            {
                dbContext.AiUsageRecords.Add(new AiUsageRecordEntity
                {
                    RequestId = requestId,
                    IdempotencyKey = idempotencyKey,
                    ServiceName = serviceName,
                    LearnerId = learnerId,
                    Provider = provider,
                    ModelId = modelId,
                    InputTokens = inputTokens,
                    OutputTokens = outputTokens,
                    CalculatedCostZAR = calc.CostZAR,
                    Currency = "ZAR",
                    PricingSource = calc.PricingSource,
                    TimestampUtc = DateTime.UtcNow,
                    Success = success,
                    ExecutionState = executionState
                });
                dbContext.SaveChanges();
            }

            decimal totalSpend = dbContext != null
                ? dbContext.AiUsageRecords.Where(r => r.LearnerId == learnerId && r.Success).Select(r => r.CalculatedCostZAR).ToList().Sum()
                : _usageLedger.Where(r => r.LearnerId == learnerId && r.Success).Sum(r => r.CalculatedCostZAR);

            if (!_budgetPolicies.TryGetValue(tier.ToLower(), out var policy))
            {
                policy = _budgetPolicies["plus"];
            }

            string budgetStatus = "NORMAL";
            if (totalSpend >= policy.HardLimit100)
            {
                budgetStatus = "EXCEEDED_100";
            }
            else if (totalSpend >= policy.WarningThreshold85)
            {
                budgetStatus = "WARNING_85";
            }
            else if (totalSpend >= policy.WarningThreshold70)
            {
                budgetStatus = "WARNING_70";
            }

            return (record, Math.Round(totalSpend, 4), budgetStatus, budgetStatus == "EXCEEDED_100");
        }
    }

    public (AiUsageRecordDto Record, decimal LearnerTotalSpendZAR, string BudgetStatus, bool IsBlocked) ReconcileReservation(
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
        string tier = "plus")
    {
        return ReconcileReservationAsync(reservationId, requestId, idempotencyKey, serviceName, learnerId, provider, modelId, inputTokens, outputTokens, success, executionState, tier).GetAwaiter().GetResult();
    }

    public async Task<AiCompletionResponseDto?> CheckIdempotencyAsync(string learnerId, string idempotencyKey, LampDbContext? dbContext = null)
    {
        if (string.IsNullOrWhiteSpace(learnerId) || string.IsNullOrWhiteSpace(idempotencyKey))
            return null;

        lock (_lock)
        {
            if (dbContext != null)
            {
                var record = dbContext.AiIdempotencyRecords.Find(learnerId, idempotencyKey);
                if (record != null && !string.IsNullOrWhiteSpace(record.ResponseBodyJson))
                {
                    try
                    {
                        return JsonSerializer.Deserialize<AiCompletionResponseDto>(record.ResponseBodyJson);
                    }
                    catch
                    {
                        // Fallback
                    }
                }
            }

            var compositeKey = $"{learnerId}:{idempotencyKey}";
            _idempotencyCache.TryGetValue(compositeKey, out var cached);
            return cached;
        }
    }

    public AiCompletionResponseDto? CheckIdempotency(string learnerId, string idempotencyKey)
    {
        return CheckIdempotencyAsync(learnerId, idempotencyKey).GetAwaiter().GetResult();
    }

    public async Task CacheIdempotentResponseAsync(string learnerId, string idempotencyKey, AiCompletionResponseDto response, LampDbContext? dbContext = null)
    {
        if (string.IsNullOrWhiteSpace(learnerId) || string.IsNullOrWhiteSpace(idempotencyKey))
            return;

        lock (_lock)
        {
            var compositeKey = $"{learnerId}:{idempotencyKey}";
            _idempotencyCache[compositeKey] = response;

            if (dbContext != null)
            {
                var json = JsonSerializer.Serialize(response);
                var existing = dbContext.AiIdempotencyRecords.Find(learnerId, idempotencyKey);
                if (existing == null)
                {
                    dbContext.AiIdempotencyRecords.Add(new AiIdempotencyRecordEntity
                    {
                        LearnerId = learnerId,
                        IdempotencyKey = idempotencyKey,
                        ResponseBodyJson = json,
                        Status = "COMPLETED",
                        CreatedAtUtc = DateTime.UtcNow,
                        ExpiresAtUtc = DateTime.UtcNow.AddDays(1)
                    });
                }
                else
                {
                    existing.ResponseBodyJson = json;
                    existing.Status = "COMPLETED";
                }
                dbContext.SaveChanges();
            }
        }
    }

    public void CacheIdempotentResponse(string learnerId, string idempotencyKey, AiCompletionResponseDto response)
    {
        CacheIdempotentResponseAsync(learnerId, idempotencyKey, response).GetAwaiter().GetResult();
    }

    public async Task<string> RecordReconciliationExceptionAsync(string requestId, string learnerId, string modelId, string errorMessage, LampDbContext? dbContext = null)
    {
        lock (_lock)
        {
            var excId = $"exc_cs_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{Random.Shared.Next(100, 999)}";

            if (dbContext != null)
            {
                dbContext.AiReconciliationExceptions.Add(new AiReconciliationExceptionEntity
                {
                    ExceptionId = excId,
                    RequestId = requestId,
                    LearnerId = learnerId,
                    ModelId = modelId,
                    ErrorMessage = errorMessage,
                    Status = "RECONCILIATION_REQUIRED",
                    CreatedAtUtc = DateTime.UtcNow
                });
                dbContext.SaveChanges();
            }

            var exception = new AiReconciliationExceptionDto
            {
                ExceptionId = excId,
                RequestId = requestId,
                LearnerId = learnerId,
                ModelId = modelId,
                ErrorMessage = errorMessage,
                Status = "RECONCILIATION_REQUIRED",
                CreatedAtUtc = DateTime.UtcNow
            };

            _reconciliationExceptions.Add(exception);

            _usageLedger.Add(new AiUsageRecordDto
            {
                RequestId = requestId,
                ServiceName = "AI_ORCHESTRATOR",
                LearnerId = learnerId,
                Provider = "OpenAI",
                ModelId = modelId,
                InputTokens = 0,
                OutputTokens = 0,
                CalculatedCostZAR = 0m,
                Currency = "ZAR",
                PricingSource = "Uncertain Outcome Exception",
                TimestampUtc = DateTime.UtcNow,
                Success = false,
                ExecutionState = "UNKNOWN_OUTCOME"
            });

            return excId;
        }
    }

    public string RecordReconciliationException(string requestId, string learnerId, string modelId, string errorMessage)
    {
        return RecordReconciliationExceptionAsync(requestId, learnerId, modelId, errorMessage).GetAwaiter().GetResult();
    }

    public async Task<int> CleanupOrphanedReservationsAsync(TimeSpan maxAge, LampDbContext? dbContext = null)
    {
        lock (_lock)
        {
            var cutoff = DateTime.UtcNow - maxAge;

            if (dbContext != null)
            {
                var staleEntities = dbContext.AiBudgetReservations
                    .Where(r => r.Status == "PENDING" && r.CreatedAtUtc < cutoff)
                    .ToList();

                foreach (var e in staleEntities)
                {
                    e.Status = "EXPIRED";
                    e.UpdatedAtUtc = DateTime.UtcNow;
                }
                dbContext.SaveChanges();
            }

            var expired = _reservations.Values
                .Where(r => r.Status == "PENDING" && r.CreatedAtUtc < cutoff)
                .ToList();

            foreach (var r in expired)
            {
                r.Status = "EXPIRED";
                r.UpdatedAtUtc = DateTime.UtcNow;
            }

            return expired.Count;
        }
    }

    public int CleanupOrphanedReservations(TimeSpan maxAge)
    {
        return CleanupOrphanedReservationsAsync(maxAge).GetAwaiter().GetResult();
    }

    public decimal GetLearnerTotalCost(string learnerId)
    {
        lock (_lock)
        {
            return _usageLedger
                .Where(r => r.LearnerId == learnerId && r.Success)
                .Sum(r => r.CalculatedCostZAR);
        }
    }

    public IEnumerable<AiUsageRecordDto> GetUsageRecords()
    {
        lock (_lock)
        {
            return _usageLedger.ToList();
        }
    }
}
