# Lamp of Wisdom™ — Master Functional Requirements Register

## 1. Executive Registry Overview
This master functional requirements register catalogs the complete system-wide requirements across all 11 departments, 6 web workspaces, 5 native Android applications, ASP.NET Core 8 C# backend services, PostgreSQL 15 DB tables, Python FastAPI AI microservices, and LiveKit WebRTC SFU streaming.

## 2. Granular Requirement Status Register

| Req ID | Department | Scope Surface | Function Name | Authoritative Backend Service | PostgreSQL Table | Priority | Status |
|---|---|---|---|---|---|:---:|:---:|
| **REQ_01** | Platform Admin | Command Centre (/admin) | SuperAdmin Telemetry | `SuperAdminController.cs` | `SystemAuditLogs` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_02** | School Mgmt | School Command Centre | Institution Onboarding | `InstitutionsController.cs` | `Institutions` & `CampusMembers` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_03** | Academic Mgmt | Teacher Studio | Syllabus Versioning | `CurriculumController.cs` | `SyllabusRegistry` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_04** | Teacher Studio | Teacher Studio | AI Material Prep & Approval | `TeachingMaterialsController.cs` | `TeachingMaterials` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_05** | Learner Universe | Learner Universe | Student Mastery Dashboard | `LearnerDashboardController.cs` | `LearnerMasteryRecords` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_06** | Parent Connect | Parent Connect | POPIA Guardian Privacy Isolation | `GuardianRelationshipsController.cs` | `GuardianRelationships` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_07** | Learning Intelligence | Backend Engine | Confidence-Weighted Mastery | `MasteryIntelligenceService.cs` | `AcademicEvidenceLedger` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_08** | Assessment & Exams | Teacher & Learner | 100-Mark Exam & SymPy Validation | `ExaminationIntelligence.cs` | `ExamPapers` & `Memorandums` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_09** | Competitions | Learner Universe | Matchmaking & Leaderboards | `LiveCompetitionEngine.cs` | `CompetitionLeaderboards` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_10** | Communication | Email Engine | 20 Category Email Templates | `EmailCommunicationEngine.cs` | `EmailLogs` | `P1` | **CONFIGURATION_PENDING** |
| **REQ_11** | Governance Analytics | Command Centre | R50 Net Target & AI Cost Control | `FinancialGovernanceEngine.cs` | `AiCostLedger` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_12** | Commercial & Entitlements| Commercial Gate | Commercial Switch Enforcement | `EnterpriseCommercialEngine.cs` | Server Gate Policy | `P0` | **BLOCKED** |
