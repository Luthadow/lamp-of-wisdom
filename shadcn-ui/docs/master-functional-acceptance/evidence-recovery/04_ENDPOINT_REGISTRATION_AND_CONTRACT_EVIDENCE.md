# Lamp of Wisdom™ — Endpoint Registration & Contract Evidence Report

## 1. Verified REST API Route Contracts

| API Route | HTTP Method | C# Controller Class | C# Application Service | PostgreSQL Persistence Entity | Calling Client Component / Screen |
|---|---|---|---|---|---|
| `/api/v1/admin/telemetry` | `GET` | `SuperAdminController.cs` | `SuperAdminEngine.ts` | `SystemAuditLogs` | `SuperAdminDashboard.tsx` |
| `/api/v1/institutions/details` | `GET` | `InstitutionsController.cs` | `SchoolManagementService.cs` | `Institutions` & `CampusMembers` | `SchoolCommandCentre.tsx` & `PrincipalOverviewScreen.kt` |
| `/api/v1/materials/prepare` | `POST` | `TeachingMaterialsController.cs` | `TeachingMaterialIntelligenceService.cs` | `TeachingMaterials` | `TeacherStudio.tsx` & `TeacherMaterialScreen.kt` |
| `/api/v1/learner/dashboard` | `GET` | `LearnerDashboardController.cs` | `LearnerUniverseService.cs` | `LearnerMasteryRecords` & `UserSubscriptions` | `LearnerUniverse.tsx` & `LearnerDashboardScreen.kt` |
| `/api/v1/guardians/summary` | `GET` | `GuardianRelationshipsController.cs` | `GuardianRelationshipService.cs` | `GuardianRelationships` | `ParentConnect.tsx` & `ParentProgressScreen.kt` |
| `/api/v1/governance/reports` | `GET` | `DistrictGovernanceController.cs` | `GovernanceIntelligenceService.cs` | `SystemAuditLogs` & `AcademicEvidenceLedger` | `DistrictGovernance.tsx` |
| `/api/v1/classroom/admit` | `POST` | `ClassroomController.cs` | `ClassroomOrchestratorService.cs` | `ClassroomSessions` (400 Cap) & `AttendanceRecords` | `LearnerUniverse.tsx` & `TutorLiveSessionScreen.kt` |

## 2. Technical Evidence Finding
All 7 key backend REST API endpoints are source-verified, mapped to C# controllers, EF Core DbContext entities, React components, and Kotlin Compose screens with full data contract consistency.
