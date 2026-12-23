# Lamp of Wisdom Critical Blocker Remediation Report

## Release decision

**NOT READY FOR PRODUCTION. Do not deploy or enable customer-facing financial, email, or billable workflows yet.**

Local source fixes and regression checks are complete for the authorization issues listed below. They have not been deployed to Railway. The current staging release remains older than this work and has previously returned HTTP 200 for anonymous requests to admin health and launch-gate endpoints.

## Remediation completed locally

- Added a shared principal-ID helper that reads the authenticated user ID from the name-identifier or `sub` claim.
- Enforced caller ownership on learner/tutor-scoped academic and AI endpoints, including profile, results, credits, forecasts, group-study actions, tutor wallet/tax/qualification/performance, AI completion, photo solver, and audio requests. Owner access is explicitly limited to administrative views/actions.
- Restricted tutor earnings and payout-batch controls to the platform-owner policy; restricted tutor withdrawal and tax acknowledgement to the authenticated tutor's own identity.
- Prevented classroom token issuance until durable session/tutor assignment authorization exists. Classroom admission and session listing return `503` rather than issuing a publisher-capable token from caller-controlled role data.
- Disabled simulated tutor balances/earnings/withdrawals/payout batches, tutor onboarding, and library checkout with explicit `503` responses until verified durable records and approved providers are available.
- Added an admin-console warning identifying static, demo, and in-memory records as non-authoritative.
- Kept route-based frontend code splitting and a Suspense loading state.
- Added `backend/Tests/AdminAuthorizationSmokeTests.ps1` for local HTTP authorization and fail-closed workflow checks.

## Local verification

| Check | Result | Scope |
|---|---|---|
| Backend build | PASS, 7 existing warnings | Local source; one nullable-grade warning and six async-without-await warnings |
| Authorization smoke test | PASS | Anonymous admin access, non-owner role denials, cross-user denials, and fail-closed classroom/financial/payment paths |
| Frontend ESLint | PASS | `pnpm exec eslint --quiet ./src` |
| Frontend TypeScript | PASS | `pnpm exec tsc --noEmit -p tsconfig.app.json` |
| Frontend production build | PASS | Largest generated JS chunks approximately 477 kB and 436 kB |
| EF model snapshot check | PASS in prior validation | No pending model changes; this does not verify the live Railway schema |
| Browser verification | Partial | The login route rendered, but local API calls were blocked because localhost is not in the development CORS allowlist. Prior owner-dashboard navigation passed before the new warning; the warning itself was not browser-verified. |

These are local results only. They are not staging, production database, or deployment evidence.

## Unresolved critical blockers

1. **Staging authorization remains exposed until deployment.** The currently deployed Railway backend previously returned HTTP 200 anonymously for `/api/v1/admin/health` and `/api/v1/admin/launch-gate`. Local policy and test results do not protect the running release.
2. **Production authentication configuration is incomplete.** A Railway variable-name check found `ConnectionStrings__DefaultConnection`, but did not find `JWT_SIGNING_KEY`, `BOOTSTRAP_OWNER_EMAIL`, or `BOOTSTRAP_OWNER_PASSWORD`. No secret values were read or changed. A persistent signing key and approved owner bootstrap are still required.
3. **Live PostgreSQL schema is unverified.** The database is private-network-only from this workstation; the attempted read-only connection and Railway SSH tunnel did not succeed. No schema comparison or migration was performed. Do not apply migrations without approved access, backup confirmation, and a reviewed plan.
4. **Account verification and recovery are incomplete.** Registration can issue a token before email verification; a verified email provider, confirmation flow, and password recovery flow have not been established. Email dispatch remains disabled.
5. **Custom-domain TLS is unresolved.** HTTPS for `www.lampofwisdom.com` did not complete from this environment; a prior validation reported a wrong-principal certificate. The Railway-hosted frontend TLS check passed.
6. **Production data is not authoritative.** Multiple admin dashboards and academic/tutor services still contain static, demo, or in-memory values. The new warning prevents treating the admin console as a source of truth, but the data sources and workflows still need durable implementations.
7. **AI spend accounting is not production-verified.** Caller-selected learner IDs are rejected locally, but budget reservations and usage records have not been verified as durable/shared across instances or restarts. Do not rely on the current local checks as proof of provider spend limits.
8. **Several workflows are intentionally unavailable.** Classroom admission/session listing, tutor financial operations/onboarding, library checkout, PDF/ZIP export, and other durable role workflows require implementation and authorized acceptance before they can be enabled.
9. **No release was deployed.** No commit, push, migration, or Railway deployment was performed during this pass. Earlier staging observations remain from the pre-fix deployed release; no post-fix staging re-probe has occurred.

## Required actions before release

1. Configure the persistent signing key and owner bootstrap through Railway's secure variable UI. Never paste secret values into chat or source control.
2. Obtain authorized read-only PostgreSQL access, compare the live schema to EF migrations, and approve a backup/migration plan before any schema change.
3. Implement durable account verification/recovery, learner/tutor/institution/library workflows, audit records, and shared AI usage/budget accounting.
4. Replace remaining static and in-memory dashboard data with verified sources; keep unsupported actions disabled.
5. Correct the custom-domain certificate and validate it from a clean browser.
6. Deploy only after the above gates and local checks pass. Re-run anonymous and role-specific tests against staging and verify the actual deployed release before changing the release decision.
7. Keep payment, payout, email dispatch, and other real-money switches disabled until separately tested and approved.

