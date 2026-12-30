using System.Reflection;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Tests;

public static class HostedServiceLifecycleTests
{
    public static async Task RunAllTestsAsync()
    {
        var workflow = DispatchProxy.Create<IClassroomWorkflowService, ReconciliationWorkflowProxy>();
        var recorder = (ReconciliationWorkflowProxy)(object)workflow;
        using var host = new HostBuilder()
            .ConfigureServices(services =>
            {
                services.AddLogging();
                services.AddSingleton<IOptions<EmailOptions>>(
                    Microsoft.Extensions.Options.Options.Create(
                        new EmailOptions { Enabled = false, PollIntervalSeconds = 1 }));
                services.AddSingleton<IOptions<PlatformEventDispatcherOptions>>(
                    Microsoft.Extensions.Options.Options.Create(
                        new PlatformEventDispatcherOptions { Enabled = false }));
                services.AddSingleton<IOptions<ClassroomLiveKitOptions>>(
                    Microsoft.Extensions.Options.Options.Create(
                        new ClassroomLiveKitOptions { ReconciliationIntervalSeconds = 5 }));
                services.AddSingleton<EmailWorkerState>();
                services.AddSingleton(workflow);
                services.AddHostedService<EmailOutboxDispatcher>();
                services.AddHostedService<PlatformEventDispatcher>();
                services.AddHostedService<ClassroomLiveKitReconciler>();
            })
            .Build();

        using var startupTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await host.StartAsync(startupTimeout.Token);
        await recorder.ReconciliationStarted.Task.WaitAsync(startupTimeout.Token);
        Console.WriteLine("[PASS] Host startup completes while a hosted reconciliation operation is pending.");

        using var shutdownTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await host.StopAsync(shutdownTimeout.Token);
        Console.WriteLine("[PASS] Hosted services stop promptly after cancellation.");
    }
}

public class ReconciliationWorkflowProxy : DispatchProxy
{
    public TaskCompletionSource ReconciliationStarted { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod?.Name != nameof(IClassroomWorkflowService.ReconcileLiveKitAsync) ||
            args is not [{ } cancellationTokenObject] ||
            cancellationTokenObject is not CancellationToken cancellationToken)
        {
            throw new NotSupportedException($"Unexpected classroom workflow call: {targetMethod?.Name}.");
        }

        ReconciliationStarted.TrySetResult();
        return Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
    }
}
