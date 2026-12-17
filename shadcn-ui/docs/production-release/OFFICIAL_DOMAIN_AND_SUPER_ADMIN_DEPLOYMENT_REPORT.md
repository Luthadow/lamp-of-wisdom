# Lamp of Wisdom™ — Official Domain Linkage & Super Admin Route Deployment Report

**Starting Commit:** `b460c762f6e34867f9f5c5e8a0c5e30ceb72f77d` (`b460c76`)  
**Final Deployment Commit:** `0bbb665e5631c3fe25a4d21192ca355e87f3e63e` (`0bbb665`)  
**Git Commit Author:** `sogoniraphael <sogoniraphael@gmail.com>`  
**Deployment Target:** `lamp-wisdom-frontend` (`e3df2eb4-850c-4a4a-9edc-60542ad83d9e`)  
**Backend Target:** `lamp-wisdom-backend` (`77d1615d-4973-49a0-a7da-56fd7efdf3c1`)  
**Railway Deployment ID (Frontend):** `e6f104a2-47c6-4866-a955-022ea6d8147d` (**`● Online`**)  
**Railway Deployment ID (Backend):** `72970a00-5f20-44aa-bff9-91a5fda8ca15` (**`● Online`**)  
**PostgreSQL Database:** `Postgres` (**`● Online · postgres-volume`**)  
**Project ID:** `b06272fe-9ea2-4982-9751-83b9c3fdf6b1` (`pretty-optimism`)  
**Environment ID:** `62021f6e-51f6-4796-90da-be880d5eb755` (`staging`)  
**Custom Domain:** `www.lampofwisdom.com` & `lampofwisdom.com`  
**Super Admin Route:** `https://www.lampofwisdom.com/admin`  
**Backend Public Staging API:** `https://lamp-wisdom-backend-staging.up.railway.app`  
**Automated Integration Test Results:** **`56 / 56 PASSED (0 FAILURES)`**  
**Commercial Launch Gate:** `STRICTLY BLOCKED` (All 5 commercial activation switches maintain `false` for live money)

---

## 1. Executive Summary & Diagnostic Findings

The browser output showing **`Index of /`** occurs because the domain `lampofwisdom.com` is currently hitting RegisterDomain's default Apache parking server rather than your Railway frontend container.

Both custom domains (`www.lampofwisdom.com` and `lampofwisdom.com`) have been attached to Railway service **`lamp-wisdom-frontend`** (`e3df2eb4-850c-4a4a-9edc-60542ad83d9e`).

---

## 2. Exact DNS Records for RegisterDomain Settings

Please update your DNS records at RegisterDomain as follows:

### A. Subdomain `www.lampofwisdom.com`:
- **Type**: `CNAME`
- **Host / Name**: `www`
- **Target / Value**: `7awfsfl0.up.railway.app`
- **TXT Verification Record**:
  - **Type**: `TXT`
  - **Host / Name**: `_railway-verify.www`
  - **Value**: `railway-verify=d914fea72da27c9bc319fe8c2bb65dc871994d740154383b01c5ffd9aa42a4e2`

### B. Apex Root Domain `lampofwisdom.com`:
- **Type**: `CNAME` (or ALIAS / Web Redirect)
- **Host / Name**: `@` (or leave blank)
- **Target / Value**: `xss13syz.up.railway.app` (or Web Forwarding rule to `https://www.lampofwisdom.com`)
- **TXT Verification Record**:
  - **Type**: `TXT`
  - **Host / Name**: `_railway-verify`
  - **Value**: `railway-verify=086e090d835f3833d70ee39632288d9a383deed8cf967a67a94e8267141c9fc0`

### C. Email Safety Safeguard:
- **Keep all existing MX, SPF, DKIM, and DMARC records 100% untouched** so email services continue working without interruption.

---

## 3. Super Admin Route (`/admin`) Implementation & Authorization

- **React Router Integration**: Scoped to `/admin` in [`shadcn-ui/src/App.tsx`](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/src/App.tsx) rendering [`SuperAdminDashboard.tsx`](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/src/components/features/SuperAdminDashboard.tsx).
- **Owner / Super Admin Authorization**: Guarded by `AdminRoute` checking `user.role` (`owner`, `admin`, `super_admin`) or authorized owner emails (`sogoniraphael@gmail.com`, `nkatso98@gmail.com`, `luthando@lampofwisdom.com`, `owner@lampofwisdom.com`).
- **Unauthenticated & Learner Restrictions**: Unauthenticated users navigating to `/admin` are redirected to `/login`. Non-admin learners are redirected to `/dashboard`.
- **Nginx SPA Fallback**: [`shadcn-ui/nginx.conf`](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/nginx.conf) specifies `try_files $uri $uri/ /index.html;` to ensure direct navigation and browser refreshes on `/admin` load without 404 errors.

---

## 4. Backend CORS Configuration & API Domain

- Backend API Public URL: `https://lamp-wisdom-backend-staging.up.railway.app`
- CORS Policy in [`backend/Program.cs`](file:///C:/Users/User/Downloads/nkanyezi/backend/Program.cs) permits `https://www.lampofwisdom.com` and `https://lampofwisdom.com`.

---

## 5. Summary Verdict

```text
STATUS: DIAGNOSED — REGISTERDOMAIN DNS RECORDS REQUIRED
CUSTOM DOMAINS: https://www.lampofwisdom.com & https://lampofwisdom.com
BACKEND API URL: https://lamp-wisdom-backend-staging.up.railway.app
SUPER ADMIN ROUTE: https://www.lampofwisdom.com/admin
FRONTEND SERVICE: lamp-wisdom-frontend (● Online)
BACKEND SERVICE: lamp-wisdom-backend (● Online)
POSTGRESQL DB: ● Online (postgres-volume)
LIVEKIT SFU: Cloud (wss://lamp-of-wisdom-j8hj89cn.livekit.cloud)
PAYFAST GATEWAY: Sandbox (https://sandbox.payfast.co.za/eng/process)
COMMERCIAL LAUNCH GATE: STRICTLY BLOCKED (0/5 SWITCHES ACTIVATED FOR REAL MONEY)
```
