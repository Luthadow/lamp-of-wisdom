# Lamp of Wisdom™ — Complete Database Data Dictionary (PostgreSQL 15)

## 1. Authoritative Schema & Entity Dictionary

### 1.1 Identity & Account Domain
- `AspNetUsers`:
  - `Id` (UUID, PK): Primary user unique identifier.
  - `AccountNumber` (VARCHAR(12), Unique): Permanent immutable Lamp of Wisdom Account Number.
  - `Email` (VARCHAR(256), Unique): Verified user email address.
  - `UserRole` (VARCHAR(64)): Role designation (Learner, Parent, Teacher, Tutor, Principal, SuperAdmin).
- `GuardianRelationships`:
  - `RelationshipId` (UUID, PK): Primary relationship identifier.
  - `ParentUserUuid` (UUID, FK -> AspNetUsers): Parent user ID.
  - `LearnerUserUuid` (UUID, FK -> AspNetUsers): Learner user ID.
  - `VerificationStatus` (VARCHAR(32)): Approval state (`PENDING`, `VERIFIED`, `REVOKED`).

### 1.2 Academic Evidence & Mastery Domain
- `AcademicEvidenceLedger`:
  - `EvidenceId` (UUID, PK): Primary evidence event ID.
  - `LearnerUserUuid` (UUID, FK -> AspNetUsers): Learner ID.
  - `Subject` (VARCHAR(128)), `Topic` (VARCHAR(128)), `LearningOutcomeId` (VARCHAR(64)).
  - `EvidenceType` (VARCHAR(64)): Assessment category (`VERIFIED_QUIZ_RESULT`, `EXAM_RESULT`).
  - `ScoreAchieved` (NUMERIC(5,2)), `MaxScore` (NUMERIC(5,2)).
  - `Timestamp` (TIMESTAMPTZ): Immutable UTC occurrence timestamp.
- `LearnerMasteryRecords`:
  - `MasteryRecordId` (UUID, PK): Primary mastery record ID.
  - `LearnerUserUuid` (UUID, FK -> AspNetUsers), `LearningOutcomeId` (VARCHAR(64)).
  - `MasteryStatus` (VARCHAR(32)): `EMERGING`, `DEVELOPING`, `APPROACHING_MASTERY`, `DEMONSTRATED_MASTERY`.
  - `ConfidenceScore` (NUMERIC(3,2)): Statistical evidence confidence (0.00 - 1.00).

### 1.3 Financial & Tutor Compensation Domain
- `TutorCompensationLedger`:
  - `LedgerEntryId` (UUID, PK): Primary ledger transaction ID.
  - `TutorUserUuid` (UUID, FK -> AspNetUsers): Tutor ID.
  - `SessionId` (UUID), `IdempotencyKey` (VARCHAR(128), Unique).
  - `VerifiedAttendeeCount` (INT), `RatePerAttendeeZAR` (NUMERIC(10,2)).
  - `GrossEarningsZAR` (NUMERIC(10,2)): Calculated liability (Attendance Count x Rate).
  - `Classification` (VARCHAR(32)): Rating classification (`Standard`, `Advanced`, `Elite`).
