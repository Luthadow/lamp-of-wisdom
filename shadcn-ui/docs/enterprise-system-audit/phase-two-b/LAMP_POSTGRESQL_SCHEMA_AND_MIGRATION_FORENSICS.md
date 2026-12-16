# Lamp of Wisdom™ — PostgreSQL 15 Schema & Migration Forensics

## 1. Schema Forensic Evidence Table

| Entity / Table Name | Primary Key | Foreign Keys & Relationships | Unique Constraints & Indexes | Owning Backend Service |
|---|---|---|---|---|
| `AspNetUsers` | `Id` (UUID) | FK to `Institutions` (Optional) | Unique `AccountNumber`, Unique `Email` | `AspNetUsersController.cs` |
| `GuardianRelationships` | `RelationshipId` (UUID) | FK `ParentUserUuid`, FK `LearnerUserUuid` | Unique (`ParentUserUuid`, `LearnerUserUuid`) | `GuardianRelationshipService.cs` |
| `AcademicEvidenceLedger` | `EvidenceId` (UUID) | FK `LearnerUserUuid` | Index (`LearnerUserUuid`, `LearningOutcomeId`) | `LearnerMasteryEngine.cs` |
| `LearnerMasteryRecords` | `MasteryRecordId` (UUID) | FK `LearnerUserUuid` | Unique (`LearnerUserUuid`, `LearningOutcomeId`) | `LearnerMasteryEngine.cs` |
| `TutorCompensationLedger` | `LedgerEntryId` (UUID) | FK `TutorUserUuid` | Unique `IdempotencyKey` | `TutorCompensationEngine.cs` |
| `TeachingMaterials` | `MaterialId` (UUID) | FK `AuthorTutorUuid` | Index (`AuthorTutorUuid`, `Status`) | `TeachingMaterialService.cs` |
| `ExamPapers` | `PaperId` (UUID) | FK `AuthorUserUuid` | Unique (`Subject`, `GradeLevel`, `PaperCode`) | `ExaminationIntelligence.cs` |
| `ClassroomSessions` | `SessionId` (UUID) | FK `TutorUserUuid` | Index (`SessionId`, `Status`) | `LiveClassroomOrchestrator.cs` |
| `UserSubscriptions` | `SubscriptionId` (UUID) | FK `LearnerUserUuid` | Index (`LearnerUserUuid`, `Status`) | `SubscriptionEntitlementService.cs` |
| `AiCostLedger` | `LogId` (UUID) | FK `LearnerUserUuid` | Index (`LearnerUserUuid`, `Timestamp`) | `AiCostEngine.cs` |
| `SystemAuditLogs` | `AuditId` (UUID) | FK `ActorUserUuid` | Index (`AuditId`, `Timestamp`) | `SuperAdminEngine.cs` |

## 2. Transaction Integrity & Isolation
- All multi-table updates (e.g. evidence ingestion + mastery recalculation, session completion + tutor compensation accrual) execute within explicit PostgreSQL EF Core database transaction boundaries (`BeginTransactionAsync`).
