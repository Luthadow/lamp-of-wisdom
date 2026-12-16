# Lamp of Wisdom™ — Full Repository Requirements Register

## 1. Executive Full Coverage Overview
This master repository requirements register catalogs all discovered functional requirements across the 11 departments, 6 web workspaces, 5 native Android applications, ASP.NET Core 8 backend services, PostgreSQL 15 database tables, Python FastAPI AI microservices, and LiveKit WebRTC SFU streaming.

## 2. Granular Requirements Register Table

| Req ID | Department | Scope Surface | User Role | Function Description | Authoritative Service | PostgreSQL Table | Priority | Status |
|---|---|---|---|---|---|---|:---:|:---:|
| **REQ_ADM_01** | Platform Admin | Command Centre | SuperAdmin | Executive Telemetry | `SuperAdminController.cs` | `SystemAuditLogs` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_ADM_02** | Platform Admin | Command Centre | SuperAdmin | Immutable Action Logging | `SuperAdminController.cs` | `SystemAuditLogs` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_SCH_01** | School Mgmt | School Command | Principal | Institution & Campus Mgmt | `InstitutionsController.cs` | `Institutions` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_SCH_02** | School Mgmt | School Command | Principal | Staff & Member Allocation | `InstitutionsController.cs` | `CampusMembers` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_SCH_03** | School Mgmt | Principal App (Android) | Principal | Native Campus Overview | `InstitutionsController.cs` | `Institutions` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_ACA_01** | Academic Mgmt | Teacher Studio | Teacher | Syllabus & Curriculum | `CurriculumController.cs` | `SyllabusRegistry` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_ACA_02** | Academic Mgmt | Learner Universe | Learner | Grade & Subject Selection | `CurriculumController.cs` | `SyllabusRegistry` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_TEA_01** | Teacher Studio | Teacher Studio | Teacher | AI Lesson Package Gen | `TeachingMaterialsController.cs` | `TeachingMaterials` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_TEA_02** | Teacher Studio | Teacher Studio | Teacher | Material Approval & Versioning | `TeachingMaterialsController.cs` | `TeachingMaterials` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_TEA_03** | Teacher Studio | Teacher App (Android) | Teacher | Native Material Prep & Push | `TeachingMaterialsController.cs` | `TeachingMaterials` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_LEA_01** | Learner Universe | Learner Universe | Learner | Student Mastery Dashboard | `LearnerDashboardController.cs` | `LearnerMasteryRecords` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_LEA_02** | Learner Universe | Learner Universe | Learner | AI Tutor Assistance | `AiTutorController.cs` | `AiUsageLogs` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_LEA_03** | Learner Universe | Learner App (Android) | Learner | Native Student Dashboard | `LearnerDashboardController.cs` | `LearnerMasteryRecords` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_PAR_01** | Parent Connect | Parent Connect | Parent | POPIA Guardian Privacy | `GuardianRelationshipsController.cs` | `GuardianRelationships` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_PAR_02** | Parent Connect | Parent App (Android) | Parent | Native Guardian Progress | `GuardianRelationshipsController.cs` | `GuardianRelationships` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_LIE_01** | Learning Intelligence | Backend Engine | Learner | Confidence-Weighted Mastery | `MasteryIntelligenceService.cs` | `AcademicEvidenceLedger` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_EXA_01** | Assessment & Exams | Teacher & Learner | Teacher / Learner | 100-Mark Blueprint & SymPy | `ExaminationIntelligence.cs` | `ExamPapers` & `Memos` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_CMP_01** | Competitions | Learner Universe | Learner | Matchmaking & Leaderboard | `LiveCompetitionEngine.cs` | `CompetitionLeaderboards` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_COM_01** | Communication | Email Engine | All Users | 20 Category Email Engine | `EmailCommunicationEngine.cs` | `EmailLogs` | `P1` | **CONFIGURATION_PENDING** |
| **REQ_GOV_01** | Analytics Governance | Command Centre | SuperAdmin | R50 Target & AI Cost Control | `FinancialGovernanceEngine.cs` | `AiCostLedger` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_CRM_01** | Commercial | Commercial Gate | SuperAdmin | 5 Commercial Switches | `EnterpriseCommercialEngine.cs` | Server Gate Policy | `P0` | **BLOCKED** |
