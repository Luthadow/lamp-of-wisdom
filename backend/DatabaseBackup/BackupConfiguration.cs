using Npgsql;

namespace LampOfWisdom.DatabaseBackup;

public sealed record BackupConfiguration(
    string DatabaseConnectionString,
    string R2Endpoint,
    string R2Bucket,
    string R2ReadAccessKeyId,
    string R2ReadSecretAccessKey,
    string? R2WriteAccessKeyId,
    string? R2WriteSecretAccessKey,
    string AgeRecipient,
    string? AgeIdentityFile,
    string? RestoreConnectionString,
    string AlertWebhookUrl,
    int RetentionDays,
    int ExpectedPostgresClientMajor,
    string StorageProvider)
{
    public static BackupConfiguration FromEnvironment(
        bool requireWriteCredentials = true,
        string? validatedRestoreConnectionString = null)
    {
        var storageProvider = BackupStorageOptIn.ResolveProvider(
            Environment.GetEnvironmentVariable("BACKUP_STORAGE_PROVIDER"),
            Environment.GetEnvironmentVariable("REGISTERDOMAIN_SFTP_ENABLED"));
        var usesSftp = storageProvider == "registerdomain-sftp";
        var databaseConnectionString = requireWriteCredentials
            ? RequiredAny("DATABASE_URL", "ConnectionStrings__DefaultConnection")
            : string.Empty;
        var endpoint = usesSftp ? string.Empty : Required("BACKUP_R2_ENDPOINT");
        Uri? endpointUri = null;
        if (!usesSftp &&
            (!Uri.TryCreate(endpoint, UriKind.Absolute, out endpointUri) ||
             endpointUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException("BACKUP_R2_ENDPOINT must be an HTTPS URL.");
        }

        var bucket = usesSftp ? string.Empty : Required("BACKUP_R2_BUCKET");
        if (!usesSftp &&
            (bucket.Contains('/') || bucket.Contains('\\') || bucket.Contains("..", StringComparison.Ordinal)))
        {
            throw new InvalidOperationException("BACKUP_R2_BUCKET must be a bucket name, not a path.");
        }

        var writeAccessKeyId = usesSftp
            ? null
            : Environment.GetEnvironmentVariable("BACKUP_R2_WRITE_ACCESS_KEY_ID");
        var writeSecretAccessKey = usesSftp
            ? null
            : Environment.GetEnvironmentVariable("BACKUP_R2_WRITE_SECRET_ACCESS_KEY");
        if (!usesSftp &&
            requireWriteCredentials &&
            (string.IsNullOrWhiteSpace(writeAccessKeyId) || string.IsNullOrWhiteSpace(writeSecretAccessKey)))
        {
            throw new InvalidOperationException("R2 write credentials are not configured.");
        }

        if (!usesSftp &&
            string.IsNullOrWhiteSpace(writeAccessKeyId) != string.IsNullOrWhiteSpace(writeSecretAccessKey))
        {
            throw new InvalidOperationException("Both R2 write credential variables must be configured together.");
        }

        var retentionDays = ReadInt("BACKUP_RETENTION_DAYS", 30);
        if (retentionDays is < 7 or > 365)
        {
            throw new InvalidOperationException("BACKUP_RETENTION_DAYS must be between 7 and 365.");
        }

        var clientMajor = ReadInt("BACKUP_POSTGRES_CLIENT_MAJOR", 0);
        if (clientMajor != 0 && (clientMajor < 14 || clientMajor > 99))
        {
            throw new InvalidOperationException("BACKUP_POSTGRES_CLIENT_MAJOR is outside the supported range.");
        }

        Uri? alertUri = null;
        if (requireWriteCredentials)
        {
            var alertWebhook = Required("BACKUP_ALERT_WEBHOOK_URL");
            if (!Uri.TryCreate(alertWebhook, UriKind.Absolute, out alertUri) ||
                alertUri.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidOperationException("BACKUP_ALERT_WEBHOOK_URL must use HTTPS.");
            }
        }

        return new BackupConfiguration(
            databaseConnectionString,
            endpointUri?.AbsoluteUri.TrimEnd('/') ?? string.Empty,
            bucket,
            usesSftp ? string.Empty : Required("BACKUP_R2_READ_ACCESS_KEY_ID"),
            usesSftp ? string.Empty : Required("BACKUP_R2_READ_SECRET_ACCESS_KEY"),
            string.IsNullOrWhiteSpace(writeAccessKeyId) ? null : writeAccessKeyId,
            string.IsNullOrWhiteSpace(writeSecretAccessKey) ? null : writeSecretAccessKey,
            requireWriteCredentials ? Required("BACKUP_AGE_RECIPIENT") : string.Empty,
            Environment.GetEnvironmentVariable("BACKUP_AGE_IDENTITY_FILE"),
            validatedRestoreConnectionString ??
            Environment.GetEnvironmentVariable("BACKUP_VERIFY_CONNECTION_STRING"),
            alertUri?.AbsoluteUri ?? string.Empty,
            retentionDays,
            clientMajor,
            storageProvider);
    }

    public static BackupConfiguration FromValidatedRestoreEnvironment(
        string validatedRestoreConnectionString) =>
        FromEnvironment(
            requireWriteCredentials: false,
            validatedRestoreConnectionString: validatedRestoreConnectionString);

    public static NpgsqlConnectionStringBuilder ParseConnectionString(string value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            (uri.Scheme != "postgres" && uri.Scheme != "postgresql"))
        {
            return new NpgsqlConnectionStringBuilder(value);
        }

        var userInfo = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort ? 5432 : uri.Port,
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length == 2 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'))
        };

        foreach (var item in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = item.Split('=', 2);
            if (pair.Length == 2 && pair[0].Equals("sslmode", StringComparison.OrdinalIgnoreCase))
            {
                builder.SslMode = pair[1].ToLowerInvariant() switch
                {
                    "disable" => SslMode.Disable,
                    "allow" => SslMode.Allow,
                    "prefer" => SslMode.Prefer,
                    "require" => SslMode.Require,
                    "verify-ca" => SslMode.VerifyCA,
                    "verify-full" => SslMode.VerifyFull,
                    _ => throw new InvalidOperationException("The PostgreSQL URL has an unsupported sslmode.")
                };
            }
        }

        return builder;
    }

    private static string Required(string name) =>
        string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(name))
            ? throw new InvalidOperationException($"{name} is required.")
            : Environment.GetEnvironmentVariable(name)!;

    private static string RequiredAny(params string[] names)
    {
        foreach (var name in names)
        {
            var value = Environment.GetEnvironmentVariable(name);
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        throw new InvalidOperationException($"{string.Join(" or ", names)} must be configured.");
    }

    private static int ReadInt(string name, int defaultValue) =>
        int.TryParse(Environment.GetEnvironmentVariable(name), out var value) ? value : defaultValue;
}
