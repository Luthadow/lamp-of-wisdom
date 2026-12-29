using System.Security.Cryptography;

namespace LampOfWisdom.DatabaseBackup;

internal static class BackupSecuritySelfTests
{
    private static int _checks;

    public static async Task RunAsync()
    {
        _checks = 0;
        await TestRestoreDestinationGuardAsync();
        TestVersionAndCapacityGuards();
        await TestSftpSecurityAsync();
        Console.WriteLine($"Database backup security self-tests passed: {_checks} checks.");
    }

    private static async Task TestRestoreDestinationGuardAsync()
    {
        var policy = TestRestorePolicy();
        var allowed = new RestoreRuntimeIdentity("restore-project", "restore-env", "restore-svc", "restore-check");
        RestoreDestinationValidator.ValidateRuntime(policy, allowed);
        Assert(true, "allowlisted restore environment accepted");

        AssertThrows<InvalidOperationException>(
            () => RestoreDestinationValidator.ValidateRuntime(
                policy,
                new RestoreRuntimeIdentity("staging-project", "staging-env", "staging-svc", "staging")),
            "staging runtime rejected");
        AssertThrows<InvalidOperationException>(
            () => RestoreDestinationValidator.ValidateRuntime(
                policy,
                new RestoreRuntimeIdentity("production-project", "production-env", "production-svc", "production")),
            "production runtime rejected");
        AssertThrows<InvalidOperationException>(
            () => new RestoreDestinationPolicy(
                policy.StagingTarget,
                policy.StagingTarget,
                policy.ProductionTarget,
                "lamp_backup_verify_"),
            "staging cannot be the allowed target");

        var credentialReads = 0;
        AssertThrows<InvalidOperationException>(
            () => RestoreDestinationValidator.ReadTargetCredentialsAfterValidation(
                policy,
                allowed,
                new RestoreDatabaseEndpoint("restore.internal", 5432, "postgres"),
                () =>
                {
                    credentialReads++;
                    return ("restore_user", "synthetic-password");
                }),
            "wrong restore database rejected");
        Assert(credentialReads == 0, "wrong database rejected before secrets are read");

        AssertThrows<InvalidOperationException>(
            () => RestoreDestinationValidator.ReadTargetCredentialsAfterValidation(
                policy,
                new RestoreRuntimeIdentity("staging-project", "staging-env", "staging-svc", "staging"),
                new RestoreDatabaseEndpoint("restore.internal", 5432, "lamp_backup_verify_case"),
                () =>
                {
                    credentialReads++;
                    return ("restore_user", "synthetic-password");
                }),
            "staging rejected before target credential access");
        Assert(credentialReads == 0, "staging rejected before secrets are read");

        AssertThrows<InvalidOperationException>(
            () => RestoreDestinationValidator.ValidateEndpoint(
                policy,
                allowed,
                new RestoreDatabaseEndpoint("staging.internal", 5432, "lamp_backup_verify_case")),
            "staging endpoint rejected");
        AssertThrows<InvalidOperationException>(
            () => RestoreDestinationValidator.ValidateEndpoint(
                policy,
                allowed,
                new RestoreDatabaseEndpoint("production.internal", 5432, "lamp_backup_verify_case")),
            "production endpoint rejected");

        var blockedStore = new CountingBackupStore();
        var invalidDestination = new ValidatedRestoreDestination(
            new RestoreRuntimeIdentity("staging-project", "staging-env", "staging-svc", "staging"),
            new Npgsql.NpgsqlConnectionStringBuilder
            {
                Host = "staging.internal",
                Port = 5432,
                Database = "lamp_backup_verify_case",
                Username = "synthetic_user",
                Password = "synthetic_password"
            },
            policy,
            new RestoreDatabaseEndpoint("staging.internal", 5432, "lamp_backup_verify_case"));
        var emptyConfiguration = new BackupConfiguration(
            "", "", "", "", "", null, null, "", null, null, "", 30, 0, "r2");
        var verifier = new RestoreVerifier(emptyConfiguration, blockedStore, invalidDestination);
        await AssertThrowsAsync<InvalidOperationException>(
            () => verifier.RunAsync("synthetic_backup", CancellationToken.None),
            "invalid target rejected before restore workflow");
        Assert(blockedStore.DownloadCount == 0, "invalid target rejected before artifact download");
    }

