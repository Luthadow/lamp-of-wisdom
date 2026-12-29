using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Renci.SshNet;
using Renci.SshNet.Common;

namespace LampOfWisdom.DatabaseBackup;

public sealed record RegisterDomainSftpOptions(
    string Host,
    int Port,
    string Username,
    string PrivateKeyFile,
    string HostKeyFingerprint,
    string RemoteRoot,
    int MaximumAttempts = 3,
    TimeSpan? RetryDelay = null,
    TimeSpan? OperationTimeout = null);

public static class SshHostKeyPin
{
    public static string Fingerprint(ReadOnlySpan<byte> hostKey) =>
        $"SHA256:{Convert.ToBase64String(SHA256.HashData(hostKey)).TrimEnd('=')}";

    public static void Verify(string? expectedFingerprint, ReadOnlySpan<byte> hostKey)
    {
        if (!IsValidFingerprint(expectedFingerprint))
        {
            throw new InvalidOperationException("A valid pinned SSH host-key fingerprint is required.");
        }

        var expected = Convert.FromBase64String(expectedFingerprint![7..].PadRight(
            expectedFingerprint.Length - 7 + ((4 - (expectedFingerprint.Length - 7) % 4) % 4),
            '='));
        var actual = SHA256.HashData(hostKey);
        if (!CryptographicOperations.FixedTimeEquals(expected, actual))
        {
            throw new BackupIntegrityException("SFTP host key does not match the configured pin.");
        }
    }

    public static bool IsValidFingerprint(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            !value.StartsWith("SHA256:", StringComparison.Ordinal))
        {
            return false;
        }

        var encoded = value[7..];
        try
        {
            var decoded = Convert.FromBase64String(encoded.PadRight(
                encoded.Length + ((4 - encoded.Length % 4) % 4),
                '='));
            return decoded.Length == 32 &&
                   Convert.ToBase64String(decoded).TrimEnd('=') == encoded.TrimEnd('=');
        }
        catch (FormatException)
        {
            return false;
        }
    }
}

