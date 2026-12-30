using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Extensions;
using Npgsql;

namespace LampOfWisdom.Backend.Tests;

public static class DatabaseConnectionStringTests
{
    public static void RunAllTests()
    {
        PostgreSqlUrisResolveTheirDatabaseAndConnectionFields();
        EncodedComponentsAreDecoded();
        UriValidationFailsClosed();
        QueryParametersAreValidated();
        DirectConnectionStringsArePreserved();
        DesignTimeEnvironmentPrecedenceIsExplicit();
        DesignTimeFactoryRequiresAnExplicitTarget();
        MigrationTargetsMustMatchTheAuthorizedDatabase();
    }

    private static void PostgreSqlUrisResolveTheirDatabaseAndConnectionFields()
    {
        AssertUri(
            "postgres://test-user:test-password@db.example.test/lamp_test?sslmode=require",
            expectedHost: "db.example.test",
            expectedPort: 5432,
            expectedUsername: "test-user",
            expectedPassword: "test-password",
            expectedDatabase: "lamp_test",
            expectedSslMode: SslMode.Require);
        AssertUri(
            "postgresql://test-user:test-password@db.example.test:5544/lamp_test",
            expectedHost: "db.example.test",
            expectedPort: 5544,
            expectedUsername: "test-user",
            expectedPassword: "test-password",
            expectedDatabase: "lamp_test",
            expectedSslMode: SslMode.Require);
    }

    private static void EncodedComponentsAreDecoded()
    {
        AssertUri(
            "postgresql://test%40user:p%3Aa%40ss%2Fword@db.example.test/lamp%20test?sslmode=verify-full",
            expectedHost: "db.example.test",
            expectedPort: 5432,
            expectedUsername: "test@user",
            expectedPassword: "p:a@ss/word",
            expectedDatabase: "lamp test",
            expectedSslMode: SslMode.VerifyFull);
        AssertUri(
            "postgresql://test-user:test-password@db.example.test/lamp%2Ftest",
            expectedHost: "db.example.test",
            expectedPort: 5432,
            expectedUsername: "test-user",
            expectedPassword: "test-password",
            expectedDatabase: "lamp/test",
            expectedSslMode: SslMode.Require);
    }

    private static void UriValidationFailsClosed()
    {
        AssertThrows(
            () => DatabaseConnectionString.FromEnvironment(
                "postgresql://test-user:test-password@db.example.test/"),
            "Missing URI database names are rejected.");
        AssertThrows(
            () => DatabaseConnectionString.FromEnvironment(
                "postgresql://test-user@db.example.test/lamp_test"),
            "Missing URI passwords are rejected.");
        AssertThrows(
            () => DatabaseConnectionString.FromEnvironment(
                "postgresql://:test-password@db.example.test/lamp_test"),
            "Missing URI usernames are rejected.");
        AssertThrows(
            () => DatabaseConnectionString.FromEnvironment(
                "postgresql://test-user:test-password@db.example.test:invalid/lamp_test"),
            "Malformed PostgreSQL URIs are rejected.");
        AssertThrows(
            () => DatabaseConnectionString.FromEnvironment(
                "postgresql://test-user:test%2@db.example.test/lamp_test"),
            "Invalid URI percent-encoding is rejected.");
        AssertThrows(
            () => DatabaseConnectionString.FromEnvironment(
                "Host=db.example.test;Username=test-user;Password=test-password"),
            "Direct connection strings without a database are rejected.");
        AssertThrows(
            () => DatabaseConnectionString.FromEnvironment(
                "Host=db.example.test;Database=lamp_test;Username=test-user;UnknownOption=value"),
            "Malformed direct connection strings are rejected.");
    }

    private static void QueryParametersAreValidated()
    {
        AssertThrows(
            () => DatabaseConnectionString.FromEnvironment(
                "postgresql://test-user:test-password@db.example.test/lamp_test?sslmode=require&SSLMode=disable"),
            "Duplicate query parameters are rejected.");
        AssertThrows(
            () => DatabaseConnectionString.FromEnvironment(
                "postgresql://test-user:test-password@db.example.test/lamp_test?sslmode"),
            "Malformed query parameters are rejected.");
        AssertThrows(
            () => DatabaseConnectionString.FromEnvironment(
                "postgresql://test-user:test-password@db.example.test/lamp_test?sslmode=unknown"),
            "Unsupported SSL modes are rejected.");

        var builder = new NpgsqlConnectionStringBuilder(
            DatabaseConnectionString.FromEnvironment(
                "postgresql://test-user:test-password@db.example.test/lamp_test?sslmode=require"));
        Assert(
            builder.Database == "lamp_test" &&
            builder.SslMode == SslMode.Require,
            "The sslmode query value cannot become the database name '=require'.");
    }

    private static void DirectConnectionStringsArePreserved()
    {
        var result = DatabaseConnectionString.FromEnvironment(
            "Host=db.example.test;Port=5433;Database=lamp_test;Username=test-user;Password=test-password;SSL Mode=VerifyFull");
        var builder = new NpgsqlConnectionStringBuilder(result);
        Assert(
            builder.Host == "db.example.test" &&
            builder.Port == 5433 &&
            builder.Database == "lamp_test" &&
            builder.Username == "test-user" &&
            builder.Password == "test-password" &&
            builder.SslMode == SslMode.VerifyFull,
            "Direct Npgsql connection strings retain their configured fields.");
    }

