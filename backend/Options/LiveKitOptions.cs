using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Options;

public class LiveKitOptions
{
    public const string SectionName = "LiveKit";

    [Required(ErrorMessage = "Missing LiveKit API Key detected: LiveKit__ApiKey / LIVEKIT_API_KEY is required.")]
    public string ApiKey { get; set; } = string.Empty;

    [Required(ErrorMessage = "Missing LiveKit API Secret detected: LiveKit__ApiSecret / LIVEKIT_API_SECRET is required.")]
    public string ApiSecret { get; set; } = string.Empty;

    public string Url { get; set; } = "ws://localhost:7880";
    public int ParticipantTokenLifetimeMinutes { get; set; } = 5;

    public bool IsCloud => Url.StartsWith("wss://", StringComparison.OrdinalIgnoreCase) ||
                           Url.Contains("livekit.cloud", StringComparison.OrdinalIgnoreCase);

    public bool CanIssueParticipantTokens =>
        !string.IsNullOrWhiteSpace(ApiKey) &&
        !string.Equals(ApiKey, "devkey", StringComparison.OrdinalIgnoreCase) &&
        ApiSecret.Length >= 32 &&
        !string.Equals(ApiSecret, "secret", StringComparison.OrdinalIgnoreCase) &&
        ParticipantTokenLifetimeMinutes is >= 1 and <= 5 &&
        Uri.TryCreate(Url, UriKind.Absolute, out var uri) &&
        (uri.Scheme == "ws" || uri.Scheme == "wss");

    public LiveKitRedactedSummary GetRedactedSummary()
    {
        return new LiveKitRedactedSummary
        {
            ApiKeyRedacted = string.IsNullOrWhiteSpace(ApiKey) ? "[NOT_CONFIGURED]" : "***REDACTED***",
            ApiSecretRedacted = string.IsNullOrWhiteSpace(ApiSecret) ? "[NOT_CONFIGURED]" : "***REDACTED***",
            Url = Url,
            IsCloud = IsCloud,
            IsValid = CanIssueParticipantTokens
        };
    }

}

public class LiveKitRedactedSummary
{
    public string ApiKeyRedacted { get; set; } = string.Empty;
    public string ApiSecretRedacted { get; set; } = "***REDACTED***";
    public string Url { get; set; } = string.Empty;
    public bool IsCloud { get; set; }
    public bool IsValid { get; set; }
}

public class LiveKitOptionsValidator : IValidateOptions<LiveKitOptions>
{
    public ValidateOptionsResult Validate(string? name, LiveKitOptions options)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            failures.Add("Missing LiveKit API Key detected: LiveKit__ApiKey / LIVEKIT_API_KEY is required.");
        }
        else if (string.Equals(options.ApiKey, "devkey", StringComparison.OrdinalIgnoreCase))
        {
            failures.Add("The placeholder LiveKit API key cannot be used to issue participant tokens.");
        }

        if (string.IsNullOrWhiteSpace(options.ApiSecret))
        {
            failures.Add("Missing LiveKit API Secret detected: LiveKit__ApiSecret / LIVEKIT_API_SECRET is required.");
        }
        else if (options.ApiSecret.Length < 32 ||
                 string.Equals(options.ApiSecret, "secret", StringComparison.OrdinalIgnoreCase))
        {
            failures.Add("LiveKit API Secret must be at least 32 characters and must not be a placeholder.");
        }

        if (!Uri.TryCreate(options.Url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != "ws" && uri.Scheme != "wss"))
        {
            failures.Add("LiveKit URL must be an absolute ws:// or wss:// URL.");
        }

        if (options.ParticipantTokenLifetimeMinutes is < 1 or > 5)
        {
            failures.Add("Participant token lifetime must be between 1 and 5 minutes.");
        }

        if (failures.Count > 0)
        {
            return ValidateOptionsResult.Fail(failures);
        }

        return ValidateOptionsResult.Success;
    }
}