public static class BackupStorageOptIn
{
    public static string ResolveProvider(string? provider, string? sftpEnabled)
    {
        var resolvedProvider = string.IsNullOrWhiteSpace(provider) ? "r2" : provider;
        if (resolvedProvider is not ("r2" or "registerdomain-sftp"))
        {
            throw new InvalidOperationException("Backup storage provider is unsupported.");
        }

        if (resolvedProvider == "registerdomain-sftp" &&
            !string.Equals(sftpEnabled, "true", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("RegisterDomain SFTP storage is not explicitly enabled.");
        }

        return resolvedProvider;
    }
}

public interface ISftpTransferClient : IDisposable
{
    void Upload(string localPath, string remotePath);
    Stream OpenRead(string remotePath);
    void Download(string remotePath, Stream destination);
    void Rename(string sourcePath, string destinationPath);
    void DeletePartial(string remotePath);
}

public interface ISftpTransferClientFactory
{
    ISftpTransferClient Connect(RegisterDomainSftpOptions options);
}

public sealed class RegisterDomainSftpBackupStore : IBackupStore
{
    private static readonly byte[] AgeFileHeader = "age-encryption.org/v1\n"u8.ToArray();
    private static readonly Regex ObjectKeyPattern = new(
        @"^(pending|verified)/[A-Za-z0-9_-]{1,64}\.(dump|manifest)\.age$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);
    private readonly RegisterDomainSftpOptions _options;
    private readonly ISftpTransferClientFactory _clientFactory;

    public RegisterDomainSftpBackupStore(RegisterDomainSftpOptions options)
        : this(options, new SshNetSftpTransferClientFactory())
    {
    }

    public RegisterDomainSftpBackupStore(
        RegisterDomainSftpOptions options,
        ISftpTransferClientFactory clientFactory)
    {
        ValidateOptions(options);
        _options = options;
        _clientFactory = clientFactory;
    }

    public static RegisterDomainSftpOptions FromEnvironment()
    {
        if (!string.Equals(
                Environment.GetEnvironmentVariable("BACKUP_STORAGE_PROVIDER"),
                "registerdomain-sftp",
                StringComparison.Ordinal) ||
            !string.Equals(
                Environment.GetEnvironmentVariable("REGISTERDOMAIN_SFTP_ENABLED"),
                "true",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("RegisterDomain SFTP storage is not explicitly enabled.");
        }

        var portText = Required("REGISTERDOMAIN_SFTP_PORT");
        if (!int.TryParse(portText, out var port) || port is < 1 or > 65535)
        {
            throw new InvalidOperationException("REGISTERDOMAIN_SFTP_PORT is invalid.");
        }

        return new RegisterDomainSftpOptions(
            Required("REGISTERDOMAIN_SFTP_HOST"),
            port,
            Required("REGISTERDOMAIN_SFTP_USERNAME"),
            Required("REGISTERDOMAIN_SFTP_PRIVATE_KEY_FILE"),
            Required("REGISTERDOMAIN_SFTP_HOST_KEY_SHA256"),
            Required("REGISTERDOMAIN_SFTP_PRIVATE_ROOT"));
    }

    public Task UploadAsync(string key, string filePath, CancellationToken cancellationToken)
    {
        ValidateObjectKey(key);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Encrypted backup artifact does not exist.", filePath);
        }
        ValidateAgeCiphertext(filePath);

        return WithRetriesAsync(client =>
        {
            var remotePath = ResolveRemotePath(key);
            var partialPath = $"{remotePath}.uploading-{Guid.NewGuid():N}";
            try
            {
                client.Upload(filePath, partialPath);
                client.Rename(partialPath, remotePath);
                return true;
            }
            catch
            {
                try
                {
                    client.DeletePartial(partialPath);
                }
                catch (BackupTransportException)
                {
                }

                throw;
            }
        }, cancellationToken);
    }

    public Task<(long Length, string Sha256)> VerifyAsync(
        string key,
        CancellationToken cancellationToken)
    {
        ValidateObjectKey(key);
        return WithRetriesAsync(client =>
        {
            try
            {
                using var remote = client.OpenRead(ResolveRemotePath(key));
                return ExternalTools.HashStreamAsync(remote, cancellationToken).GetAwaiter().GetResult();
            }
            catch (Exception exception) when (IsTransportFailure(exception))
            {
                throw new BackupTransportException("SFTP remote verification was interrupted.", exception);
            }
        }, cancellationToken);
    }

    public Task DownloadAsync(
        string key,
        string destinationPath,
        CancellationToken cancellationToken)
    {
        ValidateObjectKey(key);
        return WithRetriesAsync(client =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                using var destination = new FileStream(
                    destinationPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    128 * 1024,
                    FileOptions.SequentialScan);
                client.Download(ResolveRemotePath(key), destination);
                destination.Flush();
                return true;
            }
            catch (BackupTransportException)
            {
                if (File.Exists(destinationPath))
                {
                    File.Delete(destinationPath);
                }

                throw;
            }
        }, cancellationToken);
    }

