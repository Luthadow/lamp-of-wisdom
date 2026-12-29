# Lamp of Wisdom Enterprise Remediation Report

**Status:** In progress; not production-verified  
**Scope of this update:** Persisted classroom integration, PostgreSQL verification, LiveKit room creation and revocation, and server-verified attendance  
**Production readiness:** Not established

## Summary

This is a staged remediation record, not a claim that the platform-wide remediation mission is complete. The frontend no longer generates placeholder LiveKit tokens or reports successful admission without contacting the backend. Tutor and learner dashboards now use persisted classroom APIs; the browser validates backend admission details and implements an actual `livekit-client` room connection, checking the connected identity and server-granted media permissions.

The classroom lifecycle now uses durable PostgreSQL room-provisioning records and a hosted LiveKit reconciler. Starting a scheduled classroom persists the provisioning operation before calling LiveKit and marks the session live only after confirming the room and capacity. Retries adopt an already-created room idempotently; failed operations remain durable. The reconciler retries provisioning/cleanup, repairs missing rooms, checks participant authorization, and applies session-duration and tutor-reconnection policies.

The reviewed `20261223150332_AddClassroomLiveKitReconciliation` migration was applied only to the isolated PostgreSQL test database `lamp_classroom_test_1e33dba4`. Against that schema, 21 focused PostgreSQL workflow checks and 12 PostgreSQL concurrency/integration checks passed. The backend build completed with zero warnings and errors. Mocked LiveKit tests passed 15 checks; two credential-dependent checks were skipped. Actual LiveKit server connectivity, a two-participant join, and real participant removal remain unverified because dedicated test credentials are unavailable.

## Classroom persistence, revocation and verified attendance milestone

- Applied the additive `20261223112132_AddClassroomLiveKitEvidence` and `20261223150332_AddClassroomLiveKitReconciliation` migrations only to `lamp_classroom_test_1e33dba4`. No migration was applied to `kfms` or a production database.
- Current PostgreSQL verification passed: 21 focused workflow checks plus 12 PostgreSQL concurrency/integration checks. Coverage includes admission and lifecycle rules, failure/retry, simulated provisioning interruption, a PostgreSQL commit failure after mocked room creation, missing-room repair, tutor reconnection grace, concurrency, webhook evidence, and rollback.
- Classroom workflow tests now require `LAMP_TEST_DATABASE_URL` and use PostgreSQL; the classroom suite no longer uses EF InMemory. The test fixture enforces a local host and a database name containing `_test_` or ending in `_test`.
- Later staging isolation verification reused the existing Railway PostgreSQL service and created the separate, initially empty `lamp_staging_test` database. All 23 `LampDbContext` migrations, latest migration `20261229050140_AddUnifiedCommercialCheckout`, and rollback/reapply passed there. The 17-check PostgreSQL classroom suite passed as non-superuser `lamp_staging_test_app`; the broader backend regression suite passed 154 assertions. The new private `STAGING_TEST_DATABASE_URL` Railway variable leaves `ConnectionStrings__DefaultConnection` unchanged and was set with deploys skipped. The original staging `railway` database remained unchanged, and no production database was accessed or migrated.
- Assignment and participant revocations persist before LiveKit removal is attempted. Durable outbox work retries failed removal/room closure. LiveKit Cloud removal requests token revocation; self-hosted deployments use active removal, a five-minute token ceiling, and defensive removal on a signed join event because that deployment mode does not support the same token-revocation operation.
- A signed participant-join webhook checks current persisted admission, revocation, session status, and the latest issued token expiry; unauthorized joins queue participant removal. This is defensive enforcement, not instantaneous invalidation: a token may permit a brief connection before the webhook-triggered removal.
- Attendance is calculated only from authenticated, deduplicated LiveKit join/leave events matched to persisted admissions and bounded by session/revocation times. Open or ambiguous intervals do not count. For a standard 60-minute tutor session, the configured evidence threshold is 30 verified minutes. Admission, browser activity, and an open tab do not establish attendance; no compensation records are created.
- PostgreSQL exposed and verified fixes for two backend issues: reconciler system audit records now use a nullable actor (the audit table has a user foreign key), and a start request that loses a race to cancellation returns a state conflict instead of a misleading LiveKit-unavailable response.
- LiveKit webhook authenticity, replay protection, participant-removal requests, attendance calculations, room creation, idempotent retries, and token claims have automated coverage. These checks use HTTP fakes and do not substitute for a real LiveKit server or real participant session.

