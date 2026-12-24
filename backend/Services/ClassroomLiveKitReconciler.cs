using LampOfWisdom.Backend.Options;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Services;

public sealed class ClassroomLiveKitReconciler : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ClassroomLiveKitOptions _options;
    private readonly ILogger<ClassroomLiveKitReconciler> _logger;

    public ClassroomLiveKitReconciler(
        IServiceScopeFactory scopeFactory,
        IOptions<ClassroomLiveKitOptions> options,
        ILogger<ClassroomLiveKitReconciler> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (_options.ReconciliationIntervalSeconds is < 5 or > 300 ||
            _options.TutorReconnectGraceSeconds is < 30 or > 3600 ||
            _options.ProvisioningRetryBaseSeconds is < 1 or > 300 ||
            _options.ProvisioningRetryMaxSeconds < _options.ProvisioningRetryBaseSeconds ||
            _options.ProvisioningRetryMaxSeconds > 3600)
        {
            throw new InvalidOperationException("Classroom LiveKit reconciliation settings are outside their allowed ranges.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var workflow = scope.ServiceProvider.GetRequiredService<IClassroomWorkflowService>();
                await workflow.ReconcileLiveKitAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    "Classroom LiveKit reconciliation failed with {ExceptionType}.",
                    exception.GetType().Name);
            }

            await Task.Delay(
                TimeSpan.FromSeconds(_options.ReconciliationIntervalSeconds),
                stoppingToken);
        }
    }
}
