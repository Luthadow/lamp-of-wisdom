# Lamp of Wisdom™ — Unified Subscription Entitlement Initial Audit

## 1. Audit Scope & Objective
This initial audit evaluates backend entitlement resolution and feature access controls for all subscription products (Essential, Plus, Premium, Custom Premium, Family Allocations, and Institutional Contracts).

## 2. Key Audit Findings & Backend Authority
- **Subscription Entitlement Service (`subscriptionEntitlementService.ts`)**: Serves as the central backend authority (`resolveUnifiedCustomerEntitlements`, `authorizeFeatureAccess`) governing feature access across all 10 entitlement codes.
- **Unified Product Coverage**:
  - **Essential (R149)**: 6 subjects, 12 exam papers, 24 practice sets, 2 live credits. **STRICT DENIAL: 0 Voice AI, 0 Photo Solver**.
  - **Plus (R249)**: 10 subjects, 30 exam papers, 80 practice sets, 5 live credits, **15 Voice AI mins, 10 Photo Solver scans**, 80 text sessions.
  - **Premium (R349)**: 14 subjects, 60 exam papers, 200 practice sets, 8 live credits, **30 Voice AI mins, 25 Photo Solver scans**, 150 text sessions.
  - **Custom Premium (R349 Base + Unit Add-ons)**: Merges base Premium benefits with dynamic customer unit choices (R12 paper, R45 class, R1.50 voice min, R2.00 photo scan, R8 practice set, R5 AI text session).
- **Commercial Launch Gate**: Server-side launch gate maintains **BLOCKED** status for live payments and payouts.
