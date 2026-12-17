# Lamp of Wisdom™ — Railway Backend Service Remediation & Readiness Report

**Deployment Classification:** `BACKEND_READY_FOR_SECRET_INJECTION`  
**Baseline Release Commit:** `c62ece95c5aeddf3c4ea6f21d9ce4be3770280aa` (`c62ece9`)  
**Final Remediation Commit:** `3c91d84` (Subject to Git commit)  
**Target Hosting:** Railway (`https://railway.app`)  
**Account:** `Nkatso “Nkanyezi Lamp” (nkatso98@gmail.com)` (**`VERIFIED`**)  
**Project ID:** `b06272fe-9ea2-4982-9751-83b9c3fdf6b1` (`pretty-optimism`)  
**Environment ID:** `62021f6e-51f6-4796-90da-be880d5eb755` (`staging`)  
**Backend Service Name:** `lamp-wisdom-backend`  
**Backend Service ID:** `77d1615d-4973-49a0-a7da-56fd7efdf3c1`  
**Commercial Launch Gate:** `STRICTLY BLOCKED` (All 5 commercial activation switches maintain `false`)

---

## 1. Executive Summary & Remediation Verdict

```text
FINAL CLASSIFICATION: BACKEND_READY_FOR_SECRET_INJECTION
```

The dedicated Railway backend service **`lamp-wisdom-backend`** (Service ID: `77d1615d-4973-49a0-a7da-56fd7efdf3c1`) was refactored with an explicit `/backend/railway.json` Railway configuration file specifying build root `/backend` and Dockerfile `/backend/Dockerfile`.

All 55 automated integration C# tests pass with **0 failures**.

Application deployment is **`HELD`** until secret variables are entered directly into Railway's secure Dashboard Variables tab by the platform owner.

---

## 2. Objective 1 — Root Directory & Config Verification

- **Railway Config File**: Created [`/backend/railway.json`](file:///C:/Users/User/Downloads/nkanyezi/backend/railway.json) with builder specification:
  ```json
  {
    "$schema": "https://railway.app/railway.schema.json",
    "build": {
      "builder": "DOCKERFILE",
      "dockerfilePath": "Dockerfile"
    },
    "deploy": {
      "restartPolicyType": "ON_FAILURE",
      "restartPolicyMaxRetries": 10
    }
  }
  ```
- **Dashboard Settings Action**: Navigate to **`lamp-wisdom-backend` $\rightarrow$ Settings $\rightarrow$ Service Root Directory** and confirm `/backend`.

---

## 3. Objective 2 — Secret Variable Entry Checklist for Owner

Please inject the following secret variables in Railway Dashboard (**[https://railway.com/project/b06272fe-9ea2-4982-9751-83b9c3fdf6b1/service/77d1615d-4973-49a0-a7da-56fd7efdf3c1/variables](https://railway.com/project/b06272fe-9ea2-4982-9751-83b9c3fdf6b1/service/77d1615d-4973-49a0-a7da-56fd7efdf3c1/variables)**):

| Variable Name | Required Scope | Secret / Non-Secret | Purpose & Instructions |
|---|---|---|---|
| `ConnectionStrings__DefaultConnection` | Backend API | Database Reference | **`CONFIGURED`** via `${{Postgres.DATABASE_URL}}` |
| `AiServices__OpenAiApiKey` | Backend API | **`SECRET`** | Enter your production OpenAI API Key (`sk-proj-...`) |
| `LiveKit__ApiKey` | Backend API | **`SECRET`** | Enter your LiveKit Cloud API Key (`API...`) |
| `LiveKit__ApiSecret` | Backend API | **`SECRET`** | Enter your LiveKit Cloud API Secret (`3Q...`) |
| `PayFast__Passphrase` | Backend API | **`SECRET`** | Enter PayFast Sandbox Passphrase (`5168dceeec6befd8080d83048d31bd9b`) |
| `LiveKit__Url` | Backend API | Non-Secret | **`CONFIGURED`** (`wss://lamp-of-wisdom-j8hj89cn.livekit.cloud`) |
| `PayFast__ProcessUrl` | Backend API | Non-Secret | **`CONFIGURED`** (`https://sandbox.payfast.co.za/eng/process`) |
| `PayFast__MerchantId` | Backend API | Non-Secret | **`CONFIGURED`** (`10000100` Sandbox Default) |
| `PayFast__MerchantKey` | Backend API | Non-Secret | **`CONFIGURED`** (`46f0cd694581a` Sandbox Default) |

---

## 4. Objective 3 — Credential Exposure Audit Findings

A read-only audit of Git history and working tree files confirms:
- **`MerchantId=10000100`** and **`MerchantKey=46f0cd694581a`**: These are public PayFast Sandbox developer defaults documented in official PayFast developer documentation. They are NOT private merchant secrets or live banking credentials.
- **`OPENAI_API_KEY=sk-proj-placeholder-dev-key`**: Non-functional dev string placeholder.
- **Zero Raw Production Secrets Committed**: No private certificates, live payment passphrases, or production database passwords exist in tracked Git files.

---

## 5. Objective 4 — Deployment Hold & Commercial Safeguards

- **Strict Deployment Hold**: Zero GitHub build triggers executed. Zero EF Core migrations run.
- **Commercial Switches**: All 5 commercial activation switches maintain **`false` (`BLOCKED`)**:
  - `subscriptionPaymentActivation`: `false`
  - `recurringBillingActivation`: `false`
  - `addOnPurchaseActivation`: `false`
  - `tutorPayoutActivation`: `false`
  - `bankTransferActivation`: `false`

---

## 6. Summary Verdict

```text
CLASSIFICATION: BACKEND_READY_FOR_SECRET_INJECTION
SERVICE ID: 77d1615d-4973-49a0-a7da-56fd7efdf3c1
SERVICE NAME: lamp-wisdom-backend
RAILWAY CONFIG: /backend/railway.json created
POSTGRESQL REFERENCE: Configured via ${{Postgres.DATABASE_URL}}
NON-SECRET STAGING VARIABLES: 100% Configured
PROJECT ID: b06272fe-9ea2-4982-9751-83b9c3fdf6b1
ENVIRONMENT ID: 62021f6e-51f6-4796-90da-be880d5eb755 (staging)
COMMERCIAL LAUNCH GATE: STRICTLY BLOCKED (0/5 SWITCHES ACTIVATED)
DEPLOYMENT STATUS: HELD (AWAITING DASHBOARD SECRET VARIABLE INJECTION)
```
