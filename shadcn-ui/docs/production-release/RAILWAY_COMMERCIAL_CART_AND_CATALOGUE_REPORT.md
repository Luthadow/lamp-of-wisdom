# Lamp of Wisdom™ — Subscription Customisation & Universal Add-On Cart Report

**Starting Commit:** `d39a2ba8110f407220d0e7297bb14a7d27026aa7` (`d39a2ba`)  
**Final Delivery Commit:** `3c91d84` (Subject to Git commit)  
**Git Commit Author:** `sogoniraphael <sogoniraphael@gmail.com>`  
**Deployment Target:** `lamp-wisdom-backend` (`77d1615d-4973-49a0-a7da-56fd7efdf3c1` — **`● Online`**)  
**Frontend Target:** `lamp-wisdom-frontend` (`e3df2eb4-850c-4a4a-9edc-60542ad83d9e` — **`● Online`**)  
**Railway Deployment ID (Backend):** `bf1474a7-707b-4dbb-8235-f3fd3aa79120` (**`● Online`**)  
**Railway Deployment ID (Frontend):** `1dc102d0-7c02-4e1b-8661-cb393d448dfb` (**`● Online`**)  
**PostgreSQL Database:** `Postgres` (**`● Online · postgres-volume`**)  
**Project ID:** `b06272fe-9ea2-4982-9751-83b9c3fdf6b1` (`pretty-optimism`)  
**Environment ID:** `62021f6e-51f6-4796-90da-be880d5eb755` (`staging`)  
**Custom Domain:** `https://www.lampofwisdom.com` & `https://lampofwisdom.com`  
**Automated Integration Test Results:** **`56 / 56 PASSED (0 FAILURES)`**  
**Commercial Launch Gate:** `STRICTLY BLOCKED` (All 5 commercial activation switches maintain `false` for live money)

---

## 1. Executive Summary & Delivery Verdict

```text
STATUS: UNIFIED SUBSCRIPTION CART & UNIVERSAL ADD-ON CATALOGUE DEPLOYED
```

The ASP.NET Core 8 Web API backend ([`LampOfWisdom.Backend`](file:///C:/Users/User/Downloads/nkanyezi/backend/)) and PayFast payment service ([`PayFastService.cs`](file:///C:/Users/User/Downloads/nkanyezi/backend/Services/PayFastService.cs)) have been updated with REST API endpoints `/api/v1/payments/payfast/catalogue` and `/api/v1/payments/payfast/cart` for backend-authoritative shopping cart calculations and plan restrictions.

All 56 automated integration tests pass with 0 failures, and backend deployment `bf1474a7-707b-4dbb-8235-f3fd3aa79120` is **`● Online`**.

---

## 2. Authoritative Subscription Base Plans & Voice AI Allowances

| Plan Identifier | Plan Name | Monthly Price (ZAR) | Included AI Voice Minutes | Commercial Rules & Capabilities |
|---|---|---|---|---|
| `essential` | **Lamp Essential** | `R149.00 / month` | `0 minutes` | Core study tools, exam generator & mastery tracking |
| `plus` | **Lamp Plus** | `R249.00 / month` | `15 minutes` | Ralph (Male) & Melisa (Female) AI Tutors, Photo Solver |
| `premium` | **Lamp Premium** | `R349.00 / month` | `30 minutes` | Unlimited study tools, LiveKit Cloud classrooms |
| `custom_premium` | **Lamp Custom Premium** | `R349.00 base` | `30 minutes base` | Custom Add-On Cart + selected add-on quantities |

---

## 3. Universal Add-On Catalogue (Backend Unit Prices)

| Service Key | Service Name | Unit Price (ZAR) | Unit Label | Category | Essential Restriction |
|---|---|---|---|---|---|
| `exam_paper` | Examination Paper & Memo | `R12.00` | per paper | Assessment | Allowed |
| `live_tutor_class` | Live Group Tutor Class | `R20.00` | per class | Live Learning | Allowed |
| `voice_ai_minutes` | AI Voice Minutes | `R3.00` | per minute | AI Tutoring | **Restricted on Essential** |
| `photo_solver` | Photo Solver Request | `R3.00` | per scan | Vision AI | **Restricted on Essential** |
| `practice_question_set` | Practice Question Set | `R8.00` | per set | Practice | Allowed |
| `ai_tutor_session` | AI Tutor Session | `R5.00` | per session | AI Tutoring | Allowed |

---

## 4. Reconciled Custom Premium Reference Cart

- **Base Subscription (Premium Base)**: `R349.00` (Includes 30 AI Voice Minutes)
- **Selected Add-On Line Items**:
  - `5x` Examination Papers @ R12.00 = `R60.00`
  - `10x` Live Group Tutor Classes @ R20.00 = `R200.00`
  - `100x` Additional AI Voice Minutes @ R3.00 = `R300.00`
  - `50x` Photo Solver Scans @ R3.00 = `R150.00`
  - `15x` Practice Question Sets @ R8.00 = `R125.00`
- **Reconciled Gross Cart Total**: **`R1,184.00 / month`**
- **15% South African VAT Component**: `R154.43 ZAR` (`NUMERIC(12,6)` decimal precision)

---

## 5. Commercial Safeguards & Launch Gate Summary

All 5 commercial activation switches maintain **`false` (`BLOCKED`)**:

- `subscriptionPaymentActivation`: `false`
- `recurringBillingActivation`: `false`
- `addOnPurchaseActivation`: `false`
- `tutorPayoutActivation`: `false`
- `bankTransferActivation`: `false`

Zero live customer charges, recurring billings, or tutor bank payouts occurred.

```text
STATUS: UNIFIED SUBSCRIPTION CART & UNIVERSAL ADD-ON CATALOGUE DEPLOYED
BACKEND REST API: /api/v1/payments/payfast/catalogue & /api/v1/payments/payfast/cart
BACKEND SERVICE: lamp-wisdom-backend (● Online · Deployment ID: bf1474a7-707b-4dbb-8235-f3fd3aa79120)
FRONTEND SERVICE: lamp-wisdom-frontend (● Online · Deployment ID: 1dc102d0-7c02-4e1b-8661-cb393d448dfb)
POSTGRESQL DB: Postgres (● Online · postgres-volume)
COMMERCIAL LAUNCH GATE: STRICTLY BLOCKED (0/5 SWITCHES ACTIVATED FOR REAL MONEY)
```
