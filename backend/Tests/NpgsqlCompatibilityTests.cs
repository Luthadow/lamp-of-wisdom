using LampOfWisdom.Backend.Data;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Tests;

public static class NpgsqlCompatibilityTests
{
    public static void RunAllTests()
    {
        GeneratedGuidKeysUseUuidV7();
        CollectionMembershipQueriesTranslate();
    }

    private static void GeneratedGuidKeysUseUuidV7()
    {
        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseNpgsql("Host=127.0.0.1;Database=lamp_test;Username=test;Password=test")
            .Options;

        using var db = new LampDbContext(options);
        var entity = new TutorApplicationEntity { ApplicationId = Guid.Empty };
        db.Add(entity);

        Assert(entity.ApplicationId != Guid.Empty, "Npgsql generates a missing Guid primary key.");
        Assert(
            entity.ApplicationId.ToString("N")[12] == '7',
            "Npgsql-generated Guid primary keys use UUIDv7.");
    }

    private static void CollectionMembershipQueriesTranslate()
    {
        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseNpgsql("Host=127.0.0.1;Database=lamp_test;Username=test;Password=test")
            .Options;
        using var db = new LampDbContext(options);

        var applicationIds = new[] { Guid.NewGuid(), Guid.NewGuid() };
        var sql = db.Set<TutorApplicationEntity>()
            .Where(application => applicationIds.Contains(application.ApplicationId))
            .ToQueryString();

        Assert(
            sql.Contains("WHERE", StringComparison.OrdinalIgnoreCase) &&
            sql.Contains("tutor_applications", StringComparison.OrdinalIgnoreCase),
            "Npgsql translates collection membership against the tutor application key.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException($"Npgsql compatibility test failed: {message}");
        }

        Console.WriteLine($"[PASS] {message}");
    }
}
