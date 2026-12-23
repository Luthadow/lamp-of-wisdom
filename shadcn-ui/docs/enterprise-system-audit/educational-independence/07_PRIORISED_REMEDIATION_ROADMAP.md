# Prioritised Educational-Independence Remediation Roadmap

This roadmap is based on current source evidence. It is not a claim that the listed changes have been implemented or verified.

## P0 — Establish trustworthy results and remove false completion

**Root cause:** Educational screens and service code can report success using local scripts, static values, or simulated provider responses.

**Affected source:** `../../../src/hooks/useAI.ts`, `../../../src/lib/intelligentAI.ts`, `../../../src/lib/photoSolverEngine.ts`, `../../../src/components/features/PhotoSolverView.tsx`, `../../../../backend/Services/OpenAiService.cs`, `../../../src/components/features/QuestionPaperGenerator.tsx`.

**Required work:**

- Return explicit unavailable/provider-not-configured errors rather than successful synthetic AI results.
- Remove sample learner IDs/subscription registration and fixed Photo Solver answers from production flows.
- Keep real provider requests server-side, authenticated, cost-governed, and privacy-minimized.
- Make all buttons update authoritative UI state only after the backend operation succeeds.

**Data/API/event/security implications:** No synthetic learning evidence or usage records; propagate provider and correlation status; protect prompts and images; preserve user-visible errors.

**Acceptance:** Provider-unconfigured request fails visibly; no mocked result can increment mastery or complete an assessment; error handling tests cover timeout, invalid response, and provider denial.

## P0 — Deliver the Question Paper → Attempt → Memorandum workflow

**Root cause:** Paper routes return 503; there are no persisted paper, version, learner assignment, attempt, mark, eligibility, or protected document records. The frontend uses local storage and browser printing.

**Affected source:** `../../../src/components/features/QuestionPaperGenerator.tsx`, `../../../../backend/Controllers/PaperModerationController.cs`, `../../../../backend/Controllers/AcademicController.cs`, `../../../../backend/Data/LampDbContext.cs`, `../../../src/lib/examinationIntelligence.ts`.

**Required work:**

1. Add PostgreSQL records for immutable paper versions, exact questions/memoranda, availability assignments, release policy, attempts, answer revisions, marks, teacher review, eligibility decisions, exceptions, and protected documents.
2. Add authenticated routes for generation, moderation, publish, paper issue/download, attempt start/save/submit, marking/review, eligibility, and memo download.
3. Use server identity and tenant ownership; never trust a submitted moderator/learner ID.
4. Generate the PDF question paper and digital attempt from the same immutable version.
5. Auto-mark objective items; implement explicit tolerances/units and method marks; keep subjective/uncertain items pending teacher review.
6. Require the configured mark threshold (recommended default 60%) **and** configured release condition. Start waiting time when the paper first becomes available.
7. Protect every memo request server-side; use private storage and learner-specific watermarking. Do not expose public object URLs.
8. Keep memorandum eligibility separate from academic mastery.

**Events:** Commit paper/attempt/mark/eligibility and outbox event atomically; consumers idempotent.

**Acceptance:** Real PostgreSQL workflow covers a paper with objective, numeric, method-marked, and subjective items; tests prove version immutability, exact score denominator, pending review, both release conditions, access denial, watermark, retries, and teacher exception audit.

## P0 — Remove false mastery and progress claims

**Root cause:** The Study Room reports evidence-ledger updates, while browser storage increments progress from elapsed time; frontend mastery state is process-local and averages evidence without independence provenance.

**Affected source:** `../../../src/contexts/StudyContext.tsx`, `../../../src/lib/learnerMasteryEngine.ts`, `../../../src/pages/StudyRoom.tsx`, `../../../../backend/Services/AcademicIntelligenceService.cs`.

**Required work:** Persist authenticated evidence records and provenance; track performance conditions and marking method; only update mastery from verified evidence. Time/session completion may describe activity, never mastery.

**Acceptance:** Restart-safe PostgreSQL records; study-time-only session cannot change mastery; assisted and independent attempts remain distinct; insufficient evidence stays insufficient.

## P1 — Integrate a six-dimension learning-evidence evaluator

**Root cause:** Existing mastery and academic-intelligence concepts are split between client memory and static backend methods.

**Affected source:** `../../../src/lib/learnerMasteryEngine.ts`, `../../../../backend/Services/AcademicIntelligenceService.cs`, `../../../../backend/Services/IAcademicIntelligenceService.cs`, `../../../../backend/Controllers/AcademicController.cs`.

