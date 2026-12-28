using System.Net.Mail;
using MailKit.Security;
using MimeKit;
using LampOfWisdom.Backend.Options;

namespace LampOfWisdom.Backend.Services;

public sealed record OutboundEmail(
    string RecipientAddress,
    string Subject,
    string HtmlBody,
    string TextBody);

public interface IEmailTransport
{
    Task SendAsync(
        EmailSenderOptions sender,
        OutboundEmail message,
        int timeoutSeconds,
        CancellationToken cancellationToken);
}

public sealed class MailKitEmailTransport : IEmailTransport
{
    public async Task SendAsync(
        EmailSenderOptions sender,
        OutboundEmail outboundEmail,
        int timeoutSeconds,
        CancellationToken cancellationToken)
    {
        var recipient = ParseAddress(outboundEmail.RecipientAddress);
        var from = ParseAddress(sender.FromAddress);
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(sender.FromName, from.Address));
        message.To.Add(recipient);
        message.Subject = outboundEmail.Subject;
        message.Body = new BodyBuilder
        {
            TextBody = outboundEmail.TextBody,
            HtmlBody = outboundEmail.HtmlBody
        }.ToMessageBody();

        using var client = new MailKit.Net.Smtp.SmtpClient
        {
            Timeout = checked(timeoutSeconds * 1000)
        };
        await client.ConnectAsync(
            sender.Host,
            sender.Port,
            SecureSocketOptions.SslOnConnect,
            cancellationToken);
        await client.AuthenticateAsync(sender.Username, sender.Password, cancellationToken);
        await client.SendAsync(MimeKit.FormatOptions.Default, new MailKit.SendRequest(message), cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }

    private static MailboxAddress ParseAddress(string address)
    {
        if (string.IsNullOrWhiteSpace(address) || address.Contains('\r') || address.Contains('\n'))
        {
            throw new EmailPermanentFailureException("Email address is invalid.");
        }

        try
        {
            var parsed = new MailAddress(address);
            return new MailboxAddress(parsed.DisplayName, parsed.Address);
        }
        catch (FormatException exception)
        {
            throw new EmailPermanentFailureException("Email address is invalid.", exception);
        }
    }
}

public sealed class EmailPermanentFailureException(string message, Exception? innerException = null)
    : Exception(message, innerException);

public sealed class EmailWorkerState
{
    private long _lastPollTicks;
    private long _lastDeliveryTicks;
    private int _isEnabled;
    private int _processingCount;

    public DateTime? LastPollAtUtc => ReadDate(_lastPollTicks);
    public DateTime? LastSuccessfulDeliveryAtUtc => ReadDate(_lastDeliveryTicks);
    public bool IsEnabled => Volatile.Read(ref _isEnabled) == 1;
    public bool IsProcessing => Volatile.Read(ref _processingCount) > 0;

    internal void SetEnabled(bool enabled) => Volatile.Write(ref _isEnabled, enabled ? 1 : 0);
    internal void EnterProcessing() => Interlocked.Increment(ref _processingCount);
    internal void ExitProcessing() => Interlocked.Decrement(ref _processingCount);
    internal void MarkPoll() => Interlocked.Exchange(ref _lastPollTicks, DateTime.UtcNow.Ticks);
    internal void MarkDelivered() => Interlocked.Exchange(ref _lastDeliveryTicks, DateTime.UtcNow.Ticks);

    private static DateTime? ReadDate(long ticks) =>
        ticks == 0 ? null : new DateTime(ticks, DateTimeKind.Utc);
}
