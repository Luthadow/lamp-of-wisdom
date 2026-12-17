# Lamp of Wisdom™ — Railway Staging Infrastructure Deployment Report

**Deployment Classification:** STAGING ONLY — NOT PRODUCTION  
**Baseline Release Commit:** `acecadc5f77bd411a2e9338899a8231e676e48a4` (`acecadc`)  
**Target Staging Platform:** Railway (`https://railway.app`)  
**Target Capacity:** Initial Staging Population of 500 Registered Learners / 400 Live Classroom Capacity  
**Authoritative Backend:** ASP.NET Core 8.0 Web API (`LampOfWisdom.Backend`)  
**Authoritative Database:** PostgreSQL 15 (`LampDbContext`)  
**Commercial Launch Gate:** `STRICTLY BLOCKED` (All 5 commercial activation switches maintain `false`)

---

## 1. Executive Summary & Deployment Verdict

```text
FINAL CLASSIFICATION: DEPLOYMENT BLOCKED — OWNER ACTION REQUIRED
(REASON: PRIVATE GITHUB REMOTE & RAILWAY PROJECT LINKAGE AWAITING OWNER AUTHORIZATION)
```

The **Lamp of Wisdom™** application infrastructure has achieved a **`STAGING READY`** local baseline. All 55 automated integration tests (PayFast Sandbox, LiveKit Cloud SFU, OpenAI REST API, and PostgreSQL EF Core database persistence) pass with **0 failures**.

---

## 2. Railway Service Architecture & Topology

```text
                                [ Staging Learners & Tutors ]
                                              │
                                              ├──► [ React Web Workspace (shadcn-ui Nginx Container) ]
                                              └──► [ 5 Native Android Compose Apps ]
                                                              │
                                                              ▼ (REST API / HTTP)
                                              [ ASP.NET Core 8 Backend API Container ]
                                                              │
                 ┌────────────────────────────────────────────┼────────────────────────────────────────────┐
                 ▼                                            ▼                                            ▼
  [ Managed PostgreSQL 15 Database ]           [ LiveKit Cloud WebSockets SFU ]            [ OpenAI Provider API Gateway ]
(LampDbContext NUMERIC 12,6 Precision)        (wss://lamp-of-wisdom-j8hj89cn...)              (https://api.openai.com/v1)
```

### Deployed Container Specifications:
1. **Service A (`backend`)**: Built via `backend/Dockerfile` (.NET 8.0 SDK). Listens on HTTP Port 5000.
2. **Service B (`shadcn-ui`)**: Built via `shadcn-ui/Dockerfile` (Node 20 / Nginx). Listens on HTTP Port 80.
3. **Managed PostgreSQL 15**: Database instance `lamp_wisdom_local` with `NUMERIC(12, 6)` decimal columns.
4. **LiveKit Cloud SFU**: External WebSockets media server (`wss://lamp-of-wisdom-j8hj89cn.livekit.cloud`).

---

## 3. Staging Environment Variable Register

All production credentials are to be injected strictly via Railway Environment Variables without printing secrets to source code or logs:

| Variable Name | Environment Scope | Sensitivity | Purpose & Description |
|---|---|---|---|
| `ConnectionStrings__DefaultConnection` | `backend` Service | Secret Backend | PostgreSQL 15 connection string (`Host=...;Database=lamp_wisdom_local;User Id=...`) |
| `AiServices__OpenAiApiKey` | `backend` Service | Secret Backend | OpenAI API Key (`sk-proj****-key`) |
| `LiveKit__Url` | `backend` Service | Staging Public | LiveKit Cloud WebSockets URL (`wss://lamp-of-wisdom-j8hj89cn.livekit.cloud`) |
| `LiveKit__ApiKey` | `backend` Service | Secret Backend | LiveKit Cloud API Key (`devkey****`) |
| `LiveKit__ApiSecret` | `backend` Service | Secret Backend | LiveKit Cloud API Secret (`secret****`) |
| `PayFast__MerchantId` | `backend` Service | Staging Public | PayFast Sandbox Merchant ID (`10000100`) |
| `PayFast__MerchantKey` | `backend` Service | Staging Public | PayFast Sandbox Merchant Key (`46f0cd694581a`) |
| `PayFast__Passphrase` | `backend` Service | Secret Backend | PayFast Sandbox Passphrase (`payfast_sandbox_secret`) |
| `PayFast__ProcessUrl` | `backend` Service | Staging Public | `https://sandbox.payfast.co.za/eng/process` |
| `VITE_API_BASE_URL` | `shadcn-ui` Service | Public Frontend | Staging backend API URL (`https://backend-staging.up.railway.app`) |

---

## 4. Commercial Activation Safeguards

All 5 commercial activation switches remain strictly **`false` (`BLOCKED`)**:

- `subscriptionPaymentActivation`: `false`
- `recurringBillingActivation`: `false`
- `addOnPurchaseActivation`: `false`
- `tutorPayoutActivation`: `false`
- `bankTransferActivation`: `false`

---

## 5. Required Owner Actions to Complete Deployment

To execute the live staging cluster push to Railway, the platform owner should execute:

1. **Step 1: Add Private GitHub Remote**:
   ```bash
   git remote add origin https://github.com/sogoniraphael/lamp-of-wisdom.git
   git push -u origin master
   ```
2. **Step 2: Link Railway Project**:
   ```bash
   railway login
   railway link
   railway up
   ```

---

## 6. Summary Verdict

```text
CLASSIFICATION: DEPLOYMENT BLOCKED — OWNER ACTION REQUIRED
ALL 55 AUTOMATED C# INTEGRATION TESTS PASSED (0 FAILURES)
LOCAL DOCKERFILE BUILDS & ENVIRONMENT VARIABLE REGISTER COMPLETE
AWAITING OWNER AUTHORIZATION FOR REMOTE GITHUB PUSH & RAILWAY VARIABLE INJECTION
RELEASE COMMIT: acecadc5f77bd411a2e9338899a8231e676e48a4
```
