namespace LampOfWisdom.DatabaseBackup;

public interface IBackupStore : IDisposable
{
    Task UploadAsync(string key, string filePath, CancellationToken cancellationToken);

    Task<(long Length, string Sha256)> VerifyAsync(
        string key,
        CancellationToken cancellationToken);

    Task DownloadAsync(
        string key,
        string destinationPath,
        CancellationToken cancellationToken);

    Task PromoteAsync(
        string pendingKey,
        string verifiedKey,
        string localFilePath,
        long expectedLength,
        string expectedSha256,
        CancellationToken cancellationToken);
}

public sealed class BackupIntegrityException(string message) : Exception(message);

public sealed class BackupTransportException(string message, Exception? innerException = null)
    : IOException(message, innerException);

public static class BackupObjectVerifier
{
    public static void AssertMatches(
        long expectedLength,
        string expectedSha256,
        long actualLength,
        string actualSha256)
    {
        if (expectedLength != actualLength ||
            !System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString(expectedSha256),
                Convert.FromHexString(actualSha256)))
        {
            throw new BackupIntegrityException("Backup object failed byte verification.");
        }
    }
}