    private static void TestVersionAndCapacityGuards()
    {
        PostgreSqlVersionGuard.ValidateBackupClient(16, 16);
        Assert(true, "matching pg_dump version accepted");
        AssertThrows<InvalidOperationException>(
            () => PostgreSqlVersionGuard.ValidateBackupClient(15, 16),
            "old pg_dump rejected");
        AssertThrows<InvalidOperationException>(
            () => PostgreSqlVersionGuard.ValidateBackupClient(16, 15, configuredMajor: 15),
            "configured pg_dump mismatch rejected");
        AssertThrows<InvalidOperationException>(
            () => PostgreSqlVersionGuard.ValidateRestoreVersions(16, 16, 15),
            "target server major mismatch rejected");
        AssertThrows<InvalidOperationException>(
            () => PostgreSqlVersionGuard.ValidateRestoreVersions(15, 16, 16),
            "old pg_restore rejected");

        var required = RestoreCapacityGuard.Validate(1000, 100, 50, 1500, 1000, 100);
        Assert(required.TargetRequiredBytes == 1500, "restore expansion threshold calculated");
        AssertThrows<InsufficientRestoreCapacityException>(
            () => RestoreCapacityGuard.Validate(1000, 100, 50, 1499, 1000, 100),
            "insufficient target capacity rejected");
        AssertThrows<InsufficientRestoreCapacityException>(
            () => RestoreCapacityGuard.Validate(1000, 100, 50, 1500, 249, 100),
            "insufficient scratch capacity rejected");
    }

