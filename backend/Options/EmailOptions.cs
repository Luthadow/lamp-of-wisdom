using System.Net.Mail;

namespace LampOfWisdom.Backend.Options;

public sealed class EmailOptions
{
    public bool Enabled { get; init; }
    public string PublicBaseUrl { get; init; } = "https://www.lampofwisdom.com";
    public int PollIntervalSeconds { get; init; } = 5;
    public int BatchSize { get; init; } = 20;
    public int MaxConcurrency { get; init; } = 4;
    public int MaxAttempts { get; init; } = 8;
    public int TimeoutSeconds { get; init; } = 20;

    public EmailSenderOptions Payments { get; init; } = new(
        "mail.lampofwisdom.com", 465, "payments@lampofwisdom.com", string.Empty, "payments@lampofwisdom.com");
    public EmailSenderOptions Accounts { get; init; } = new(
        "mail.lampofwisdom.com", 465, "accounts@lampofwisdom.com", string.Empty, "accounts@lampofwisdom.com");
    public EmailSenderOptions NoReply { get; init; } = new(
        "s60.registerdomain.net.za", 465, "noreply@lampofwisdom.com", string.Empty, "noreply@lampofwisdom.com");
    public EmailSenderOptions Security { get; init; } = new(
        "mail.lampofwisdom.com", 465, "security@lampofwisdom.com", string.Empty, "security@lampofwisdom.com");

    public static EmailOptions FromConfiguration(IConfiguration configuration) => new()
    {
        Enabled = bool.TryParse(configuration["EMAIL_ENABLED"], out var enabled) && enabled,
        PublicBaseUrl = Read(configuration, "EMAIL_PUBLIC_BASE_URL", "https://www.lampofwisdom.com"),
        PollIntervalSeconds = ReadInt(configuration, "EMAIL_POLL_INTERVAL_SECONDS", 5),
        BatchSize = ReadInt(configuration, "EMAIL_BATCH_SIZE", 20),
        MaxConcurrency = ReadInt(configuration, "EMAIL_MAX_CONCURRENCY", 4),
        MaxAttempts = ReadInt(configuration, "EMAIL_MAX_ATTEMPTS", 8),
        TimeoutSeconds = ReadInt(configuration, "EMAIL_TIMEOUT_SECONDS", 20),
        Payments = ReadSender(configuration, "PAYMENTS", "mail.lampofwisdom.com", "payments@lampofwisdom.com"),
        Accounts = ReadSender(configuration, "ACCOUNTS", "mail.lampofwisdom.com", "accounts@lampofwisdom.com"),
        NoReply = ReadSender(configuration, "NOREPLY", "s60.registerdomain.net.za", "noreply@lampofwisdom.com"),
        Security = ReadSender(configuration, "SECURITY", "mail.lampofwisdom.com", "security@lampofwisdom.com")
    };

    public EmailSenderOptions? GetSender(string senderKey) => senderKey switch
    {
        EmailSenderKeys.Payments => Payments,
        EmailSenderKeys.Accounts => Accounts,
        EmailSenderKeys.NoReply => NoReply,
        EmailSenderKeys.Security => Security,
        _ => null
    };

    public IReadOnlyList<EmailSenderConfigurationStatus> GetSenderStatuses() =>
    [
        Payments.GetStatus(EmailSenderKeys.Payments),
        Accounts.GetStatus(EmailSenderKeys.Accounts),
        NoReply.GetStatus(EmailSenderKeys.NoReply),
        Security.GetStatus(EmailSenderKeys.Security)
    ];

    public bool IsValidForProcessing(out string error)
    {
        if (PollIntervalSeconds is < 1 or > 300 ||
            BatchSize is < 1 or > 100 ||
            MaxConcurrency is < 1 or > 20 ||
            MaxAttempts is < 1 or > 20 ||
            TimeoutSeconds is < 1 or > 120)
        {
            error = "Email worker limits are outside their allowed ranges.";
            return false;
        }

        if (!Uri.TryCreate(PublicBaseUrl, UriKind.Absolute, out var publicUri) ||
            (publicUri.Scheme != Uri.UriSchemeHttps &&
             !(publicUri.IsLoopback && publicUri.Scheme == Uri.UriSchemeHttp)))
        {
            error = "EMAIL_PUBLIC_BASE_URL must use HTTPS, except for a loopback development URL.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static EmailSenderOptions ReadSender(
        IConfiguration configuration,
        string prefix,
        string defaultHost,
        string defaultAddress)
    {
        var port = ReadInt(configuration, $"EMAIL_{prefix}_PORT", 465);
        return new EmailSenderOptions(
            Read(configuration, $"EMAIL_{prefix}_HOST", defaultHost),
            port,
            Read(configuration, $"EMAIL_{prefix}_USERNAME", defaultAddress),
            configuration[$"EMAIL_{prefix}_PASSWORD"] ?? string.Empty,
            Read(configuration, $"EMAIL_{prefix}_FROM_ADDRESS", defaultAddress),
            Read(configuration, $"EMAIL_{prefix}_FROM_NAME", "Lamp of Wisdom"));
    }

    private static string Read(IConfiguration configuration, string key, string defaultValue) =>
        string.IsNullOrWhiteSpace(configuration[key]) ? defaultValue : configuration[key]!.Trim();

    private static int ReadInt(IConfiguration configuration, string key, int defaultValue) =>
        int.TryParse(configuration[key], out var value) ? value : defaultValue;
}

public sealed record EmailSenderOptions(
    string Host,
    int Port,
    string Username,
    string Password,
    string FromAddress,
    string FromName = "Lamp of Wisdom")
{
    public EmailSenderConfigurationStatus GetStatus(string senderKey)
    {
        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(Host)) missing.Add("host");
        if (Port is < 1 or > 65535) missing.Add("port");
        if (string.IsNullOrWhiteSpace(Username)) missing.Add("username");
        if (string.IsNullOrEmpty(Password)) missing.Add("password");
        if (!IsValidAddress(FromAddress)) missing.Add("fromAddress");

        return new EmailSenderConfigurationStatus(
            senderKey,
            missing.Count == 0,
            missing);
    }

    private static bool IsValidAddress(string address)
    {
        try
        {
            return !string.IsNullOrWhiteSpace(address) &&
                   new MailAddress(address).Address.Equals(address, StringComparison.OrdinalIgnoreCase);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}

public sealed record EmailSenderConfigurationStatus(
    string SenderKey,
    bool Configured,
    IReadOnlyList<string> MissingFields);

public static class EmailSenderKeys
{
    public const string Payments = "payments";
    public const string Accounts = "accounts";
    public const string NoReply = "noreply";
    public const string Security = "security";
}
