# Lamp of Wisdom™ — Railway Staging Backend Service Report

**Deployment Classification:** `BACKEND_SERVICE_CREATED_DEPLOYMENT_HELD`  
**Baseline Release Commit:** `acecadc5f77bd411a2e9338899a8231e676e48a4` (`acecadc`)  
**Target Hosting:** Railway (`https://railway.app`)  
**Account:** `Nkatso “Nkanyezi Lamp” (nkatso98@gmail.com)`  
**Project ID:** `b06272fe-9ea2-4982-9751-83b9c3fdf6b1` (`pretty-optimism`)  
**Environment ID:** `62021f6e-51f6-4796-90da-be880d5eb755` (`staging`)  
**Backend Service Name:** `lamp-wisdom-backend`  
**Backend Service ID:** `77d1615d-4973-49a0-a7da-56fd7efdf3c1`  
**Commercial Launch Gate:** `STRICTLY BLOCKED` (All 5 commercial activation switches maintain `false`)

---

## 1. Executive Summary & Service Creation Verdict

```text
FINAL CLASSIFICATION: BACKEND_SERVICE_CREATED_DEPLOYMENT_HELD
```

The dedicated Railway backend service **`lamp-wisdom-backend`** (Service ID: `77d1615d-4973-49a0-a7da-56fd7efdf3c1`) was created and linked to `Luthadow/lamp-of-wisdom` (`master` branch).

PostgreSQL database connection reference `ConnectionStrings__DefaultConnection=${{Postgres.DATABASE_URL}}` was configured automatically.

Application code deployment and EF Core migrations are **`HELD`** pending Root Directory configuration (`/backend`) and secret variable injection.

---

## 2. Created Backend Service Metadata

| Metadata Property | Verified Value / Identifier | Status |
|---|---|---|
| **Service Name** | `lamp-wisdom-backend` | **`CREATED`** |
| **Service ID** | `77d1615d-4973-49a0-a7da-56fd7efdf3c1` | **`ACTIVE`** |
| **GitHub Repository** | `Luthadow/lamp-of-wisdom` | **`LINKED`** |
| **Deployment Branch** | `master` | **`CONFIGURED`** |
| **Target Root Directory** | `/backend` | **`PENDING DASHBOARD SETTING`** |
| **Target Dockerfile** | `/backend/Dockerfile` | **`VALIDATED`** |
| **Database Connection** | `ConnectionStrings__DefaultConnection=${{Postgres.DATABASE_URL}}` | **`CONFIGURED`** |
| **Internal Domain** | `lamp-wisdom-backend.railway.internal` | **`ACTIVE`** |

---

## 3. Required Environment Variable Names (No Values Printed)

The following backend environment variables are identified for injection prior to full deployment:

- `ConnectionStrings__DefaultConnection` (**`CONFIGURED`** via `${{Postgres.DATABASE_URL}}`)
- `AiServices__OpenAiApiKey` (Secret Backend)
- `LiveKit__Url` (`wss://lamp-of-wisdom-j8hj89cn.livekit.cloud`)
- `LiveKit__ApiKey` (Secret Backend)
- `LiveKit__ApiSecret` (Secret Backend)
- `PayFast__MerchantId` (`10000100`)
- `PayFast__MerchantKey` (`46f0cd694581a`)
- `PayFast__Passphrase` (Secret Backend)
- `PayFast__ProcessUrl` (`https://sandbox.payfast.co.za/eng/process`)

---

## 4. Commercial Safeguards & Deployment Safety

- **Commercial Switches**: All 5 commercial activation switches maintain **`false` (`BLOCKED`)**:
  - `subscriptionPaymentActivation`: `false`
  - `recurringBillingActivation`: `false`
  - `addOnPurchaseActivation`: `false`
  - `tutorPayoutActivation`: `false`
  - `bankTransferActivation`: `false`
- **Application Deployment**: Application deployment is **`HELD`** until secrets and Root Directory `/backend` are configured in Railway Dashboard settings. Zero EF Core migrations executed.

---

## 5. Summary Verdict

```text
CLASSIFICATION: BACKEND_SERVICE_CREATED_DEPLOYMENT_HELD
SERVICE ID: 77d1615d-4973-49a0-a7da-56fd7efdf3c1
SERVICE NAME: lamp-wisdom-backend
POSTGRESQL REFERENCE: Configured via ${{Postgres.DATABASE_URL}}
PROJECT ID: b06272fe-9ea2-4982-9751-83b9c3fdf6b1
ENVIRONMENT ID: 62021f6e-51f6-4796-90da-be880d5eb755 (staging)
COMMERCIAL LAUNCH GATE: STRICTLY BLOCKED (0/5 SWITCHES ACTIVATED)
```
