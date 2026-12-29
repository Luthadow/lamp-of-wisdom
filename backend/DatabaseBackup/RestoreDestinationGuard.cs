using Npgsql;

namespace LampOfWisdom.DatabaseBackup;

public sealed record RestoreDatabaseEndpoint(string Host, int Port, string Database);

public sealed record RestoreDeploymentTarget(
    string ProjectId,
    string EnvironmentId,
    string ServiceId,
    string Host,
    int Port);

public sealed record RestoreRuntimeIdentity(
    string ProjectId,
    string EnvironmentId,
    string ServiceId,
    string EnvironmentName);

public sealed class RestoreDestinationPolicy
{
    public RestoreDestinationPolicy(
        RestoreDeploymentTarget allowedTarget,
        RestoreDeploymentTarget stagingTarget,
        RestoreDeploymentTarget productionTarget,
        string databasePrefix)
    {
        AllowedTarget = ValidateTarget(allowedTarget, nameof(allowedTarget));
        StagingTarget = ValidateTarget(stagingTarget, nameof(stagingTarget));
        ProductionTarget = ValidateTarget(productionTarget, nameof(productionTarget));
        DatabasePrefix = databasePrefix;

        if (string.IsNullOrWhiteSpace(databasePrefix) ||
            !databasePrefix.StartsWith("lamp_backup_verify_", StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "Restore database prefix must begin with lamp_backup_verify_.");
        }

        if (SameDeployment(AllowedTarget, StagingTarget) ||
            SameDeployment(AllowedTarget, ProductionTarget) ||
            SameEndpoint(AllowedTarget, StagingTarget) ||
            SameEndpoint(AllowedTarget, ProductionTarget))
        {
            throw new InvalidOperationException(
                "The restore allowlist must identify a destination distinct from staging and production.");
        }
    }

    public RestoreDeploymentTarget AllowedTarget { get; }
    public RestoreDeploymentTarget StagingTarget { get; }
    public RestoreDeploymentTarget ProductionTarget { get; }
    public string DatabasePrefix { get; }

    public static RestoreDestinationPolicy FromEnvironment() =>
        new(
            ReadTarget("RESTORE_ALLOWED"),
            ReadTarget("RESTORE_STAGING"),
            ReadTarget("RESTORE_PRODUCTION"),
            Required("RESTORE_DATABASE_PREFIX"));

    public RestoreDatabaseEndpoint ReadTargetEndpoint()
    {
        var host = Required("BACKUP_VERIFY_HOST");
        var portText = Required("BACKUP_VERIFY_PORT");
        if (!int.TryParse(portText, out var port) || port is < 1 or > 65535)
        {
            throw new InvalidOperationException("BACKUP_VERIFY_PORT is invalid.");
        }

        return new RestoreDatabaseEndpoint(host, port, Required("BACKUP_VERIFY_DATABASE"));
    }

    private static RestoreDeploymentTarget ReadTarget(string prefix)
    {
        var host = Required($"{prefix}_HOST");
        if (host.Contains(',', StringComparison.Ordinal) ||
            host.Contains('/', StringComparison.Ordinal) ||
            Uri.CheckHostName(host) == UriHostNameType.Unknown)
        {
            throw new InvalidOperationException($"{prefix}_HOST must be a single host name.");
        }

        var portText = Required($"{prefix}_PORT");
        if (!int.TryParse(portText, out var port) || port is < 1 or > 65535)
        {
            throw new InvalidOperationException($"{prefix}_PORT is invalid.");
        }

        return new RestoreDeploymentTarget(
            Required($"{prefix}_PROJECT_ID"),
            Required($"{prefix}_ENVIRONMENT_ID"),
            Required($"{prefix}_SERVICE_ID"),
            host,
            port);
    }

    private static RestoreDeploymentTarget ValidateTarget(
        RestoreDeploymentTarget target,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(target.ProjectId) ||
            string.IsNullOrWhiteSpace(target.EnvironmentId) ||
            string.IsNullOrWhiteSpace(target.ServiceId) ||
            string.IsNullOrWhiteSpace(target.Host) ||
            target.Port is < 1 or > 65535)
        {
            throw new ArgumentException("Restore deployment identity is incomplete.", parameterName);
        }

        return target;
    }

    private static bool SameDeployment(RestoreDeploymentTarget left, RestoreDeploymentTarget right) =>
        Equal(left.ProjectId, right.ProjectId) &&
        Equal(left.EnvironmentId, right.EnvironmentId) &&
        Equal(left.ServiceId, right.ServiceId);

    private static bool SameEndpoint(RestoreDeploymentTarget left, RestoreDeploymentTarget right) =>
        Equal(left.Host, right.Host) && left.Port == right.Port;

    internal static bool Equal(string left, string right) =>
        string.Equals(left, right, StringComparison.OrdinalIgnoreCase);

    private static string Required(string name) =>
        string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(name))
            ? throw new InvalidOperationException($"{name} is required.")
            : Environment.GetEnvironmentVariable(name)!;
}

public sealed class ValidatedRestoreDestination
{
    internal ValidatedRestoreDestination(
        RestoreRuntimeIdentity runtime,
        NpgsqlConnectionStringBuilder target,
        RestoreDestinationPolicy policy,
        RestoreDatabaseEndpoint endpoint)
    {
        Runtime = runtime;
        Target = target;
        Policy = policy;
        Endpoint = endpoint;
    }

