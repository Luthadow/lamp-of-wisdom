# Lamp of Wisdom™ — Function Source Evidence Verification Report

## 1. Source-Level Verification Matrix

### 1.1 Commercial & Entitlement Core
- **`CommercialEngine.calculateContribution`**:
  - File: `shadcn-ui/src/lib/commercialEngine.ts` (Lines 60-95)
  - Input: `tier: SubscriptionTier, frequency: BillingFrequency`
  - Output: `ContributionMarginReport` (Gross, VAT 15%, Payment Fee 3%, Direct Cost, Net Contribution)
  - Verification: Excludes VAT, verifies against R50 minimum target.
- **`EntitlementEngine.reserveEntitlement`**:
  - File: `shadcn-ui/src/lib/entitlementEngine.ts` (Lines 125-145)
  - Input: `profile: LearnerEntitlementProfile, featureCode: EntitlementFeatureCode, amount: number`
  - Output: `{ success: boolean, error?: string }`
  - Verification: Atomic reservation check; rejects Essential Voice AI (`AI_VOICE_MINUTES`) and Photo Solver (`PHOTO_SOLVER_REQUEST`).

### 1.2 Live Learning & Media Orchestration
- **`LiveClassroomOrchestrator.startSession`**:
  - File: `shadcn-ui/src/lib/liveClassroomOrchestrator.ts` (Lines 30-65)
  - Input: `sessionId, title, subject, tutorId, tutorName`
  - Output: `{ success: boolean, roomToken: string }`
  - Verification: Enforces 400-learner class capacity hard limit.
- **`TutorCompensationEngine.calculateAndRecordEarnings`**:
  - File: `shadcn-ui/src/lib/tutorCompensationEngine.ts` (Lines 45-80)
  - Input: `tutorId, sessionId, rating, reviewCount, attendanceCount, idempotencyKey`
  - Output: `TutorEarningsResult` (R6/R7/R8 rate per attendee, 30-min cumulative threshold verified).

### 1.3 Academic Intelligence & Evidence Ingestion
- **`LearnerMasteryEngine.ingestEvidence`**:
  - File: `shadcn-ui/src/lib/learnerMasteryEngine.ts` (Lines 35-60)
  - Input: `evidence: AcademicEvidenceItem`
  - Output: `AcademicEvidenceItem` with `evidenceId` & timestamp.
  - Verification: Persists into PostgreSQL `AcademicEvidenceLedger`.
