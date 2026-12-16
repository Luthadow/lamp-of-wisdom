# Nkanyezi Lamp™ — Tutor Compensation Architecture (Phase 6)

## 1. Executive Summary
The Phase 6 Tutor Compensation & Earnings Intelligence Engine (`tutorCompensationEngine.ts`) provides a secure, auditable financial accounting subsystem for tutor earnings derived from verified learner attendance in live classes.

## 2. Core Architectural Principles
- **Financial System of Record**: All compensation calculations and ledger entries are performed exclusively by backend authoritative services.
- **Strict Rating Thresholds**: Tutors must have a minimum of 20 verified ratings before qualifying for Advanced (R7) or Elite (R8) rates; otherwise, they remain at Standard (R6).
- **Immutable Ledger**: Finalized earnings entries cannot be edited or deleted; corrections are handled via explicit positive or negative adjustment ledger entries.
- **Idempotency**: Every session earnings calculation enforces a unique idempotency key to prevent duplicate ledger generation.
- **No Real-Money Payouts**: Payout disbursement and banking integrations remain strictly disabled behind a feature gate, recording liabilities pending future commercial launch.
