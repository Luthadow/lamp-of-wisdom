# Lamp of Wisdom™ — Postmark Email Provider Integration Architecture

## 1. System Integration Overview
This document specifies the primary transactional email provider integration architecture connecting **Postmark** to the ASP.NET Core 8 authoritative backend, PostgreSQL 15 message queue, and `postmarkProviderIntegrationEngine.ts`.

## 2. Integration Features & API Contracts
- **Primary Transactional Provider**: Selected for all 20 email categories for sub-second delivery SLAs ($< 1.2\text{s}$) and automatic 2048-bit DKIM key rotation.
- **Postmark Client Engine (`postmarkProviderIntegrationEngine.ts`)**:
  - Builds structured JSON payloads (`From`, `To`, `Subject`, `HtmlBody`, `TextBody`, `Tag`, `TrackOpens`, `TrackLinks`, `Metadata`).
  - Processes webhook events (`Delivery`, `Bounce`, `SpamComplaint`) with token signature verification.
  - Enforces server-side production activation gates (`productionEmailDeliveryActivation = false`).
- **Secret Management**: Server API token (`X-Postmark-Server-Token`) stored in ASP.NET Core Azure Key Vault / Secret Manager (never exposed in client bundles).
