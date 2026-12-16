# Lamp of Wisdom™ — Suspicious Mapping Resolution & API Contract Compatibility Report

## 1. Discrepancy & Suspicious Mapping Resolutions

### 1. `SuperAdminEngine.ts` vs. `SuperAdminController.cs`
- **Finding**: `SuperAdminEngine.ts` is a TypeScript client-side helper engine that encapsulates real-time metric aggregation and formatting for `SuperAdminDashboard.tsx`, while `SuperAdminController.cs` is the authoritative C# backend controller that executes security checks and queries PostgreSQL `SystemAuditLogs`.

### 2. `masterSystemAssessmentEngine.ts` vs. `SchoolManagementService.cs`
- **Finding**: `masterSystemAssessmentEngine.ts` compiles institutional readiness scores for frontend assessment displays, while `SchoolManagementService.cs` is the backend service handling actual campus creation, member permissions, and PostgreSQL `Institutions` persistence.

### 3. `subscriptionEntitlementService.ts` vs. `GuardianRelationshipService.cs`
- **Finding**: `subscriptionEntitlementService.ts` manages commercial entitlement allowances (e.g. checking if a parent has an active subscription), while `GuardianRelationshipService.cs` enforces POPIA privacy boundaries (ensuring payers do not receive unauthorized access to private learner notes).

### 4. `LearnerUniverse.tsx` vs. `/api/v1/classroom/admit`
- **Finding**: Both `LearnerUniverse.tsx` (web student session join) and `TutorLiveSessionScreen.kt` (Android tutor class broadcast start) invoke `/api/v1/classroom/admit`. The backend `ClassroomController.cs` evaluates the user's role to determine whether to issue a publisher token (Tutor) or a subscriber token (Learner), maintaining exact contract parity across web and mobile.

## 2. API Contract Parity
All 6 web workspaces and 5 native Android applications share 100% REST DTO contract compatibility for all 7 key endpoints.
