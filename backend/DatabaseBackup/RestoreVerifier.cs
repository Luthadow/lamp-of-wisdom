using System.Text.Json;
using Npgsql;

namespace LampOfWisdom.DatabaseBackup;

public sealed class RestoreVerifier(
    BackupConfiguration configuration,
    IBackupStore store,
    ValidatedRestoreDestination destination)
{
    public async Task RunAsync(string backupId, CancellationToken cancellationToken)
    {
        if (!BackupIdentifiers.IsValid(backupId))
        {
            throw new ArgumentException("Backup identifier is invalid.", nameof(backupId));
        }

        destination.ThrowIfInvalid();
        var identityFile = configuration.AgeIdentityFile;
        if (string.IsNullOrWhiteSpace(identityFile) || !File.Exists(identityFile))
        {
            throw new InvalidOperationException("An offline age identity file is required for restore verification.");
        }

        var restoreConnectionString = configuration.RestoreConnectionString;
        if (string.IsNullOrWhiteSpace(restoreConnectionString))
        {
            throw new InvalidOperationException("BACKUP_VERIFY_CONNECTION_STRING is required for restore verification.");
        }

        var target = destination.Target;
        var pgRestoreMajor = await ExternalTools.GetPgRestoreMajorVersionAsync(cancellationToken);
        var directory = Path.Combine(
            Path.GetTempPath(),
            "lamp-wisdom-restore-verification",
            $"{backupId}_{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var encryptedDumpPath = Path.Combine(directory, $"{backupId}.dump.age");
        var encryptedManifestPath = Path.Combine(directory, $"{backupId}.manifest.age");

        try
        {
            await store.DownloadAsync($"verified/{backupId}.manifest.age", encryptedManifestPath, cancellationToken);
            var manifestBytes = await ExternalTools.DecryptManifestAsync(
                encryptedManifestPath,
                identityFile,
                cancellationToken);
            var manifest = BackupManifest.Deserialize(manifestBytes);
            if (manifest.BackupId != backupId ||
                manifest.FormatVersion is not (1 or 2))
            {
                throw new InvalidDataException("Backup manifest identity or format is invalid.");
            }

            long? legacySizeEstimate = null;
            if (manifest.FormatVersion == 1)
            {
                if (!string.Equals(
                        Environment.GetEnvironmentVariable("RESTORE_LEGACY_FORMAT1_ENABLED"),
                        "true",
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "Format-1 restore requires explicit RESTORE_LEGACY_FORMAT1_ENABLED=true.");
                }

                legacySizeEstimate = RequiredPositiveLong("RESTORE_LEGACY_DATABASE_SIZE_ESTIMATE_BYTES");
            }
            var estimatedDatabaseBytes = manifest.ResolveDatabaseSizeEstimate(legacySizeEstimate);

            var targetCapacityBytes = RequiredPositiveLong("RESTORE_TARGET_CAPACITY_BYTES");
            var manifestInfo = new FileInfo(encryptedManifestPath);
            var scratchCapacityBytes = new DriveInfo(Path.GetPathRoot(directory)!).AvailableFreeSpace;
            _ = RestoreCapacityGuard.Validate(
                estimatedDatabaseBytes,
                manifest.EncryptedBackupBytes,
                manifestInfo.Length,
                targetCapacityBytes,
                scratchCapacityBytes);

            await using (var targetConnection = new NpgsqlConnection(target.ConnectionString))
            {
                await targetConnection.OpenAsync(cancellationToken);
                var serverVersionNumber = Convert.ToInt32(
                    await new NpgsqlCommand("SHOW server_version_num", targetConnection)
                        .ExecuteScalarAsync(cancellationToken));
                var targetMajorVersion = serverVersionNumber / 10_000;
                PostgreSqlVersionGuard.ValidateRestoreVersions(
                    pgRestoreMajor,
                    manifest.PostgreSqlMajorVersion,
                    targetMajorVersion);

                var existing = await PostgresSnapshot.CaptureInventoryAsync(
                    targetConnection,
                    transaction: null,
                    cancellationToken);
                if (existing.Tables.Count != 0 || existing.Sequences.Count != 0)
                {
                    throw new InvalidOperationException(
                        "Restore target is not empty. No tables or sequences were changed.");
                }
            }

            await store.DownloadAsync($"verified/{backupId}.dump.age", encryptedDumpPath, cancellationToken);
            var encryptedInfo = new FileInfo(encryptedDumpPath);
            var encryptedSha256 = await ExternalTools.HashFileAsync(encryptedDumpPath, cancellationToken);
            BackupObjectVerifier.AssertMatches(
                manifest.EncryptedBackupBytes,
                manifest.EncryptedBackupSha256,
                encryptedInfo.Length,
                encryptedSha256);

            await ExternalTools.RestoreArchiveAsync(
                encryptedDumpPath,
                identityFile,
                target,
                cancellationToken);

            await using var restoredConnection = new NpgsqlConnection(target.ConnectionString);
            await restoredConnection.OpenAsync(cancellationToken);
            var restored = await PostgresSnapshot.CaptureInventoryAsync(
                restoredConnection,
                transaction: null,
                cancellationToken);
            if (!InventoryMatches(manifest.Inventory, restored))
            {
                throw new InvalidDataException(
                    "Restored database inventory does not match the encrypted backup manifest.");
            }

            Console.WriteLine(JsonSerializer.Serialize(new
            {
                status = "restore-verified",
                backupId,
                postgreSqlMajorVersion = manifest.PostgreSqlMajorVersion,
                restoredTableCount = restored.Tables.Count,
                restoredSequenceCount = restored.Sequences.Count,
                restoredIndexCount = restored.Indexes.Count,
                restoredConstraintCount = restored.Constraints.Count,
                restoredTableRowCountEntries = restored.TableRowCounts.Count,
                targetDatabase = target.Database
            }));
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    private static bool InventoryMatches(DatabaseInventory expected, DatabaseInventory actual) =>
        expected.Schemas.SequenceEqual(actual.Schemas, StringComparer.Ordinal) &&
        expected.Tables.SequenceEqual(actual.Tables, StringComparer.Ordinal) &&
        expected.Sequences.SequenceEqual(actual.Sequences, StringComparer.Ordinal) &&
        expected.Indexes.SequenceEqual(actual.Indexes, StringComparer.Ordinal) &&
        expected.Constraints.SequenceEqual(actual.Constraints, StringComparer.Ordinal) &&
        expected.TableRowCounts.Count == actual.TableRowCounts.Count &&
        expected.TableRowCounts.All(pair =>
            actual.TableRowCounts.TryGetValue(pair.Key, out var count) && count == pair.Value);

    private static long RequiredPositiveLong(string name)
    {
        if (!long.TryParse(Environment.GetEnvironmentVariable(name), out var value) || value <= 0)
        {
            throw new InvalidOperationException($"{name} must contain a positive byte count.");
        }

        return value;
    }
}