## LiveKit consistency and lifecycle review

The database-backed behaviors below were exercised against the isolated PostgreSQL test database with a stateful HTTP fake. No real LiveKit server was available for runtime verification.

- **Room creation versus PostgreSQL commit:** The start path commits a pending provisioning operation while the session remains scheduled, then calls LiveKit and verifies the returned room/capacity before committing `LIVE`. A PostgreSQL `SavedChanges` failure injected after fake room creation rolled back finalization; the pending operation survived and reconciliation adopted the existing room. Provider failure/retry is also covered. This verifies recovery logic against PostgreSQL and a fake provider; it does not prove real provider behavior or every network/commit-ambiguity case.
- **Provisioning cleanup and retries:** Failed create/close operations retain retry state. End/cancel paths queue cleanup; reconciliation processes pending cleanup. Existing live rooms are backfilled by the additive migration. A room with mismatched capacity is only replaced when it is empty; occupied mismatched rooms fail closed.
- **Token scope and revocation:** Tests inspect signed claims for the authoritative room and participant identity, tutor/learner publishing permissions, subscription permission, and five-minute maximum. Admission checks current authorization and room availability. Issued-token expiry is persisted. Revoked or expired participant joins are queued for removal. LiveKit Cloud removal requests token revocation; on self-hosted LiveKit, active removal and join-event enforcement do not prevent a short connection before disconnection, and a signed token can remain valid until expiry.
- **Room/session reconciliation:** The hosted reconciler is configured for 15-second polling by default, a 300-second tutor reconnect grace, and bounded provisioning retries. PostgreSQL tests verify missing-room repair, persisted tutor absence/grace, lifecycle termination, and retry behavior using the HTTP fake. The hosted process itself, real participant presence, network interruption, restart against a real LiveKit room, and real webhook delivery remain unverified.
- **Real test environment:** The two credential-dependent LiveKit tests were skipped. No real RoomService request, token acceptance, participant connection/removal, reconnection, or webhook delivery was performed. LiveKit credentials were not placed in source, reports, or chat.

## Tutor Dashboard classroom integration milestone

### Legacy route and root cause

The former caller was `TutorDashboardView.handleStartLiveClass` in `shadcn-ui/src/components/features/TutorDashboardView.tsx`. It posted client-supplied `{ tutorId, classId }` to `POST /api/v1/tutor/classroom/start`. `TutorPortalController.StartLiveClassroom` deliberately returned HTTP 503, and that route's legacy class-ID contract does not match the persisted workflow's canonical subject and session IDs. The dashboard now opens the persisted classroom workspace instead of calling that endpoint. The old route remains an explicit 503 for external-client compatibility and explains the supported persisted-session endpoints; it is not redirected.

### Integrated persisted APIs

- Tutor: `GET /api/v1/classroom/sessions/mine`, `GET /api/v1/classroom/tutor/eligible-subjects`, `GET /api/v1/classroom/invitations/mine`, `GET /api/v1/classroom/assignments/mine`, `POST /api/v1/classroom/sessions`, `POST /api/v1/classroom/sessions/{id}/start|end|cancel`, `POST /api/v1/classroom/invitations`, and `GET /api/v1/classroom/sessions/{id}/participants`.
- Learner: `GET /api/v1/classroom/invitations/pending`, `POST /api/v1/classroom/invitations/{id}/accept|decline`, `GET /api/v1/classroom/sessions/eligible`, and `POST /api/v1/classroom/sessions/{id}/admission`.
- Both dashboards use the authenticated API client. The backend continues to derive identity and authoritative subject/enrolment/assignment context. Participant rows are explicitly labelled admission grants, not attendance evidence.

