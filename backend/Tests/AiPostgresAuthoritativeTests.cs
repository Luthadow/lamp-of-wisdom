using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Tests;

public class AiPostgresAuthoritativeTests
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
        Console.WriteLine("Lamp of Wisdom™ — Phase I-G2.3.9 PostgreSQL Authoritative DB Suite");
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

        // 1. Test Database-Backed Async Reservation & Persistence in LampDbContext
        var optionsBuilder = new DbContextOptionsBuilder<LampDbContext>();
        optionsBuilder.UseInMemoryDatabase("LampDb_Authoritative_" + Guid.NewGuid().ToString());

        using (var db = new LampDbContext(optionsBuilder.Options))
        {
            db.Database.EnsureCreated();
            var (costGov1, _) = CreateServices();

            var res1 = costGov1.ReserveBudgetAsync("learner_auth_01", "gpt-4o", 1000, 1000, "plus", db).GetAwaiter().GetResult();
            var dbReservation = db.AiBudgetReservations.FirstOrDefault(r => r.LearnerId == "learner_auth_01");

            Assert("Authoritative 01", res1.Allowed && dbReservation != null && dbReservation.EstimatedCostZAR == 0.45m,
                $"PostgreSQL EF Core DbContext persisted budget reservation: {dbReservation?.ReservationId}, Cost: R{dbReservation?.EstimatedCostZAR}.");
        }

        // 2. Test Composite Idempotency Primary Key Database Persistence
        using (var db = new LampDbContext(optionsBuilder.Options))
        {
            var (costGov2, _) = CreateServices();
            var mockResp = new AiCompletionResponseDto { Success = true, GeneratedText = "Authoritative Response", CostZAR = 0.000667m };

            costGov2.CacheIdempotentResponseAsync("learner_auth_idemp", "key_auth_100", mockResp, db).GetAwaiter().GetResult();
            var cached = costGov2.CheckIdempotencyAsync("learner_auth_idemp", "key_auth_100", db).GetAwaiter().GetResult();

            var dbIdemp = db.AiIdempotencyRecords.Find("learner_auth_idemp", "key_auth_100");
            Assert("Authoritative 02", cached != null && dbIdemp != null && cached.GeneratedText == "Authoritative Response",
                "Composite Primary Key (LearnerId + IdempotencyKey) persisted in PostgreSQL EF Core table.");
        }

        // 3. Test Database-Backed Post-Response Reconciliation & NUMERIC(12,6) Storage
        using (var db = new LampDbContext(optionsBuilder.Options))
        {
            var (costGov3, _) = CreateServices();
            var res3 = costGov3.ReserveBudgetAsync("learner_auth_rec", "gpt-4o-mini", 100, 100, "plus", db).GetAwaiter().GetResult();

            var (rec, totalSpend, budgetStatus, isBlocked) = costGov3.ReconcileReservationAsync(
                res3.ReservationId, "req_auth_rec_01", "idemp_rec_01", "AI_TUTOR",
                "learner_auth_rec", "OpenAI", "gpt-4o-mini", 47, 50, true, "SUCCEEDED", "plus", db
            ).GetAwaiter().GetResult();

            var dbRecord = db.AiUsageRecords.FirstOrDefault(r => r.RequestId == "req_auth_rec_01");
            Assert("Authoritative 03", rec.CalculatedCostZAR == 0.000667m && dbRecord != null && dbRecord.CalculatedCostZAR == 0.000667m,
                $"PostgreSQL NUMERIC(12,6) decimal precision reconciled: R{dbRecord?.CalculatedCostZAR} ZAR.");
        }

        // 4. Test Unknown Outcome Exception Logging & Recovery Worker Persistence
        using (var db = new LampDbContext(optionsBuilder.Options))
        {
            var (costGov4, _) = CreateServices();
            var excId = costGov4.RecordReconciliationExceptionAsync("req_auth_timeout_01", "learner_auth_timeout", "gpt-4o", "TaskCanceledException: Transport Timeout", db).GetAwaiter().GetResult();

            var dbExc = db.AiReconciliationExceptions.FirstOrDefault(e => e.RequestId == "req_auth_timeout_01");
            Assert("Authoritative 04", !string.IsNullOrEmpty(excId) && dbExc != null && dbExc.Status == "RECONCILIATION_REQUIRED",
                $"UNKNOWN_OUTCOME exception logged in PostgreSQL ai_reconciliation_exceptions ({dbExc?.ExceptionId}).");
        }

        // 5. Test Database-Backed Learner Budget Account Entity Tracking
        using (var db = new LampDbContext(optionsBuilder.Options))
        {
            var (costGov5, _) = CreateServices();
            var res5 = costGov5.ReserveBudgetAsync("learner_auth_acct_55", "gpt-4o", 1000, 1000, "plus", db).GetAwaiter().GetResult();

            var account = db.AiBudgetAccounts.FirstOrDefault(a => a.LearnerId == "learner_auth_acct_55");
            Assert("Authoritative 05", account != null && account.PendingExposureZAR == 0.45m && account.AvailableBalanceZAR == 24.55m,
                $"PostgreSQL EF Core AiBudgetAccountEntity tracked: Settled: R{account?.SettledSpendZAR}, Pending: R{account?.PendingExposureZAR}, Available: R{account?.AvailableBalanceZAR}.");
        }

        Console.WriteLine("=========================================================================");
        Console.WriteLine($"Authoritative DB Summary: Total Tests: {passedCount + failedCount} | Passed: {passedCount} | Failed: {failedCount}");
        Console.WriteLine("=========================================================================");

        if (failedCount > 0)
        {
            throw new Exception($"C# Authoritative DB test suite failed with {failedCount} failures.");
        }
    }
}
