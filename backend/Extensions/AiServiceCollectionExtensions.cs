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

        // 2. Register Options Validator
        services.AddSingleton<IValidateOptions<AiOptions>, AiOptionsValidator>();

        // 3. Register HttpClient for OpenAiService
        services.AddHttpClient<IOpenAiService, OpenAiService>();

        // 4. Register Cost Governance Service
        services.AddSingleton<IAiCostGovernanceService, AiCostGovernanceService>();

        return services;
    }
}
