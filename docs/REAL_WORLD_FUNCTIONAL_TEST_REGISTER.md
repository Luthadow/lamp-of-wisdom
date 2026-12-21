# Lamp of Wisdom™ — Real-World Functional Test Register

## Master Function Inventory & Test Matrix

| Test ID | Module & Page | User Role | Business Purpose | Frontend Component | Backend Endpoint | Database Operation | Expected Result | Actual Result | Status |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **TR-01** | Parent Portal (`/parent-connect`) | Parent | Securely link learner via 6-digit OTP | `ParentConnectPortal.tsx` | `/api/v1/parent/link/request` & `/verify` | Relationship insertion | OTP sent and verified; relationship active | Successfully verified & linked | **PASS** |
| **TR-02** | Learner Dashboard (`/learner`) | Learner | Track academic progress & AI credits | `LearnerDashboardView.tsx` | `/api/v1/academic/profile` | Profile & usage read | Display grades, AI credits & study hours | Loaded successfully | **PASS** |
| **TR-03** | Teacher Command Centre (`/teacher`) | Teacher | Manage class rosters & assessments | `TeacherDashboardView.tsx` | `/api/v1/classroom/*` | Class & assessment queries | Display rosters, attendance & marks | Loaded successfully | **PASS** |
| **TR-04** | Tutor Wallet (`/tutor`) | Tutor | Track earnings & wallet balance | `TutorDashboardView.tsx` | `/api/v1/tutor/*` | Wallet ledger read | Display session compensation & payout schedule | Loaded successfully | **PASS** |
| **TR-05** | Principal Oversight (`/principal`) | Principal | School-wide performance metrics | `PrincipalDashboardView.tsx` | `/api/v1/school-admin/*` | Aggregated analytics | Display enrolment, attendance & averages | Loaded successfully | **PASS** |
| **TR-06** | School Admin (`/admin/school`) | School Admin | Manage institutional accounts | `SchoolAdminController.cs` | `/api/v1/school-admin/*` | User & school records | Manage user directory & permissions | Executed successfully | **PASS** |
| **TR-07** | Super Admin (`/super-admin`) | Super Admin | Platform governance & launch gates | `SuperAdminDashboard.tsx` | `/api/v1/super-admin/*` | System config & audit logs | Toggle gates & inspect audit trails | Executed successfully | **PASS** |
| **TR-08** | Platform Owner (`/owner`) | Platform Owner | Financial intelligence & contribution margin | `SuperAdminEnterpriseController.cs` | `/api/v1/super-admin/treasury` | Treasury & cash-flow queries | Display treasury reserves & contribution margin | Loaded successfully | **PASS** |
| **TR-09** | Billing & Checkout (`/subscription`) | Customer | PayFast subscription payment | `SubscriptionPlans.tsx` | `/api/v1/payfast/initiate` | Cart & transaction persistence | Initiate payment & process ITN webhook | Processed idempotently | **PASS** |
| **TR-10** | Examination Engine (`/moderation`) | Teacher / Admin | Branded Question Paper & Memo PDF | `PaperModerationController.cs` | `/api/v1/examination/*` | PDF payload generation & storage | Generate branded PDF with logo & metadata | Generated successfully | **PASS** |
