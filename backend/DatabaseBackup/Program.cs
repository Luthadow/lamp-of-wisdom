using LampOfWisdom.DatabaseBackup;

if (args.Length == 1 && args[0] == "self-test")
{
    await BackupSelfTests.RunAsync();
    return 0;
}

if (args.Length == 1 && args[0] == "backup-once")
{
    var configuration = BackupConfiguration.FromEnvironment();
    using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    using var store = BackupStorageFactory.Create(configuration);
    var job = new BackupJob(configuration, store, httpClient);
    return await job.RunAsync(CancellationToken.None);
}

if (args.Length == 2 && args[0] == "restore-verify")
{
    var policy = RestoreDestinationPolicy.FromEnvironment();
    var runtime = RestoreDestinationValidator.ReadRuntimeIdentity();
    RestoreDestinationValidator.ValidateRuntime(policy, runtime);
    var targetEndpoint = policy.ReadTargetEndpoint();
    RestoreDestinationValidator.ValidateEndpoint(policy, runtime, targetEndpoint);
    var destination = RestoreDestinationValidator.ReadTargetCredentialsAfterValidation(
        policy,
        runtime,
        targetEndpoint,
        () =>
        {
            var username = Environment.GetEnvironmentVariable("BACKUP_VERIFY_USERNAME")
                ?? throw new InvalidOperationException("BACKUP_VERIFY_USERNAME is required.");
            var password = Environment.GetEnvironmentVariable("BACKUP_VERIFY_PASSWORD")
                ?? throw new InvalidOperationException("BACKUP_VERIFY_PASSWORD is required.");
            return (username, password);
        });
    var configuration = BackupConfiguration.FromValidatedRestoreEnvironment(
        destination.Target.ConnectionString);
    using var store = BackupStorageFactory.Create(configuration);
    var verifier = new RestoreVerifier(configuration, store, destination);
    await verifier.RunAsync(args[1], CancellationToken.None);
    return 0;
}

Console.Error.WriteLine("Usage: LampOfWisdom.DatabaseBackup [backup-once|restore-verify <backup-id>|self-test]");
return 2;