    public RestoreRuntimeIdentity Runtime { get; }
    public NpgsqlConnectionStringBuilder Target { get; }
    public RestoreDestinationPolicy Policy { get; }
    public RestoreDatabaseEndpoint Endpoint { get; }

    public void ThrowIfInvalid()
    {
        RestoreDestinationValidator.ValidateRuntime(Policy, Runtime);
        RestoreDestinationValidator.ValidateEndpoint(Policy, Runtime, Endpoint);
        if (!RestoreDestinationPolicy.Equal(Target.Host ?? string.Empty, Endpoint.Host) ||
            Target.Port != Endpoint.Port ||
            !RestoreDestinationPolicy.Equal(Target.Database ?? string.Empty, Endpoint.Database))
        {
            throw new InvalidOperationException("Restore connection does not match the validated destination.");
        }
    }
}

public static class RestoreDestinationValidator
{
    public static RestoreRuntimeIdentity ReadRuntimeIdentity() =>
        new(
            Required("RAILWAY_PROJECT_ID"),
            Required("RAILWAY_ENVIRONMENT_ID"),
            Required("RAILWAY_SERVICE_ID"),
            Required("RAILWAY_ENVIRONMENT_NAME"));

    public static RestoreRuntimeIdentity ValidateRuntime(
        RestoreDestinationPolicy policy,
        RestoreRuntimeIdentity runtime)
    {
        if (RestoreDestinationPolicy.Equal(runtime.EnvironmentName, "staging") ||
            RestoreDestinationPolicy.Equal(runtime.EnvironmentName, "production"))
        {
            throw new InvalidOperationException("Restore verification cannot run in staging or production.");
        }

        var actual = new RestoreDeploymentTarget(
            runtime.ProjectId,
            runtime.EnvironmentId,
            runtime.ServiceId,
            policy.AllowedTarget.Host,
            policy.AllowedTarget.Port);

        if (!SameDeployment(actual, policy.AllowedTarget) ||
            SameDeployment(actual, policy.StagingTarget) ||
            SameDeployment(actual, policy.ProductionTarget))
        {
            throw new InvalidOperationException("Restore runner deployment is not explicitly allowlisted.");
        }

        return runtime;
    }

    public static RestoreDatabaseEndpoint ValidateEndpoint(
        RestoreDestinationPolicy policy,
        RestoreRuntimeIdentity runtime,
        RestoreDatabaseEndpoint endpoint)
    {
        ValidateRuntime(policy, runtime);
        var actualEndpoint = new RestoreDeploymentTarget(
            policy.AllowedTarget.ProjectId,
            policy.AllowedTarget.EnvironmentId,
            policy.AllowedTarget.ServiceId,
            endpoint.Host,
            endpoint.Port);

        if (!SameEndpoint(actualEndpoint, policy.AllowedTarget) ||
            SameEndpoint(actualEndpoint, policy.StagingTarget) ||
            SameEndpoint(actualEndpoint, policy.ProductionTarget))
        {
            throw new InvalidOperationException("Restore database endpoint is not explicitly allowlisted.");
        }

        if (string.IsNullOrWhiteSpace(endpoint.Database) ||
            !endpoint.Database.StartsWith(policy.DatabasePrefix, StringComparison.Ordinal) ||
            endpoint.Database.Length <= policy.DatabasePrefix.Length ||
            endpoint.Database.Length > 63 ||
            endpoint.Database.Any(character =>
                !char.IsAsciiLetterOrDigit(character) && character != '_'))
        {
            throw new InvalidOperationException("Restore database name is outside the disposable allowlist.");
        }

        return endpoint;
    }

    public static ValidatedRestoreDestination ReadTargetCredentialsAfterValidation(
        RestoreDestinationPolicy policy,
        RestoreRuntimeIdentity runtime,
        RestoreDatabaseEndpoint endpoint,
        Func<(string Username, string Password)> readCredentials)
    {
        ValidateRuntime(policy, runtime);
        ValidateEndpoint(policy, runtime, endpoint);
        var (username, password) = readCredentials();
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            throw new InvalidOperationException("Isolated restore target credentials are required.");
        }

        var target = new NpgsqlConnectionStringBuilder
        {
            Host = endpoint.Host,
            Port = endpoint.Port,
            Database = endpoint.Database,
            Username = username,
            Password = password,
            SslMode = SslMode.VerifyFull
        };
        return new ValidatedRestoreDestination(runtime, target, policy, endpoint);
    }

    private static bool SameDeployment(
        RestoreDeploymentTarget left,
        RestoreDeploymentTarget right) =>
        RestoreDestinationPolicy.Equal(left.ProjectId, right.ProjectId) &&
        RestoreDestinationPolicy.Equal(left.EnvironmentId, right.EnvironmentId) &&
        RestoreDestinationPolicy.Equal(left.ServiceId, right.ServiceId);

    private static bool SameEndpoint(
        RestoreDeploymentTarget left,
        RestoreDeploymentTarget right) =>
        RestoreDestinationPolicy.Equal(left.Host, right.Host) &&
        left.Port == right.Port;

    private static string Required(string name) =>
        string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(name))
            ? throw new InvalidOperationException($"{name} is required.")
            : Environment.GetEnvironmentVariable(name)!;
}