### Workflow status

| Workflow | Status | Evidence boundary |
|---|---|---|
| Legacy caller removed; compatibility route remains explicit | PASSED | Source trace; the UI no longer invokes the incompatible 503 route. |
| Tutor create/list/start/end/cancel workspace wiring | PASSED | Implemented against persisted API routes; frontend build/lint results are recorded below. |
| Authorized LiveKit room creation on session start | BLOCKED (real-server verification) | Mocked RoomService tests verify request claims, retry behavior, and fail-closed handling. A real LiveKit server has not verified room creation, returned room state, or persisted-session consistency. |
| Learner invitations, eligible sessions, admission request | PASSED | Implemented against authenticated API routes; frontend build/lint results are recorded below. |
| End-to-end persisted admission followed by actual LiveKit room join | BLOCKED | PostgreSQL admission behavior passes; no dedicated LiveKit test project or credentials are configured to verify a real room join. |
| PostgreSQL dashboard-query/concurrency verification | PASSED | The 12-check PostgreSQL integration/concurrency suite and 21-check workflow suite passed against `lamp_classroom_test_1e33dba4`; the temporary test login was removed after the run. |
| Actual LiveKit server acceptance and participant join | BLOCKED | No dedicated test credentials/server were configured; UI implementation is not proof of connectivity. |
| Server-verified attendance and post-issuance revocation | PASSED (automated verification) | Signed webhook evidence, persisted revocation, outbox retry, and PostgreSQL tests pass. Real LiveKit removal/disconnection remains unverified. |
| Frontend API integration test suite | NOT IMPLEMENTED | This frontend package has no test script/framework; lint/build validate compilation, not live API behavior. |

### Classroom integration files changed

- `backend/Controllers/ClassroomController.cs`
- `backend/Controllers/TutorPortalController.cs`
- `backend/Models/ClassroomWorkflowModels.cs`
- `backend/Services/ClassroomWorkflowService.cs`
- `backend/Services/ILiveKitService.cs`
- `backend/Services/LiveKitService.cs`
- `backend/Options/LiveKitOptions.cs`
- `backend/Tests/ClassroomWorkflowTests.cs`
- `backend/Tests/LiveKitIntegrationTests.cs`
- `backend/Tests/ClassroomPostgresIntegrationTests.cs`
- `backend/ClassroomWorkflow.http`
- `shadcn-ui/package.json`
- `shadcn-ui/pnpm-lock.yaml`
- `shadcn-ui/src/components/features/TutorDashboardView.tsx`
- `shadcn-ui/src/components/features/TutorClassroomWorkspace.tsx`
- `shadcn-ui/src/components/features/LearnerDashboardView.tsx`
- `shadcn-ui/src/components/features/LearnerClassroomPanel.tsx`
- `shadcn-ui/src/components/features/LiveKitRoomPanel.tsx`
- `shadcn-ui/src/lib/liveClassroomOrchestrator.ts`
- `shadcn-ui/src/lib/liveKitIntegrationService.ts`
- `backend/Controllers/LiveKitWebhookController.cs`
- `backend/Data/ClassroomEntities.cs`
- `backend/Data/LampDbContext.cs`
- `backend/Data/Migrations/LampDbContextModelSnapshot.cs`
- `backend/Data/Migrations/20261223112132_AddClassroomLiveKitEvidence.cs`
- `backend/Services/LiveKitWebhookService.cs`
- `backend/Services/ClassroomLiveKitEventConsumers.cs`
- `backend/Program.cs`
- `backend/Tests/LiveKitTestHttpMessageHandler.cs`
- `backend/Options/ClassroomLiveKitOptions.cs`
- `backend/Services/ClassroomLiveKitReconciler.cs`
- `backend/Data/Migrations/20261223150332_AddClassroomLiveKitReconciliation.cs`
- `backend/Data/Migrations/20261223150332_AddClassroomLiveKitReconciliation.Designer.cs`
- `LAMP_OF_WISDOM_ENTERPRISE_REMEDIATION_REPORT.md`

