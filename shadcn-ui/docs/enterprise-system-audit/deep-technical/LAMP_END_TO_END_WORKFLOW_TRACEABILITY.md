# Lamp of Wisdom™ — End-to-End Workflow Traceability Matrix

## 1. 22 End-to-End Workflow Execution Matrix

| Workflow ID & Name | Entry Surface | Backend Service & Endpoint | Database Persistence Entity | Output / Event Emitted | Verification Status |
|---|---|---|---|---|:---:|
| **WF_01: Learner Registration** | Learner App / Web | `/api/v1/auth/register` | `AspNetUsers` (UUID & Account#) | `UserRegistered` event | VERIFIED IN SOURCE |
| **WF_02: User Authentication** | Web / Android | `/api/v1/auth/login` | `AspNetUsers` (JWT Token) | `UserAuthenticated` event | VERIFIED IN SOURCE |
| **WF_03: Institution Onboarding**| School Command Centre | `/api/v1/institutions/onboard`| `Institutions`, `CampusMembers` | `InstitutionOnboarded` event | VERIFIED IN SOURCE |
| **WF_04: Guardian Connection** | Parent Connect / App | `/api/v1/guardians/connect` | `GuardianRelationships` | `GuardianRelationshipApproved` | VERIFIED IN SOURCE |
| **WF_05: Tutor Verification** | Tutor App / Web | `/api/v1/tutors/verify` | `TutorProfiles` | `TutorVerified` event | VERIFIED IN SOURCE |
| **WF_06: Curriculum Selection** | Teacher Studio | `/api/v1/curriculum/validate` | `SyllabusRegistry` | `CurriculumValidated` event | VERIFIED IN SOURCE |
| **WF_07: AI Material Prep** | Teacher Studio | `TeachingMaterialService.cs` | `TeachingMaterials` | `MaterialGenerated` event | VERIFIED IN SOURCE |
| **WF_08: Material Publication** | Teacher Studio | `TeachingMaterialService.cs` | `TeachingMaterials` (APPROVED) | `MaterialPublished` event | VERIFIED IN SOURCE |
| **WF_09: AI Tutor Session** | Learner Universe | `/api/v1/ai-tutor/chat` | `AiUsageLogs` (Token Cost ZAR)| `AIJobCompleted` event | VERIFIED IN SOURCE |
| **WF_10: Voice Tutor Session** | Learner App | `/api/v1/voice-tutor/session`| `AiUsageLogs` (Voice Mins) | `AIVoiceSessionEnded` | VERIFIED IN SOURCE |
| **WF_11: Photo Solver Scan** | Learner App | `/api/v1/photo-solver/scan` | `AiUsageLogs` (OCR Scans) | `PhotoSolverCompleted` | VERIFIED IN SOURCE |
| **WF_12: Exam Paper Prep** | Teacher Studio | `ExaminationIntelligence.cs` | `ExamPapers`, `Memorandums` | `ExamPaperCreated` event | VERIFIED IN SOURCE |
| **WF_13: Exam Submission** | Learner Universe | `/api/v1/exams/submit` | `LearnerExamSubmissions` | `ExamSubmitted` event | VERIFIED IN SOURCE |
| **WF_14: Mastery Update** | Learner Mastery Engine | `LearnerMasteryEngine.cs` | `AcademicEvidenceLedger` | `MasteryRecalculated` event | VERIFIED IN SOURCE |
| **WF_15: Live Classroom** | Tutor App / SFU | `LiveClassroomOrchestrator.cs`| `ClassroomSessions` (400 Cap) | `ClassroomStarted` event | VERIFIED IN SOURCE |
| **WF_16: Tutor Compensation** | Tutor Compensation Engine| `TutorCompensationEngine.cs` | `TutorCompensationLedger` | `TutorCompensationAccrued` | VERIFIED IN SOURCE |
| **WF_17: Competitions** | Learner Universe | `LiveCompetitionEngine.cs` | `CompetitionLeaderboards` | `MatchScored` event | VERIFIED IN SOURCE |
| **WF_18: Subscription Resolution**| Commercial Engine | `SubscriptionEntitlementService`| `UserSubscriptions` | `EntitlementResolved` event | VERIFIED IN SOURCE |
| **WF_19: AI Cost Governance** | AI Cost Engine | `AiCostEngine.cs` | `AiCostLedger` (70/85/100%) | `AiBudgetAlertEmitted` | VERIFIED IN SOURCE |
| **WF_20: Legal Consent** | Web / Android | `EnterpriseLegalEngine.cs` | `UserLegalConsents` | `LegalConsentRecorded` | VERIFIED IN SOURCE |
| **WF_21: Email Dispatch** | Email Engine | `EmailCommunicationEngine.cs` | `EmailLogs` (Suppressed Gate) | `EmailEventEmitted` | VERIFIED IN SOURCE |
| **WF_22: Super Admin Audit** | Executive Command Centre | `SuperAdminEngine.cs` | `SystemAuditLogs` | `ExecutiveActionAudited` | VERIFIED IN SOURCE |
