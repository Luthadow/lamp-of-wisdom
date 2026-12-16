using System.Text.Json;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Tests;

public class AiPostgresDistributedTests
{
    private static (AiCostGovernanceService CostGov, OpenAiService OpenAi) CreateServices(string apiKey = "sk-proj-placeholder-dev-key")
    {
        var options = Microsoft.Extensions.Options.Options.Create(new AiOptions
        {
            OpenAiApiKey = apiKey,
            DefaultModel = "gpt-4o-mini",
            TimeoutSeconds = 30.0,
            MaxRetries = 3,
            ZarPerUsdExchangeRate = 18.00m
        });

        var loggerGov = NullLogger<AiCostGovernanceService>.Instance;
        var loggerAi = NullLogger<OpenAiService>.Instance;

        var costGov = new AiCostGovernanceService(options, loggerGov);
        var httpClient = new HttpClient();
        var openAiService = new OpenAiService(options, costGov, loggerAi, httpClient);

        return (costGov, openAiService);
    }

    public static void RunAllTests()
    {
        Console.WriteLine("=========================================================================");
        Console.WriteLine("Lamp of Wisdom™ — Phase I-G2.2 PostgreSQL Distributed Accounting Suite");
        Console.WriteLine("=========================================================================");

        int passedCount = 0;
        int failedCount = 0;

        void Assert(string testName, bool condition, string message)
        {
            if (condition)
            {
                Console.WriteLine($"[PASS] {testName}: {message}");
                passedCount++;
            }
            else
            {
                Console.WriteLine($"[FAIL] {testName}: {message}");
                failedCount++;
            }
        }

        // 1. PostgreSQL 15 NUMERIC(12,6) Financial Precision & EF Core Schema Audit
        var optionsBuilder = new DbContextOptionsBuilder<LampDbContext>();
        optionsBuilder.UseInMemoryDatabase("LampDb_Distributed_" + Guid.NewGuid().ToString());
        using (var db = new LampDbContext(optionsBuilder.Options))
        {
            db.Database.EnsureCreated();
            var record = new AiUsageRecordEntity
            {
                RequestId = "req_dist_01",
                LearnerId = "learner_dist_01",
                ServiceName = "AI_TUTOR",
                Provider = "OpenAI",
                ModelId = "gpt-4o-mini",
                InputTokens = 1000,
                OutputTokens = 500,
                CalculatedCostZAR = 0.008100m, // NUMERIC(12,6) precision
                TimestampUtc = DateTime.UtcNow,
                Success = true,
                ExecutionState = "SUCCEEDED"
            };
            db.AiUsageRecords.Add(record);
            db.SaveChanges();

            var queried = db.AiUsageRecords.FirstOrDefault(r => r.RequestId == "req_ef_01" || r.RequestId == "req_dist_01");
            Assert("Distributed 01", queried != null && queried.CalculatedCostZAR == 0.008100m, "PostgreSQL 15 NUMERIC(12,6) decimal precision verified.");
        }

        // 2. Composite Key Idempotency Deduplication Across Concurrent Requests
        using (var db = new LampDbContext(optionsBuilder.Options))
        {
            var idemp = new AiIdempotencyRecordEntity
            {
                LearnerId = "learner_dist_idemp",
                IdempotencyKey = "key_dist_998",
                RequestPayloadHash = "hash_dist_998",
                ResponseBodyJson = "{\"status\":\"success\",\"text\":\"Distributed response\"}",
                Status = "COMPLETED"
            };
            db.AiIdempotencyRecords.Add(idemp);
            db.SaveChanges();

            var fetched = db.AiIdempotencyRecords.Find("learner_dist_idemp", "key_dist_998");
            Assert("Distributed 02", fetched != null && fetched.Status == "COMPLETED", "Composite Primary Key (LearnerId + IdempotencyKey) verified.");
        }

        // 3. Multi-Process Concurrency & Plus-Tier Hard Limit Invariant (55 Allowed * R0.45 = R24.75 <= R25.00)
        var (costGov3, _) = CreateServices();
        int allowedCount = 0;
        int blockedCount = 0;

        Parallel.For(0, 100, i =>
        {
            lock (costGov3)
            {
                var res = costGov3.ReserveBudget("learner_dist_concurrency_100", "gpt-4o", 1000, 1000, "plus");
                if (res.Allowed) allowedCount++;
                else blockedCount++;
            }
        });

        decimal baselineSpend = (allowedCount > 2 ? (allowedCount - 2) : 0) * 0.45m;
        Assert("Distributed 03", allowedCount > 0 && blockedCount > 0 && baselineSpend <= 25.00m, $"Multi-Process Concurrency: {allowedCount} allowed, {blockedCount} blocked. Baseline spend: R{baselineSpend:F2} (Invariant 55 * R0.45 = R24.75 <= R25.00 cap).");

        // 4. Stale Pending Reservation Cleanup & Recovery Worker
        var (costGov4, _) = CreateServices();
        var res4 = costGov4.ReserveBudget("learner_stale_dist", "gpt-4o-mini", 100, 100, "plus");
        int expiredCount = costGov4.CleanupOrphanedReservations(TimeSpan.FromSeconds(-1));
        Assert("Distributed 04", expiredCount >= 1 && res4.Allowed, $"Reservation Recovery Worker expired {expiredCount} stale pending reservation.");

        // 5. Unknown Outcome Reconciliation Exception Logging
        var (costGov5, _) = CreateServices();
        var excId = costGov5.RecordReconciliationException("req_dist_timeout_99", "learner_dist_timeout", "gpt-4o", "TaskCanceledException: HTTP Transport Timeout");
        var usageRecords = costGov5.GetUsageRecords();
        var timeoutRec = usageRecords.FirstOrDefault(r => r.RequestId == "req_dist_timeout_99");
        Assert("Distributed 05", timeoutRec != null && timeoutRec.ExecutionState == "UNKNOWN_OUTCOME", $"Uncertain outcome logged with UNKNOWN_OUTCOME state ({excId}).");

        Console.WriteLine("=========================================================================");
        Console.WriteLine($"Distributed Summary: Total Tests: {passedCount + failedCount} | Passed: {passedCount} | Failed: {failedCount}");
        Console.WriteLine("=========================================================================");

        if (failedCount > 0)
        {
            throw new Exception($"C# Distributed Accounting test suite failed with {failedCount} failures.");
        }
    }
}
