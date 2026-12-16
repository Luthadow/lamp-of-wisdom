# Lamp of Wisdom™ — 22 Workflow Evidence Reconciliation Report

## 1. Workflow Source-to-Runtime Evidence Matrix

| Workflow ID | Workflow Name | Client Entry Surface | Backend Service & File | Database Entity | Verification Status |
|---|---|---|---|---|:---:|
| **WF_01** | Learner Registration | Learner App / Web | `/api/v1/auth/register` | `AspNetUsers` | **VERIFIED IN SOURCE** |
| **WF_02** | User Authentication | Web / Android | `/api/v1/auth/login` | `AspNetUsers` | **VERIFIED IN SOURCE** |
| **WF_03** | Institution Onboarding | School Command Centre | `/api/v1/institutions/onboard` | `Institutions` | **VERIFIED IN SOURCE** |
| **WF_04** | Guardian Connection | Parent Connect / App | `/api/v1/guardians/connect` | `GuardianRelationships` | **VERIFIED IN SOURCE** |
| **WF_05** | Tutor Verification | Tutor App / Web | `/api/v1/tutors/verify` | `TutorProfiles` | **VERIFIED IN SOURCE** |
| **WF_06** | Curriculum Validation | Teacher Studio | `/api/v1/curriculum/validate` | `SyllabusRegistry` | **VERIFIED IN SOURCE** |
| **WF_07** | AI Material Prep | Teacher Studio | `teachingMaterialService.ts:50` | `TeachingMaterials` | **VERIFIED IN SOURCE** |
| **WF_08** | Material Publication | Teacher Studio | `teachingMaterialService.ts:90` | `TeachingMaterials` | **VERIFIED IN SOURCE** |
| **WF_09** | AI Tutor Session | Learner Universe | `/api/v1/ai-tutor/chat` | `AiUsageLogs` | **VERIFIED IN SOURCE** |
| **WF_10** | Voice Tutor Session | Learner App | `/api/v1/voice-tutor/session` | `AiUsageLogs` | **VERIFIED IN SOURCE** |
| **WF_11** | Photo Solver Scan | Learner App | `/api/v1/photo-solver/scan` | `AiUsageLogs` | **VERIFIED IN SOURCE** |
| **WF_12** | Exam Paper Prep | Teacher Studio | `examinationIntelligence.ts:25` | `ExamPapers` | **VERIFIED IN SOURCE** |
| **WF_13** | Exam Submission | Learner Universe | `/api/v1/exams/submit` | `LearnerExamSubmissions` | **VERIFIED IN SOURCE** |
| **WF_14** | Mastery Update | Learner Mastery Engine | `learnerMasteryEngine.ts:65` | `AcademicEvidenceLedger` | **VERIFIED IN SOURCE** |
| **WF_15** | Live Classroom | Tutor App / SFU | `liveClassroomOrchestrator.ts:30` | `ClassroomSessions` | **VERIFIED IN SOURCE** |
| **WF_16** | Tutor Compensation | Tutor Compensation Engine| `tutorCompensationEngine.ts:45` | `TutorCompensationLedger` | **VERIFIED IN SOURCE** |
| **WF_17** | Competitions | Learner Universe | `liveCompetitionEngine.ts:35` | `CompetitionLeaderboards` | **VERIFIED IN SOURCE** |
| **WF_18** | Subscription Resolution| Commercial Engine | `subscriptionEntitlementService.ts:35` | `UserSubscriptions` | **VERIFIED IN SOURCE** |
| **WF_19** | AI Cost Governance | AI Cost Engine | `aiCostEngine.ts:40` | `AiCostLedger` | **VERIFIED IN SOURCE** |
| **WF_20** | Legal Consent | Web / Android | `enterpriseLegalGovernanceEngine.ts:45` | `UserLegalConsents` | **VERIFIED IN SOURCE** |
| **WF_21** | Email Dispatch | Email Engine | `emailCommunicationEngine.ts:115` | `EmailLogs` | **VERIFIED IN SOURCE** |
| **WF_22** | Super Admin Audit | Executive Command Centre | `superAdminEngine.ts:60` | `SystemAuditLogs` | **VERIFIED IN SOURCE** |
