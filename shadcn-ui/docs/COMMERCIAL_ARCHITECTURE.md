# Nkanyezi Lamp™ — Commercial & Subscription Architecture (Phase 1)

## 1. Executive Summary
The Nkanyezi Lamp Commercial Architecture provides a unified, production-grade subscription, entitlement, and tutor compensation engine serving all five Android applications and six web workspaces.

## 2. Core Architectural Pillars
- **Authoritative Identity Backend**: ASP.NET Core 8 C# manages tenant membership, JWT authentication, and institutional boundaries.
- **Central Entitlement Service**: Resolves overlapping personal subscriptions, school sponsorships, subject registrations, and purchased credits.
- **Contribution Margin Protection**: Enforces the R50 minimum contribution target per subscription period.
- **Verified Tutor Compensation**: Computes attendance-based payouts using rolling 90-day tutor ratings (R6, R7, R8 tiers).

## 3. Subscription Catalogue
- **Lamp Essential (R149/mo)**: 6 subjects, 30 AI sessions, 30 voice mins, 12 exam papers, 20 photo solver requests, 2 live credits.
- **Lamp Plus (R249/mo)**: 10 subjects, 80 AI sessions, 120 voice mins, 30 exam papers, 75 photo solver requests, 5 live credits.
- **Lamp Premium (R349/mo)**: 14 subjects, 150 AI sessions, 300 voice mins, 60 exam papers, 200 photo solver requests, 8 live credits.
- **Annual Billing**: 5% discount against 12 monthly payments with monthly entitlement issuance.
