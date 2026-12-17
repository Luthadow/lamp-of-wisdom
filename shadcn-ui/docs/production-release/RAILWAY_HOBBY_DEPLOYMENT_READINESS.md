# Lamp of Wisdom™ — Railway Hobby Staging Deployment Readiness Report

**Deployment Target:** Railway Hobby Staging (`https://railway.app`)  
**GitHub Repository:** `https://github.com/luthando/lamp-of-wisdom`  
**Deployment Branch:** `master`  
**Baseline Commit:** `6b515dd1ac6b4e80f01a2675f1c1e7efc5ae18e2` (`6b515dd`)  
**Railway Project:** `lamp of wisdom`  
**Official Domain Routing:** `www.lampofwisdom.com` (Frontend) & `api.lampofwisdom.com` (Backend)  
**Authoritative Backend:** ASP.NET Core 8.0 Web API (`backend/`)  
**Authoritative Database:** PostgreSQL 15 (`LampDbContext.cs`)  
**Frontend Workspace:** React 19 / Vite / Nginx (`shadcn-ui/`)  
**Live Classroom Media:** LiveKit Cloud (`wss://lamp-of-wisdom-j8hj89cn.livekit.cloud`)  
**Automated Test Suite Results:** **`55 / 55 PASSED (0 FAILURES)`**  
**Commercial Launch Gate:** `STRICTLY BLOCKED` (All 5 commercial activation switches maintain `false`)

---

## 1. Executive Summary & Verdict

```text
FINAL VERDICT: READY FOR RAILWAY STAGING DEPLOYMENT
(REQUIREMENT: USER TO EXECUTE BROWSER AUTHENTICATION 'railway login' AND PROJECT LINKAGE 'railway link')
```

The **Lamp of Wisdom™** platform has completed all local readiness preflight checks. All 55 automated C# integration tests pass cleanly with **0 failures**. Both backend (`backend/Dockerfile`) and frontend (`shadcn-ui/Dockerfile`) container build configurations are validated and ready for deployment to the existing `lamp of wisdom` Railway project.

---

## 2. Railway Service Topology & Configuration (3 Services)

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

### Service Specifications:
1. **Service A — `lamp-wisdom-postgres` (Managed PostgreSQL 15)**:
   - Plugin: Railway PostgreSQL 15 managed volume.
   - Initial Database: `lamp_wisdom_local`.
   - Data Precision: `NUMERIC(12, 6)` for financial decimal columns.
2. **Service B — `lamp-wisdom-backend` (ASP.NET Core 8 Web API)**:
   - Root Directory: `/backend`
   - Dockerfile: `/backend/Dockerfile`
   - Environment Variable `$PORT`: Listens dynamically on Railway's assigned `$PORT` (default 5000).
   - Health Check Endpoint: `GET /api/v1/ai/config` or `GET /swagger/index.html`.
3. **Service C — `lamp-wisdom-frontend` (React 19 / Nginx)**:
   - Root Directory: `/shadcn-ui`
   - Dockerfile: `/shadcn-ui/Dockerfile`
   - Listens on assigned Railway `$PORT` (default 80).
   - Serves Nginx static build (`/usr/share/nginx/html`).

---

## 3. Environment Variable Register

All credentials must be set in Railway's secure dashboard settings and never committed to Git:

| Variable Name | Service Scope | Sensitivity | Classification & Value Description |
|---|---|---|---|
| `ConnectionStrings__DefaultConnection` | `lamp-wisdom-backend` | Secret Backend | Railway PostgreSQL connection string (`Host=${{Postgres.HOST}};Database=lamp_wisdom_local;User=${{Postgres.USER}};Password=${{Postgres.PASSWORD}}`) |
| `AiServices__OpenAiApiKey` | `lamp-wisdom-backend` | Secret Backend | OpenAI API Key (`sk-proj****-key`) |
| `LiveKit__Url` | `lamp-wisdom-backend` | Staging Public | LiveKit Cloud WebSockets URL (`wss://lamp-of-wisdom-j8hj89cn.livekit.cloud`) |
| `LiveKit__ApiKey` | `lamp-wisdom-backend` | Secret Backend | LiveKit Cloud API Key (`devkey****`) |
| `LiveKit__ApiSecret` | `lamp-wisdom-backend` | Secret Backend | LiveKit Cloud API Secret (`secret****`) |
| `PayFast__MerchantId` | `lamp-wisdom-backend` | Staging Public | PayFast Sandbox Merchant ID (`10000100`) |
| `PayFast__MerchantKey` | `lamp-wisdom-backend` | Staging Public | PayFast Sandbox Merchant Key (`46f0cd694581a`) |
| `PayFast__Passphrase` | `lamp-wisdom-backend` | Secret Backend | PayFast Sandbox Passphrase (`payfast_sandbox_secret`) |
| `PayFast__ProcessUrl` | `lamp-wisdom-backend` | Staging Public | `https://sandbox.payfast.co.za/eng/process` |
| `VITE_API_BASE_URL` | `lamp-wisdom-frontend` | Public Frontend | Backend API URL (`https://api.lampofwisdom.com` or Railway domain) |

---

## 4. Commercial Launch Gate Protection

All 5 commercial activation switches maintain **`false` (`BLOCKED`)**:

- `subscriptionPaymentActivation`: `false`
- `recurringBillingActivation`: `false`
- `addOnPurchaseActivation`: `false`
- `tutorPayoutActivation`: `false`
- `bankTransferActivation`: `false`

---

## 5. Domain Configuration Instructions (Phase 5)

Once Railway generates deployment URLs for `lamp-wisdom-frontend` and `lamp-wisdom-backend`:

1. **Frontend Custom Domain**:
   - `www.lampofwisdom.com` $\rightarrow$ CNAME to Railway frontend target URL (e.g. `lamp-wisdom-frontend.up.railway.app`).
   - `lampofwisdom.com` $\rightarrow$ Redirect rule to `www.lampofwisdom.com`.
2. **Backend Custom Domain**:
   - `api.lampofwisdom.com` $\rightarrow$ CNAME to Railway backend target URL (e.g. `lamp-wisdom-backend.up.railway.app`).
3. **DNS Safety**: Preserve existing MX, SPF, DKIM, and DMARC records without modification.

---

## 6. Step-by-Step Railway Staging Execution Procedure

To complete the Railway deployment, perform the following commands:

1. **Step 1: Authenticate Railway CLI**:
   ```bash
   npx @railway/cli login
   ```
   *(Complete the browser authentication prompt).*

2. **Step 2: Link Existing Railway Project**:
   ```bash
   npx @railway/cli link
   ```
   *(Select `lamp of wisdom` from the project list).*

3. **Step 3: Deploy Backend Service**:
   ```bash
   cd backend
   npx @railway/cli up --service lamp-wisdom-backend
   ```

4. **Step 4: Deploy Frontend Service**:
   ```bash
   cd ../shadcn-ui
   npx @railway/cli up --service lamp-wisdom-frontend
   ```

---

## 7. Summary Verdict

```text
FINAL VERDICT: READY FOR RAILWAY STAGING DEPLOYMENT
55/55 AUTOMATED C# INTEGRATION TESTS PASSED (0 FAILURES)
RAILWAY SERVICE ARCHITECTURE & ENVIRONMENT REGISTER COMPLETE
COMMERCIAL LAUNCH GATE REMAINS STRICTLY BLOCKED (0/5 SWITCHES ACTIVATED)
```
