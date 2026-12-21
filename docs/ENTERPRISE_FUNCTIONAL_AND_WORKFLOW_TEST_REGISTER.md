# Lamp of Wisdom™ — Enterprise Functional and Workflow Test Register

## Master Test Register (All 8 Roles & 20 Core Functions)

| Test ID | Dashboard / Module | Role | Business Workflow | API Endpoint | DB Operation | Result |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **ENT-01** | Parent Portal | Parent | 2-Step OTP Link & Verify | `/api/v1/parent/link/*` | Relationship insertion | **PASS** |
| **ENT-02** | Learner Dashboard | Learner | Academic Baseline & AI Budget | `/api/v1/academic/profile` | `ai_budget_accounts` read/write | **PASS** |
| **ENT-03** | Teacher Workspace | Teacher | Branded Question Paper Generator | `/api/v1/examination/generate` | PDF Payload Logging | **PASS** |
| **ENT-04** | Tutor Command Centre | Tutor | Onboarding Fee & Wallet Ledger | `/api/v1/tutor/wallet` | Append-only ledger read/write | **PASS** |
| **ENT-05** | Principal Oversight | Principal | School Performance Aggregation | `/api/v1/school-admin/analytics` | Institutional query aggregation | **PASS** |
| **ENT-06** | School Administrator | School Admin | User Directory & Settings CRUD | `/api/v1/school-admin/users` | User entity persistence | **PASS** |
| **ENT-07** | Super Administrator | Super Admin | 13-Section Governance & Gates | `/api/v1/super-admin/gates` | Enterprise settings persistence | **PASS** |
| **ENT-08** | Platform Owner | Platform Owner | Treasury Reserves & Margins | `/api/v1/super-admin/treasury` | Financial ledger queries | **PASS** |
