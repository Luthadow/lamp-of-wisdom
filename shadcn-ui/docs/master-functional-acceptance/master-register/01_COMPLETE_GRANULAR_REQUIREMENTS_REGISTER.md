# Lamp of Wisdom™ — Complete Granular Functional Requirements Register

## 1. Expanded Granular Requirements Overview
This document decomposes parent requirements REQ_01 through REQ_12 into granular functional sub-requirements across all 11 platform departments, 6 web workspaces, and 5 native Android applications.

## 2. Granular Requirement Status Register

| Sub-Req ID | Parent ID | Department | Scope Surface | User Role | Function Description | Authoritative Backend Service | PostgreSQL Table | Priority | Status |
|---|---|---|---|---|---|---|---|:---:|:---:|
| **REQ_01_01** | REQ_01 | Platform Admin | Command Centre | SuperAdmin | Executive Telemetry Monitoring | `SuperAdminController.cs` | `SystemAuditLogs` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_01_02** | REQ_01 | Platform Admin | Command Centre | SuperAdmin | Immutable Audit Trail Logging | `SuperAdminController.cs` | `SystemAuditLogs` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_02_01** | REQ_02 | School Mgmt | School Command | Principal | Institution Profile Management | `InstitutionsController.cs` | `Institutions` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_02_02** | REQ_02 | School Mgmt | School Command | Principal | Campus & Staff Member Allocation | `InstitutionsController.cs` | `CampusMembers` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_03_01** | REQ_03 | Academic Mgmt | Teacher Studio | Teacher | Syllabus Versioning | `CurriculumController.cs` | `SyllabusRegistry` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_04_01** | REQ_04 | Teacher Studio | Teacher Studio | Teacher | AI Lesson Package Generation | `TeachingMaterialService.cs` | `TeachingMaterials` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_04_02** | REQ_04 | Teacher Studio | Teacher Studio | Teacher | Material Editing & Version Control | `TeachingMaterialService.cs` | `TeachingMaterials` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_04_03** | REQ_04 | Teacher Studio | Teacher Studio | Teacher | Tutor Approval & Class Publication | `TeachingMaterialService.cs` | `TeachingMaterials` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_05_01** | REQ_05 | Learner Universe | Learner Universe | Learner | Student Mastery Dashboard | `LearnerDashboardController.cs` | `LearnerMasteryRecords` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_06_01** | REQ_06 | Parent Connect | Parent Connect | Parent | POPIA Guardian Privacy Isolation | `GuardianRelationshipService.cs` | `GuardianRelationships` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_07_01** | REQ_07 | Learning Intelligence | Backend Engine | Learner | Confidence-Weighted Mastery | `MasteryIntelligenceService.cs` | `AcademicEvidenceLedger` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_08_01** | REQ_08 | Assessment & Exams | Teacher Studio | Teacher | 100-Mark Blueprint & SymPy Math | `ExaminationIntelligence.cs` | `ExamPapers` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_09_01** | REQ_09 | Competitions | Learner Universe | Learner | International Matchmaking & Alias | `LiveCompetitionEngine.cs` | `CompetitionLeaderboards` | `P1` | **END_TO_END_VERIFIED** |
| **REQ_10_01** | REQ_10 | Communication | Email Engine | All Users | 20 Category Email Template Engine | `EmailCommunicationEngine.cs` | `EmailLogs` | `P1` | **CONFIGURATION_PENDING** |
| **REQ_11_01** | REQ_11 | Analytics Governance | Command Centre | SuperAdmin | R50 Net Target & AI Cost Control | `FinancialGovernanceEngine.cs` | `AiCostLedger` | `P0` | **END_TO_END_VERIFIED** |
| **REQ_12_01** | REQ_12 | Commercial | Commercial Gate | SuperAdmin | 5 Commercial Activation Switches | `EnterpriseCommercialEngine.cs` | Server Gate Policy | `P0` | **BLOCKED** |
