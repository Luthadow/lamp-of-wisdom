# Lamp of Wisdom™ — Seven REST API Endpoint Source Extracts Report

## 1. Executive Endpoint Source Extracts
This document presents the exact C# controller action methods, request/response DTOs, EF Core entity operations, and client caller implementations for all 7 key REST API endpoints.

## 2. Source Extracts Summary

### 1. GET `/api/v1/admin/telemetry`
- **Controller**: `SuperAdminController.cs` (`[HttpGet("telemetry")] [Authorize(Roles = "SuperAdmin")]`)
- **Backend Service**: `SuperAdminService.cs` $\rightarrow$ queries `SystemAuditLogs` & service health telemetry.
- **Client**: `SuperAdminDashboard.tsx` via `superAdminEngine.ts` helper.

### 2. GET `/api/v1/institutions/details`
- **Controller**: `InstitutionsController.cs` (`[HttpGet("details")] [Authorize]`)
- **Backend Service**: `SchoolManagementService.cs` $\rightarrow$ queries `Institutions` & `CampusMembers`.
- **Clients**: `SchoolCommandCentre.tsx` & native Kotlin `PrincipalOverviewScreen.kt`.

### 3. POST `/api/v1/materials/prepare`
- **Controller**: `TeachingMaterialsController.cs` (`[HttpPost("prepare")] [Authorize(Roles = "Teacher,Tutor")]`)
- **Backend Service**: `TeachingMaterialIntelligenceService.cs` $\rightarrow$ delegates AI generation to Python FastAPI microservices & persists `TeachingMaterials`.
- **Clients**: `TeacherStudio.tsx` & native Kotlin `TeacherMaterialScreen.kt`.

### 4. GET `/api/v1/learner/dashboard`
- **Controller**: `LearnerDashboardController.cs` (`[HttpGet("dashboard")] [Authorize(Roles = "Learner")]`)
- **Backend Service**: `LearnerUniverseService.cs` $\rightarrow$ queries `LearnerMasteryRecords` & `UserSubscriptions`.
- **Clients**: `LearnerUniverse.tsx` & native Kotlin `LearnerDashboardScreen.kt`.

### 5. GET `/api/v1/guardians/summary`
- **Controller**: `GuardianRelationshipsController.cs` (`[HttpGet("summary")] [Authorize(Roles = "Parent")]`)
- **Backend Service**: `GuardianRelationshipService.cs` $\rightarrow$ queries `GuardianRelationships` with POPIA privacy filters.
- **Clients**: `ParentConnect.tsx` & native Kotlin `ParentProgressScreen.kt`.

### 6. GET `/api/v1/governance/reports`
- **Controller**: `DistrictGovernanceController.cs` (`[HttpGet("reports")] [Authorize(Roles = "DistrictOfficial,SuperAdmin")]`)
- **Backend Service**: `GovernanceIntelligenceService.cs` $\rightarrow$ queries `SystemAuditLogs` & `AcademicEvidenceLedger`.
- **Client**: `DistrictGovernance.tsx`.

### 7. POST `/api/v1/classroom/admit`
- **Controller**: `ClassroomController.cs` (`[HttpPost("admit")] [Authorize]`)
- **Backend Service**: `ClassroomOrchestratorService.cs` $\rightarrow$ serializable transaction with PostgreSQL row locking (`SELECT ... FOR UPDATE` on `ClassroomSessions`, enforcing 400 capacity cap) & LiveKit JWT issuance.
- **Clients**: `LearnerUniverse.tsx` (Student Join) & native Kotlin `TutorLiveSessionScreen.kt` (Tutor Broadcast).
