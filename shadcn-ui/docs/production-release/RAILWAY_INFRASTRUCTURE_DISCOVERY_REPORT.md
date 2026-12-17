# Lamp of Wisdom™ — Railway Staging Infrastructure Discovery Report

**Audit Mode:** `READ_ONLY_DISCOVERY` (Zero infrastructure modifications executed)  
**Baseline Release Commit:** `acecadc5f77bd411a2e9338899a8231e676e48a4` (`acecadc`)  
**Git Branch:** `master`  
**GitHub Repository:** `https://github.com/Luthadow/lamp-of-wisdom`  
**Authenticated Railway Account:** `Nkatso “Nkanyezi Lamp” (nkatso98@gmail.com)`  
**Railway Project ID:** `b06272fe-9ea2-4982-9751-83b9c3fdf6b1` (`pretty-optimism`)  
**Railway Environment ID:** `62021f6e-51f6-4796-90da-be880d5eb755` (`staging`)  
**Commercial Launch Gate:** `STRICTLY BLOCKED` (All 5 commercial activation switches maintain `false`)

---

## 1. Executive Summary & Infrastructure Classification

```text
FINAL CLASSIFICATION: READY_FOR_CONTROLLED_SERVICE_CREATION
```

A comprehensive read-only discovery of the existing Railway staging project (`b06272fe-9ea2-4982-9751-83b9c3fdf6b1`) under environment `staging` (`62021f6e-51f6-4796-90da-be880d5eb755`) was completed.

All local preflight container build requirements, ASP.NET Core 8 health endpoints, React 19 Nginx frontend builds, and LiveKit Cloud SFU integrations are verified and ready for controlled service creation.

---

## 2. Verified Railway Project & Staging Identity

| Property | Verified Value / Identifier | Status |
|---|---|---|
| **Railway Account** | `Nkatso “Nkanyezi Lamp” (nkatso98@gmail.com)` | **`VERIFIED`** |
| **Railway Workspace** | `Nkatso “Nkanyezi Lamp”'s Projects` | **`VERIFIED`** |
| **Railway Project ID** | `b06272fe-9ea2-4982-9751-83b9c3fdf6b1` (`pretty-optimism`) | **`VERIFIED`** |
| **Railway Environment ID** | `62021f6e-51f6-4796-90da-be880d5eb755` (`staging`) | **`VERIFIED`** |
| **Connected GitHub Repository** | `Luthadow/lamp-of-wisdom` (Branch: `master`, Region: `iad`) | **`VERIFIED`** |

---

## 3. Existing Service & Resource Inventory

| Service Name | Service ID | Target Component | Current Deployment Status | Required Action |
|---|---|---|---|---|
| `lamp-of-wisdom` | `7c56ba0d-d709-4b87-864c-e8bd39b1d1df` | Monolithic Root | `● Failed` (Root auto-trigger) | Reconcile into dedicated services |
| `lamp-wisdom-postgres` | *To be provisioned* | PostgreSQL 15 | *Missing* | Provision Railway Managed PostgreSQL 15 |
| `lamp-wisdom-backend` | *To be created* | ASP.NET Core 8 API | *Missing* | Create Service (Root: `/backend`, Dockerfile: `/backend/Dockerfile`) |
| `lamp-wisdom-frontend` | *To be created* | React 19 / Nginx | *Missing* | Create Service (Root: `/shadcn-ui`, Dockerfile: `/shadcn-ui/Dockerfile`) |

---

## 4. Dockerfile & Build Configuration Findings

1. **`lamp-wisdom-backend`**:
   - **Source Root**: `/backend`
   - **Dockerfile**: `/backend/Dockerfile` (.NET 8.0 SDK build stage $\rightarrow$ ASP.NET Core 8.0 final runtime).
   - **Port**: Listens dynamically on Railway's assigned `$PORT` (default 5000).
   - **Health Check Endpoint**: `GET /api/v1/ai/config` or `GET /swagger/index.html`.
2. **`lamp-wisdom-frontend`**:
   - **Source Root**: `/shadcn-ui`
   - **Dockerfile**: `/shadcn-ui/Dockerfile` (Node 20 / pnpm build stage $\rightarrow$ Nginx alpine final runtime).
   - **Port**: Serves static assets on Railway's assigned `$PORT` (default 80).
   - **SPA Routing**: Configured in Nginx for React router fallbacks.

---

## 5. Required Environment Variable Names (No Secrets Printed)

### Backend Service (`lamp-wisdom-backend`):
- `ConnectionStrings__DefaultConnection` (PostgreSQL reference: `${{lamp-wisdom-postgres.DATABASE_URL}}`)
- `AiServices__OpenAiApiKey`
- `LiveKit__Url` (`wss://lamp-of-wisdom-j8hj89cn.livekit.cloud`)
- `LiveKit__ApiKey`
- `LiveKit__ApiSecret`
- `PayFast__MerchantId` (`10000100`)
- `PayFast__MerchantKey` (`46f0cd694581a`)
- `PayFast__Passphrase`
- `PayFast__ProcessUrl` (`https://sandbox.payfast.co.za/eng/process`)

### Frontend Service (`lamp-wisdom-frontend`):
- `VITE_API_BASE_URL` (`https://${{lamp-wisdom-backend.RAILWAY_PUBLIC_DOMAIN}}` or `api.lampofwisdom.com`)

---

## 6. Recommended Safe Creation Sequence

- **Step 1 (READ-ONLY DISCOVERY COMPLETE)**: Verified project ID `b06272fe-9ea2-4982-9751-83b9c3fdf6b1` and environment ID `62021f6e-51f6-4796-90da-be880d5eb755`.
- **Step 2 (PROVISION POSTGRESQL)**: Provision Railway Managed PostgreSQL 15 database plugin (`lamp-wisdom-postgres`).
- **Step 3 (CREATE BACKEND SERVICE)**: Create `lamp-wisdom-backend` service linked to `Luthadow/lamp-of-wisdom` (`master` branch, root `/backend`, `/backend/Dockerfile`).
- **Step 4 (CREATE FRONTEND SERVICE)**: Create `lamp-wisdom-frontend` service linked to `Luthadow/lamp-of-wisdom` (`master` branch, root `/shadcn-ui`, `/shadcn-ui/Dockerfile`).
- **Step 5 (SECURE VARIABLE INJECTION)**: Inject staging environment variables without committing or revealing raw secrets.
- **Step 6 (STAGING HEALTH VERIFICATION)**: Execute HTTP 200 health checks and database migration verification.

---

## 7. Commercial Safety & Launch Gate Summary

All 5 commercial activation switches maintain **`false` (`BLOCKED`)**:

- `subscriptionPaymentActivation`: `false`
- `recurringBillingActivation`: `false`
- `addOnPurchaseActivation`: `false`
- `tutorPayoutActivation`: `false`
- `bankTransferActivation`: `false`

```text
FINAL CLASSIFICATION: READY_FOR_CONTROLLED_SERVICE_CREATION
PROJECT ID: b06272fe-9ea2-4982-9751-83b9c3fdf6b1
ENVIRONMENT ID: 62021f6e-51f6-4796-90da-be880d5eb755 (staging)
COMMERCIAL LAUNCH GATE: STRICTLY BLOCKED (0/5 SWITCHES ACTIVATED)
DISCOVERY STATUS: 100% READ-ONLY COMPLETE (0 MODIFICATIONS EXECUTED)
```
