namespace LampOfWisdom.DatabaseBackup;

public sealed class InsufficientRestoreCapacityException(string message) : Exception(message);

public static class RestoreCapacityGuard
{
    private const decimal TargetExpansionFactor = 1.5m;

    public static (long TargetRequiredBytes, long ScratchRequiredBytes) Validate(
        long estimatedDatabaseBytes,
        long encryptedDumpBytes,
        long encryptedManifestBytes,
        long availableTargetBytes,
        long availableScratchBytes,
        long scratchSafetyMarginBytes = 100 * 1024 * 1024)
    {
        if (estimatedDatabaseBytes <= 0 ||
            encryptedDumpBytes <= 0 ||
            encryptedManifestBytes <= 0 ||
            availableTargetBytes < 0 ||
            availableScratchBytes < 0 ||
            scratchSafetyMarginBytes < 0)
        {
            throw new InvalidOperationException("Restore capacity measurements must be positive and complete.");
        }

        var targetRequired = checked((long)Math.Ceiling(
            estimatedDatabaseBytes * TargetExpansionFactor));
        var scratchRequired = checked(
            encryptedDumpBytes + encryptedManifestBytes + scratchSafetyMarginBytes);
        if (availableTargetBytes < targetRequired || availableScratchBytes < scratchRequired)
        {
            throw new InsufficientRestoreCapacityException(
                "Restore target or runner scratch capacity is below the required safety threshold.");
        }

        return (targetRequired, scratchRequired);
    }
}