**Required work:** Evolve the existing engine behind one backend service. Evaluate independent problem-solving, research, critical thinking, conceptual understanding, knowledge application, and self-directed learning separately. Store criteria versions, evidence references, confidence, and missing evidence.

**API implications:** Authorized learner and teacher read/review endpoints; no client-supplied mastery values.

**Acceptance:** Scenario tests distinguish correct answer/wrong reasoning, assisted success/independent failure, and transfer to an unseen variant; teacher can inspect evidence for every status.

## P1 — Add integrated Research & Investigation Workspace

**Root cause:** No project/source/evidence/citation/review/oral-defence workflow exists; library routes and content are unavailable/fallback.

**Affected source:** `../../../src/pages/DigitalLibrary.tsx`, `../../../../backend/Controllers/DigitalLibraryController.cs`, `../../../../backend/Services/AcademicIntelligenceService.cs`, Teacher Studio components, and `../../../../backend/Data/LampDbContext.cs`.

**Required work:** Add assignment/project versions, source provenance, evidence notes, claim-source links, source evaluation, synthesis, citation, submission, teacher rubric, and oral-defence records. Reuse the Digital Library catalogue and Academic Intelligence; do not create duplicates.

**External dependencies:** Publisher licences, verified source metadata, storage, and any approved search integration.

**Acceptance:** Real multi-source project with verified source records, conflicting claims, citations, teacher review, and defended conclusion; fabricated AI citations remain unverified.

## P1 — Persist teacher authority and safeguarding rules

**Root cause:** Conversational modes and client UI visibility are not server-enforced assessment configuration.

**Affected source:** `../../../src/lib/teachingModes.ts`, `../../../src/components/features/QuestionPaperGenerator.tsx`, `../../../../backend/Controllers/PaperModerationController.cs`, `../../../../backend/Controllers/AcademicController.cs`.

**Required work:** Version assessment mode and rubric, enforce at all APIs, derive actor identity from claims, validate tenant/ownership, support accommodations and appeal, and audit teacher overrides.

**Acceptance:** Cross-learner/cross-school authorization tests, forged actor IDs rejected, accessible assessment path tested, and AI logs alone never trigger misconduct outcomes.

## P1 — Make Platform Nervous System events durable

**Root cause:** `PlatformNervousSystemBroker.PublishEventAsync` marks events processed at insertion and swallows exceptions after logging.

**Affected source:** `../../../../backend/Services/PlatformNervousSystemBroker.cs`, `../../../../backend/Data/LampDbContext.cs`.

**Required work:** Transactional outbox with real worker, leases, bounded retries/backoff, dead-letter/replay, consumer inbox idempotency, health/metrics, and failure recovery. A publish must not report delivery when only queued.

**Acceptance:** Worker restart, duplicate event, transient failure, and poison event tests against PostgreSQL; no lost or duplicate evidence transitions.

## P2 — Restore verifiable infrastructure and test pipelines

**Root cause:** PostgreSQL 15 was unreachable in this audit; test claims are mostly source/report assertions, and the frontend has no normal test command.

**Affected source:** `../../../../infrastructure/local/docker-compose.yml`, backend EF migrations/tests, `../../../package.json`, AI FastAPI tests.

**Required work:** Restore Docker PostgreSQL 15 access; verify and back up existing data before migrations; add PostgreSQL-backed integration fixtures and browser E2E suite; keep in-memory tests clearly classified as unit tests.

**Acceptance:** Verified backup, migration history/schema drift report, cross-restart persistence, real authorization and complete browser journeys; no production/Railway mutation.

## P2 — Build the coordinated Android applications

**Root cause:** No Android source projects exist in the repository.

**Required work:** Create a shared mobile architecture with five separately releasable Tutor, Teacher, Learner, Parent, and Principal applications, common authenticated API client/design system, role-specific navigation, persistence-aware offline policy, and shared contract tests.

**Dependencies:** Product IDs/package names, supported Android versions, signing/release process, accessibility requirements, and validated API contracts.

**Acceptance:** Each app builds and authenticates against the same backend; role authorization, navigation, persistence, offline behavior, and parity journeys are tested against real services.

## Release gate

Do not claim educational independence readiness or push a release based only on builds, UI screenshots, static local engines, or historical reports. Require the P0 acceptance tests and real PostgreSQL/browser evidence first; keep production email, real-money payments, and real payouts disabled unless separately approved and validated.

