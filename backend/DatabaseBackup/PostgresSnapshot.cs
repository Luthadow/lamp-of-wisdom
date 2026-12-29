using System.Data;
using Npgsql;

namespace LampOfWisdom.DatabaseBackup;

public sealed class PostgresSnapshot : IAsyncDisposable
{
    private const int AdvisoryLockClass = 0x4C4F57;
    private const int AdvisoryLockObject = 1;
    private readonly NpgsqlConnection _connection;
    private readonly NpgsqlTransaction _transaction;
    private bool _disposed;

    private PostgresSnapshot(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        string exportedSnapshot,
        int serverMajorVersion,
        DatabaseInventory inventory)
    {
        _connection = connection;
        _transaction = transaction;
        ExportedSnapshot = exportedSnapshot;
        ServerMajorVersion = serverMajorVersion;
        Inventory = inventory;
    }

    public string ExportedSnapshot { get; }
    public int ServerMajorVersion { get; }
    public DatabaseInventory Inventory { get; }

    public static async Task<PostgresSnapshot?> OpenAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        var connection = new NpgsqlConnection(connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);
            await using (var lockCommand = new NpgsqlCommand(
                "SELECT pg_try_advisory_lock(@class_id, @object_id)",
                connection))
            {
                lockCommand.Parameters.AddWithValue("class_id", AdvisoryLockClass);
                lockCommand.Parameters.AddWithValue("object_id", AdvisoryLockObject);
                if (!Convert.ToBoolean(await lockCommand.ExecuteScalarAsync(cancellationToken)))
                {
                    await connection.DisposeAsync();
                    return null;
                }
            }

            var serverVersion = Convert.ToInt32(
                await new NpgsqlCommand("SHOW server_version_num", connection)
                    .ExecuteScalarAsync(cancellationToken));
            var transaction = await connection.BeginTransactionAsync(
                IsolationLevel.RepeatableRead,
                cancellationToken);

            try
            {
                await using (var readOnlyCommand = new NpgsqlCommand("SET TRANSACTION READ ONLY", connection, transaction))
                {
                    await readOnlyCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                var snapshot = (string?)await new NpgsqlCommand(
                    "SELECT pg_export_snapshot()",
                    connection,
                    transaction).ExecuteScalarAsync(cancellationToken);
                if (string.IsNullOrWhiteSpace(snapshot))
                {
                    throw new InvalidOperationException("PostgreSQL did not provide an exported snapshot.");
                }

                var inventory = await CaptureInventoryAsync(connection, transaction, cancellationToken);
                var databaseBytes = Convert.ToInt64(
                    await new NpgsqlCommand(
                        "SELECT pg_database_size(current_database())",
                        connection,
                        transaction).ExecuteScalarAsync(cancellationToken));
                inventory = inventory with { EstimatedDatabaseBytes = databaseBytes };
                return new PostgresSnapshot(
                    connection,
                    transaction,
                    snapshot,
                    serverVersion / 10_000,
                    inventory);
            }
            catch
            {
                await transaction.DisposeAsync();
                throw;
            }
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        try
        {
            await _transaction.DisposeAsync();
            await using var unlock = new NpgsqlCommand(
                "SELECT pg_advisory_unlock(@class_id, @object_id)",
                _connection);
            unlock.Parameters.AddWithValue("class_id", AdvisoryLockClass);
            unlock.Parameters.AddWithValue("object_id", AdvisoryLockObject);
            await unlock.ExecuteNonQueryAsync();
        }
        finally
        {
            await _connection.DisposeAsync();
        }
    }

    public static async Task<DatabaseInventory> CaptureInventoryAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction? transaction,
        CancellationToken cancellationToken)
    {
        var schemas = await ReadNamesAsync(
            connection,
            transaction,
            """
            SELECT nspname
            FROM pg_namespace
            WHERE nspname <> 'information_schema'
              AND nspname NOT LIKE 'pg_%'
            ORDER BY nspname
            """,
            cancellationToken);

        var tableNames = await ReadNamesAsync(
            connection,
            transaction,
            """
            SELECT n.nspname || '.' || c.relname
            FROM pg_class c
            JOIN pg_namespace n ON n.oid = c.relnamespace
            WHERE c.relkind IN ('r', 'p')
              AND n.nspname <> 'information_schema'
              AND n.nspname NOT LIKE 'pg_%'
            ORDER BY n.nspname, c.relname
            """,
            cancellationToken);

        var sequences = await ReadNamesAsync(
            connection,
            transaction,
            """
            SELECT n.nspname || '.' || c.relname
            FROM pg_class c
            JOIN pg_namespace n ON n.oid = c.relnamespace
            WHERE c.relkind = 'S'
              AND n.nspname <> 'information_schema'
              AND n.nspname NOT LIKE 'pg_%'
            ORDER BY n.nspname, c.relname
            """,
            cancellationToken);

        var indexes = await ReadNamesAsync(
            connection,
            transaction,
            """
            SELECT n.nspname || '.' || c.relname
            FROM pg_class c
            JOIN pg_namespace n ON n.oid = c.relnamespace
            WHERE c.relkind IN ('i', 'I')
              AND n.nspname <> 'information_schema'
              AND n.nspname NOT LIKE 'pg_%'
            ORDER BY n.nspname, c.relname
            """,
            cancellationToken);

        var constraints = await ReadNamesAsync(
            connection,
            transaction,
            """
            SELECT n.nspname || '.' || t.relname || '.' || c.conname
            FROM pg_constraint c
            JOIN pg_class t ON t.oid = c.conrelid
            JOIN pg_namespace n ON n.oid = t.relnamespace
            WHERE n.nspname <> 'information_schema'
              AND n.nspname NOT LIKE 'pg_%'
            ORDER BY n.nspname, t.relname, c.conname
            """,
            cancellationToken);

        var counts = new SortedDictionary<string, long>(StringComparer.Ordinal);
        foreach (var table in await ReadTableNamesAsync(connection, transaction, cancellationToken))
        {
            var quotedName = $"{QuoteIdentifier(table.Schema)}.{QuoteIdentifier(table.Name)}";
            await using var countCommand = new NpgsqlCommand($"SELECT COUNT(*) FROM {quotedName}", connection, transaction);
            counts[$"{table.Schema}.{table.Name}"] =
                Convert.ToInt64(await countCommand.ExecuteScalarAsync(cancellationToken));
        }

        return new DatabaseInventory(schemas, tableNames, sequences, indexes, constraints, counts);
    }

    private static async Task<IReadOnlyList<string>> ReadNamesAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction? transaction,
        string sql,
        CancellationToken cancellationToken)
    {
        var names = new List<string>();
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            names.Add(reader.GetString(0));
        }

        return names;
    }

    private static async Task<IReadOnlyList<(string Schema, string Name)>> ReadTableNamesAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction? transaction,
        CancellationToken cancellationToken)
    {
        var tables = new List<(string Schema, string Name)>();
        await using var command = new NpgsqlCommand(
            """
            SELECT n.nspname, c.relname
            FROM pg_class c
            JOIN pg_namespace n ON n.oid = c.relnamespace
            WHERE c.relkind IN ('r', 'p')
              AND n.nspname <> 'information_schema'
              AND n.nspname NOT LIKE 'pg_%'
            ORDER BY n.nspname, c.relname
            """,
            connection,
            transaction);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            tables.Add((reader.GetString(0), reader.GetString(1)));
        }

        return tables;
    }

    private static string QuoteIdentifier(string value) =>
        $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
}
