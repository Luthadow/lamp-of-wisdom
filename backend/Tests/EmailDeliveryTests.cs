using System.Security.Cryptography;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace LampOfWisdom.Backend.Tests;

public static class EmailDeliveryTests
{
    private static readonly string TestEmailEncryptionKey =
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));

    public static void RunAllTests()
    {
        ConfigurationRequiresIndependentSenderCredentials();
        ConsecutiveDotAddressesAreRejected();
        ProtectedPayloadsRoundTripAndRejectTampering();
        TemplatesEscapeUserContentAndProvideTextFallback();
        OutboxQueuesEncryptedMessagesAsQueued();
        DeliveryProcessorPersistsSuccessAndRetryOutcomes();
    }

    private static void ConfigurationRequiresIndependentSenderCredentials()
    {
        var values = new Dictionary<string, string?>
        {
            ["EMAIL_ENABLED"] = "true",
            ["EMAIL_PAYMENTS_PASSWORD"] = "payments-secret",
            ["EMAIL_ACCOUNTS_PASSWORD"] = "accounts-secret"
        };
        var options = EmailOptions.FromConfiguration(new ConfigurationBuilder().AddInMemoryCollection(values).Build());
        var payments = options.GetSenderStatuses().Single(item => item.SenderKey == EmailSenderKeys.Payments);
        var accounts = options.GetSenderStatuses().Single(item => item.SenderKey == EmailSenderKeys.Accounts);
        var security = options.GetSenderStatuses().Single(item => item.SenderKey == EmailSenderKeys.Security);

        Assert(options.Enabled && payments.Configured && accounts.Configured && !security.Configured,
            "Sender configuration is evaluated independently and email activation is explicit.");
        Assert(security.MissingFields.Contains("password"),
            "Incomplete sender status names a missing field without returning any credential value.");
    }

    private static void ConsecutiveDotAddressesAreRejected()
    {
        var invalidOptions = EmailOptions.FromConfiguration(
            new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["EMAIL_ACCOUNTS_PASSWORD"] = "test-only-password",
                    ["EMAIL_ACCOUNTS_FROM_ADDRESS"] = "first..last@example.test"
                })
                .Build());
        var validOptions = EmailOptions.FromConfiguration(
            new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["EMAIL_ACCOUNTS_PASSWORD"] = "test-only-password",
                    ["EMAIL_ACCOUNTS_FROM_ADDRESS"] = "ada.lovelace+lamp@example.test"
                })
                .Build());

        Assert(
            !invalidOptions.GetSenderStatuses().Single(item => item.SenderKey == EmailSenderKeys.Accounts).Configured,
            "Email sender addresses containing consecutive dots are rejected.");
        Assert(
            validOptions.GetSenderStatuses().Single(item => item.SenderKey == EmailSenderKeys.Accounts).Configured,
            "Valid plus-address sender addresses remain accepted.");
    }

    private static void ProtectedPayloadsRoundTripAndRejectTampering()
    {
        var protector = CreateProtection();
        var data = new EmailTemplateData(
            "learner@example.test",
            "Ada",
            "https://www.lampofwisdom.com/reset-password#token=one-time-secret");

        var protectedValue = protector.Protect(data);
        Assert(!protectedValue.Contains("one-time-secret", StringComparison.Ordinal),
            "Email outbox payloads do not store bearer links in plaintext.");
        var restored = protector.Unprotect<EmailTemplateData>(protectedValue);
        Assert(restored == data, "Protected email payload can be decrypted using the dedicated email encryption key.");

        var sameKeyProtector = CreateProtection();
        Assert(sameKeyProtector.Unprotect<EmailTemplateData>(protectedValue) == data,
            "The same persistent email key can decrypt the payload across protection instances.");

        var otherKeyProtector = CreateProtection(
            Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)));
        try
        {
            otherKeyProtector.Unprotect<EmailTemplateData>(protectedValue);
            throw new InvalidOperationException("A different email encryption key must not decrypt the payload.");
        }
        catch (CryptographicException)
        {
            Console.WriteLine("[PASS] Email payloads cannot be decrypted with a different key.");
        }

        var jwtOnlyOptions = EmailPayloadProtectionOptions.FromConfiguration(
            new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["JWT_SIGNING_KEY"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48))
                })
                .Build());
        try
        {
            new EmailPayloadProtection(jwtOnlyOptions).Protect(data);
            throw new InvalidOperationException("The JWT signing key must not be used as an email encryption key.");
        }
        catch (InvalidOperationException exception) when (
            exception.Message.Contains("EMAIL_ENCRYPTION_KEY", StringComparison.Ordinal))
        {
            Console.WriteLine("[PASS] JWT_SIGNING_KEY alone cannot protect email payloads.");
        }

        var bytes = Convert.FromBase64String(protectedValue);
        bytes[^1] ^= 0x01;
        try
        {
            protector.Unprotect<EmailTemplateData>(Convert.ToBase64String(bytes));
            throw new InvalidOperationException("Tampered email payloads must not decrypt.");
        }
        catch (CryptographicException)
        {
            Console.WriteLine("[PASS] Tampered email payloads are rejected.");
        }
    }

    private static void TemplatesEscapeUserContentAndProvideTextFallback()
    {
        var renderer = new EmailTemplateRenderer(new EmailOptions());
        var email = renderer.Render(
            "account.email-verification",
            1,
            new EmailTemplateData(
                "learner@example.test",
                "<Ada>",
                "https://www.lampofwisdom.com/verify-email#token=private",
                "This link expires in 24 hours."));

        Assert(email.Subject == "Verify your email address" &&
               email.HtmlBody.Contains("&lt;Ada&gt;", StringComparison.Ordinal) &&
               !email.HtmlBody.Contains("<Ada>", StringComparison.Ordinal),
            "Email templates encode personalized user input before inserting it into HTML.");
        Assert(email.HtmlBody.Contains("href=", StringComparison.Ordinal) &&
               email.HtmlBody.Contains("lamp-of-wisdom-email-logo.svg", StringComparison.Ordinal) &&
               email.TextBody.Contains("https://www.lampofwisdom.com/verify-email", StringComparison.Ordinal),
            "Action email templates include the branded logo and HTML/plain-text alternatives.");

        try
        {
            renderer.Render("account.email-verification", 2, new EmailTemplateData("learner@example.test", "Ada"));
            throw new InvalidOperationException("Unknown email template versions must not silently render current content.");
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("[PASS] Unknown template versions are rejected explicitly.");
        }
    }

    private static void OutboxQueuesEncryptedMessagesAsQueued()
    {
        var options = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"email-outbox-{Guid.NewGuid():N}")
            .Options;
        using var db = new LampDbContext(options);
        var outbox = new EmailOutboxService(db, CreateProtection());
        var request = new EmailEnqueueRequest(
            EmailOutboxService.IdempotencyKey("test.email", "stable-event-id"),
            EmailSenderKeys.Accounts,
            "account.email-verification",
            "ESSENTIAL",
            new EmailTemplateData(
                "learner@example.test",
                "Ada",
                "https://www.lampofwisdom.com/verify-email#token=one-time-secret"));

        var queued = outbox.EnqueueAsync(request).GetAwaiter().GetResult();
        var duplicate = outbox.EnqueueAsync(request).GetAwaiter().GetResult();
        db.SaveChanges();

        Assert(queued.Status == EmailDeliveryStatuses.Queued &&
               db.EmailOutbox.Count() == 1 &&
               queued.TemplateVersion == 1 &&
               queued.EmailId == duplicate.EmailId &&
               db.EmailDeliveryAttempts.Count() == 0,
            "Email enqueue is idempotent and queued jobs are not represented as delivered.");
        Assert(EmailOutboxService.IdempotencyKey("test.email", "stable-event-id") == request.IdempotencyKey,
            "Stable event identifiers produce deterministic email idempotency keys.");
    }

    private static void DeliveryProcessorPersistsSuccessAndRetryOutcomes()
    {
        var dbOptions = new DbContextOptionsBuilder<LampDbContext>()
            .UseInMemoryDatabase($"email-processing-{Guid.NewGuid():N}")
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        using var db = new LampDbContext(dbOptions);
        var protection = CreateProtection();
        var workerState = new EmailWorkerState();
        var emailOptions = new EmailOptions
        {
            Enabled = true,
            MaxAttempts = 3,
            Accounts = new EmailSenderOptions(
                "mail.example.test", 465, "accounts@example.test", "separate-mailbox-secret", "accounts@example.test")
        };
        var successfulTransport = new StubEmailTransport();
        var processor = CreateProcessor(
            db,
            emailOptions,
            protection,
            successfulTransport,
            workerState);

        var successfulEmail = CreateClaimedEmail(protection, "success@example.test");
        db.EmailOutbox.Add(successfulEmail);
        db.SaveChanges();
        processor.ProcessAsync(successfulEmail, "worker-test", CancellationToken.None).GetAwaiter().GetResult();

        Assert(successfulEmail.Status == EmailDeliveryStatuses.Sent &&
               successfulEmail.SentAtUtc is not null &&
               db.EmailDeliveryAttempts.Single(item => item.EmailId == successfulEmail.EmailId).Status == EmailDeliveryStatuses.Sent,
            "Successful transport is the only path that marks an email sent and records its attempt.");

        var retryingTransport = new StubEmailTransport(new IOException("transient test failure"));
        var retryProcessor = CreateProcessor(db, emailOptions, protection, retryingTransport, workerState);
        var retryEmail = CreateClaimedEmail(protection, "retry@example.test");
        db.EmailOutbox.Add(retryEmail);
        db.SaveChanges();
        retryProcessor.ProcessAsync(retryEmail, "worker-test", CancellationToken.None).GetAwaiter().GetResult();

        Assert(retryEmail.Status == EmailDeliveryStatuses.RetryPending &&
               retryEmail.LastErrorType == nameof(IOException) &&
               retryEmail.NextAttemptAtUtc > DateTime.UtcNow &&
               db.EmailDeliveryAttempts.Single(item => item.EmailId == retryEmail.EmailId).Status == EmailDeliveryStatuses.RetryPending,
            "Transient SMTP transport failures are persisted for bounded retry without exposing exception text.");

        var invalidEmail = CreateClaimedEmail(protection, "not-an-email");
        db.EmailOutbox.Add(invalidEmail);
        db.SaveChanges();
        processor.ProcessAsync(invalidEmail, "worker-test", CancellationToken.None).GetAwaiter().GetResult();
        Assert(invalidEmail.Status == EmailDeliveryStatuses.Failed &&
               invalidEmail.LastErrorType == nameof(EmailPermanentFailureException),
            "Invalid recipients are permanently failed before the transport is called.");

        var consecutiveDotEmail = CreateClaimedEmail(protection, "first..last@example.test");
        db.EmailOutbox.Add(consecutiveDotEmail);
        db.SaveChanges();
        var successfulSendCount = successfulTransport.SendCount;
        processor.ProcessAsync(consecutiveDotEmail, "worker-test", CancellationToken.None).GetAwaiter().GetResult();
        Assert(consecutiveDotEmail.Status == EmailDeliveryStatuses.Failed &&
               consecutiveDotEmail.LastErrorType == nameof(EmailPermanentFailureException) &&
               successfulTransport.SendCount == successfulSendCount,
            "Consecutive-dot recipients are rejected before SMTP transport.");

        var authenticationTransport = new StubEmailTransport(
            new MailKit.Security.AuthenticationException("test authentication failure"));
        var authenticationProcessor = CreateProcessor(
            db,
            emailOptions,
            protection,
            authenticationTransport,
            workerState);
        var authenticationEmail = CreateClaimedEmail(protection, "auth-failure@example.test");
        db.EmailOutbox.Add(authenticationEmail);
        db.SaveChanges();
        authenticationProcessor.ProcessAsync(authenticationEmail, "worker-test", CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        Assert(authenticationEmail.Status == EmailDeliveryStatuses.Failed &&
               authenticationEmail.LastErrorType == nameof(MailKit.Security.AuthenticationException),
            "Rejected SMTP credentials fail visibly instead of retrying a permanent authentication error.");

        var manuallyRetriedEmail = CreateClaimedEmail(protection, "manual-retry@example.test");
        manuallyRetriedEmail.AttemptCount = 1;
        db.EmailOutbox.Add(manuallyRetriedEmail);
        db.EmailDeliveryAttempts.Add(new EmailDeliveryAttemptEntity
        {
            EmailId = manuallyRetriedEmail.EmailId,
            AttemptNumber = 1,
            Status = EmailDeliveryStatuses.DeadLetter,
            StartedAtUtc = DateTime.UtcNow.AddMinutes(-1),
            CompletedAtUtc = DateTime.UtcNow
        });
        db.SaveChanges();
        processor.ProcessAsync(manuallyRetriedEmail, "worker-test", CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        Assert(db.EmailDeliveryAttempts
                   .AsEnumerable()
                   .Where(item => item.EmailId == manuallyRetriedEmail.EmailId)
                   .OrderBy(item => item.AttemptNumber)
                   .Select(item => item.AttemptNumber)
                   .SequenceEqual([1, 2]),
            "Manual retries preserve monotonically increasing attempt history.");

        var exhaustedTransport = new StubEmailTransport(new IOException("exhausted test failure"));
        var exhaustedProcessor = CreateProcessor(db, emailOptions, protection, exhaustedTransport, workerState);
        var exhaustedEmail = CreateClaimedEmail(protection, "exhausted@example.test");
        exhaustedEmail.AttemptCount = emailOptions.MaxAttempts;
        db.EmailOutbox.Add(exhaustedEmail);
        db.SaveChanges();
        exhaustedProcessor.ProcessAsync(exhaustedEmail, "worker-test", CancellationToken.None).GetAwaiter().GetResult();

        Assert(exhaustedEmail.Status == EmailDeliveryStatuses.DeadLetter &&
               db.EmailDeliveryAttempts.Single(item => item.EmailId == exhaustedEmail.EmailId).Status == EmailDeliveryStatuses.DeadLetter,
            "Transient failures stop retrying at the configured maximum and are dead-lettered.");
    }

    private static EmailOutboxDeliveryProcessor CreateProcessor(
        LampDbContext db,
        EmailOptions options,
        IEmailPayloadProtection protection,
        IEmailTransport transport,
        EmailWorkerState workerState) =>
        new(
            db,
            Microsoft.Extensions.Options.Options.Create(options),
            protection,
            new EmailTemplateRenderer(options),
            transport,
            workerState,
            NullLogger<EmailOutboxDeliveryProcessor>.Instance);

    private static EmailOutboxEntity CreateClaimedEmail(
        IEmailPayloadProtection protection,
        string recipient) =>
        new()
        {
            EmailId = Guid.NewGuid().ToString("N"),
            IdempotencyKey = Guid.NewGuid().ToString("N"),
            SenderKey = EmailSenderKeys.Accounts,
            TemplateKey = "account.welcome",
            TemplateVersion = 1,
            Category = "ESSENTIAL",
            ProtectedPayload = protection.Protect(new EmailTemplateData(recipient, "Ada")),
            Status = EmailDeliveryStatuses.Processing,
            AttemptCount = 1,
            LeaseOwner = "worker-test",
            LeaseExpiresAtUtc = DateTime.UtcNow.AddMinutes(2)
        };

    private static EmailPayloadProtection CreateProtection(string? encryptionKey = null) =>
        new(new EmailPayloadProtectionOptions
        {
            EncryptionKey = encryptionKey ?? TestEmailEncryptionKey
        });

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }

        Console.WriteLine($"[PASS] {message}");
    }

    private sealed class StubEmailTransport(Exception? failure = null) : IEmailTransport
    {
        public int SendCount { get; private set; }

        public Task SendAsync(
            EmailSenderOptions sender,
            OutboundEmail message,
            int timeoutSeconds,
            CancellationToken cancellationToken)
        {
            SendCount++;
            if (failure is not null)
            {
                throw failure;
            }

            return Task.CompletedTask;
        }
    }
}
