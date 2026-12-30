using LampOfWisdom.Backend.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LampOfWisdom.Backend.Data;

public sealed class LampDbContextFactory : IDesignTimeDbContextFactory<LampDbContext>
{
    public LampDbContext CreateDbContext(string[] args)
    {
        var databaseUrl = ResolveDatabaseUrl(
            Environment.GetEnvironmentVariable("STAGING_TEST_DATABASE_URL"),
            Environment.GetEnvironmentVariable("DATABASE_URL"),
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection"));
        if (string.IsNullOrWhiteSpace(databaseUrl))
        {
            throw new InvalidOperationException(
                "An explicit PostgreSQL connection target is required for EF design-time operations.");
        }

        var connectionString = DatabaseConnectionString.FromEnvironment(databaseUrl);
        var expectedDatabase = Environment.GetEnvironmentVariable(
            DatabaseMigrationTargetGuard.ExpectedDatabaseVariable) ?? string.Empty;
        DatabaseMigrationTargetGuard.VerifyActiveDatabaseAsync(
                connectionString,
                expectedDatabase)
            .GetAwaiter()
            .GetResult();

        var optionsBuilder = new DbContextOptionsBuilder<LampDbContext>();
        optionsBuilder.UseNpgsql(connectionString);
        optionsBuilder.AddInterceptors(
            new DatabaseMigrationTargetInterceptor(expectedDatabase));

        return new LampDbContext(optionsBuilder.Options);
    }

    internal static string? ResolveDatabaseUrl(
        string? stagingTestDatabaseUrl,
        string? databaseUrl,
        string? defaultConnectionString) =>
        !string.IsNullOrWhiteSpace(stagingTestDatabaseUrl)
            ? stagingTestDatabaseUrl
            : !string.IsNullOrWhiteSpace(databaseUrl)
                ? databaseUrl
                : defaultConnectionString;
}
