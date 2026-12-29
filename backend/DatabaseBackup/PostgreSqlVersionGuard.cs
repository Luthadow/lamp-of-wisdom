namespace LampOfWisdom.DatabaseBackup;

public static class PostgreSqlVersionGuard
{
    public static void ValidateBackupClient(int pgDumpMajor, int sourceServerMajor, int configuredMajor = 0)
    {
        if (pgDumpMajor <= 0 || sourceServerMajor <= 0 ||
            pgDumpMajor < sourceServerMajor ||
            configuredMajor > 0 && pgDumpMajor != configuredMajor)
        {
            throw new InvalidOperationException(
                "pg_dump major version is incompatible with the source PostgreSQL server.");
        }
    }

    public static void ValidateRestoreVersions(
        int pgRestoreMajor,
        int sourceServerMajor,
        int targetServerMajor)
    {
        if (pgRestoreMajor <= 0 || sourceServerMajor <= 0 ||
            targetServerMajor <= 0 || pgRestoreMajor < sourceServerMajor ||
            targetServerMajor != sourceServerMajor)
        {
            throw new InvalidOperationException(
                "PostgreSQL restore client or target server major version is incompatible with the backup.");
        }
    }
}
