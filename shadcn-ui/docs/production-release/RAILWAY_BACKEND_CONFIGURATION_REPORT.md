# Lamp of Wisdom™ — Railway Staging Backend Service Configuration Report

**Deployment Classification:** `BACKEND_CONFIGURATION_COMPLETE_DEPLOYMENT_HELD`  
**Baseline Release Commit:** `acecadc5f77bd411a2e9338899a8231e676e48a4` (`acecadc`)  
**Target Hosting:** Railway (`https://railway.app`)  
**Account:** `Nkatso “Nkanyezi Lamp” (nkatso98@gmail.com)` (**`VERIFIED`**)  
**Project ID:** `b06272fe-9ea2-4982-9751-83b9c3fdf6b1` (`pretty-optimism`)  
**Environment ID:** `62021f6e-51f6-4796-90da-be880d5eb755` (`staging`)  
**Backend Service Name:** `lamp-wisdom-backend`  
**Backend Service ID:** `77d1615d-4973-49a0-a7da-56fd7efdf3c1`  
**Commercial Launch Gate:** `STRICTLY BLOCKED` (All 5 commercial activation switches maintain `false`)

---

## 1. Executive Summary & Configuration Verdict

```text
FINAL CLASSIFICATION: BACKEND_CONFIGURATION_COMPLETE_DEPLOYMENT_HELD
```

The dedicated Railway backend service **`lamp-wisdom-backend`** (Service ID: `77d1615d-4973-49a0-a7da-56fd7efdf3c1`) configuration was completed across database reference connections and non-secret staging environment variables.

Application code deployment, GitHub build triggers, and EF Core migrations remain strictly **`HELD`** pending Root Directory setting (`/backend`) in Railway Dashboard Settings and secret variable injection.

---

## 2. Configured Service Settings & Environment Variables

| Variable / Setting Name | Service Scope | Value / Reference | Configuration Status |
|---|---|---|---|
| **Root Directory** | `lamp-wisdom-backend` | `/backend` | **`REQUIRES DASHBOARD SETTING`** |
| **Dockerfile Path** | `lamp-wisdom-backend` | `/backend/Dockerfile` | **`VALIDATED`** |
| **Deployment Branch** | `lamp-wisdom-backend` | `master` | **`CONFIGURED`** |
| **`ConnectionStrings__DefaultConnection`** | `lamp-wisdom-backend` | `${{Postgres.DATABASE_URL}}` | **`VERIFIED & CONFIGURED`** |
| **`LiveKit__Url`** | `lamp-wisdom-backend` | `wss://lamp-of-wisdom-j8hj89cn.livekit.cloud` | **`VERIFIED & CONFIGURED`** |
| **`PayFast__ProcessUrl`** | `lamp-wisdom-backend` | `https://sandbox.payfast.co.za/eng/process` | **`VERIFIED & CONFIGURED`** |
| **`PayFast__MerchantId`** | `lamp-wisdom-backend` | `10000100` | **`VERIFIED & CONFIGURED`** |
| **`PayFast__MerchantKey`** | `lamp-wisdom-backend` | `46f0cd694581a` | **`VERIFIED & CONFIGURED`** |
| **`AiServices__OpenAiApiKey`** | `lamp-wisdom-backend` | Secret Backend | **`AWAITING SECURE DASHBOARD INJECTION`** |
| **`LiveKit__ApiKey`** | `lamp-wisdom-backend` | Secret Backend | **`AWAITING SECURE DASHBOARD INJECTION`** |
| `LiveKit__ApiSecret` | `lamp-wisdom-backend` | Secret Backend | **`AWAITING SECURE DASHBOARD INJECTION`** |
| `PayFast__Passphrase` | `lamp-wisdom-backend` | Secret Backend | **`AWAITING SECURE DASHBOARD INJECTION`** |

---

## 3. Commercial Safeguards & Launch Gate Verification

All 5 commercial activation switches maintain **`false` (`BLOCKED`)**:

- `subscriptionPaymentActivation`: `false`
- `recurringBillingActivation`: `false`
- `addOnPurchaseActivation`: `false`
- `tutorPayoutActivation`: `false`
- `bankTransferActivation`: `false`

---

## 4. Deployment Safety Checklist

- [x] Railway project ID `b06272fe-9ea2-4982-9751-83b9c3fdf6b1` and environment `staging` verified.
- [x] PostgreSQL database connection string linked via `${{Postgres.DATABASE_URL}}`.
- [x] Non-secret staging variables configured (`LiveKit__Url`, `PayFast__ProcessUrl`, `PayFast__MerchantId`, `PayFast__MerchantKey`).
- [ ] Set Root Directory to `/backend` in Railway Dashboard Settings (`lamp-wisdom-backend` service $\rightarrow$ Settings $\rightarrow$ Root Directory).
- [ ] Inject secret variables (`AiServices__OpenAiApiKey`, `LiveKit__ApiKey`, `LiveKit__ApiSecret`, `PayFast__Passphrase`) in Railway Dashboard Variables tab.

---

## 5. Summary Verdict

```text
CLASSIFICATION: BACKEND_CONFIGURATION_COMPLETE_DEPLOYMENT_HELD
SERVICE ID: 77d1615d-4973-49a0-a7da-56fd7efdf3c1
SERVICE NAME: lamp-wisdom-backend
POSTGRESQL CONNECTION: Connected via ${{Postgres.DATABASE_URL}}
NON-SECRET STAGING VARIABLES: 100% Configured
PROJECT ID: b06272fe-9ea2-4982-9751-83b9c3fdf6b1
ENVIRONMENT ID: 62021f6e-51f6-4796-90da-be880d5eb755 (staging)
COMMERCIAL LAUNCH GATE: STRICTLY BLOCKED (0/5 SWITCHES ACTIVATED)
DEPLOYMENT STATUS: HELD (NO DEPLOYMENT INITIATED)
```
