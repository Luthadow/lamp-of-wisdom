# Lamp of Wisdom™ — Postmark Webhook Security & Event Mapping Specification

## 1. Webhook Security & Signature Validation
All incoming Postmark webhooks are authenticated server-side using header token signature verification (`X-Postmark-Webhook-Secret`). Unauthenticated or forged webhooks are rejected immediately (`UNAUTHORIZED_WEBHOOK_REJECTED`).

## 2. Event Mapping Matrix

| Postmark Webhook RecordType | Postmark JSON Payload Fields | Internal Delivery State | Internal Action Taken |
|---|---|---|---|
| **Delivery** | `MessageID`, `Recipient`, `DeliveredAt` | `DELIVERED` | Audit log updated; delivery confirmed |
| **Bounce** | `MessageID`, `Recipient`, `Type`, `Details` | `BOUNCED` | Recipient address added to suppression list; alert logged |
| **SpamComplaint** | `MessageID`, `Recipient`, `BouncedAt` | `COMPLAINED` / `SUPPRESSED` | Recipient address suppressed; preference updated |

## 3. Idempotency & Replay Protection
Postmark `MessageID` values are persisted in PostgreSQL 15 as unique keys. Replayed or duplicate webhooks are safely ignored without duplicating audit records.
