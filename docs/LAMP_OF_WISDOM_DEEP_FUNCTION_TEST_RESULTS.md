# Lamp of Wisdom™ — Deep Function Test Results Matrix

## Comprehensive Control-by-Control & Workflow Test Results

| Dashboard | Control / Function ID | Component / Endpoint | UI Action | Backend Operation | DB Persistence | Test Outcome | Evidence |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Parent** | PAR-CTRL-01 | `ParentConnectPortal.tsx` → `/api/v1/parent/link/request` | Submit OTP Request form | Generates 6-digit OTP & stores in map | In-Memory / DB Request Store | **PASS** | Request ID returned successfully |
| **Parent** | PAR-CTRL-02 | `ParentConnectPortal.tsx` → `/api/v1/parent/link/verify` | Submit 6-digit OTP code | Validates OTP & creates relationship | Inserts active guardian relation | **PASS** | Relationship active and linked |
| **Parent** | PAR-CTRL-03 | `ParentConnectPortal.tsx` → `/voice-safeguards` | Update monthly voice limit | Validates limits & updates budget policy | Updates account policy entity | **PASS** | Voice safeguard limit saved |
| **Learner** | LRN-CTRL-01 | `LearnerDashboardView.tsx` → `/api/v1/academic/profile` | Load command centre | Fetches academic baseline & mastery ledger | Reads profile & grades | **PASS** | Academic profile loaded |
| **Learner** | LRN-CTRL-02 | `AiController.cs` → `/api/v1/ai/tutor` | Request AI tutoring assistance | Validates ZAR balance & reserves cost | Updates `ai_budget_accounts` | **PASS** | Budget reserved with NUMERIC(12,6) |
| **Teacher** | TCH-CTRL-01 | `TeacherDashboardView.tsx` → `/api/v1/classroom/roster` | View class roster & attendance | Queries class roster and attendance | Database class queries | **PASS** | Class roster loaded |
| **Teacher** | TCH-CTRL-02 | `PaperModerationController.cs` → `/api/v1/examination/generate` | Generate branded question paper | Compiles PDF payload with school logo & metadata | Blob storage / metadata logging | **PASS** | Dual ZIP package export verified |
| **Tutor** | TUT-CTRL-01 | `TutorPortalController.cs` → `/api/v1/tutor/onboarding` | Submit R99 onboarding fee | Processes payment intent & verification | `tutor_qualifications` update | **PASS** | Onboarding payment initiated |
| **Tutor** | TUT-CTRL-02 | `TutorPortalController.cs` → `/api/v1/tutor/wallet` | Check wallet ledger balance | Queries append-only tutor wallet ledger | Ledger table aggregation | **PASS** | Wallet balance calculated correctly |
| **Principal** | PRN-CTRL-01 | `PrincipalDashboardView.tsx` → `/api/v1/school-admin/analytics` | Load school analytics | Aggregates school-wide term averages | Institutional query aggregation | **PASS** | Analytics aggregated |
| **School Admin** | ADM-CTRL-01 | `SchoolAdminController.cs` → `/api/v1/school-admin/users` | Manage school users | CRUD operations on user directory | User entity persistence | **PASS** | User directory updated |
| **Super Admin** | SUP-CTRL-01 | `SuperAdminDashboard.tsx` → `/api/v1/super-admin/gates` | Toggle launch gate switch | Enforces commercial launch gate blocks | Enterprise settings table | **PASS** | Launch gate status updated |
| **Platform Owner** | OWN-CTRL-01 | `SuperAdminEnterpriseController.cs` → `/api/v1/super-admin/treasury` | Inspect treasury reserve | Queries ring-fenced treasury & cash-flow | Financial ledger query | **PASS** | Treasury balance displayed |
