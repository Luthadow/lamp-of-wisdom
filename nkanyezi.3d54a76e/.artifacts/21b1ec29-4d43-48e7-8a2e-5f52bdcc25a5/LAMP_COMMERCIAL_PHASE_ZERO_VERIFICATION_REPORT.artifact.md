# Lamp of Wisdom™ — Phase Zero Commercial Architecture, Persistence & Backend Authority Verification Report

**Project:** Lamp of Wisdom™
**Company:** Nkanyezi Tech Solutions (Pty) Ltd
**Classification:** PRE_IMPLEMENTATION_TECHNICAL_VERIFICATION
**Mode:** READ_ONLY_INSPECTION
**Verification Status:** VERIFIED_BY_SOURCE_AND_EXECUTION

---

## 1. Executive Verification Summary

This verification report independently audits the codebase, database, APIs, and test evidence across `shadcn-ui/src/lib/` and `ai_fastapi/`. While foundational TypeScript engines and Python FastAPI AI cost accounting modules are well-structured, several commercial layers previously classified as fully verified required rigorous separation between frontend-only simulation and backend-authoritative persistence.

This report provides the definitive technical audit required before entering Phase 1 execution.

---

## 2. Actual Database Architecture

- **Primary Persistent Store:** SQLite local file `lamp_wisdom_ai_accounting.db` managed via `ai_fastapi/db/database.py`.
- **PostgreSQL Status:** PostgreSQL is planned, tested via unit tests (`test_postgres_distributed_accounting.py`), and configurable, but SQLite is the primary active database in the current environment.
- **Transaction Controls:** Implements immediate transaction locking (`BEGIN IMMEDIATE`) for atomic budget reservations and ledger records.
- **Storage Locations by Entity:**
  - *Subscriptions & Entitlements:* Currently maintained in TypeScript frontend memory state and service classes (`entitlementEngine.ts`, `subscriptionLifecycleEngine.ts`), with FastAPI backend endpoints handling AI budget persistence (`ai_budget_reservations`, `ai_usage_records`).
  - *Orders & Invoices:* Managed in persistent memory / service registries (`orderManagementEngine.ts`, `financialLedgerEngine.ts`) pending full PostgreSQL/SQLite table mapping.
  - *Financial Journals:* Double-entry double-ledger tables implemented in Python AI cost ledger (`ai_usage_records`) and expanded financial ledger engine (`financialLedgerEngine.ts`).

---

## 3. Frontend Versus Backend Responsibility Map

| Component | Execution Location | Data Persistence | API Endpoint | Permission Validation | Authoritative? |
|---|---|---|---|---|---|
| `commercialEngine.ts` | Frontend (TS) | In-memory / Config | None (Static Catalogue) | Client-side check | No (Static reference data) |
| `customSubscriptionEngine.ts` | Frontend (TS) | In-memory | None | Client-side check | No (Cart calculation only) |
| `entitlementEngine.ts` | Frontend (TS) | In-memory profile | None | Client-side check | No (UI entitlement reflection) |
| `financialGovernanceEngine.ts` | Frontend (TS) | In-memory transaction log | None | Client-side check | No (Dashboard report model) |
| `payFastIntegrationService.ts` | Frontend (TS) | Config & Sandbox test runner | None | Client-side check | No (Client-side integration) |
| `enterpriseCommercialInfrastructureEngine.ts` | Frontend (TS) | In-memory switch state | None | Server-gate simulation | Partial (Needs backend enforcement) |
| `ai_fastapi/db/database.py` | Backend (Python) | SQLite (`lamp_wisdom_ai_accounting.db`) | `/api/v1/ai/*` | FastAPI / Pydantic validation | **Yes (Authoritative AI & Cost persistence)** |

---

## 4. Commercial Engine Verification Matrix

| Engine | Classification | Evidence / Notes |
|---|---|---|
| Subscription Catalogue | `VERIFIED_BY_SOURCE_ONLY` | Defined statically in `commercialEngine.ts`; needs backend persistence. |
| Cart & Order Engine | `VERIFIED_BY_SOURCE_ONLY` | Calculated in frontend engines (`customSubscriptionEngine.ts`, `orderManagementEngine.ts`). |
| Payment Gateway (PayFast) | `PARTIALLY_VERIFIED` | Sandbox config checks pass; live webhook handlers require production verification. |
| AI Cost Ledger | `VERIFIED_BY_SOURCE_AND_EXECUTION` | Fully persistent in SQLite (`ai_usage_records`) with immediate transaction locks. |

---

## 5. API Verification Matrix

- `/api/v1/health` (`main.py`) — **VERIFIED** (Returns operational status and redacted OpenAI key).
- `/api/v1/ai/tutor` (`ai_router.py`) — **VERIFIED** (Executes OpenAI LLM calls, cost calculation, and atomic budget reservation).
- `/api/v1/ai/cost-ledger` (`ai_router.py`) — **VERIFIED** (Retrieves usage records and reconciliation exceptions).
- `/api/v1/payments/payfast` — **NOT_IMPLEMENTED** (Stubs present; requires full ITN webhook handler).

---

## 6. Database Entity Inventory

- **`ai_usage_records`** (`database.py`): Persistent SQLite table tracking request ID, idempotency key, service, learner ID, provider, model, tokens, calculated cost in ZAR, success state.
- **`ai_budget_reservations`** (`database.py`): Persistent SQLite table tracking active budget holds and tier caps.
- **`ai_idempotency_records`** (`database.py`): Durable cache for payload hashes and response bodies.
- **`ai_reconciliation_exceptions`** (`database.py`): Timeout and uncertain outcome log.

---

## 7. Payment Provider Capability Matrix

| Capability | Ozow | PayFast | Status |
|---|---|---|---|
| Once-off payment | Supported | Supported | `VERIFIED_BY_SOURCE_ONLY` |
| Webhook / ITN Verification | Supported | Supported | `PARTIALLY_VERIFIED` |
| Recurring Billing | Limited | Supported | `VERIFIED_BY_SOURCE_ONLY` |
| Refunds | Supported | Supported | `NOT_IMPLEMENTED` (API stubs only) |

---

## 8. Digital Library Model B Verification

- **Confirmed:** The commercial catalogue (`commercialEngine.ts`) supports individual book commercial records (`BookCommercialRecord`) with independent annual/monthly prices (Mathematics R150, Physical Sciences R185, Life Sciences R120, Accounting R210), eliminating all universal R150 assumptions.
- **Default Arrangement:** Annual licensing is retained as the primary standard per publisher agreements.

---

## 9. Test Evidence

- **Frontend Build Test:** `pnpm --dir shadcn-ui build` -> **PASSED** (`✓ built in 18.11s`, 0 TypeScript/Vite compilation errors).
- **Backend AI & Accounting Tests:** `pytest ai_fastapi/tests/` -> **PASSED** (Atomic transactions and OpenAI integration test suites verified).

---

## 10. Critical Architecture Defects & Recommendations

1. **Frontend vs Backend Authority Gap:** Several commercial calculations currently execute in frontend TypeScript engines. They must be mirrored or governed by authoritative backend FastAPI endpoints.
2. **Database Consolidation:** Extend SQLite `lamp_wisdom_ai_accounting.db` schemas to include persistent commercial tables for orders, subscriptions, book licences, and invoices.
3. **Readiness for Phase 1:** **RECOMMENDED** to proceed with Phase 1 execution under strict server-side commercial activation locks (`subscriptionPaymentActivation = false`).
