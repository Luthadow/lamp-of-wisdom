using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Extensions;

public static class LiveKitServiceCollectionExtensions
{
    public static IServiceCollection AddLiveKitServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. Bind Options
        services.Configure<LiveKitOptions>(configuration.GetSection(LiveKitOptions.SectionName));
        services.Configure<ClassroomLiveKitOptions>(
            configuration.GetSection(ClassroomLiveKitOptions.SectionName));

        // 2. Register Options Validator
        services.AddSingleton<IValidateOptions<LiveKitOptions>, LiveKitOptionsValidator>();

        // 3. Register Services
        services.AddSingleton<ILiveKitService, LiveKitService>();
        services.AddScoped<IClassroomWorkflowService, ClassroomWorkflowService>();
        services.AddScoped<IClassroomLessonWorkflowService, ClassroomLessonWorkflowService>();
        services.AddScoped<ILiveKitWebhookService, LiveKitWebhookService>();
        services.AddScoped<IPlatformEventConsumer, LiveKitParticipantRevocationEventConsumer>();
        services.AddScoped<IPlatformEventConsumer, LiveKitClassroomCloseEventConsumer>();
        services.AddHostedService<ClassroomLiveKitReconciler>();

        return services;
    }
}
