using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Services;

public class AiCostGovernanceService : IAiCostGovernanceService
{
    private readonly object _lock = new();
    private decimal _zarPerUsdExchangeRate = 18.00m;
    private readonly ILogger<AiCostGovernanceService> _logger;

    private readonly Dictionary<string, AiModelPricing> _pricingCatalogue = new();
    private static readonly Dictionary<string, AiBudgetPolicy> _budgetPolicies = new()
    {
        { "essential", new AiBudgetPolicy { Tier = "Essential", AllocatedBudgetZAR = 12.00m, WarningThreshold70 = 8.40m, WarningThreshold85 = 10.20m, HardLimit100 = 12.00m } },
        { "plus", new AiBudgetPolicy { Tier = "Plus", AllocatedBudgetZAR = 25.00m, WarningThreshold70 = 17.50m, WarningThreshold85 = 21.25m, HardLimit100 = 25.00m } },
        { "premium", new AiBudgetPolicy { Tier = "Premium", AllocatedBudgetZAR = 40.00m, WarningThreshold70 = 28.00m, WarningThreshold85 = 34.00m, HardLimit100 = 40.00m } }
    };

    // PostgreSQL / Store Persistence simulation with thread locks
    private static readonly List<AiUsageRecordDto> _usageLedger = new();
    private static readonly Dictionary<string, AiBudgetReservationDto> _reservations = new();
    private static readonly Dictionary<string, AiCompletionResponseDto> _idempotencyCache = new(); // key: "learnerId:idempotencyKey"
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
                InputPer1kTokensZAR = Math.Round((0.15m / 1000.0m) * newRate, 6),   // 0.002700 ZAR @ R18
                OutputPer1kTokensZAR = Math.Round((0.60m / 1000.0m) * newRate, 6),  // 0.010800 ZAR @ R18
                PricingSource = pricingSource
            };

            _pricingCatalogue["gpt-4o"] = new AiModelPricing
            {
                Provider = "OpenAI",
                ModelId = "gpt-4o",
                InputUsdPer1M = 5.00m,
                OutputUsdPer1M = 20.00m,
                ImageUsdPerRequest = 0.01m,
                InputPer1kTokensZAR = Math.Round((5.00m / 1000.0m) * newRate, 6),   // 0.090000 ZAR @ R18
                OutputPer1kTokensZAR = Math.Round((20.00m / 1000.0m) * newRate, 6),  // 0.360000 ZAR @ R18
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

    public ReservationResultDto ReserveBudget(
        string learnerId,
        string modelId,
        int estimatedInputTokens = 200,
        int estimatedMaxOutputTokens = 150,
        string tier = "plus")
    {
        lock (_lock)
        {
            var calc = CalculateCost(modelId, estimatedInputTokens, estimatedMaxOutputTokens);
            decimal estimatedCost = calc.CostZAR;

            // 1. Calculate settled spend for learner
            decimal settledSpend = _usageLedger
                .Where(r => r.LearnerId == learnerId && r.Success)
                .Sum(r => r.CalculatedCostZAR);

            // 2. Calculate active pending reservations for learner
            decimal pendingSpend = _reservations.Values
                .Where(r => r.LearnerId == learnerId && r.Status == "PENDING")
                .Sum(r => r.EstimatedCostZAR);

            decimal totalProjected = settledSpend + pendingSpend + estimatedCost;

            if (!_budgetPolicies.TryGetValue(tier.ToLower(), out var policy))
            {
                policy = _budgetPolicies["plus"];
            }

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

            var resId = $"res_cs_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{Random.Shared.Next(100, 999)}";
            var reservation = new AiBudgetReservationDto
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

            _reservations[resId] = reservation;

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
                Reason = "Budget reserved successfully in C# backend."
            };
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
        lock (_lock)
        {
            if (!string.IsNullOrEmpty(reservationId) && _reservations.TryGetValue(reservationId, out var reservation))
            {
                reservation.Status = "RECONCILED";
                reservation.UpdatedAtUtc = DateTime.UtcNow;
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

            decimal totalSpend = _usageLedger
                .Where(r => r.LearnerId == learnerId && r.Success)
                .Sum(r => r.CalculatedCostZAR);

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

    public AiCompletionResponseDto? CheckIdempotency(string learnerId, string idempotencyKey)
    {
        if (string.IsNullOrWhiteSpace(learnerId) || string.IsNullOrWhiteSpace(idempotencyKey))
            return null;

        lock (_lock)
        {
            var compositeKey = $"{learnerId}:{idempotencyKey}";
            _idempotencyCache.TryGetValue(compositeKey, out var cached);
            return cached;
        }
    }

    public void CacheIdempotentResponse(string learnerId, string idempotencyKey, AiCompletionResponseDto response)
    {
        if (string.IsNullOrWhiteSpace(learnerId) || string.IsNullOrWhiteSpace(idempotencyKey))
            return;

        lock (_lock)
        {
            var compositeKey = $"{learnerId}:{idempotencyKey}";
            _idempotencyCache[compositeKey] = response;
        }
    }

    public string RecordReconciliationException(string requestId, string learnerId, string modelId, string errorMessage)
    {
        lock (_lock)
        {
            var excId = $"exc_cs_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{Random.Shared.Next(100, 999)}";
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

            // Record in usage ledger with UNKNOWN_OUTCOME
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

    public int CleanupOrphanedReservations(TimeSpan maxAge)
    {
        lock (_lock)
        {
            var cutoff = DateTime.UtcNow - maxAge;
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
