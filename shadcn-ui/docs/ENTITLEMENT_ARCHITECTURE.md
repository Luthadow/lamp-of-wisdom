# Nkanyezi Lamp™ — Central Entitlement Architecture (Phase 3)

## 1. Overview
The Central Entitlement & Usage Engine (`entitlementEngine.ts`) is the authoritative backend-managed service responsible for resolving learner allowances, enforcing per-subject and account-wide limits, handling atomic reservations, and managing monthly/annual resets.

## 2. Core Workflows
1. **Resolution**: Query active subscriptions and verified subject registrations to calculate remaining balances across all 10 feature codes (`AI_TUTOR_SESSION`, `EXAMINATION_PAPER`, `LIVE_CLASS_CREDIT`, etc.).
2. **Atomic Reservation**: When a learner initiates an AI session or generates a paper, the engine checks remaining balance, reserves the credit transaction-safely, and confirms consumption upon successful completion or releases it upon failure.
3. **Monthly Resets**: Automatically issues allowances at the start of each billing period without resetting early or creating duplicate balances.
