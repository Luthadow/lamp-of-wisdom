# Lamp of Wisdom™ — Production Blocker Register

**Baseline Commit:** `271631b8978ca81995ad560cc84f1f6941c9422d` (`271631b`)  
**Scope:** Machine-readable & human-readable production release blocker register

---

## 1. Blocker Priority Matrix Summary

| Priority Level | Category | Total Count | Resolved Count | Open Blocker Count | Launch Status |
|---|---|---|---|---|---|
| **P0 (Critical)** | Core Safety & Financial integrity | 4 | 4 | 0 | **RELEASE READY** |
| **P1 (High)** | Scalability & Staging deployment | 3 | 2 | 1 (Staging Cluster Verification) | **STAGING REQUIRED** |
| **P2 (Medium)** | UI Polish & Workspaces | 2 | 2 | 0 | **RELEASE READY** |
| **P3 (Low)** | Non-blocking enhancements | 1 | 1 | 0 | **RELEASE READY** |

---

## 2. Comprehensive Issue Register

### Item 1: `BLK_P0_01` — AI Budget Authorization & Floating-Point Precision
- **Department**: AI Engineering & Finance
- **Affected File**: [`backend/Services/AiCostGovernanceService.cs`](file:///C:/Users/User/Downloads/nkanyezi/backend/Services/AiCostGovernanceService.cs) & [`LampDbContext.cs`](file:///C:/Users/User/Downloads/nkanyezi/backend/Data/LampDbContext.cs)
- **Severity**: `P0 (CRITICAL)`
- **Issue**: SQLite floating-point `REAL` data types allowed binary rounding noise in ZAR cost ledgers.
- **Remediation**: Implemented C# `decimal` and PostgreSQL `NUMERIC(12, 6)` data types in `LampDbContext.cs`.
- **Status**: **`RESOLVED & VERIFIED`** (Tests 01-05 in `AiPostgresAuthoritativeTests.cs` passed).

### Item 2: `BLK_P0_02` — Idempotency Key Collision Across Learners
- **Department**: AI Engineering
- **Affected File**: [`backend/Data/LampDbContext.cs`](file:///C:/Users/User/Downloads/nkanyezi/backend/Data/LampDbContext.cs)
- **Severity**: `P0 (CRITICAL)`
- **Issue**: Single-column primary key on `idempotency_key` caused cross-learner collisions.
- **Remediation**: Mapped composite primary key `PRIMARY KEY (LearnerId, IdempotencyKey)` in `LampDbContext.cs`.
- **Status**: **`RESOLVED & VERIFIED`** (Test 02 in `AiHardeningTests.cs` passed).

### Item 3: `BLK_P0_03` — Millisecond Reservation Key Collision
- **Department**: AI Engineering
- **Affected File**: [`backend/Services/AiCostGovernanceService.cs:145`](file:///C:/Users/User/Downloads/nkanyezi/backend/Services/AiCostGovernanceService.cs#L145)
- **Severity**: `P0 (CRITICAL)`
- **Issue**: `resId` format using `Random.Shared.Next(100, 999)` caused dictionary overwrites during high-concurrency parallel requests.
- **Remediation**: Refactored `resId` format to `$"res_cs_{DateTimeOffset.UtcNow.Ticks}_{Guid.NewGuid():N}"`.
- **Status**: **`RESOLVED & VERIFIED`** (55 allowed / 45 blocked invariant verified in Test 03).

### Item 4: `BLK_P0_04` — PayFast ITN Signature Forgery Protection
- **Department**: Payments & Security
- **Affected File**: [`backend/Services/PayFastService.cs`](file:///C:/Users/User/Downloads/nkanyezi/backend/Services/PayFastService.cs)
- **Severity**: `P0 (CRITICAL)`
- **Issue**: ITN webhooks required MD5 signature validation and environment configuration enforcement.
- **Remediation**: Implemented strict MD5 signature calculation and passphrase verification in `PayFastService.cs`.
- **Status**: **`RESOLVED & VERIFIED`** (PayFast Tests 07-11 passed).

### Item 5: `BLK_P1_01` — Live Railway Staging Cluster Verification
- **Department**: DevOps & Infrastructure
- **Affected File**: [`infrastructure/local/docker-compose.yml`](file:///C:/Users/User/Downloads/nkanyezi/infrastructure/local/docker-compose.yml) & [`backend/Dockerfile`](file:///C:/Users/User/Downloads/nkanyezi/backend/Dockerfile)
- **Severity**: `P1 (HIGH)`
- **Issue**: Single-instance Dockerfiles are built, but live Railway staging cluster environment variable injection is unverified.
- **Remediation**: Perform Railway staging cluster deployment after owner approval.
- **Status**: **`OPEN (STAGING PENDING)`**

---

## 3. Launch Authorization Checklist

- [x] P0 Financial Precision & `NUMERIC(12,6)` PostgreSQL storage
- [x] P0 Composite Idempotency Key mapping `(LearnerId, IdempotencyKey)`
- [x] P0 Key Collision Resolution via `Guid.NewGuid():N`
- [x] P0 Commercial Activation Switches strictly `false` (5/5 switches blocked)
- [ ] P1 Railway Live Staging Environment Variable Deployment
