using System.Net;
using System.Text.Encodings.Web;
using LampOfWisdom.Backend.Options;

namespace LampOfWisdom.Backend.Services;

public sealed record EmailTemplateData(
    string RecipientAddress,
    string FirstName,
    string? ActionUrl = null,
    string? ExpiryText = null);

public sealed record RenderedEmail(string Subject, string HtmlBody, string TextBody);

public interface IEmailTemplateRenderer
{
    RenderedEmail Render(string templateKey, int templateVersion, EmailTemplateData data);
}

public sealed class EmailTemplateRenderer(EmailOptions options) : IEmailTemplateRenderer
{
    private const string BrandColor = "#44208C";
    private const string GoldColor = "#C9A34E";
    private const string NavyColor = "#11152B";
    private const string BackgroundColor = "#F8F6F1";

    public RenderedEmail Render(string templateKey, int templateVersion, EmailTemplateData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (templateVersion != 1)
        {
            throw new ArgumentOutOfRangeException(nameof(templateVersion), "The requested email template version is not available.");
        }

        var name = HtmlEncoder.Default.Encode(string.IsNullOrWhiteSpace(data.FirstName) ? "there" : data.FirstName);
        var logoUrl = HtmlEncoder.Default.Encode(
            $"{options.PublicBaseUrl.TrimEnd('/')}/lamp-of-wisdom-email-logo.svg");

        return templateKey switch
        {
            "account.email-verification" => ActionEmail(
                "Verify your email address",
                "Please verify your email address to activate your Lamp of Wisdom account.",
                "Verify email address",
                data,
                name,
                logoUrl),
            "security.password-reset" => ActionEmail(
                "Reset your password",
                "We received a request to reset the password for your Lamp of Wisdom account.",
                "Reset password",
                data,
                name,
                logoUrl),
            "account.welcome" => InformationEmail(
                "Welcome to Lamp of Wisdom",
                "Your email is verified and your account is active. You can now sign in and continue your learning journey.",
                name,
                logoUrl),
            "security.password-changed" => InformationEmail(
                "Your password was changed",
                "The password for your Lamp of Wisdom account was changed. If you did not make this change, reset your password and contact support.",
                name,
                logoUrl),
            _ => throw new ArgumentException($"Unknown email template '{templateKey}'.", nameof(templateKey))
        };
    }

    private static RenderedEmail ActionEmail(
        string subject,
        string description,
        string actionLabel,
        EmailTemplateData data,
        string encodedName,
        string logoUrl)
    {
        if (!Uri.TryCreate(data.ActionUrl, UriKind.Absolute, out var actionUri) ||
            (actionUri.Scheme != Uri.UriSchemeHttps && !actionUri.IsLoopback))
        {
            throw new ArgumentException("Email action links must use HTTPS or a loopback development URL.", nameof(data));
        }

        var urlAttribute = HtmlEncoder.Default.Encode(actionUri.AbsoluteUri);
        var expiry = HtmlEncoder.Default.Encode(data.ExpiryText ?? "This link will expire soon.");
        var html = $"""
            <!doctype html>
            <html lang="en">
              <body style="margin:0;background:{BackgroundColor};font-family:Arial,Helvetica,sans-serif;color:{NavyColor};">
                <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="background:{BackgroundColor};padding:32px 12px;">
                  <tr><td align="center">
                    <table role="presentation" width="600" cellspacing="0" cellpadding="0" style="max-width:600px;background:#ffffff;border-radius:12px;overflow:hidden;">
                      <tr><td style="background:{BrandColor};padding:18px 32px;"><img src="{logoUrl}" alt="Lamp of Wisdom" width="270" style="display:block;width:270px;max-width:100%;height:auto;background:#ffffff;border-radius:4px;padding:4px;"></td></tr>
                      <tr><td style="padding:32px;">
                        <div style="height:3px;width:48px;background:{GoldColor};margin-bottom:20px;"></div>
                        <h1 style="font-size:24px;line-height:1.3;margin:0 0 16px;color:{NavyColor};">{subject}</h1>
                        <p style="font-size:16px;line-height:1.6;margin:0 0 16px;">Hello {encodedName},</p>
                        <p style="font-size:16px;line-height:1.6;margin:0 0 24px;">{description}</p>
                        <p style="margin:0 0 24px;"><a href="{urlAttribute}" style="display:inline-block;background:{BrandColor};color:#ffffff;text-decoration:none;padding:13px 20px;border-radius:6px;font-weight:bold;">{actionLabel}</a></p>
                        <p style="font-size:13px;line-height:1.5;color:#555;margin:0 0 16px;">{expiry} If you did not request this, you can ignore this message.</p>
                        <p style="font-size:13px;line-height:1.5;color:#555;margin:0;">If the button does not work, open this link:<br><a href="{urlAttribute}" style="color:{BrandColor};word-break:break-all;">{urlAttribute}</a></p>
                      </td></tr>
                      <tr><td style="padding:20px 32px;background:#f3f1f7;color:#555;font-size:12px;line-height:1.5;">Lamp of Wisdom · <a href="https://www.lampofwisdom.com/privacy" style="color:{BrandColor};">Privacy notice</a></td></tr>
                    </table>
                  </td></tr>
                </table>
              </body>
            </html>
            """;

        var text = $"{subject}\n\nHello {WebUtility.HtmlDecode(encodedName)},\n\n{description}\n\n{actionLabel}: {actionUri.AbsoluteUri}\n\n{data.ExpiryText ?? "This link will expire soon."} If you did not request this, you can ignore this message.\n\nLamp of Wisdom · https://www.lampofwisdom.com/privacy";
        return new RenderedEmail(subject, html, text);
    }

    private static RenderedEmail InformationEmail(
        string subject,
        string description,
        string encodedName,
        string logoUrl)
    {
        var html = $"""
            <!doctype html>
            <html lang="en">
              <body style="margin:0;background:{BackgroundColor};font-family:Arial,Helvetica,sans-serif;color:{NavyColor};">
                <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="background:{BackgroundColor};padding:32px 12px;">
                  <tr><td align="center">
                    <table role="presentation" width="600" cellspacing="0" cellpadding="0" style="max-width:600px;background:#ffffff;border-radius:12px;overflow:hidden;">
                      <tr><td style="background:{BrandColor};padding:18px 32px;"><img src="{logoUrl}" alt="Lamp of Wisdom" width="270" style="display:block;width:270px;max-width:100%;height:auto;background:#ffffff;border-radius:4px;padding:4px;"></td></tr>
                      <tr><td style="padding:32px;">
                        <div style="height:3px;width:48px;background:{GoldColor};margin-bottom:20px;"></div>
                        <h1 style="font-size:24px;line-height:1.3;margin:0 0 16px;color:{NavyColor};">{subject}</h1>
                        <p style="font-size:16px;line-height:1.6;margin:0 0 16px;">Hello {encodedName},</p>
                        <p style="font-size:16px;line-height:1.6;margin:0;">{description}</p>
                      </td></tr>
                      <tr><td style="padding:20px 32px;background:#f3f1f7;color:#555;font-size:12px;line-height:1.5;">Lamp of Wisdom · <a href="https://www.lampofwisdom.com/privacy" style="color:{BrandColor};">Privacy notice</a></td></tr>
                    </table>
                  </td></tr>
                </table>
              </body>
            </html>
            """;

        var text = $"{subject}\n\nHello {WebUtility.HtmlDecode(encodedName)},\n\n{description}\n\nLamp of Wisdom · https://www.lampofwisdom.com/privacy";
        return new RenderedEmail(subject, html, text);
    }
}
