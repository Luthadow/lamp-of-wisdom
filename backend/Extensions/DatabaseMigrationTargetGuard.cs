using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Npgsql;

namespace LampOfWisdom.Backend.Extensions;

internal static class DatabaseMigrationTargetGuard
{
    public const string ExpectedDatabaseVariable = "LAMP_EXPECTED_DATABASE";
    public const string AuthorizedDatabase = "lamp_staging_migration_test_20261229";

    public static string VerifyConfiguredTarget(
        string connectionString,
        string? expectedDatabase)
    {
        if (!string.Equals(expectedDatabase, AuthorizedDatabase, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"{ExpectedDatabaseVariable} must explicitly name the authorized migration-test database.");
        }

        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        if (!string.Equals(builder.Database, expectedDatabase, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "The configured PostgreSQL database does not match the explicitly expected migration target.");
        }

        return builder.ConnectionString;
    }

    public static async Task VerifyActiveDatabaseAsync(
        string connectionString,
        string expectedDatabase,
        CancellationToken cancellationToken = default)
    {
        VerifyConfiguredTarget(connectionString, expectedDatabase);

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand("SELECT current_database();", connection);
        var actualDatabase = (string?)await command.ExecuteScalarAsync(cancellationToken);
        VerifyActiveDatabase(expectedDatabase, actualDatabase);
    }

    public static void VerifyActiveDatabase(string expectedDatabase, string? actualDatabase)
    {
        if (!string.Equals(expectedDatabase, AuthorizedDatabase, StringComparison.Ordinal) ||
            !string.Equals(actualDatabase, expectedDatabase, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "The active PostgreSQL database does not match the explicitly expected migration target.");
        }
    }
}

internal sealed class DatabaseMigrationTargetInterceptor(string expectedDatabase) : DbConnectionInterceptor
{
    public override InterceptionResult ConnectionOpening(
        DbConnection connection,
        ConnectionEventData eventData,
        InterceptionResult result)
    {
        VerifyConnectionTarget(connection);
        return result;
    }

    public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
        DbConnection connection,
        ConnectionEventData eventData,
        InterceptionResult result,
        CancellationToken cancellationToken = default)
    {
        VerifyConnectionTarget(connection);
        return ValueTask.FromResult(result);
    }

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        VerifyCurrentDatabase(connection);
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection,
        ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        await VerifyCurrentDatabaseAsync(connection, cancellationToken);
    }

    private void VerifyConnectionTarget(DbConnection connection)
    {
        DatabaseMigrationTargetGuard.VerifyConfiguredTarget(
            connection.ConnectionString,
            expectedDatabase);
    }

    private void VerifyCurrentDatabase(DbConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT current_database();";
        var actualDatabase = (string?)command.ExecuteScalar();
        DatabaseMigrationTargetGuard.VerifyActiveDatabase(expectedDatabase, actualDatabase);
    }

    private async Task VerifyCurrentDatabaseAsync(
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT current_database();";
        var actualDatabase = (string?)await command.ExecuteScalarAsync(cancellationToken);
        DatabaseMigrationTargetGuard.VerifyActiveDatabase(expectedDatabase, actualDatabase);
    }
}
