# Lamp of Wisdom™ — Complete Function-Level Inventory

## 1. Core Service Function Matrix

### 1.1 Commercial & Entitlement Engines (`shadcn-ui/src/lib/`)
- `commercialEngine.ts`:
  - `CommercialEngine.calculateContribution(tier, frequency)`: Calculates net contribution ZAR after 15% VAT, 3% payment fees, and direct costs. Checks R50 minimum target.
- `entitlementEngine.ts`:
  - `EntitlementEngine.resolveLearnerEntitlements(learnerId, tier, activeSubjects)`: Resolves per-subject and account-wide allowance balances across 8 feature codes.
  - `EntitlementEngine.reserveEntitlement(profile, featureCode, amount)`: Atomic backend usage reservation check. Rejects Essential Voice AI & Photo Solver.
- `customSubscriptionEngine.ts`:
  - `CustomSubscriptionEngine.calculateCustomPremiumCart(quantities, baseTier)`: Calculates line subtotals and final Custom Premium total (Reference cart = R1,184/mo).
  - `CustomSubscriptionEngine.resolveMergedEntitlementsWithUnitQuantities(learnerId, baseTier, subjects, quantities)`: Merges base Premium benefits with unit add-ons.

### 1.2 Live Video Teaching & Orchestration (`shadcn-ui/src/lib/`)
- `liveClassroomOrchestrator.ts`:
  - `LiveClassroomOrchestrator.startSession(sessionId, title, subject, tutorId, tutorName)`: Initializes LiveKit room and enforces 400-learner class capacity hard cap.
  - `LiveClassroomOrchestrator.admitParticipant(sessionId, participantId, name, role)`: Verifies role permissions and issues secure LiveKit JWT participant tokens.
- `tutorCompensationEngine.ts`:
  - `TutorCompensationEngine.calculateAndRecordEarnings(tutorId, sessionId, rating, reviewCount, attendanceCount, idempotencyKey)`: Accrues R6/R7/R8 tutor liability based on 30-min cumulative verified attendance on 60-min sessions.

### 1.3 Academic Intelligence & Evidence Processing (`shadcn-ui/src/lib/`)
- `learnerMasteryEngine.ts`:
  - `LearnerMasteryEngine.ingestEvidence(event)`: Ingests assessment evidence into PostgreSQL Academic Evidence Ledger.
  - `LearnerMasteryEngine.calculateMasteryStatus(learnerId, objectiveId)`: Evaluates confidence-weighted mastery status (`EMERGING`, `DEVELOPING`, `APPROACHING_MASTERY`, `DEMONSTRATED_MASTERY`).
- `teachingMaterialService.ts`:
  - `TeachingMaterialService.generateMaterialPackage(title, type, context, tutorId)`: Generates AI-assisted educational packages with ZAR cost attribution.
  - `TeachingMaterialService.approveMaterial(materialId, tutorId)`: Tutor approval state transition (`DRAFT` -> `APPROVED`).
  - `TeachingMaterialService.publishMaterialToClasses(materialId, targetClassIds)`: Publishes approved material to target class cohorts.
