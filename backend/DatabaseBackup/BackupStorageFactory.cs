namespace LampOfWisdom.DatabaseBackup;

public static class BackupStorageFactory
{
    public static IBackupStore Create(BackupConfiguration configuration) =>
        configuration.StorageProvider switch
        {
            "r2" => new R2BackupStore(configuration),
            "registerdomain-sftp" => new RegisterDomainSftpBackupStore(
                RegisterDomainSftpBackupStore.FromEnvironment()),
            _ => throw new InvalidOperationException("Backup storage provider is unsupported.")
        };
}
