using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Options;

public class PayFastOptions
{
    public const string SectionName = "PayFast";

    public const string SandboxProcessUrl = "https://sandbox.payfast.co.za/eng/process";
    public const string SandboxValidateUrl = "https://sandbox.payfast.co.za/eng/query/validate";
    public const string LiveProcessUrl = "https://www.payfast.co.za/eng/process";
    public const string LiveValidateUrl = "https://www.payfast.co.za/eng/query/validate";

    [Required(ErrorMessage = "Missing Merchant ID detected: PayFast__MerchantId is required.")]
    public string MerchantId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Missing Merchant Key detected: PayFast__MerchantKey is required.")]
    public string MerchantKey { get; set; } = string.Empty;

    [Required(ErrorMessage = "Missing Passphrase detected: PayFast__Passphrase is required.")]
    public string Passphrase { get; set; } = string.Empty;

    public string Environment { get; set; } = "sandbox";

    public bool IsSandbox => string.Equals(Environment, "sandbox", StringComparison.OrdinalIgnoreCase);

    public string ProcessUrl => IsSandbox ? SandboxProcessUrl : LiveProcessUrl;
    public string ValidateUrl => IsSandbox ? SandboxValidateUrl : LiveValidateUrl;

    public PayFastRedactedSummary GetRedactedSummary(bool isDevEnvironment = true)
    {
        return new PayFastRedactedSummary
        {
            MerchantIdRedacted = RedactValue(MerchantId, 3, 2),
            MerchantKeyRedacted = RedactValue(MerchantKey, 4, 3),
            PassphraseRedacted = "***REDACTED***",
            Environment = Environment,
            ProcessUrl = ProcessUrl,
            ValidateUrl = ValidateUrl,
            IsSandbox = IsSandbox
        };
    }

    private static string RedactValue(string value, int prefixLen, int suffixLen)
    {
        if (string.IsNullOrWhiteSpace(value)) return "[EMPTY]";
        if (value.Length <= prefixLen + suffixLen) return "***REDACTED***";
        var prefix = value.Substring(0, prefixLen);
        var suffix = value.Substring(value.Length - suffixLen);
        var mask = new string('*', Math.Max(4, value.Length - prefixLen - suffixLen));
        return $"{prefix}{mask}{suffix}";
    }
}

public class PayFastRedactedSummary
{
    public string MerchantIdRedacted { get; set; } = string.Empty;
    public string MerchantKeyRedacted { get; set; } = string.Empty;
    public string PassphraseRedacted { get; set; } = "***REDACTED***";
    public string Environment { get; set; } = "sandbox";
    public string ProcessUrl { get; set; } = string.Empty;
    public string ValidateUrl { get; set; } = string.Empty;
    public bool IsSandbox { get; set; } = true;
}

public class PayFastOptionsValidator : IValidateOptions<PayFastOptions>
{
    private readonly bool _isDevelopment;

    public PayFastOptionsValidator(bool isDevelopment = true)
    {
        _isDevelopment = isDevelopment;
    }

    public ValidateOptionsResult Validate(string? name, PayFastOptions options)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.MerchantId))
        {
            failures.Add("Missing Merchant ID detected: PayFast__MerchantId is required.");
        }

        if (string.IsNullOrWhiteSpace(options.MerchantKey))
        {
            failures.Add("Missing Merchant Key detected: PayFast__MerchantKey is required.");
        }

        if (string.IsNullOrWhiteSpace(options.Passphrase))
        {
            failures.Add("Missing Passphrase detected: PayFast__Passphrase is required.");
        }

        if (_isDevelopment && string.Equals(options.Environment, "live", StringComparison.OrdinalIgnoreCase))
        {
            failures.Add("Accidental Live endpoint selection blocked in development environment.");
        }

        if (failures.Count > 0)
        {
            return ValidateOptionsResult.Fail(failures);
        }

        return ValidateOptionsResult.Success;
    }
}
