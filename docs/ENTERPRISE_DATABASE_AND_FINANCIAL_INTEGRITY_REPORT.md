# Lamp of Wisdom™ — Enterprise Database and Financial Integrity Report

## 1. Database & Financial Integrity Audit
- **Database Engine**: PostgreSQL 15 accessed via Entity Framework Core (`LampDbContext.cs`).
- **Decimal Precision**: All financial and AI cost columns strictly enforce PostgreSQL `NUMERIC(12,6)` precision, eliminating floating-point rounding errors.
- **Idempotency & Concurrency**: Composite primary keys (`LearnerId + IdempotencyKey`) and multi-process concurrency limits verified across 100 parallel request stress tests.
- **Ledger Invariants**: Append-only tutor wallet ledgers and ring-fenced treasury reserves verified.
- **Migration Status**: EF Core migrations validated and tested.
