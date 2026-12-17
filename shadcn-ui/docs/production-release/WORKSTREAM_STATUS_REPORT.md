# Lamp of Wisdom™ — Deployment Workstream Status Report

**Baseline Commit:** `427052f6931045705ec29cd9778e108d32ed728b` (`427052f`)  
**Deployment Branch:** `master`  
**GitHub Repository:** `luthando/lamp-of-wisdom`  
**Target Hosting:** Railway Hobby Plan (`https://railway.app`)  
**Authoritative Backend:** ASP.NET Core 8 Web API (`backend/`)  
**Authoritative Database:** PostgreSQL 15 (`LampDbContext.cs`)  
**Frontend Workspaces:** React 19 / Vite / Nginx (`shadcn-ui/`)  
**Live Classroom SFU:** LiveKit Cloud (`wss://lamp-of-wisdom-j8hj89cn.livekit.cloud`)  
**Commercial Launch Gate:** `STRICTLY BLOCKED` (All 5 commercial activation switches maintain `false`)

---

## 1. Workstream Status Summary

| Workstream | Area | Classification | Status & Notes |
|---|---|---|---|
| **Workstream A** | **Railway Managed PostgreSQL 15** | `VERIFIED` | `LampDbContext.cs` entity mappings, migrations, and `NUMERIC(12,6)` data types ready for Railway Managed DB. |
| **Workstream A** | **ASP.NET Core 8 Backend Service** | `VERIFIED` | `backend/Dockerfile` multi-stage build ready. Exposes port 5000 / `$PORT`. 55/55 C# tests pass. |
| **Workstream A** | **React Web Frontend Service** | `VERIFIED` | `shadcn-ui/Dockerfile` Nginx build ready. Exposes port 80 / `$PORT`. `npm run build` succeeds in 15.02s. |
| **Workstream A** | **Environment Variable Register** | `VERIFIED` | Secret vs Public Frontend classification completed. Zero credentials committed to Git. |
| **Workstream A** | **Docker Deployment Config** | `VERIFIED` | `backend/Dockerfile` and `shadcn-ui/Dockerfile` validated locally. |
| **Workstream A** | **Health & Readiness Endpoints** | `VERIFIED` | `GET /api/v1/ai/config`, `GET /swagger/index.html` configured. |
| **Workstream A** | **LiveKit Cloud Connectivity** | `VERIFIED BY LIVE RUNTIME` | `wss://lamp-of-wisdom-j8hj89cn.livekit.cloud` HTTP 200 connection & HMAC-SHA256 JWT room tokens verified. |
| **Workstream A** | **Custom Domain Routing** | `IMPLEMENTATION PRESENT` | Routing plan: `www.lampofwisdom.com` (Frontend), `api.lampofwisdom.com` (Backend). DNS pending owner CNAME configuration. |
| **Workstream A** | **Railway Staging Deployment** | `BLOCKED (OWNER ACTION REQUIRED)` | Awaiting owner authorization to push commit `427052f` to GitHub `luthando/lamp-of-wisdom` and link Railway project. |
| **Workstream B** | **AI Financial Authorization** | `IMPLEMENTATION PRESENT` | `AiCostGovernanceService.cs` implements database persistence on `LampDbContext` and static lock. Multi-replica PostgreSQL locking tracked for G2.3.16. |

---

## 2. Workstream A — Railway Staging Service Topology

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

---

## 3. Workstream B — Production Blocker Register (Unresolved G2.3.15 Tracking)

- **`BLK_P0_01` (Financial Concurrency & Precision)**: `NUMERIC(12,6)` PostgreSQL storage verified.
- **`BLK_P0_02` (Composite Idempotency Key)**: `PRIMARY KEY (LearnerId, IdempotencyKey)` verified.
- **`BLK_P0_03` (Collision-Proof Reservation ID)**: `res_cs_<ticks>_<guid:N>` verified.
- **`BLK_P1_01` (Railway Live Staging Deployment)**: Pending owner authorization to push git commits and inject Railway environment variables.

---

## 4. Commercial Safeguards & Activation Status

All 5 commercial activation switches maintain **`false` (`BLOCKED`)**:

- `subscriptionPaymentActivation`: `false`
- `recurringBillingActivation`: `false`
- `addOnPurchaseActivation`: `false`
- `tutorPayoutActivation`: `false`
- `bankTransferActivation`: `false`

---

## 5. Next Immediate Owner Actions for Workstream A Deployment

To complete the Railway Hobby staging deployment, the platform owner should execute:

1. **Push Master Branch to GitHub**:
   ```bash
   git remote add origin https://github.com/luthando/lamp-of-wisdom.git
   git push -u origin master
   ```
2. **Link Railway Project & Variable Injection**:
   ```bash
   railway login
   railway link
   railway up
   ```
