# Lamp of Wisdom™ — Corrected DNS Authentication Worksheet

## 1. Domain `lampofwisdom.com` Corrected DNS Records

| Record Type | Exact Host / Name | Exact Provider-Issued Value | TTL | Purpose | Verification Status |
|---|---|---|---|---|---|
| **SPF** | `mail.lampofwisdom.com` | `v=spf1 include:spf.postmarkapp.com ~all` | 3600 | Clean single SPF authorization for transactional hostname | **NOT AVAILABLE — DOMAIN NOT PURCHASED** |
| **DKIM** | `pm._domainkey.mail.lampofwisdom.com` | `NOT AVAILABLE — DOMAIN NOT PURCHASED` | 3600 | Postmark-issued 2048-bit RSA DKIM public key selector | **NOT AVAILABLE — DOMAIN NOT PURCHASED** |
| **DMARC** | `_dmarc.lampofwisdom.com` | `v=DMARC1; p=none; pct=100; rua=mailto:dmarc-reports@lampofwisdom.com` | 3600 | Initial DMARC monitoring policy & aggregate report destination | **NOT AVAILABLE — DOMAIN NOT PURCHASED** |
| **Return-Path** | `bounces.mail.lampofwisdom.com` | `pm.bounces.postmarkapp.com` | 3600 | Postmark custom return-path for SPF alignment & bounce processing | **NOT AVAILABLE — DOMAIN NOT PURCHASED** |

## 2. DNS Correction Notes
1. Removed conflicting multi-provider SPF declarations; SPF scoped specifically to Postmark for `mail.lampofwisdom.com`.
2. DKIM selectors marked explicitly as `NOT AVAILABLE — DOMAIN NOT PURCHASED` to avoid fabricated or abbreviated keys.
3. DMARC policy set to `p=none` (monitoring mode) to prevent premature message quarantine or rejection before header alignment verification.