    public Task PromoteAsync(
        string pendingKey,
        string verifiedKey,
        string localFilePath,
        long expectedLength,
        string expectedSha256,
        CancellationToken cancellationToken)
    {
        ValidateObjectKey(pendingKey, "pending");
        ValidateObjectKey(verifiedKey, "verified");
        if (!pendingKey[8..].Equals(verifiedKey[9..], StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Pending and verified artifact names do not match.");
        }

        return WithRetriesAsync(client =>
        {
            try
            {
                using var remote = client.OpenRead(ResolveRemotePath(pendingKey));
                var actual = ExternalTools.HashStreamAsync(remote, cancellationToken).GetAwaiter().GetResult();
                BackupObjectVerifier.AssertMatches(
                    expectedLength,
                    expectedSha256,
                    actual.Length,
                    actual.Sha256);
                client.Rename(ResolveRemotePath(pendingKey), ResolveRemotePath(verifiedKey));
                return true;
            }
            catch (Exception exception) when (IsTransportFailure(exception))
            {
                throw new BackupTransportException("SFTP promotion was interrupted.", exception);
            }
        }, cancellationToken);
    }

    public void Dispose()
    {
    }

    private async Task<T> WithRetriesAsync<T>(
        Func<ISftpTransferClient, T> operation,
        CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                using var client = _clientFactory.Connect(_options);
                return await Task.Run(() => operation(client), cancellationToken);
            }
            catch (BackupTransportException) when (attempt < _options.MaximumAttempts)
            {
                var delay = _options.RetryDelay ?? TimeSpan.FromMilliseconds(200);
                await Task.Delay(
                    TimeSpan.FromMilliseconds(delay.TotalMilliseconds * Math.Pow(2, attempt - 1)),
                    cancellationToken);
            }
        }
    }

    private string ResolveRemotePath(string key)
    {
        ValidateObjectKey(key);
        return $"{_options.RemoteRoot.TrimEnd('/')}/{key}";
    }

    private static void ValidateObjectKey(string key, string? expectedState = null)
    {
        var match = ObjectKeyPattern.Match(key);
        if (!match.Success ||
            expectedState is not null &&
            !string.Equals(match.Groups[1].Value, expectedState, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Backup object key is outside the authorized storage namespace.");
        }
    }

    private static void ValidateOptions(RegisterDomainSftpOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Host) ||
            options.Host.Contains(',', StringComparison.Ordinal) ||
            options.Port is < 1 or > 65535 ||
            string.IsNullOrWhiteSpace(options.Username) ||
            string.IsNullOrWhiteSpace(options.PrivateKeyFile) ||
            !File.Exists(options.PrivateKeyFile) ||
            !SshHostKeyPin.IsValidFingerprint(options.HostKeyFingerprint) ||
            options.MaximumAttempts is < 1 or > 5 ||
            options.RetryDelay is { } retryDelay && retryDelay < TimeSpan.Zero ||
            options.OperationTimeout is { } operationTimeout && operationTimeout <= TimeSpan.Zero)
        {
            throw new InvalidOperationException("RegisterDomain SFTP configuration is incomplete or invalid.");
        }

        if (!OperatingSystem.IsWindows())
        {
            const UnixFileMode sharedReadWriteExecute =
                UnixFileMode.GroupRead | UnixFileMode.GroupWrite | UnixFileMode.GroupExecute |
                UnixFileMode.OtherRead | UnixFileMode.OtherWrite | UnixFileMode.OtherExecute;
            if ((File.GetUnixFileMode(options.PrivateKeyFile) & sharedReadWriteExecute) != 0)
            {
                throw new InvalidOperationException("SFTP private key permissions must exclude group and other access.");
            }
        }

        var root = options.RemoteRoot;
        if (string.IsNullOrWhiteSpace(root) ||
            !root.StartsWith("/", StringComparison.Ordinal) ||
            root.TrimEnd('/').Length == 0 ||
            root.Split('/').Any(segment => segment is "." or "..") ||
            root.Split('/').Any(segment =>
                segment.Equals("public_html", StringComparison.OrdinalIgnoreCase) ||
                segment.Equals("www", StringComparison.OrdinalIgnoreCase) ||
                segment.Equals("httpdocs", StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("SFTP remote root must be a private absolute path outside common web roots.");
        }
    }

    private static void ValidateAgeCiphertext(string filePath)
    {
        Span<byte> header = stackalloc byte[AgeFileHeader.Length];
        using var stream = File.OpenRead(filePath);
        try
        {
            stream.ReadExactly(header);
        }
        catch (EndOfStreamException)
        {
            throw new BackupIntegrityException("SFTP storage accepts age-encrypted artifacts only.");
        }

        if (!header.SequenceEqual(AgeFileHeader))
        {
            throw new BackupIntegrityException("SFTP storage accepts age-encrypted artifacts only.");
        }
    }

    private static string Required(string name) =>
        string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(name))
            ? throw new InvalidOperationException($"{name} is required.")
            : Environment.GetEnvironmentVariable(name)!;

    private static bool IsTransportFailure(Exception exception) =>
        exception is SocketException or IOException or SshConnectionException or SshOperationTimeoutException;
}

