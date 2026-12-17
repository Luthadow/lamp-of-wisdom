# Lamp of Wisdom™ — Railway Staging PostgreSQL Provisioning Report

**Deployment Classification:** `POSTGRESQL_STAGING_PROVISIONED`  
**Baseline Release Commit:** `acecadc5f77bd411a2e9338899a8231e676e48a4` (`acecadc`)  
**Target Hosting:** Railway (`https://railway.app`)  
**Account:** `Nkatso “Nkanyezi Lamp” (nkatso98@gmail.com)`  
**Project ID:** `b06272fe-9ea2-4982-9751-83b9c3fdf6b1` (`pretty-optimism`)  
**Environment ID:** `62021f6e-51f6-4796-90da-be880d5eb755` (`staging`)  
**Commercial Launch Gate:** `STRICTLY BLOCKED` (All 5 commercial activation switches maintain `false`)

---

## 1. Executive Summary & Provisioning Verdict

```text
FINAL CLASSIFICATION: POSTGRESQL_STAGING_PROVISIONED
```

Railway Managed PostgreSQL 15 database service (`Postgres`) was successfully provisioned under the dedicated **`staging`** environment (`62021f6e-51f6-4796-90da-be880d5eb755`). The database container is **`● Online`** and backed by a persistent Railway volume (`postgres-volume`).

---

## 2. Provisioned Database Service Inventory

| Metadata Property | Verified Value / Identifier | Status |
|---|---|---|
| **Service Name** | `Postgres` | **`PROVISIONED & ONLINE`** |
| **Service ID** | `0e0e977a-4588-4729-a1e0-e8ec7ca05348` | **`ACTIVE`** |
| **Database Engine** | PostgreSQL 15 | **`RUNNING`** |
| **Storage Volume** | `postgres-volume` (`876f71dd-c63e-40ed-8aa7-20d9a91a96ac`) | **`PERSISTENT MOUNT`** |
| **Volume Mount Path** | `/var/lib/postgresql/data` | **`ACTIVE`** |
| **Internal Host** | `postgres.railway.internal` | **`PRIVATE NETWORKING`** |
| **Internal Port** | `5432` | **`LISTENING`** |
| **Database Name** | `railway` | **`INITIALIZED`** |
| **Database User** | `postgres` | **`AUTHENTICATED`** |

---

## 3. Available Railway Connection Reference Variables

For linking backend container `lamp-wisdom-backend`, use Railway's reference variables:

- `${{Postgres.DATABASE_URL}}`
- `${{Postgres.PGHOST}}`
- `${{Postgres.PGPORT}}`
- `${{Postgres.POSTGRES_DB}}`
- `${{Postgres.POSTGRES_USER}}`
- `${{Postgres.POSTGRES_PASSWORD}}`

*(All raw password values are stored securely in Railway's secret store and are never exposed in Git or public frontend configurations).*

---

## 4. Connectivity & Safeguard Verification

- **Database Health**: `● Online` in `iad` region.
- **Commercial Switches**: All 5 commercial activation switches maintain **`false` (`BLOCKED`)**:
  - `subscriptionPaymentActivation`: `false`
  - `recurringBillingActivation`: `false`
  - `addOnPurchaseActivation`: `false`
  - `tutorPayoutActivation`: `false`
  - `bankTransferActivation`: `false`
- **Application Deployment**: Zero application code deployed; zero EF Core migrations applied.

---

## 5. Summary Verdict

```text
CLASSIFICATION: POSTGRESQL_STAGING_PROVISIONED
SERVICE ID: 0e0e977a-4588-4729-a1e0-e8ec7ca05348
STATUS: ● Online (postgres-volume)
PROJECT ID: b06272fe-9ea2-4982-9751-83b9c3fdf6b1
ENVIRONMENT ID: 62021f6e-51f6-4796-90da-be880d5eb755 (staging)
COMMERCIAL LAUNCH GATE: STRICTLY BLOCKED (0/5 SWITCHES ACTIVATED)
```
