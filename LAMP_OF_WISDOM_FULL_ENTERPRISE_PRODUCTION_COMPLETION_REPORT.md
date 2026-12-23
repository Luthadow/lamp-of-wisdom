# Lamp of Wisdom production readiness report

**Status: NOT READY FOR PRODUCTION**

This report records the repository and staging evidence available in this session. Local checks pass, but critical application workflows, staging security, data migration, and deployment prerequisites remain unverified or blocked. No deployment or production-readiness claim is made.

## Work completed in this pass

- Replaced explicit frontend `any` annotations with typed API records, `unknown` error handling, and checked tab/select values.
- Removed fabricated learner analytics (random streaks, synthetic totals, and hard-coded challenges); analytics now derive from the learner's recorded study sessions and progress.
- Updated legacy login/register forms to use the current API-backed authentication contract and display server errors.
- Updated Tesseract.js setup and OCR word-box extraction for the installed v6 API.
- Fixed voice-tutor calls to use the current `useAI` contract and corrected AI usage record identifiers/types.
- Changed question-paper generation to surface the API's error instead of silently generating a local fallback. The backend generation route is currently unavailable.
- Replaced mislabeled HTML-as-PDF output with a browser print view (users can choose “Save as PDF”). ZIP export is visibly unavailable because the backend currently returns references, not an archive.
- Changed the backend PDF and ZIP endpoints to return `503 Service Unavailable` rather than success-shaped metadata that was not a real document/archive.
- Updated the EF design-time context factory to accept Railway's `ConnectionStrings__DefaultConnection` variable as well as `DATABASE_URL`; verified the design-time context initializes without connecting to or changing the database.
- Kept payment, payout, email dispatch, and unrestricted-money execution disabled/fail-closed.
- Added authenticated-principal ID helpers and enforced caller ownership for learner/tutor-scoped academic, AI, audio, wallet, tax, and group-study requests. Global financial and reservation-management routes require the platform-owner policy.
- Disabled classroom admission/session listings, tutor financial operations, tutor onboarding, and library purchases with explicit `503` responses until durable authorization, verified records, and approved payment/payout services are available.
- Added an explicit warning to the admin shell that its static, demo, and in-memory records are not production data.
- Added a local HTTP authorization regression script covering anonymous/admin access, cross-user access, role restrictions, and fail-closed money/classroom workflows.
- Lazy-loaded frontend route pages and wrapped route rendering in `Suspense` to reduce initial bundle size.

## Local verification

| Check | Result | Notes |
|---|---|---|
| Frontend ESLint | PASS | `pnpm exec eslint --quiet ./src` |
| Frontend TypeScript | PASS | `pnpm exec tsc --noEmit -p tsconfig.app.json` |
| Frontend production build | PASS | Largest emitted JS chunks are about 477 kB and 436 kB, below Vite's 500 kB advisory threshold. |
| Backend build | PASS with 7 warnings | Includes one nullable-grade warning and six async-without-await warnings. |
| Backend integration harness | PASS: 94/94 | Harness aggregates service and accounting checks. It is not a substitute for real PostgreSQL Identity/auth tests or seven-role browser E2E. |
| Local HTTP authorization smoke test | PASS | Anonymous admin requests returned 401; non-owner admin requests returned 403; cross-user requests were denied; financial/classroom/payment-dependent paths failed closed. |
| `git diff --check` | PASS | Only line-ending conversion warnings were reported. |

No browser E2E suite was run. No role-specific staging test accounts were available.

## Live staging findings

These are observations of the currently deployed Railway staging release, not evidence that the uncommitted local changes are deployed:

- The backend Swagger JSON endpoint returned HTTP 500.
- Anonymous requests to `/api/v1/admin/health` and `/api/v1/admin/launch-gate` returned HTTP 200. Treat the deployed staging backend as exposed until a new build is deployed and those routes are re-probed.
- The Railway frontend host returned HTTP 200 with TLS verification successful. The custom `www` domain did not complete an HTTPS request from this environment; a previous validation reported a wrong-principal certificate.
- The currently deployed frontend/backend are older than this local worktree; no deployment was performed.

