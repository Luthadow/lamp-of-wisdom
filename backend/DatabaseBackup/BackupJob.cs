using System.Net.Http.Json;
using System.Text.Json;
using Npgsql;

namespace LampOfWisdom.DatabaseBackup;

public sealed class BackupJob(
    BackupConfiguration configuration,
    IBackupStore store,
    HttpClient httpClient)
{
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var createdAt = DateTimeOffset.UtcNow;
        var backupId = BackupIdentifiers.Create(createdAt);
        var stage = "database-preflight";
        string? temporaryDirectory = null;

        try
        {
            var connection = BackupConfiguration.ParseConnectionString(configuration.DatabaseConnectionString);
            await using var snapshot = await PostgresSnapshot.OpenAsync(connection.ConnectionString, cancellationToken);
            if (snapshot is null)
            {
                Console.WriteLine(JsonSerializer.Serialize(new
                {
                    status = "skipped",
                    reason = "another backup holds the advisory lock"
                }));
                return 0;
            }

            var pgDumpMajor = await ExternalTools.GetPgDumpMajorVersionAsync(cancellationToken);
            PostgreSqlVersionGuard.ValidateBackupClient(
                pgDumpMajor,
                snapshot.ServerMajorVersion,
                configuration.ExpectedPostgresClientMajor);

            temporaryDirectory = Path.Combine(Path.GetTempPath(), "lamp-wisdom-database-backup", backupId);
            Directory.CreateDirectory(temporaryDirectory);
            var encryptedDumpPath = Path.Combine(temporaryDirectory, $"{backupId}.dump.age");
            var encryptedManifestPath = Path.Combine(temporaryDirectory, $"{backupId}.manifest.age");

            stage = "dump-and-encrypt";
            await ExternalTools.EncryptDumpAsync(
                connection,
                snapshot.ExportedSnapshot,
                configuration.AgeRecipient,
                encryptedDumpPath,
                cancellationToken);

            stage = "verify-local-artifact";
            var dumpInfo = new FileInfo(encryptedDumpPath);
            var dumpSha256 = await ExternalTools.HashFileAsync(encryptedDumpPath, cancellationToken);
            var manifest = new BackupManifest(
                FormatVersion: 2,
                BackupId: backupId,
                CreatedAtUtc: createdAt,
                PostgreSqlMajorVersion: snapshot.ServerMajorVersion,
                PgDumpMajorVersion: pgDumpMajor,
                RetentionDays: configuration.RetentionDays,
                EncryptedBackupBytes: dumpInfo.Length,
                EncryptedBackupSha256: dumpSha256,
                Inventory: snapshot.Inventory);

            stage = "manifest-encryption";
            await ExternalTools.EncryptBytesAsync(
                manifest.Serialize(),
                configuration.AgeRecipient,
                encryptedManifestPath,
                cancellationToken);

            var pendingBackupKey = $"pending/{backupId}.dump.age";
            var pendingManifestKey = $"pending/{backupId}.manifest.age";
            var verifiedBackupKey = $"verified/{backupId}.dump.age";
            var verifiedManifestKey = $"verified/{backupId}.manifest.age";

            stage = "upload-pending";
            await store.UploadAsync(pendingBackupKey, encryptedDumpPath, cancellationToken);
            await VerifyRemoteObjectAsync(pendingBackupKey, dumpInfo.Length, dumpSha256, cancellationToken);
            await store.UploadAsync(pendingManifestKey, encryptedManifestPath, cancellationToken);
            var manifestInfo = new FileInfo(encryptedManifestPath);
            var manifestSha256 = await ExternalTools.HashFileAsync(encryptedManifestPath, cancellationToken);
            await VerifyRemoteObjectAsync(
                pendingManifestKey,
                manifestInfo.Length,
                manifestSha256,
                cancellationToken);

            stage = "publish-verified";
            await store.PromoteAsync(
                pendingBackupKey,
                verifiedBackupKey,
                encryptedDumpPath,
                dumpInfo.Length,
                dumpSha256,
                cancellationToken);
            await VerifyRemoteObjectAsync(verifiedBackupKey, dumpInfo.Length, dumpSha256, cancellationToken);
            await store.PromoteAsync(
                pendingManifestKey,
                verifiedManifestKey,
                encryptedManifestPath,
                manifestInfo.Length,
                manifestSha256,
                cancellationToken);
            await VerifyRemoteObjectAsync(
                verifiedManifestKey,
                manifestInfo.Length,
                manifestSha256,
                cancellationToken);

            Console.WriteLine(JsonSerializer.Serialize(new
            {
                status = "verified",
                backupId,
                createdAtUtc = createdAt,
                postgreSqlMajorVersion = snapshot.ServerMajorVersion,
                pgDumpMajorVersion = pgDumpMajor,
                encryptedBytes = dumpInfo.Length,
                sha256 = dumpSha256,
                retentionDays = configuration.RetentionDays
            }));
            return 0;
        }
        catch (Exception exception)
        {
            var alertSent = await SendFailureAlertAsync(backupId, stage, exception, cancellationToken);
            Console.Error.WriteLine(JsonSerializer.Serialize(new
            {
                status = "failed",
                backupId,
                stage,
                errorType = exception.GetType().Name,
                failureAlertSent = alertSent
            }));
            return 1;
        }
        finally
        {
            if (temporaryDirectory is not null && Directory.Exists(temporaryDirectory))
            {
                Directory.Delete(temporaryDirectory, recursive: true);
            }
        }
    }

    private async Task VerifyRemoteObjectAsync(
        string objectKey,
        long expectedLength,
        string expectedSha256,
        CancellationToken cancellationToken)
    {
        var actual = await store.VerifyAsync(objectKey, cancellationToken);
        BackupObjectVerifier.AssertMatches(expectedLength, expectedSha256, actual.Length, actual.Sha256);
    }

    private async Task<bool> SendFailureAlertAsync(
        string backupId,
        string stage,
        Exception exception,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await httpClient.PostAsJsonAsync(
                configuration.AlertWebhookUrl,
                new
                {
                    eventType = "database_backup_failed",
                    backupId,
                    stage,
                    errorType = exception.GetType().Name,
                    occurredAtUtc = DateTimeOffset.UtcNow
                },
                cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