    private static void DesignTimeEnvironmentPrecedenceIsExplicit()
    {
        var selected = LampDbContextFactory.ResolveDatabaseUrl(
            "postgresql://test-user:test-password@127.0.0.1/lamp_staging_migration_test_20261229",
            "Host=127.0.0.1;Database=railway;Username=test",
            "Host=127.0.0.1;Database=lamp_staging_test;Username=test");
        Assert(
            selected?.Contains("/lamp_staging_migration_test_20261229", StringComparison.Ordinal) == true,
            "STAGING_TEST_DATABASE_URL has precedence over DATABASE_URL and the default connection.");

        selected = LampDbContextFactory.ResolveDatabaseUrl(
            null,
            "Host=127.0.0.1;Database=railway;Username=test",
            "Host=127.0.0.1;Database=lamp_staging_test;Username=test");
        Assert(
            selected == "Host=127.0.0.1;Database=railway;Username=test",
            "DATABASE_URL has precedence over the default connection when the test URL is absent.");

        selected = LampDbContextFactory.ResolveDatabaseUrl(
            null,
            null,
            "Host=127.0.0.1;Database=lamp_staging_test;Username=test");
        Assert(
            selected == "Host=127.0.0.1;Database=lamp_staging_test;Username=test",
            "The default connection is used only when both higher-priority variables are absent.");
    }

    private static void DesignTimeFactoryRequiresAnExplicitTarget()
    {
        var names = new[]
        {
            "STAGING_TEST_DATABASE_URL",
            "DATABASE_URL",
            "ConnectionStrings__DefaultConnection",
            DatabaseMigrationTargetGuard.ExpectedDatabaseVariable
        };
        var originalValues = names.ToDictionary(
            name => name,
            Environment.GetEnvironmentVariable,
            StringComparer.Ordinal);

        try
        {
            foreach (var name in names)
            {
                Environment.SetEnvironmentVariable(name, null);
            }

            AssertThrows(
                () => new LampDbContextFactory().CreateDbContext([]),
                "EF design-time operations fail instead of falling back to a default connection.");

            Environment.SetEnvironmentVariable(
                "STAGING_TEST_DATABASE_URL",
                $"Host=127.0.0.1;Database={DatabaseMigrationTargetGuard.AuthorizedDatabase};Username=test-user;Password=test-password");
            AssertThrows(
                () => new LampDbContextFactory().CreateDbContext([]),
                "An explicitly configured connection without an expected database is rejected before opening.");

            Environment.SetEnvironmentVariable(
                DatabaseMigrationTargetGuard.ExpectedDatabaseVariable,
                DatabaseMigrationTargetGuard.AuthorizedDatabase);
            Environment.SetEnvironmentVariable(
                "STAGING_TEST_DATABASE_URL",
                "Host=127.0.0.1;Database=railway;Username=test-user;Password=test-password");
            AssertThrows(
                () => new LampDbContextFactory().CreateDbContext([]),
                "An unexpected parsed target is rejected before opening a connection.");
        }
        finally
        {
            foreach (var name in names)
            {
                Environment.SetEnvironmentVariable(name, originalValues[name]);
            }
        }
    }

    private static void MigrationTargetsMustMatchTheAuthorizedDatabase()
    {
        var target = DatabaseMigrationTargetGuard.AuthorizedDatabase;
        var validConnectionString =
            $"Host=127.0.0.1;Database={target};Username=test-user;Password=test-password";
        Assert(
            new NpgsqlConnectionStringBuilder(
                DatabaseMigrationTargetGuard.VerifyConfiguredTarget(validConnectionString, target)).Database == target,
            "The explicitly authorized database matches the parsed connection target.");
        AssertThrows(
            () => DatabaseMigrationTargetGuard.VerifyConfiguredTarget(validConnectionString, null),
            "An absent expected database name is rejected.");
        AssertThrows(
            () => DatabaseMigrationTargetGuard.VerifyConfiguredTarget(validConnectionString, "railway"),
            "The default railway database is rejected.");
        AssertThrows(
            () => DatabaseMigrationTargetGuard.VerifyConfiguredTarget(validConnectionString, "lamp_staging_test"),
            "The existing staging test database is rejected.");
        AssertThrows(
            () => DatabaseMigrationTargetGuard.VerifyConfiguredTarget(
                "Host=127.0.0.1;Database=lamp_staging_test;Username=test-user",
                target),
            "A parsed connection target that differs from the expected database is rejected.");
        AssertThrows(
            () => DatabaseMigrationTargetGuard.VerifyActiveDatabase(target, "railway"),
            "An active connection selecting the default railway database is rejected.");
        AssertThrows(
            () => DatabaseMigrationTargetGuard.VerifyActiveDatabase(target, "lamp_staging_test"),
            "An active connection selecting the existing staging test database is rejected.");
        DatabaseMigrationTargetGuard.VerifyActiveDatabase(target, target);
        Assert(
            true,
            "The active connection is accepted only when current_database() matches the authorized database.");
    }

    private static void AssertUri(
        string value,
        string expectedHost,
        int expectedPort,
        string expectedUsername,
        string expectedPassword,
        string expectedDatabase,
        SslMode expectedSslMode)
    {
        var builder = new NpgsqlConnectionStringBuilder(DatabaseConnectionString.FromEnvironment(value));
        Assert(
            builder.Host == expectedHost &&
            builder.Port == expectedPort &&
            builder.Username == expectedUsername &&
            builder.Password == expectedPassword &&
            builder.Database == expectedDatabase &&
            builder.SslMode == expectedSslMode,
            "A PostgreSQL URI resolves the expected host, port, credentials, database, and SSL mode.");
    }

    private static void AssertThrows(Action action, string message)
    {
        Assert(Throws(action), message);
    }

    private static bool Throws(Action action)
    {
        try
        {
            action();
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException($"Database connection-string test failed: {message}");
        }

        Console.WriteLine($"[PASS] {message}");
    }
}
