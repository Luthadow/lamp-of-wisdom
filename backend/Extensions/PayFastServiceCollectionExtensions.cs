using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Extensions;

public static class PayFastServiceCollectionExtensions
{
    public static IServiceCollection AddPayFastServices(
        this IServiceCollection services,
        IConfiguration configuration,
        bool isDevelopment = true)
    {
        // 1. Bind Options
        services.Configure<PayFastOptions>(configuration.GetSection(PayFastOptions.SectionName));
        services.Configure<CommercialActivationSwitchesOptions>(configuration.GetSection(CommercialActivationSwitchesOptions.SectionName));

        // 2. Register Startup Options Validator
        services.AddSingleton<IValidateOptions<PayFastOptions>>(new PayFastOptionsValidator(isDevelopment));

        // 3. Register PayFast Integration Service
        services.AddSingleton<IPayFastService, PayFastService>();

        return services;
    }
}