    private static async Task TestSftpSecurityAsync()
    {
        Assert(BackupStorageOptIn.ResolveProvider(null, null) == "r2", "R2 is default");
        AssertThrows<InvalidOperationException>(
            () => BackupStorageOptIn.ResolveProvider("registerdomain-sftp", "false"),
            "SFTP is disabled without explicit opt-in");
        Assert(
            BackupStorageOptIn.ResolveProvider("registerdomain-sftp", "true") == "registerdomain-sftp",
            "explicit SFTP opt-in accepted");

        var hostKey = new byte[] { 1, 2, 3, 4 };
        var matchingFingerprint = SshHostKeyPin.Fingerprint(hostKey);
        SshHostKeyPin.Verify(matchingFingerprint, hostKey);
        Assert(true, "matching SSH fingerprint accepted by pin verifier");
        AssertThrows<InvalidOperationException>(
            () => SshHostKeyPin.Verify(null, hostKey),
            "missing SSH fingerprint rejected");
        AssertThrows<BackupIntegrityException>(
            () => SshHostKeyPin.Verify(SshHostKeyPin.Fingerprint(hostKey), [4, 3, 2, 1]),
            "changed SSH fingerprint rejected");

        var privateKeyPath = Path.Combine(Path.GetTempPath(), $"lamp-sftp-test-{Guid.NewGuid():N}.key");
        var artifactPath = Path.Combine(Path.GetTempPath(), $"lamp-sftp-test-{Guid.NewGuid():N}.age");
        var downloadedPath = Path.Combine(Path.GetTempPath(), $"lamp-sftp-download-{Guid.NewGuid():N}.age");
        await File.WriteAllBytesAsync(privateKeyPath, [0]);
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(privateKeyPath, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        }
        var artifact = "age-encryption.org/v1\n"u8.ToArray()
            .Concat(RandomNumberGenerator.GetBytes(64))
            .ToArray();
        await File.WriteAllBytesAsync(artifactPath, artifact);
        try
        {
            var interruptedFactory = new FakeSftpClientFactory { FailedUploadsRemaining = 1 };
            using var interruptedStore = new RegisterDomainSftpBackupStore(
                TestSftpOptions(privateKeyPath),
                interruptedFactory);
            await interruptedStore.UploadAsync("pending/test_backup.dump.age", artifactPath, CancellationToken.None);
            var expectedHash = Convert.ToHexString(SHA256.HashData(artifact)).ToLowerInvariant();
            var uploaded = await interruptedStore.VerifyAsync(
                "pending/test_backup.dump.age",
                CancellationToken.None);
            BackupObjectVerifier.AssertMatches(artifact.Length, expectedHash, uploaded.Length, uploaded.Sha256);
            Assert(interruptedFactory.UploadAttempts == 2, "interrupted upload retries and completes");
            await interruptedStore.DownloadAsync(
                "pending/test_backup.dump.age",
                downloadedPath,
                CancellationToken.None);
            Assert(
                (await File.ReadAllBytesAsync(downloadedPath)).SequenceEqual(artifact),
                "remote download matches local ciphertext");
            Assert(
                new FileInfo(downloadedPath).Length == artifact.Length &&
                await ExternalTools.HashFileAsync(downloadedPath, CancellationToken.None) == expectedHash,
                "download has exact byte size and SHA-256");
            File.Delete(downloadedPath);

            interruptedFactory.CorruptReads = true;
            var corrupted = await interruptedStore.VerifyAsync(
                "pending/test_backup.dump.age",
                CancellationToken.None);
            AssertThrows<BackupIntegrityException>(
                () => BackupObjectVerifier.AssertMatches(
                    artifact.Length,
                    expectedHash,
                    corrupted.Length,
                    corrupted.Sha256),
                "remote corruption checksum detected");
            interruptedFactory.CorruptReads = false;
            await interruptedStore.PromoteAsync(
                "pending/test_backup.dump.age",
                "verified/test_backup.dump.age",
                artifactPath,
                artifact.Length,
                expectedHash,
                CancellationToken.None);
            Assert(
                interruptedFactory.Files.ContainsKey("/private/verified/test_backup.dump.age") &&
                !interruptedFactory.Files.ContainsKey("/private/pending/test_backup.dump.age"),
                "verified promotion occurs only after remote checksum match");

            var mismatchFactory = new FakeSftpClientFactory();
            using var mismatchStore = new RegisterDomainSftpBackupStore(
                TestSftpOptions(privateKeyPath),
                mismatchFactory);
            await mismatchStore.UploadAsync(
                "pending/checksum_mismatch.dump.age",
                artifactPath,
                CancellationToken.None);
            var connectionsBeforePromotion = mismatchFactory.ConnectionCount;
            await AssertThrowsAsync<BackupIntegrityException>(
                () => mismatchStore.PromoteAsync(
                    "pending/checksum_mismatch.dump.age",
                    "verified/checksum_mismatch.dump.age",
                    artifactPath,
                    artifact.Length + 1,
                    expectedHash,
                    CancellationToken.None),
                "checksum mismatch prevents promotion");
            Assert(
                mismatchFactory.ConnectionCount == connectionsBeforePromotion + 1,
                "checksum failure is not retried");
            Assert(
                !mismatchFactory.Files.ContainsKey("/private/verified/checksum_mismatch.dump.age"),
                "unverified file is not promoted");

            var exhaustedFactory = new FakeSftpClientFactory { FailedUploadsRemaining = 10 };
            using var exhaustedStore = new RegisterDomainSftpBackupStore(
                TestSftpOptions(privateKeyPath, 3),
                exhaustedFactory);
            await AssertThrowsAsync<BackupTransportException>(
                () => exhaustedStore.UploadAsync(
                    "pending/retry_exhaustion.dump.age",
                    artifactPath,
                    CancellationToken.None),
                "retry exhaustion fails");
            Assert(exhaustedFactory.ConnectionCount == 3, "transport retries have an upper bound");

            var unauthorizedFactory = new FakeSftpClientFactory();
            using var unauthorizedStore = new RegisterDomainSftpBackupStore(
                TestSftpOptions(privateKeyPath),
                unauthorizedFactory);
            await AssertThrowsAsync<InvalidOperationException>(
                () => unauthorizedStore.UploadAsync(
                    "../../staging/users.dump.age",
                    artifactPath,
                    CancellationToken.None),
                "unauthorized storage path rejected");
            Assert(unauthorizedFactory.ConnectionCount == 0, "bad storage path rejected before connect");

            var plaintextPath = Path.Combine(Path.GetTempPath(), $"lamp-sftp-plaintext-{Guid.NewGuid():N}.age");
            await File.WriteAllTextAsync(plaintextPath, "not encrypted");
            try
            {
                await AssertThrowsAsync<BackupIntegrityException>(
                    () => unauthorizedStore.UploadAsync(
                        "pending/plaintext.dump.age",
                        plaintextPath,
                        CancellationToken.None),
                    "plaintext upload rejected");
                Assert(unauthorizedFactory.ConnectionCount == 0, "plaintext rejected before connect");
            }
            finally
            {
                File.Delete(plaintextPath);
            }
        }
        finally
        {
            File.Delete(artifactPath);
            File.Delete(privateKeyPath);
            if (File.Exists(downloadedPath))
            {
                File.Delete(downloadedPath);
            }
        }
    }

