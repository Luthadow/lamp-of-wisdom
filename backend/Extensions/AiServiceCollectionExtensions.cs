using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Extensions;

public static class AiServiceCollectionExtensions
{
    public static IServiceCollection AddAiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. Bind Options
        services.Configure<AiOptions>(configuration.GetSection(AiOptions.SectionName));

        // 2. Post-configure to sanitize whitespace/newlines and support OPENAI_API_KEY fallback
        services.PostConfigure<AiOptions>(options =>
        {
            if (string.IsNullOrWhiteSpace(options.OpenAiApiKey))
            {
                options.OpenAiApiKey = configuration["OPENAI_API_KEY"] ?? string.Empty;
            }
            if (!string.IsNullOrWhiteSpace(options.OpenAiApiKey))
            {
                options.OpenAiApiKey = options.OpenAiApiKey.Trim(' ', '\t', '\r', '\n', '"', '\'');
                if (options.OpenAiApiKey.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    options.OpenAiApiKey = options.OpenAiApiKey.Substring(7).Trim();
                }
            }
            if (!string.IsNullOrWhiteSpace(options.OpenAiOrganizationId))
            {
                options.OpenAiOrganizationId = options.OpenAiOrganizationId.Trim(' ', '\t', '\r', '\n', '"', '\'');
            }
        });

        // 3. Register Options Validator
        services.AddSingleton<IValidateOptions<AiOptions>, AiOptionsValidator>();

        // 4. Register HttpClient for OpenAiService
        services.AddSingleton<AiRequestGovernor>();
        services.AddHttpClient<IOpenAiService, OpenAiService>();

        // 5. Register Cost Governance Service
        services.AddSingleton<IAiCostGovernanceService, AiCostGovernanceService>();

        return services;
    }
}
