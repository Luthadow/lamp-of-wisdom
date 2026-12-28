using System.Security.Cryptography;
using System.Text;
using LampOfWisdom.Backend.Data;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Services;

public sealed record EmailEnqueueRequest(
    string IdempotencyKey,
    string SenderKey,
    string TemplateKey,
    string Category,
    EmailTemplateData Data);

public interface IEmailOutbox
{
    Task<EmailOutboxEntity> EnqueueAsync(
        EmailEnqueueRequest request,
        CancellationToken cancellationToken = default);
}

public sealed class EmailOutboxService(
    LampDbContext db,
    IEmailPayloadProtection payloadProtection) : IEmailOutbox
{
    public async Task<EmailOutboxEntity> EnqueueAsync(
        EmailEnqueueRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.IdempotencyKey) || request.IdempotencyKey.Length > 200)
        {
            throw new ArgumentException("Email idempotency key must contain 1 to 200 characters.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Data.RecipientAddress) ||
            request.Data.RecipientAddress.Length > 320 ||
            request.Data.RecipientAddress.Contains('\r') ||
            request.Data.RecipientAddress.Contains('\n'))
        {
            throw new ArgumentException("A valid email recipient is required.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.SenderKey) || request.SenderKey.Length > 32 ||
            string.IsNullOrWhiteSpace(request.TemplateKey) || request.TemplateKey.Length > 100 ||
            string.IsNullOrWhiteSpace(request.Category) || request.Category.Length > 32)
        {
            throw new ArgumentException("Email sender, template, and category are required.", nameof(request));
        }

        var existingLocal = db.EmailOutbox.Local
            .FirstOrDefault(item => item.IdempotencyKey == request.IdempotencyKey);
        var existing = existingLocal ?? await db.EmailOutbox
            .SingleOrDefaultAsync(
                item => item.IdempotencyKey == request.IdempotencyKey,
                cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        var email = new EmailOutboxEntity
        {
            EmailId = Guid.NewGuid().ToString("N"),
            IdempotencyKey = request.IdempotencyKey,
            SenderKey = request.SenderKey,
            TemplateKey = request.TemplateKey,
            Category = request.Category,
            ProtectedPayload = payloadProtection.Protect(request.Data),
            Status = EmailDeliveryStatuses.Queued,
            CreatedAtUtc = DateTime.UtcNow,
            NextAttemptAtUtc = DateTime.UtcNow
        };

        db.EmailOutbox.Add(email);
        return email;
    }

    public static string IdempotencyKey(string eventName, string stableKey)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(stableKey)));
        return $"{eventName}:{hash}";
    }
}
