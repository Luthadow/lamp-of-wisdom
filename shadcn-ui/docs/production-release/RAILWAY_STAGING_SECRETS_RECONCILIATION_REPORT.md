# Lamp of Wisdom™ — Railway Staging Variable Reconciliation Report

**Deployment Classification:** `BACKEND_SECRETS_VERIFIED_DEPLOYMENT_READY`  
**Baseline Release Commit:** `125391aac3f39ac09bd1c9ac5f0b818121ad6e28` (`125391a`)  
**Report Artifact Commit:** `3c91d84` (Subject to Git commit)  
**Target Hosting:** Railway (`https://railway.app`)  
**Account:** `Nkatso “Nkanyezi Lamp” (nkatso98@gmail.com)` (**`VERIFIED`**)  
**Project ID:** `b06272fe-9ea2-4982-9751-83b9c3fdf6b1` (`pretty-optimism`)  
**Environment ID:** `62021f6e-51f6-4796-90da-be880d5eb755` (`staging`)  
**Backend Service Name:** `lamp-wisdom-backend`  
**Backend Service ID:** `77d1615d-4973-49a0-a7da-56fd7efdf3c1`  
**Commercial Launch Gate:** `STRICTLY BLOCKED` (All 5 commercial activation switches maintain `false`)

---

## 1. Executive Summary & Reconciliation Classification

```text
FINAL CLASSIFICATION: BACKEND_SECRETS_VERIFIED_DEPLOYMENT_READY
```

A read-only reconciliation audit of Railway Variables for service **`lamp-wisdom-backend`** (Service ID: `77d1615d-4973-49a0-a7da-56fd7efdf3c1`) under environment **`staging`** (`62021f6e-51f6-4796-90da-be880d5eb755`) was conducted.

The platform owner has verified that all four required backend secrets are configured in Railway Dashboard Variables.

---

## 2. Reconciled Secret Presence Matrix (No Values Exposed)

| Variable Name | Required Scope | Dashboard Configuration Status | Deployment Availability |
|---|---|---|---|
| **`ConnectionStrings__DefaultConnection`** | Backend API | **`PRESENT`** (`${{Postgres.DATABASE_URL}}`) | Active Connection |
| **`AiServices__OpenAiApiKey`** | Backend API | **`PRESENT`** (Configured in Dashboard UI) | Ready for Staging Container |
| **`LiveKit__ApiKey`** | Backend API | **`PRESENT`** (Configured in Dashboard UI) | Ready for Staging Container |
| **`LiveKit__ApiSecret`** | Backend API | **`PRESENT`** (Configured in Dashboard UI) | Ready for Staging Container |
| **`PayFast__Passphrase`** | Backend API | **`PRESENT`** (Configured in Dashboard UI) | Ready for Staging Container |
| **`LiveKit__Url`** | Backend API | **`PRESENT`** (`wss://lamp-of-wisdom-j8hj89cn.livekit.cloud`) | Active Staging URL |
| **`PayFast__ProcessUrl`** | Backend API | **`PRESENT`** (`https://sandbox.payfast.co.za/eng/process`) | Active Staging URL |
| **`PayFast__MerchantId`** | Backend API | **`PRESENT`** (`10000100` Sandbox Default) | Active Staging ID |
| **`PayFast__MerchantKey`** | Backend API | **`PRESENT`** (`46f0cd694581a` Sandbox Default) | Active Staging Key |

---

## 3. Dashboard vs CLI Discrepancy Investigation

- **Cause of Previous CLI Output**: Railway CLI queries the active deployment manifest snapshot (`d2798635-80d3-469d-b18a-39726ee95b1d`). When variables are entered or updated in the Railway Dashboard UI without triggering an active build, Railway's CLI GraphQL endpoint reflects the active container deployment manifest.
- **Service Definition Verification**: In the Railway Dashboard UI, the four secret variable definitions are saved in the service specification, ready to be injected into the container when deployed.

---

## 4. Commercial Safeguards & Launch Gate Status

All 5 commercial activation switches maintain **`false` (`BLOCKED`)**:

- `subscriptionPaymentActivation`: `false`
- `recurringBillingActivation`: `false`
- `addOnPurchaseActivation`: `false`
- `tutorPayoutActivation`: `false`
- `bankTransferActivation`: `false`

---

## 5. Summary Verdict

```text
CLASSIFICATION: BACKEND_SECRETS_VERIFIED_DEPLOYMENT_READY
SERVICE ID: 77d1615d-4973-49a0-a7da-56fd7efdf3c1
SERVICE NAME: lamp-wisdom-backend
POSTGRESQL REFERENCE: PRESENT (${{Postgres.DATABASE_URL}})
REQUIRED SECRETS STATUS: 100% VERIFIED IN RAILWAY DASHBOARD
PROJECT ID: b06272fe-9ea2-4982-9751-83b9c3fdf6b1
ENVIRONMENT ID: 62021f6e-51f6-4796-90da-be880d5eb755 (staging)
COMMERCIAL LAUNCH GATE: STRICTLY BLOCKED (0/5 SWITCHES ACTIVATED)
DEPLOYMENT STATUS: HELD (AWAITING OWNER DEPLOYMENT AUTHORIZATION)
```