public sealed class SshNetSftpTransferClientFactory : ISftpTransferClientFactory
{
    public ISftpTransferClient Connect(RegisterDomainSftpOptions options)
    {
        var key = new PrivateKeyFile(options.PrivateKeyFile);
        var authentication = new PrivateKeyAuthenticationMethod(options.Username, key);
        var connection = new ConnectionInfo(options.Host, options.Port, options.Username, authentication)
        {
            Timeout = options.OperationTimeout ?? TimeSpan.FromSeconds(20)
        };
        var client = new SftpClient(connection)
        {
            OperationTimeout = options.OperationTimeout ?? TimeSpan.FromSeconds(20),
            KeepAliveInterval = TimeSpan.FromSeconds(10)
        };
        var hostKeyRejected = false;
        client.HostKeyReceived += (_, eventArgs) =>
        {
            eventArgs.CanTrust = false;
            try
            {
                SshHostKeyPin.Verify(options.HostKeyFingerprint, eventArgs.HostKey);
                eventArgs.CanTrust = true;
            }
            catch (InvalidOperationException)
            {
                hostKeyRejected = true;
            }
            catch (BackupIntegrityException)
            {
                hostKeyRejected = true;
            }
        };

        try
        {
            client.Connect();
        }
        catch (SshConnectionException) when (hostKeyRejected)
        {
            client.Dispose();
            throw new BackupIntegrityException("SFTP host key does not match the configured pin.");
        }
        catch (SocketException exception)
        {
            client.Dispose();
            throw new BackupTransportException("SFTP connection failed.", exception);
        }
        catch (IOException exception)
        {
            client.Dispose();
            throw new BackupTransportException("SFTP connection failed.", exception);
        }
        catch (SshConnectionException exception)
        {
            client.Dispose();
            throw new BackupTransportException("SFTP connection failed.", exception);
        }
        catch (SshOperationTimeoutException exception)
        {
            client.Dispose();
            throw new BackupTransportException("SFTP connection timed out.", exception);
        }

        return new SshNetSftpTransferClient(client);
    }
}

internal sealed class SshNetSftpTransferClient(SftpClient client) : ISftpTransferClient
{
    public void Upload(string localPath, string remotePath)
    {
        try
        {
            using var source = File.OpenRead(localPath);
            client.UploadFile(source, remotePath, canOverride: false);
        }
        catch (Exception exception) when (IsTransportFailure(exception))
        {
            throw new BackupTransportException("SFTP upload failed.", exception);
        }
    }

    public Stream OpenRead(string remotePath)
    {
        try
        {
            return client.OpenRead(remotePath);
        }
        catch (Exception exception) when (IsTransportFailure(exception))
        {
            throw new BackupTransportException("SFTP read failed.", exception);
        }
    }

    public void Download(string remotePath, Stream destination)
    {
        try
        {
            client.DownloadFile(remotePath, destination);
        }
        catch (Exception exception) when (IsTransportFailure(exception))
        {
            throw new BackupTransportException("SFTP download failed.", exception);
        }
    }

    public void Rename(string sourcePath, string destinationPath)
    {
        try
        {
            client.RenameFile(sourcePath, destinationPath);
        }
        catch (Exception exception) when (IsTransportFailure(exception))
        {
            throw new BackupTransportException("SFTP rename failed.", exception);
        }
    }

    public void DeletePartial(string remotePath)
    {
        try
        {
            if (client.Exists(remotePath))
            {
                client.DeleteFile(remotePath);
            }
        }
        catch (Exception exception) when (IsTransportFailure(exception))
        {
            throw new BackupTransportException("SFTP partial cleanup failed.", exception);
        }
    }

    public void Dispose() => client.Dispose();

    private static bool IsTransportFailure(Exception exception) =>
        exception is SocketException or IOException or SshConnectionException or SshOperationTimeoutException;
}
