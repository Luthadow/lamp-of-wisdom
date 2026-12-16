# Nkanyezi Lamp™ — Data Ownership Register (Phase 8)

| Entity / Domain | Authoritative Department / Backend Service | Persistence Store |
|---|---|---|
| User Identity & Auth | Platform Administration / ASP.NET Core Identity | PostgreSQL |
| Nkanyezi Account Number | Platform Administration | PostgreSQL |
| Institution & Campus | School Management | PostgreSQL |
| Curriculum Syllabi | Global Curriculum Intelligence | PostgreSQL / JSONB |
| Assessment Blueprints | Assessment & Examination Engine | PostgreSQL |
| Examination Papers & Memos | Assessment & Examination Engine | PostgreSQL |
| Subscription Entitlements | Central Entitlement Engine (`entitlementEngine.ts`) | PostgreSQL |
| AI Usage & Costs | AI Cost Intelligence Engine (`aiCostEngine.ts`) | PostgreSQL |
| Tutor Compensation Ledger | Tutor Compensation Engine (`tutorCompensationEngine.ts`) | PostgreSQL |
| Financial Transactions | Financial Governance Engine (`financialGovernanceEngine.ts`) | PostgreSQL |
| Learning Mastery | Learning Intelligence Engine | PostgreSQL |
