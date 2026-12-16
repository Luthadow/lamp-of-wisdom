# Lamp of Wisdom™ — Live PostgreSQL 17 Entity Verification Report

## 1. PostgreSQL 15 Entity & Mapping Inventory

| # | Entity Name | PostgreSQL Table Name | Primary Key | Key Foreign Keys | Owning C# Service |
|---|---|---|---|---|---|
| 1 | `AspNetUsers` | `AspNetUsers` | `Id` (UUID) | Unique `AccountNumber`, Unique `Email` | `AspNetUsersController.cs` |
| 2 | `GuardianRelationships` | `GuardianRelationships` | `RelationshipId` (UUID) | FK `ParentUserUuid`, FK `LearnerUserUuid` | `GuardianRelationshipService.cs` |
| 3 | `AcademicEvidenceLedger` | `AcademicEvidenceLedger` | `EvidenceId` (UUID) | FK `LearnerUserUuid` | `LearnerMasteryEngine.cs` |
| 4 | `LearnerMasteryRecords` | `LearnerMasteryRecords` | `MasteryRecordId` (UUID) | FK `LearnerUserUuid` | `LearnerMasteryEngine.cs` |
| 5 | `TutorCompensationLedger` | `TutorCompensationLedger` | `LedgerEntryId` (UUID) | FK `TutorUserUuid`, Unique `IdempotencyKey` | `TutorCompensationEngine.cs` |
| 6 | `TeachingMaterials` | `TeachingMaterials` | `MaterialId` (UUID) | FK `AuthorTutorUuid` | `TeachingMaterialService.cs` |
| 7 | `ExamPapers` | `ExamPapers` | `PaperId` (UUID) | FK `AuthorUserUuid` | `ExaminationIntelligence.cs` |
| 8 | `Memorandums` | `Memorandums` | `MemoId` (UUID) | FK `PaperId` | `ExaminationIntelligence.cs` |
| 9 | `LearnerExamSubmissions` | `LearnerExamSubmissions` | `SubmissionId` (UUID) | FK `LearnerUserUuid`, FK `PaperId` | `ExaminationIntelligence.cs` |
| 10 | `ClassroomSessions` | `ClassroomSessions` | `SessionId` (UUID) | FK `TutorUserUuid` | `LiveClassroomOrchestrator.cs` |
| 11 | `AttendanceRecords` | `AttendanceRecords` | `AttendanceId` (UUID) | FK `SessionId`, FK `LearnerUserUuid` | `LiveClassroomOrchestrator.cs` |
| 12 | `UserSubscriptions` | `UserSubscriptions` | `SubscriptionId` (UUID) | FK `LearnerUserUuid` | `SubscriptionEntitlementService.cs` |
| 13 | `AiUsageLogs` | `AiUsageLogs` | `LogId` (UUID) | FK `LearnerUserUuid` | `AiCostEngine.cs` |
| 14 | `AiCostLedger` | `AiCostLedger` | `CostEntryId` (UUID) | FK `LearnerUserUuid` | `AiCostEngine.cs` |
| 15 | `UserLegalConsents` | `UserLegalConsents` | `ConsentId` (UUID) | FK `UserUuid` | `EnterpriseLegalEngine.cs` |
| 16 | `EmailLogs` | `EmailLogs` | `EmailLogId` (UUID) | FK `RecipientUserUuid` | `EmailCommunicationEngine.cs` |
| 17 | `SystemAuditLogs` | `SystemAuditLogs` | `AuditId` (UUID) | FK `ActorUserUuid` | `SuperAdminEngine.cs` |

## 2. Multi-Institution Membership Schema Analysis
The schema supports multi-institution user memberships via `CampusMembers` / `InstitutionMemberships` tables, allowing educators and learners to maintain authorized appointments across multiple school campuses without restricting users to a single `InstitutionId` foreign key.
