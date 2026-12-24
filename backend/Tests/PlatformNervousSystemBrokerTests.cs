using System.Text.Json;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace LampOfWisdom.Backend.Tests;

public static class PlatformNervousSystemBrokerTests
{
    public static void RunAllTests()
    {
        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"platform-outbox-{Guid.NewGuid():N}")
            .Options;
        using var db = new LampDbContext(options);
        var broker = new PlatformNervousSystemBroker(db, NullLogger<PlatformNervousSystemBroker>.Instance);

        db.ParentLearnerLinks.Add(new ParentLearnerLinkEntity
        {
            ParentId = "parent-test",
            LearnerId = "learner-test",
            Status = "PENDING_VERIFICATION"
        });
        broker.EnqueueEvent("test.event", new { value = "queued" }, "test-correlation");
        db.SaveChanges();

        var queuedEvent = db.OutboxEvents.Single();
        Assert(!queuedEvent.Processed &&
               queuedEvent.Status == OutboxEventStatuses.Pending &&
               queuedEvent.ProcessedAtUtc is null,
            "New outbox events remain pending and share the caller's DbContext commit.");
        Assert(db.ParentLearnerLinks.Count() == 1,
            "The business record and its outbox event persist in the same SaveChanges call.");

        broker.SendNotificationAsync("learner-test", "ACADEMIC", "Queued", "A test notice.")
            .GetAwaiter()
            .GetResult();
        Assert(db.PlatformNotifications.Single().DeliveryStatus == "PENDING",
            "Persisted notifications are not reported as externally delivered.");

        var cyclicPayload = new Dictionary<string, object>();
        cyclicPayload["self"] = cyclicPayload;

        try
        {
            broker.PublishEventAsync("test.invalid", cyclicPayload, "test-correlation")
                .GetAwaiter()
                .GetResult();
            throw new InvalidOperationException("Outbox serialization failures must propagate to the caller.");
        }
        catch (JsonException)
        {
            Console.WriteLine("[PASS] Outbox serialization failures propagate to the caller.");
        }

        Assert(db.OutboxEvents.Count() == 1,
            "A failed event serialization does not create an outbox record.");

        var failingOptions = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"platform-outbox-failure-{Guid.NewGuid():N}")
            .Options;
        using var failingDb = new FailingLampDbContext(failingOptions);
        var failingBroker = new PlatformNervousSystemBroker(
            failingDb,
            NullLogger<PlatformNervousSystemBroker>.Instance);
        try
        {
            failingBroker.PublishEventAsync("test.persistence-failure", new { value = "fail" }, "test-correlation")
                .GetAwaiter()
                .GetResult();
            throw new InvalidOperationException("Outbox persistence failures must propagate to the caller.");
        }
        catch (InvalidOperationException exception) when (exception.Message == "Forced persistence failure.")
        {
            Console.WriteLine("[PASS] Outbox persistence failures propagate to the caller.");
        }
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }

        Console.WriteLine($"[PASS] {message}");
    }

    private sealed class FailingLampDbContext(DbContextOptions<LampDbContext> options) : LampDbContext(options)
    {
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Forced persistence failure.");
    }
}
