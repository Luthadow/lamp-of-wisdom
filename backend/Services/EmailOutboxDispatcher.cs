using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Services;

public sealed class EmailOutboxDispatcher : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly EmailOptions _options;
    private readonly EmailWorkerState _workerState;
    private readonly ILogger<EmailOutboxDispatcher> _logger;
    private readonly string _leaseOwner = $"{Environment.MachineName}:{Environment.ProcessId}:{Guid.NewGuid():N}";
    private bool _warnedDisabled;
    private bool _warnedMissingAccounts;

    public EmailOutboxDispatcher(
        IServiceScopeFactory scopeFactory,
        IOptions<EmailOptions> options,
        EmailWorkerState workerState,
        ILogger<EmailOutboxDispatcher> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _workerState = workerState;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _workerState.SetEnabled(false);
            _logger.LogInformation("Email delivery is disabled. Persisted email jobs remain queued.");
        }

        if (_options.Enabled && !_options.IsValidForProcessing(out var configurationError))
        {
            _workerState.SetEnabled(false);
            _logger.LogError("Email worker configuration is invalid: {ConfigurationError}", configurationError);
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            _workerState.MarkPoll();
            if (!_options.Enabled)
            {
                if (!_warnedDisabled)
                {
                    _logger.LogWarning("Set EMAIL_ENABLED=true to start processing email outbox messages.");
                    _warnedDisabled = true;
                }

                await Task.Delay(TimeSpan.FromSeconds(_options.PollIntervalSeconds), stoppingToken);
                continue;
            }

            var configuredSenderKeys = _options.GetSenderStatuses()
                .Where(status => status.Configured)
                .Select(status => status.SenderKey)
                .ToArray();
            _workerState.SetEnabled(configuredSenderKeys.Length > 0);
            if (configuredSenderKeys.Length == 0)
            {
                if (!_warnedMissingAccounts)
                {
                    _logger.LogWarning("Email delivery is enabled, but no sender account has complete credentials.");
                    _warnedMissingAccounts = true;
                }

                await Task.Delay(TimeSpan.FromSeconds(_options.PollIntervalSeconds), stoppingToken);
                continue;
            }

            try
            {
                var processed = await DispatchBatchAsync(configuredSenderKeys, stoppingToken);
                if (processed > 0)
                {
                    continue;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    "Email outbox batch failed with {ExceptionType}.",
                    exception.GetType().Name);
            }

            await Task.Delay(TimeSpan.FromSeconds(_options.PollIntervalSeconds), stoppingToken);
        }
    }

    private async Task<int> DispatchBatchAsync(string[] senderKeys, CancellationToken cancellationToken)
    {
        var claimed = await ClaimBatchAsync(senderKeys, cancellationToken);
        await Parallel.ForEachAsync(
            claimed,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = _options.MaxConcurrency,
                CancellationToken = cancellationToken
            },
            async (email, token) =>
            {
                _workerState.EnterProcessing();
                try
                {
                    await ProcessEmailAsync(email, token);
                }
                finally
                {
                    _workerState.ExitProcessing();
                }
            });

        return claimed.Count;
    }

    private async Task<List<EmailOutboxEntity>> ClaimBatchAsync(
        string[] senderKeys,
        CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<LampDbContext>();
        if (!db.Database.IsNpgsql())
        {
            throw new InvalidOperationException("The email dispatcher requires PostgreSQL.");
        }

        var now = DateTime.UtcNow;
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            var claimed = await db.EmailOutbox
                .FromSqlInterpolated($"""
                    SELECT * FROM email_outbox
                    WHERE "SenderKey" = ANY ({senderKeys})
                      AND (
                        (("Status" = 'QUEUED' OR "Status" = 'RETRY_PENDING')
                          AND "NextAttemptAtUtc" <= {now}
                          AND "AttemptCount" < {_options.MaxAttempts})
                        OR ("Status" = 'PROCESSING' AND "LeaseExpiresAtUtc" <= {now})
                      )
                    ORDER BY "NextAttemptAtUtc", "CreatedAtUtc", "EmailId"
                    LIMIT {Math.Min(_options.BatchSize, _options.MaxConcurrency)}
                    FOR UPDATE SKIP LOCKED
                    """)
                .ToListAsync(cancellationToken);

            foreach (var email in claimed)
            {
                if (email.AttemptCount >= _options.MaxAttempts)
                {
                    email.Status = EmailDeliveryStatuses.DeadLetter;
                    email.LastErrorType = "MaximumAttemptsExceeded";
                    email.LeaseOwner = null;
                    email.LeaseExpiresAtUtc = null;
                    continue;
                }

                email.Status = EmailDeliveryStatuses.Processing;
                email.LeaseOwner = _leaseOwner;
                email.LeaseExpiresAtUtc = now.AddSeconds(Math.Max(300, _options.TimeoutSeconds * 4));
                email.AttemptCount++;
                email.LastAttemptAtUtc = now;
            }

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return claimed.Where(email => email.Status == EmailDeliveryStatuses.Processing).ToList();
        });
    }

    private async Task ProcessEmailAsync(EmailOutboxEntity claimed, CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var processor = scope.ServiceProvider.GetRequiredService<EmailOutboxDeliveryProcessor>();
        await processor.ProcessAsync(claimed, _leaseOwner, cancellationToken);
    }
}
