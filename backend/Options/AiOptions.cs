using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Options;

public class AiOptions
{
    public const string SectionName = "AiServices";

    public string OpenAiApiKey { get; set; } = string.Empty;
    public string OpenAiOrganizationId { get; set; } = string.Empty;
    public string DefaultModel { get; set; } = "gpt-4o-mini";
    public double TimeoutSeconds { get; set; } = 30.0;
    public int MaxRetries { get; set; } = 3;
    public decimal ZarPerUsdExchangeRate { get; set; } = 18.00m;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(OpenAiApiKey) &&
                                !OpenAiApiKey.StartsWith("sk-proj-placeholder", StringComparison.OrdinalIgnoreCase);

    public AiRedactedSummary GetRedactedSummary()
    {
        return new AiRedactedSummary
        {
            ApiKeyRedacted = RedactValue(OpenAiApiKey, 7, 4),
            DefaultModel = DefaultModel,
            TimeoutSeconds = TimeoutSeconds,
            MaxRetries = MaxRetries,
            ZarPerUsdExchangeRate = ZarPerUsdExchangeRate,
            IsConfigured = IsConfigured
        };
    }

    private static string RedactValue(string value, int prefixLen, int suffixLen)
    {
        if (string.IsNullOrWhiteSpace(value)) return "[EMPTY]";
        if (value.Length <= prefixLen + suffixLen) return "***REDACTED***";
        var prefix = value.Substring(0, prefixLen);
        var suffix = value.Substring(value.Length - suffixLen);
        return $"{prefix}***REDACTED***{suffix}";
    }
}

public class AiRedactedSummary
{
    public string ApiKeyRedacted { get; set; } = string.Empty;
    public string DefaultModel { get; set; } = "gpt-4o-mini";
    public double TimeoutSeconds { get; set; } = 30.0;
    public int MaxRetries { get; set; } = 3;
    public decimal ZarPerUsdExchangeRate { get; set; } = 18.00m;
    public bool IsConfigured { get; set; }
}

public class AiOptionsValidator : IValidateOptions<AiOptions>
{
    public ValidateOptionsResult Validate(string? name, AiOptions options)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.OpenAiApiKey))
        {
            failures.Add("Missing OpenAI API Key detected: AiServices__OpenAiApiKey / OPENAI_API_KEY is required.");
        }

        if (string.IsNullOrWhiteSpace(options.DefaultModel))
        {
            failures.Add("Missing default AI model: AiServices__DefaultModel is required.");
        }

        if (options.TimeoutSeconds <= 0)
        {
            failures.Add("TimeoutSeconds must be greater than zero.");
        }

        if (failures.Count > 0)
        {
            return ValidateOptionsResult.Fail(failures);
        }

        return ValidateOptionsResult.Success;
    }
}