    private static RegisterDomainSftpOptions TestSftpOptions(
        string privateKeyPath,
        int maximumAttempts = 3) =>
        new(
            "sftp.synthetic.invalid",
            2222,
            "synthetic",
            privateKeyPath,
            SshHostKeyPin.Fingerprint([1, 2, 3]),
            "/private",
            maximumAttempts,
            TimeSpan.Zero);

    private static RestoreDestinationPolicy TestRestorePolicy() =>
        new(
            new RestoreDeploymentTarget(
                "restore-project", "restore-env", "restore-svc", "restore.internal", 5432),
            new RestoreDeploymentTarget(
                "staging-project", "staging-env", "staging-svc", "staging.internal", 5432),
            new RestoreDeploymentTarget(
                "production-project", "production-env", "production-svc", "production.internal", 5432),
            "lamp_backup_verify_");

    private sealed class CountingBackupStore : IBackupStore
    {
        public int DownloadCount { get; private set; }

        public Task UploadAsync(string key, string filePath, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<(long Length, string Sha256)> VerifyAsync(
            string key,
            CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task DownloadAsync(
            string key,
            string destinationPath,
            CancellationToken cancellationToken)
        {
            DownloadCount++;
            throw new InvalidOperationException("Unexpected download in invalid-target test.");
        }

        public Task PromoteAsync(
            string pendingKey,
            string verifiedKey,
            string localFilePath,
            long expectedLength,
            string expectedSha256,
            CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public void Dispose()
        {
        }
    }

    private static void Assert(bool condition, string name)
    {
        _checks++;
        if (!condition)
        {
            throw new InvalidOperationException($"Backup security self-test failed: {name}.");
        }
    }

    private static void AssertThrows<TException>(Action action, string name)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            Assert(true, name);
            return;
        }

        Assert(false, name);
    }

    private static async Task AssertThrowsAsync<TException>(Func<Task> action, string name)
        where TException : Exception
    {
        try
        {
            await action();
        }
        catch (TException)
        {
            Assert(true, name);
            return;
        }

        Assert(false, name);
    }

    private sealed class FakeSftpClientFactory : ISftpTransferClientFactory
    {
        public Dictionary<string, byte[]> Files { get; } = new(StringComparer.Ordinal);
        public int FailedUploadsRemaining { get; set; }
        public int UploadAttempts { get; set; }
        public int ConnectionCount { get; private set; }
        public bool CorruptReads { get; set; }

        public ISftpTransferClient Connect(RegisterDomainSftpOptions options)
        {
            ConnectionCount++;
            return new FakeSftpTransferClient(this);
        }
    }

    private sealed class FakeSftpTransferClient(FakeSftpClientFactory factory) : ISftpTransferClient
    {
        public void Upload(string localPath, string remotePath)
        {
            factory.UploadAttempts++;
            if (factory.FailedUploadsRemaining > 0)
            {
                factory.FailedUploadsRemaining--;
                var bytes = File.ReadAllBytes(localPath);
                factory.Files[remotePath] = bytes[..Math.Max(1, bytes.Length / 2)];
                throw new BackupTransportException("Synthetic interrupted transfer.");
            }

            factory.Files[remotePath] = File.ReadAllBytes(localPath);
        }

        public Stream OpenRead(string remotePath)
        {
            var bytes = factory.Files[remotePath].ToArray();
            if (factory.CorruptReads && bytes.Length > 0)
            {
                bytes[0] ^= 0xff;
            }

            return new MemoryStream(bytes, writable: false);
        }

        public void Download(string remotePath, Stream destination) =>
            OpenRead(remotePath).CopyTo(destination);

        public void Rename(string sourcePath, string destinationPath)
        {
            factory.Files[destinationPath] = factory.Files[sourcePath];
            factory.Files.Remove(sourcePath);
        }

        public void DeletePartial(string remotePath) => factory.Files.Remove(remotePath);

        public void Dispose()
        {
        }
    }
}
