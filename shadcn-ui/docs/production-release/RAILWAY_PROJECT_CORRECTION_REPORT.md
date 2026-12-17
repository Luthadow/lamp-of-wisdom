# Lamp of Wisdom™ — Railway Project & Staging Environment Correction Report

**Date:** December 17, 2026  
**Git Baseline Commit:** `c875c8dd14dc6e7969ca8be08c355efb304bdf7d` (`c875c8d`)  
**Deployment Branch:** `master`  
**GitHub Repository:** `https://github.com/Luthadow/lamp-of-wisdom`  
**Authenticated Railway Account:** `Nkatso “Nkanyezi Lamp” (nkatso98@gmail.com)`  
**Intended Project Name:** `lamp of wisdom`  
**Intended Environment:** `staging`  
**Commercial Launch Gate:** `STRICTLY BLOCKED` (All 5 commercial activation switches maintain `false`)

---

## 1. Project Linkage Correction Findings

During the initial project linkage, the CLI connected to Railway's auto-generated project name `pretty-optimism` under the `production` environment.

### Unlink Actions Taken:
- Executed `npx @railway/cli unlink -y` to disassociate the local workspace from `pretty-optimism` / `production`.
- Directory is unlinked and ready to link to the exact project `lamp of wisdom` and environment `staging`.

---

## 2. Dashboard Verification Instructions for Owner

Please verify the following in your Railway dashboard (**[https://railway.com/dashboard](https://railway.com/dashboard)**):

1. **Verify Project Name**:
   - In your workspace (**Nkatso “Nkanyezi Lamp”'s Projects**), check if your project is named **`lamp of wisdom`** (or rename `pretty-optimism` to `lamp of wisdom` in Project Settings).
2. **Create / Verify Staging Environment**:
   - Inside the project, navigate to **Environments**.
   - Create or select an environment named **`staging`** (dedicated staging environment, distinct from `production`).

---

## 3. Exact CLI Commands to Link to Staging Environment

Once confirmed in the dashboard, execute:

```bash
# 1. Interactively link project and select 'lamp of wisdom' + 'staging'
npx @railway/cli link
```
*(Select `Nkatso “Nkanyezi Lamp”'s Projects` $\rightarrow$ Select `lamp of wisdom` $\rightarrow$ Select `staging`).*

Alternatively, specify project and environment flags directly:
```bash
npx @railway/cli link --project "lamp of wisdom" --environment "staging"
```

---

## 4. Current Status Summary

```text
STATUS: UNLINKED FROM AUTO-GENERATED PROJECT 'pretty-optimism'
CLI AUTHENTICATION: VERIFIED as nkatso98@gmail.com
GITHUB REPOSITORY: https://github.com/Luthadow/lamp-of-wisdom (master branch)
TARGET RAILWAY PROJECT: lamp of wisdom
TARGET ENVIRONMENT: staging
COMMERCIAL LAUNCH GATE: STRICTLY BLOCKED (0/5 SWITCHES ACTIVATED)
DEPLOYMENT STATUS: NO SERVICES CREATED / NO DEPLOYMENTS INITIATED
```