## Deployment and schema blockers

1. **Authentication configuration:** A Railway backend variable-presence check found `ConnectionStrings__DefaultConnection` set, but `DATABASE_URL`, `JWT_SIGNING_KEY`, `BOOTSTRAP_OWNER_EMAIL`, and `BOOTSTRAP_OWNER_PASSWORD` unset. Production startup requires a persistent signing key of at least 32 bytes. No owner bootstrap account has been verified. Secret values were not read or changed.
2. **Migration safety:** EF migrations have not been compared against the Railway PostgreSQL schema or applied. The read-only connection attempt from this workstation could not resolve/reach Railway's private database, and Railway's SSH tunnel command failed. Applying migrations without a schema comparison could collide with existing operational tables.
3. **Production authorization evidence:** The unauthenticated admin responses from the deployed version must be retested after deployment. A local harness is not enough to clear this finding.
4. **Custom-domain TLS:** The wrong-principal certificate must be corrected and validated before the custom domain is considered production-ready.
5. **Email and account recovery:** No email provider configuration was present in the inspected Railway variable names. Email verification and password recovery are not verified; email dispatch remains disabled.
6. **Core role workflows:** Parent linking, tutor, publisher, school/district, digital-library, and paper-moderation operations still have unavailable (`503`) paths pending durable storage and authorization. The question-paper generation API is not operational.
7. **Document exports:** The backend does not generate actual PDF files or ZIP archives. PDF/ZIP API actions now fail explicitly; the frontend offers a print view for an existing paper, not a server-generated PDF/ZIP workflow.
8. **End-to-end acceptance:** Seven-role browser workflows, real PostgreSQL Identity/migration tests, object-level authorization tests, and deployed staging verification remain outstanding.
9. **Release transport:** No GitHub push or Railway deployment was made. GitHub CLI was not authenticated during the baseline inspection.
10. **Production data integrity:** Several admin dashboards and academic/tutor services still contain static, demo, or in-memory values. The admin shell now warns users; the affected data sources still need to be replaced with verified durable services.
11. **Email verification and recovery:** Registration currently issues tokens without an email-confirmation workflow, while no verified transactional email configuration or password-recovery flow has been established.
12. **AI usage accounting:** Local authorization now prevents caller-selected learner IDs, but provider usage/budget reservations have not been verified against a durable shared ledger or tested across multiple application instances.

## Required next steps before deployment

1. In Railway's secure variable UI, configure a persistent `JWT_SIGNING_KEY` (at least 32 bytes) and bootstrap-owner credentials. **Do not paste secret values into chat or commit them.**
2. Obtain authorized read-only access to the staging PostgreSQL schema, compare it with the checked-in EF migrations, and plan any migration before applying it. No schema query or migration was completed in this pass.
3. Implement and test durable parent/tutor/institution/library/paper workflows and replace static/in-memory dashboard data, including per-object authorization, before enabling those routes.
4. Configure and verify email delivery, account verification, and password recovery.
5. Implement real PDF/ZIP generation and persisted paper retrieval; do not re-enable the current unavailable API responses until the output is real.
6. Make AI budget reservations and usage records durable and shared, then test provider spend limits before enabling billable AI operations.
7. Correct custom-domain TLS and configure browser test accounts for each permitted role.
8. Deploy only after local validation, schema review, and secrets/account setup. Then re-run anonymous/role-based authorization probes and browser workflows against staging.
9. Keep payments, payouts, email dispatch, and unrestricted real-money switches disabled until their separate acceptance and approval gates pass.

**Conclusion:** local build/type/lint checks are green, but the live staging security findings, missing production auth bootstrap, unverified database migration plan, and incomplete core workflows prevent a production release.