## Remediation completed in this update

- Replaced frontend JWT fabrication, fake API keys, and placeholder WebSocket defaults in `shadcn-ui/src/lib/liveKitIntegrationService.ts` with a call to `POST /api/v1/classroom/sessions/{sessionId}/admission`.
- The frontend no longer supplies participant identity, display name, or role. The backend derives these from the authenticated principal and authoritative classroom records.
- Replaced the in-memory session start/end and participant admission path in `shadcn-ui/src/lib/liveClassroomOrchestrator.ts` with authenticated backend session actions and admission requests. Removed its local payout calculation; classroom completion does not imply compensation eligibility.
- Replaced the Tutor Dashboard's legacy `/api/v1/tutor/classroom/start` call with a persisted classroom workspace; added learner invitation and eligible-session controls, and a LiveKit client room panel.
- Lazy-loaded the LiveKit client panel so learners and tutors who are not joining a classroom do not download the media SDK.
- Added authenticated tutor/learner dashboard read endpoints and participant admission-record listing to the persisted classroom API; updated `backend/ClassroomWorkflow.http` with examples.
- Retained the legacy route as HTTP 503 compatibility behavior and corrected its OpenAPI response metadata and message to point clients to the persisted workflow without redirecting.
- Added a durable provisioning operation before RoomService calls. The session remains `SCHEDULED` until LiveKit confirms the persisted room name and capacity; retries accept only explicit `already_exists` and verify the room. Failed operations remain retryable, and the reconciler repairs missing rooms and processes cleanup.
- Persisted participant token expiry and tutor disconnect state; added signed-join authorization enforcement and a configurable tutor reconnect grace period. A start request that races with cancellation now reports a state conflict when the persisted session is no longer scheduled.
- Added PostgreSQL failure-injection coverage for provider failure/retry, an already-created room after provisioning interruption, a finalization rollback after room creation, missing-room repair, and tutor reconnect grace. Classroom workflow tests use only the isolated PostgreSQL database.
- Restricted participant token lifetime configuration to 1–5 minutes, with five minutes as the default and enforced maximum for the revocation policy.
- Changed the browser platform self-test to report PostgreSQL/LiveKit admission as unexecuted instead of claiming a fabricated token proved success.
- Corrected related evidence-generation outputs: test counts now come from the current runner; unavailable file sizes and SHA-256 values are null rather than invented; database, compensation, and LiveKit claims are marked unverified where those engines do not test them.
- Updated the PostgreSQL establishment report to reflect current readiness endpoints and the removed placeholder-token path.

The browser now has an actual SDK-based room-join implementation, but this update does not claim that it completed a real media connection or that unrelated simulator-based features have been made durable.

## Evidence

