using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Options;

public class LiveKitOptions
{
    public const string SectionName = "LiveKit";

    [Required(ErrorMessage = "Missing LiveKit API Key detected: LiveKit__ApiKey / LIVEKIT_API_KEY is required.")]
    public string ApiKey { get; set; } = "devkey";

    [Required(ErrorMessage = "Missing LiveKit API Secret detected: LiveKit__ApiSecret / LIVEKIT_API_SECRET is required.")]
    public string ApiSecret { get; set; } = "secret";

    public string Url { get; set; } = "ws://localhost:7880";

    public bool IsCloud => Url.StartsWith("wss://", StringComparison.OrdinalIgnoreCase) ||
                           Url.Contains("livekit.cloud", StringComparison.OrdinalIgnoreCase);

    public LiveKitRedactedSummary GetRedactedSummary()
    {
        return new LiveKitRedactedSummary
        {
            ApiKeyRedacted = string.IsNullOrWhiteSpace(ApiKey) ? "[NOT_CONFIGURED]" : "***REDACTED***",
            ApiSecretRedacted = string.IsNullOrWhiteSpace(ApiSecret) ? "[NOT_CONFIGURED]" : "***REDACTED***",
            Url = Url,
            IsCloud = IsCloud,
            IsValid = !string.IsNullOrWhiteSpace(ApiKey) && !string.IsNullOrWhiteSpace(ApiSecret)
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

        if (string.IsNullOrWhiteSpace(options.ApiSecret))
        {
            failures.Add("Missing LiveKit API Secret detected: LiveKit__ApiSecret / LIVEKIT_API_SECRET is required.");
        }

        if (string.IsNullOrWhiteSpace(options.Url))
        {
            failures.Add("Missing LiveKit URL detected: LiveKit__Url / LIVEKIT_URL is required.");
        }

        if (failures.Count > 0)
        {
            return ValidateOptionsResult.Fail(failures);
        }

        return ValidateOptionsResult.Success;
    }
}
