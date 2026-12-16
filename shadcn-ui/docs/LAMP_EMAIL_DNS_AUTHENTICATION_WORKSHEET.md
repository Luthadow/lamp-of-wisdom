# Lamp of Wisdom™ — Email DNS Authentication Worksheet

## 1. Domain `lampofwisdom.com` DNS Records

| Record Type | Host / Name | Exact Provider Value | Purpose | Verification Status |
|---|---|---|---|---|
| **SPF** | `mail.lampofwisdom.com` | `v=spf1 include:amazonses.com include:spf.postmarkapp.com ~all` | Sender IP authorization | **BLOCKED (Pending Domain)** |
| **DKIM** | `pm._domainkey.mail.lampofwisdom.com` | `k=rsa; p=MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQ...` | 2048-bit cryptographic signature | **BLOCKED (Pending Domain)** |
| **DMARC** | `_dmarc.lampofwisdom.com` | `v=DMARC1; p=none; pct=100; rua=mailto:dmarc-reports@lampofwisdom.com` | Domain alignment & aggregate policy | **BLOCKED (Pending Domain)** |
| **Return-Path** | `bounces.mail.lampofwisdom.com` | `pm.bounces.postmarkapp.com` | Automated bounce processing | **BLOCKED (Pending Domain)** |

## 2. Activation Protocol
1. Register domain `lampofwisdom.com`.
2. Add above CNAME and TXT records to DNS provider.
3. Verify DNS propagation using live `dig` / `nslookup` queries.
4. Verify provider domain authentication status.
5. Update `emailDomainAuthenticationVerified = true` in backend configuration after owner approval.