| Area | Evidence and status |
|---|---|
| Frontend lint | Passed: ESLint on all changed classroom UI and integration files. |
| Frontend production build | Passed: `pnpm --dir .\\shadcn-ui run build`. Vite reports stale Browserslist data and a 623 KB lazy LiveKit chunk; this is a warning, not a build failure. The SDK is not part of the initial dashboard download. |
| Frontend TypeScript project check | Passed after removing the unsupported Photo Solver OCR-confidence display and using ES2020-compatible status formatting in `TutorApplicationView.tsx`, `NotificationCentre.tsx`, and `TutorOperations.tsx`. Verified with `pnpm exec tsc --noEmit -p tsconfig.app.json`. |
| Backend build | Passed after the latest change: `dotnet build backend\\LampOfWisdom.Backend.csproj --no-restore` (0 warnings, 0 errors). |
| Focused classroom workflow tests | Passed: 21 checks against the isolated PostgreSQL database. Includes failure injection after LiveKit room creation and recovery from the durable pending operation. |
| PostgreSQL classroom integration/concurrency | Passed: 12/12 checks against `lamp_classroom_test_1e33dba4`, including concurrency, capacity, revocation, attendance, lifecycle race serialization, and rollback. The current migration/schema check passed. |
| LiveKit service/token/room/webhook tests | Passed: 15; skipped: 2 because credentials were unavailable. RoomService behavior uses a mocked HTTP handler; no real room join or server-side participant removal was performed. |
| Placeholder token path | Search found no remaining `lk_jwt_sig`, `generateParticipantToken`, or `getConnectionConfig` frontend implementation. |
| Evidence metadata | The browser evidence engines no longer emit hard-coded file sizes/digests or unconditional `9/9 passed` claims for these records. The classroom check is explicitly blocked until real dependencies are configured. |
| PostgreSQL classroom schema | Passed: latest reviewed migration `20261223150332_AddClassroomLiveKitReconciliation` is applied only to isolated database `lamp_classroom_test_1e33dba4`; schema, indexes, and constraints were verified. The temporary test login was removed, and generated classroom test rows were cleaned. No changes were made to `kfms`. See [the PostgreSQL establishment and migration report](./LAMP_OF_WISDOM_POSTGRESQL_DATABASE_ESTABLISHMENT_AND_MIGRATION_REPORT.md). |
| Database readiness | `/health/live` checks process liveness. `/health/ready` checks database connectivity and reports pending migrations when automatic migration is disabled. A prior negative readiness test returned HTTP 503 for an unreachable database. |

## Mission status

| Workstream | Status |
|---|---|
| Repository and real workflow inventory | In progress. Existing frontend-to-backend paths and simulation boundaries still require a complete trace. |
| PostgreSQL and migration safety | Partial. The additive classroom migrations, 21 PostgreSQL workflow checks, and 12 PostgreSQL integration/concurrency checks were verified on the isolated test database. Existing application-database compatibility, approved backup/restore, and production migration are not verified. |
| Durable domain persistence | Partial. Classroom, identity, curriculum, and event-delivery schemas exist; durable workflows for learning evidence, assessments, study plans, library usage, attendance, and other domains require further implementation and verification. |
| LiveKit admission and lifecycle | Backend authorization/token generation, durable room provisioning, retry/reconciliation, signed webhook enforcement, revocation requests, and automated attendance evidence are implemented and PostgreSQL-tested. Real LiveKit connectivity and participant behavior remain blocked on a dedicated configured test project. |
| Event delivery and consumers | Schema/dispatcher code exists. Dispatch is disabled by default and no real consumers/provider delivery have been demonstrated. |
| Curriculum and AI learning | Partial. Official subject/enrolment paths exist; end-to-end authoritative learning evidence, mastery, recommendations, and assessment feedback need further verification. |
| Frontend workflows | Partial. Tutor and learner dashboards are wired to persisted classroom APIs and an actual LiveKit client join path. Browser/API journey and accessibility verification remain outstanding; the legacy route is intentionally unavailable for compatibility. |
| Observability and incident operations | Partial. Health/readiness and some event-queue operations exist. End-to-end traces, impact analysis, audited support access, remediation workflows, and synthetic journeys are not established. |
| Automated and integration testing | Partial. Backend build, 21 PostgreSQL workflow checks, 12 PostgreSQL integration/concurrency checks, and 15 mocked LiveKit checks passed. Two LiveKit credential tests were skipped. Browser/API journey, real LiveKit, broad cross-domain, production-like load, and resilience testing remain outstanding. |
| Backup, restore, and recovery | Not verified. No approved backup was restored and no recovery-time/recovery-point objective has been demonstrated. |
| Commercial and security controls | Partial and intentionally constrained. Payment collection, payout, and production email remain disabled; no entitlement or financial-ledger production readiness is claimed. |
| Scale and resilience | Not verified. No multi-region, load, soak, or disaster-recovery test has been performed. |
| Final production readiness | Blocked. This report records incremental evidence and remaining work; it is not a launch approval. |

