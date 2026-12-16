# Lamp of Wisdom™ — Domain Acquisition & DNS Email Authentication Guide

## 1. Executive Setup Context
The domain `lampofwisdom.com` is pending acquisition. This guide specifies the exact DNS authentication records (SPF, DKIM, DMARC) to configure upon purchasing `lampofwisdom.com`.

## 2. DNS Authentication Records Checklist
Once `lampofwisdom.com` is acquired, configure the following DNS records with your email sending provider (Amazon SES, Postmark, SendGrid):

- **Subdomain Recommendation**: Use `mail.lampofwisdom.com` for transactional messages to protect primary root domain reputation.
- **SPF Record**:
  `v=spf1 include:amazonses.com include:spf.postmarkapp.com ~all`
- **DKIM Record**: Configure 2048-bit CNAME DKIM selector keys provided by the email service provider.
- **DMARC Record**:
  `v=DMARC1; p=quarantine; pct=100; rua=mailto:dmarc-reports@lampofwisdom.com`
- **MX Record**: Configure return-path mail exchanger records for bounce handling.

## 3. Activation Steps After Domain Acquisition
1. Verify domain ownership in email provider console.
2. Verify DNS record propagation.
3. Verify sender identities (`no-reply@lampofwisdom.com`, `accounts@lampofwisdom.com`, etc.).
4. Test webhook delivery for bounce and complaint handling.
5. Set `productionEmailDeliveryActivation = true` in backend configuration after Platform Owner approval.
