using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Extensions;

public static class PayFastServiceCollectionExtensions
{
    public static IServiceCollection AddPayFastServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. Bind Options
        services.Configure<PayFastOptions>(configuration.GetSection(PayFastOptions.SectionName));
        services.Configure<CommercialActivationSwitchesOptions>(configuration.GetSection(CommercialActivationSwitchesOptions.SectionName));

        // Payment execution is hard-blocked until durable processing is implemented, so missing
        // provider credentials must not prevent unrelated authenticated backend features from starting.
        services.AddSingleton<IPayFastService, PayFastService>();

        return services;
    }
}