## Staging backend reachability investigation

- Targeted only the Railway `pretty-optimism` staging environment and the `lamp-wisdom-backend` service. The separate `lamp-of-wisdom` service appeared in a pending deletion preview; after explicit user approval, **Keep Service** was selected. The deletion was not applied.
- Before the approved change, the root `railway.json` selected `shadcn-ui/Dockerfile`. The frontend service is configured with root directory `/shadcn-ui`, uses `/shadcn-ui/Dockerfile`, and has its own unchanged `shadcn-ui/railway.json`.
- With explicit user approval, changed only the root `railway.json` Dockerfile path to `backend/Dockerfile`. Committed and pushed as `ae59590387ea37cecbd7d918060e6af18ee05cf` (`fix(railway): use backend Dockerfile in root config`). The backend root directory remains unset, preserving repository-root build context. The backend `Dockerfile` COPY sources and .NET project were verified locally; `dotnet build backend\\LampOfWisdom.Backend.csproj --configuration Release --no-restore` passed with zero warnings/errors. A local Docker image build could not run because Docker Desktop could not start.
- The backend-only Railway deployment `6788ebc3-3bba-44cd-a8cd-fa85ae3451e2` used source revision `ae59590387ea37cecbd7d918060e6af18ee05cf`. Actual build logs load `backend/Dockerfile`, restore the project, successfully COPY the repository-root `backend/` sources, build and publish .NET 8 with zero errors (six CS1998 warnings). The image uses `mcr.microsoft.com/dotnet/aspnet:8.0`; this confirms the wrong-frontend-Dockerfile issue is fixed.
- ASP.NET startup then crashed because `JWT_SIGNING_KEY` does not meet the application's 32-byte minimum. Railway marks the backend deployment CRASHED, with zero running replicas. `/health/live`, `/health/ready`, and `/api/v1/academic/subjects` return HTTP 502. The staging signing key must be configured securely before another deploy; no secret value was read, printed, committed, or included here.
- The frontend deployment remains `f549f327-41b7-46ac-87d0-97f7678a2b6f` and is still SUCCESS; no frontend deployment was triggered. The separate `lamp-of-wisdom` service remains present and unchanged.
- No production environment was targeted, and no PostgreSQL migration, reset, or application-data write was performed. Database readiness, subjects API, and CORS are not verified because the app exits before serving requests.
- **Status: BLOCKED on staging runtime configuration.** Keep payments, payouts, production email, and databases untouched. Configure `JWT_SIGNING_KEY` only through Railway's staging backend secret settings; do not send its value in chat or source control. After it is set, redeploy only the staging backend and repeat liveness, readiness, subjects, and CORS checks.

## Blockers and safeguards

1. Configure a dedicated LiveKit test project locally before running Cloud connectivity and real participant tests. Keep credentials in local environment configuration; do not place them in source, reports, logs, or chat.
2. Continue using only the isolated `lamp_classroom_test_1e33dba4` PostgreSQL test database for classroom integration work. The current run used a temporary login with ownership limited to that database, removed it afterward, and verified that generated test rows were cleaned; `kfms` remains untouched.
3. Do not apply migrations to an existing database until its owner, schema, migration history, backup, and approved data/backfill policy are verified.
4. Keep payments, tutor compensation, and production email disabled until their durable records, provider integration, idempotency, audit, reconciliation, and approval controls have been tested.
5. Preserve unrelated work. Only the approved root `railway.json` change was committed and pushed (`ae59590`); report/backend config changes and the generated `.railway/railway.ts` remain uncommitted. No resets, force-pushes, stashes, or broad cleanup were performed.

## Next verification milestone

With an authorized dedicated LiveKit test project, run the authenticated workflow against the isolated PostgreSQL database: tutor creates and starts a persisted session, an officially assigned learner obtains an admission grant, two independent clients join the same actual LiveKit room, participant removal and rejoin denial are tested, and session termination/attendance reconciliation are verified. Record real results and failures; do not infer participant connectivity from a successful token response.
