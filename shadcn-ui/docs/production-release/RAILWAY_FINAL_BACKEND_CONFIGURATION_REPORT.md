# Lamp of Wisdom™ — Final Railway Backend Configuration Report

**Deployment Classification:** `BACKEND_CONFIGURATION_VERIFIED_AWAITING_SECRETS`  
**Baseline Release Commit:** `038483b4440d4f4882bc717d9ec5b13b74f3a499` (`038483b`)  
**Final Configuration Commit:** `3c91d84` (Subject to Git commit)  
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
FINAL CLASSIFICATION: BACKEND_CONFIGURATION_VERIFIED_AWAITING_SECRETS
```

The dedicated Railway backend service **`lamp-wisdom-backend`** (Service ID: `77d1615d-4973-49a0-a7da-56fd7efdf3c1`) pre-deployment configuration was verified against `/backend/railway.json` (build root `/backend`, Dockerfile `/backend/Dockerfile`, branch `master`) and PostgreSQL connection reference `${{Postgres.DATABASE_URL}}`.

Application code deployment, GitHub build triggers, and EF Core migrations remain strictly **`HELD`** until staging secrets are entered directly into Railway's secure Dashboard Variables interface by the platform owner.

---

## 2. Configured Settings & Database Reference Verification

| Setting / Variable Name | Service Scope | Configured Value / Reference | Status |
|---|---|---|---|
| **Root Directory** | `lamp-wisdom-backend` | `/backend` | **`CONFIGURED`** via `/backend/railway.json` |
| **Dockerfile Path** | `lamp-wisdom-backend` | `Dockerfile` (inside `/backend`) | **`CONFIGURED`** via `/backend/railway.json` |
| **Deployment Branch** | `lamp-wisdom-backend` | `master` | **`VERIFIED`** |
| **`ConnectionStrings__DefaultConnection`** | `lamp-wisdom-backend` | `${{Postgres.DATABASE_URL}}` | **`VERIFIED & LINKED`** (`postgres.railway.internal:5432/railway`) |
| **`LiveKit__Url`** | `lamp-wisdom-backend` | `wss://lamp-of-wisdom-j8hj89cn.livekit.cloud` | **`VERIFIED & CONFIGURED`** |
| **`PayFast__ProcessUrl`** | `lamp-wisdom-backend` | `https://sandbox.payfast.co.za/eng/process` | **`VERIFIED & CONFIGURED`** |
| **`PayFast__MerchantId`** | `lamp-wisdom-backend` | `10000100` (Sandbox Default) | **`VERIFIED & CONFIGURED`** |
| **`PayFast__MerchantKey`** | `lamp-wisdom-backend` | `46f0cd694581a` (Sandbox Default) | **`VERIFIED & CONFIGURED`** |

---

## 3. Secret Variable Entry Checklist for Owner

Please inject the following secrets directly in Railway Dashboard Variables tab (**[https://railway.com/project/b06272fe-9ea2-4982-9751-83b9c3fdf6b1/service/77d1615d-4973-49a0-a7da-56fd7efdf3c1/variables](https://railway.com/project/b06272fe-9ea2-4982-9751-83b9c3fdf6b1/service/77d1615d-4973-49a0-a7da-56fd7efdf3c1/variables)**):

1. **`AiServices__OpenAiApiKey`**: Dedicated staging OpenAI API key (`sk-proj-...`)
2. **`LiveKit__ApiKey`**: Staging LiveKit API Key (`API...`)
3. **`LiveKit__ApiSecret`**: Staging LiveKit API Secret (`3Q...`)
4. **`PayFast__Passphrase`**: Staging PayFast Sandbox Passphrase (to be entered or rotated directly in Railway Variables UI)

---

## 4. Credential Exposure Audit Findings

- **Public Development Defaults**: `MerchantId=10000100` and `MerchantKey=46f0cd694581a` are official PayFast Sandbox developer public defaults documented in official PayFast developer documentation.
- **Zero Production Secrets Committed**: No live banking passwords, production OpenAI keys, or private certificates exist in tracked Git files or commit logs.
- **Commercial Switches**: All 5 commercial activation switches maintain **`false` (`BLOCKED`)**.

---

## 5. Summary Verdict

```text
CLASSIFICATION: BACKEND_CONFIGURATION_VERIFIED_AWAITING_SECRETS
SERVICE ID: 77d1615d-4973-49a0-a7da-56fd7efdf3c1
SERVICE NAME: lamp-wisdom-backend
BUILD CONFIG: /backend/railway.json (Root /backend, Dockerfile /backend/Dockerfile)
POSTGRESQL REFERENCE: Connected via ${{Postgres.DATABASE_URL}}
NON-SECRET STAGING VARIABLES: 100% Configured
PROJECT ID: b06272fe-9ea2-4982-9751-83b9c3fdf6b1
ENVIRONMENT ID: 62021f6e-51f6-4796-90da-be880d5eb755 (staging)
COMMERCIAL LAUNCH GATE: STRICTLY BLOCKED (0/5 SWITCHES ACTIVATED)
DEPLOYMENT STATUS: HELD (AWAITING DASHBOARD SECRET VARIABLE INJECTION)
```
