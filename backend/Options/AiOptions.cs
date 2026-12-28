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
    public int RequestsPerMinute { get; set; } = 60;
    public int MaxConcurrentRequests { get; set; } = 4;
    public decimal ZarPerUsdExchangeRate { get; set; } = 18.00m;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(OpenAiApiKey) &&
                                !OpenAiApiKey.StartsWith("sk-proj-placeholder", StringComparison.OrdinalIgnoreCase);

    public AiRedactedSummary GetRedactedSummary()
    {
        return new AiRedactedSummary
        {
            ApiKeyRedacted = string.IsNullOrWhiteSpace(OpenAiApiKey) ? "[NOT_CONFIGURED]" : "***REDACTED***",
            DefaultModel = DefaultModel,
            TimeoutSeconds = TimeoutSeconds,
            MaxRetries = MaxRetries,
            RequestsPerMinute = RequestsPerMinute,
            MaxConcurrentRequests = MaxConcurrentRequests,
            ZarPerUsdExchangeRate = ZarPerUsdExchangeRate,
            IsConfigured = IsConfigured
        };
    }

}

public class AiRedactedSummary
{
    public string ApiKeyRedacted { get; set; } = string.Empty;
    public string DefaultModel { get; set; } = "gpt-4o-mini";
    public double TimeoutSeconds { get; set; } = 30.0;
    public int MaxRetries { get; set; } = 3;
    public int RequestsPerMinute { get; set; } = 60;
    public int MaxConcurrentRequests { get; set; } = 4;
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

        if (options.TimeoutSeconds > 120)
        {
            failures.Add("TimeoutSeconds cannot exceed 120 seconds.");
        }

        if (options.MaxRetries is < 0 or > 5)
        {
            failures.Add("MaxRetries must be between zero and five.");
        }

        if (options.RequestsPerMinute is < 1 or > 600)
        {
            failures.Add("RequestsPerMinute must be between 1 and 600.");
        }

        if (options.MaxConcurrentRequests is < 1 or > 32)
        {
            failures.Add("MaxConcurrentRequests must be between 1 and 32.");
        }

        if (failures.Count > 0)
        {
            return ValidateOptionsResult.Fail(failures);
        }

        return ValidateOptionsResult.Success;
    }
}
