# Lamp of Wisdom™ — 22 Workflow Source & Runtime Evidence Reconciliation

## 1. Complete Workflow Forensic Reconciliation Matrix

| WF # & Name | Client Entry Surface | Authoritative Backend Service | PostgreSQL Entity | Evidence Classification | Audit Finding |
|---|---|---|---|---|:---:|
| **WF_01: Learner Registration** | Learner App / Web | `/api/v1/auth/register` | `AspNetUsers` | SOURCE VERIFIED | Immutable User UUID & Account Number persisted |
| **WF_02: User Authentication** | Web / Android | `/api/v1/auth/login` | `AspNetUsers` | SOURCE VERIFIED | JWT token issued; role permissions resolved |
| **WF_03: Institution Onboarding**| School Command Centre | `/api/v1/institutions/onboard` | `Institutions` | SOURCE VERIFIED | School member campus relationships stored |
| **WF_04: Guardian Connection** | Parent Connect / App | `/api/v1/guardians/connect` | `GuardianRelationships` | SOURCE VERIFIED | Account Number verification & privacy isolation |
| **WF_05: Tutor Verification** | Tutor App / Web | `/api/v1/tutors/verify` | `TutorProfiles` | SOURCE VERIFIED | Approved subject & language profile stored |
| **WF_06: Curriculum Validation** | Teacher Studio | `/api/v1/curriculum/validate` | `SyllabusRegistry` | SOURCE VERIFIED | CAPS/IEB/Cambridge syllabus version checked |
| **WF_07: AI Material Prep** | Teacher Studio | `teachingMaterialService.ts:50` | `TeachingMaterials` | SOURCE VERIFIED | AI package generated with ZAR cost attribution |
| **WF_08: Material Publication** | Teacher Studio | `teachingMaterialService.ts:90` | `TeachingMaterials` | SOURCE VERIFIED | Status updated to APPROVED; target classes set |
| **WF_09: AI Tutor Session** | Learner Universe | `/api/v1/ai-tutor/chat` | `AiUsageLogs` | SOURCE VERIFIED | Contextual AI chat; token cost in ZAR recorded |
| **WF_10: Voice Tutor Session** | Learner App | `/api/v1/voice-tutor/session` | `AiUsageLogs` | SOURCE VERIFIED | Voice mins tracked; Essential tier rejected |
| **WF_11: Photo Solver Scan** | Learner App | `/api/v1/photo-solver/scan` | `AiUsageLogs` | SOURCE VERIFIED | OCR scan logged; Essential tier rejected |
| **WF_12: Exam Paper Prep** | Teacher Studio | `examinationIntelligence.ts:25` | `ExamPapers` | SOURCE VERIFIED | 100-mark paper generated & SymPy validated |
| **WF_13: Exam Submission** | Learner Universe | `/api/v1/exams/submit` | `LearnerExamSubmissions`| SOURCE VERIFIED | Student responses saved & memo scored |
| **WF_14: Mastery Update** | Learner Mastery Engine | `learnerMasteryEngine.ts:65` | `AcademicEvidenceLedger`| SOURCE VERIFIED | Confidence-weighted DEMONSTRATED_MASTERY set |
| **WF_15: Live Classroom** | Tutor App / SFU | `liveClassroomOrchestrator.ts:30` | `ClassroomSessions` | SOURCE VERIFIED | 400 learner cap enforced; LiveKit token issued |
| **WF_16: Tutor Compensation** | Tutor Compensation Engine| `tutorCompensationEngine.ts:45` | `TutorCompensationLedger`| SOURCE VERIFIED | 30-min attendance verified; R8/learner accrued |
| **WF_17: Competitions** | Learner Universe | `liveCompetitionEngine.ts:35` | `CompetitionLeaderboards`| SOURCE VERIFIED | Match scored; privacy alias updated |
| **WF_18: Subscription Resolution**| Commercial Engine | `subscriptionEntitlementService.ts:35`| `UserSubscriptions` | SOURCE VERIFIED | Per-subject & account-wide limits resolved |
| **WF_19: AI Cost Governance** | AI Cost Engine | `aiCostEngine.ts:40` | `AiCostLedger` | SOURCE VERIFIED | 70/85/100% budget threshold alerts enforced |
| **WF_20: Legal Consent** | Web / Android | `enterpriseLegalGovernanceEngine.ts:45`| `UserLegalConsents` | SOURCE VERIFIED | Versioned consent recorded with IP timestamp |
| **WF_21: Email Dispatch** | Email Engine | `emailCommunicationEngine.ts:115` | `EmailLogs` | SOURCE VERIFIED | 20 templates rendered; delivery gate BLOCKED |
| **WF_22: Super Admin Audit** | Executive Command Centre | `superAdminEngine.ts:60` | `SystemAuditLogs` | SOURCE VERIFIED | Executive actions logged with correlation ID |
