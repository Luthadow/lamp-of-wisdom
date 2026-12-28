using System.Security.Cryptography;
using System.Text.Json;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Options;
using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Services;

public sealed class EmailOutboxDeliveryProcessor(
    LampDbContext db,
    IOptions<EmailOptions> options,
    IEmailPayloadProtection payloadProtection,
    IEmailTemplateRenderer templateRenderer,
    IEmailTransport transport,
    EmailWorkerState workerState,
    ILogger<EmailOutboxDeliveryProcessor> logger)
{
    private readonly EmailOptions _options = options.Value;

    public async Task ProcessAsync(
        EmailOutboxEntity claimed,
        string leaseOwner,
        CancellationToken cancellationToken)
    {
        var started = DateTime.UtcNow;
        var attempt = new EmailDeliveryAttemptEntity
        {
            EmailId = claimed.EmailId,
            Status = EmailDeliveryStatuses.Processing,
            StartedAtUtc = started
        };
        Exception? failure = null;

        try
        {
            var sender = _options.GetSender(claimed.SenderKey)
                ?? throw new EmailPermanentFailureException("Email sender account is unknown.");
            var data = payloadProtection.Unprotect<EmailTemplateData>(claimed.ProtectedPayload);
            ValidateRecipient(data.RecipientAddress);
            var rendered = templateRenderer.Render(claimed.TemplateKey, claimed.TemplateVersion, data);
            await transport.SendAsync(
                sender,
                new OutboundEmail(data.RecipientAddress, rendered.Subject, rendered.HtmlBody, rendered.TextBody),
                _options.TimeoutSeconds,
                cancellationToken);
            attempt.Status = EmailDeliveryStatuses.Sent;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            failure = exception;
            attempt.Status = IsPermanentFailure(exception)
                ? EmailDeliveryStatuses.Failed
                : EmailDeliveryStatuses.RetryPending;
            attempt.ErrorType = exception.GetType().Name;
        }

        attempt.CompletedAtUtc = DateTime.UtcNow;
        attempt.DurationMilliseconds = (int)Math.Clamp(
            (attempt.CompletedAtUtc.Value - started).TotalMilliseconds,
            0,
            int.MaxValue);

        EmailOutboxEntity? updated = null;
        var strategy = db.Database.CreateExecutionStrategy();
        var firstExecution = true;
        await strategy.ExecuteAsync(async () =>
        {
            if (!firstExecution)
            {
                db.ChangeTracker.Clear();
            }
            firstExecution = false;

            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            var current = await db.EmailOutbox.SingleOrDefaultAsync(
                item => item.EmailId == claimed.EmailId && item.LeaseOwner == leaseOwner,
                cancellationToken);
            if (current is null)
            {
                return;
            }

            attempt.AttemptNumber = (await db.EmailDeliveryAttempts
                .Where(item => item.EmailId == claimed.EmailId)
                .MaxAsync(item => (int?)item.AttemptNumber, cancellationToken) ?? 0) + 1;
            db.EmailDeliveryAttempts.Add(attempt);
            current.LeaseOwner = null;
            current.LeaseExpiresAtUtc = null;
            if (failure is null)
            {
                current.Status = EmailDeliveryStatuses.Sent;
                current.SentAtUtc = attempt.CompletedAtUtc;
                current.LastErrorType = null;
            }
            else
            {
                current.LastErrorType = failure.GetType().Name;
                if (attempt.Status == EmailDeliveryStatuses.Failed)
                {
                    current.Status = EmailDeliveryStatuses.Failed;
                }
                else if (current.AttemptCount >= _options.MaxAttempts)
                {
                    current.Status = EmailDeliveryStatuses.DeadLetter;
                    attempt.Status = EmailDeliveryStatuses.DeadLetter;
                }
                else
                {
                    current.Status = EmailDeliveryStatuses.RetryPending;
                    current.NextAttemptAtUtc = DateTime.UtcNow.Add(GetRetryDelay(current.AttemptCount));
                }
            }

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            updated = current;
            if (failure is null)
            {
                workerState.MarkDelivered();
            }
        });

        if (failure is not null && updated is not null)
        {
            logger.LogWarning(
                "Email {EmailId} template {TemplateKey} failed with {ExceptionType}; state is {Status}.",
                claimed.EmailId,
                claimed.TemplateKey,
                failure.GetType().Name,
                updated.Status);
        }
    }

    private static void ValidateRecipient(string recipient)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(recipient) ||
                recipient.Contains('\r') ||
                recipient.Contains('\n') ||
                new System.Net.Mail.MailAddress(recipient).Address != recipient)
            {
                throw new EmailPermanentFailureException("Email recipient address is invalid.");
            }
        }
        catch (FormatException exception)
        {
            throw new EmailPermanentFailureException("Email recipient address is invalid.", exception);
        }
    }

    private static bool IsPermanentFailure(Exception exception) =>
        exception is EmailPermanentFailureException ||
        exception is MailKit.Security.AuthenticationException ||
        exception is CryptographicException ||
        exception is JsonException ||
        exception is ArgumentException ||
        exception is SmtpCommandException smtpException && (int)smtpException.StatusCode >= 500;

    private static TimeSpan GetRetryDelay(int attempt)
    {
        var exponentialSeconds = Math.Min(3600, Math.Pow(2, Math.Min(attempt, 11)));
        return TimeSpan.FromSeconds(exponentialSeconds * (0.5 + Random.Shared.NextDouble()));
    }
}
