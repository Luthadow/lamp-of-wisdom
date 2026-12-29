# Email delivery operations

The backend uses a PostgreSQL email outbox and a hosted SMTP background worker in the backend process. API requests enqueue messages; only a successful SMTP `SendAsync` transitions an item to `SENT`. The worker remains disabled unless `EMAIL_ENABLED=true`, and missing sender credentials do not prevent the HTTP API from starting. Email availability is reported separately from application readiness.

## Railway variables

Set these on the **backend service** in the intended Railway environment. Never paste passwords or tokens into source control, logs, reports, or chat.

| Variable | Required value |
| --- | --- |
| `EMAIL_ENABLED` | `true` to process queued email; defaults to `false` |
| `EMAIL_ENCRYPTION_KEY` | Persistent, independently generated secret with at least 32 UTF-8 bytes; required for the backend to start |
| `EMAIL_PUBLIC_BASE_URL` | HTTPS frontend origin, such as `https://www.lampofwisdom.com` |
| `EMAIL_TIMEOUT_SECONDS` | Optional; defaults to `20` |
| `EMAIL_POLL_INTERVAL_SECONDS` | Optional; defaults to `5` |
| `EMAIL_BATCH_SIZE` | Optional; defaults to `20` |
| `EMAIL_MAX_CONCURRENCY` | Optional; defaults to `4` |
| `EMAIL_MAX_ATTEMPTS` | Optional; defaults to `8` |
| `EMAIL_PAYMENTS_HOST` | `mail.lampofwisdom.com` |
| `EMAIL_PAYMENTS_PORT` | `465` |
| `EMAIL_PAYMENTS_USERNAME` | `payments@lampofwisdom.com` |
| `EMAIL_PAYMENTS_PASSWORD` | Supply privately from the mailbox operator |
| `EMAIL_PAYMENTS_FROM_ADDRESS` | `payments@lampofwisdom.com` |
| `EMAIL_ACCOUNTS_HOST` | `mail.lampofwisdom.com` |
| `EMAIL_ACCOUNTS_PORT` | `465` |
| `EMAIL_ACCOUNTS_USERNAME` | `accounts@lampofwisdom.com` |
| `EMAIL_ACCOUNTS_PASSWORD` | Supply privately from the mailbox operator |
| `EMAIL_ACCOUNTS_FROM_ADDRESS` | `accounts@lampofwisdom.com` |
| `EMAIL_NOREPLY_HOST` | `s60.registerdomain.net.za` |
| `EMAIL_NOREPLY_PORT` | `465` |
| `EMAIL_NOREPLY_USERNAME` | `noreply@lampofwisdom.com` |
| `EMAIL_NOREPLY_PASSWORD` | Supply privately from the mailbox operator |
| `EMAIL_NOREPLY_FROM_ADDRESS` | `noreply@lampofwisdom.com` |
| `EMAIL_SECURITY_HOST` | `mail.lampofwisdom.com` |
| `EMAIL_SECURITY_PORT` | `465` |
| `EMAIL_SECURITY_USERNAME` | `security@lampofwisdom.com` |
| `EMAIL_SECURITY_PASSWORD` | Supply privately from the mailbox operator |
| `EMAIL_SECURITY_FROM_ADDRESS` | `security@lampofwisdom.com` |

All SMTP connections use implicit TLS (`SslOnConnect`) and normal certificate validation. Do not configure a plaintext or certificate-validation bypass. Each account has an independent password; partial account configuration is reported as incomplete and that sender's messages remain queued.

Email outbox payloads are AES-GCM encrypted with a purpose-derived key based only on `EMAIL_ENCRYPTION_KEY`. This key must be generated and stored separately from `JWT_SIGNING_KEY`; the application does not decode it as Base64, so its configured UTF-8 representation must contain at least 32 bytes. Keep the same email encryption key across replicas and deployments. Rotating it makes existing queued payloads undecryptable unless they are re-encrypted with a reviewed migration procedure.

The backend fails startup when `EMAIL_ENCRYPTION_KEY` is absent or too short. Set it in each environment's backend service before deploying this email implementation. Never reuse the JWT key or commit either secret.

## Current implementation boundary

The backend currently queues and sends verification, password-recovery, welcome, and password-change messages. Each outbox item records its template key and version. Templates use the repository's branded email logo and approved English copy; no other email-language translation has been verified. Other academic, classroom, tutor, institution, payment, subscription, and administrative events are not yet wired to email. No real SMTP mailbox has been tested by this change. The administration API reports persisted outbox/attempt data and configured-variable presence, but deliberately does not claim SMTP connectivity without an operator-controlled test.

## Schema and activation

Review and apply the generated EF Core migrations through the approved, operator-run database change process before deploying email code. Application startup must never apply migrations. The backend now rejects `APPLY_DATABASE_MIGRATIONS=true`; `/health/ready` always reports the actual pending migration count. Do not set `EMAIL_ENABLED=true` or deploy until the required approval gates below are met.

The admin API is `GET /api/v1/admin/email/summary`, `GET /api/v1/admin/email/deliveries`, `GET /api/v1/admin/email/{emailId}/attempts`, and `POST /api/v1/admin/email/{emailId}/retry`. All require the Platform Owner policy. Recipient addresses and message bodies are not returned.

## Phase 1 readiness and scope

This is an outbound-only implementation. There is no inbound mailbox polling or automatic reply feature.

Implemented event-to-outbox paths are limited to:

- Account registration or a verification resend: an email-verification link is persisted with the security token.
- Password recovery request: a password-reset link is persisted with the recovery token.
- Successful email verification: a welcome message is persisted with the account update.
- Successful password reset or authenticated password change: a security notification is persisted with the password update.

These are real database outbox writes, not just platform-event publications. Enqueueing uses the same scoped `LampDbContext` as the identity operations; an unsuccessful identity operation does not commit its queued notification. Registration receives the welcome message after email verification, not as a separate pre-verification message. Password reset continues to revoke active refresh tokens and sessions.

The following workflows are **not** wired to the email outbox: parent/learner linking and OTP delivery, tutor application submission/review, classroom/tutor invitations and session changes, learner/teacher workflow notices, billing/payment receipts, and platform-owner/admin alerts. Platform events in the general platform outbox are not automatically transformed into emails. PayFast receipts and payout messages cannot be activated: the payment/payout gates remain hard-blocked by code, including when their configuration switches are set. No inbound autoresponder is in scope.

The hosted worker is registered with `AddHostedService<EmailOutboxDispatcher>`. It claims PostgreSQL rows with `FOR UPDATE SKIP LOCKED`, uses a lease so another replica can recover expired claims, and processes bounded batches/concurrency. Transient failures use exponential backoff with jitter (capped at one hour); known permanent failures become `FAILED`, and retry exhaustion becomes `DEAD_LETTER`. The Platform Owner operations API exposes status, attempt counts, and retry operations without returning message bodies or recipients. Worker state appears in that operations summary; `/health/ready` only proves database connectivity and reports pending migrations. Neither HTTP health endpoint proves SMTP delivery.

The unique outbox idempotency key prevents duplicate enqueue rows for the same stable event. It does **not** provide exactly-once SMTP delivery: if the SMTP server accepts a message but the connection fails before the application records success, a retry can result in a duplicate. This ambiguous-acceptance case and real-provider deduplication have not been verified.

The earlier local validation passed the focused email checks, backend regression suite, classroom PostgreSQL integration suite, Release build, and all 12 local migrations on a newly created isolated test database. In this continuation, the focused email suite passed again, including permanent SMTP-authentication failure handling and monotonic attempt history after an operator retry. The full backend `--test` suite passed 154 assertions, using the isolated Railway staging `lamp_staging_test` database through a private tunnel; the PostgreSQL classroom suite also passed with the restricted test role. The existing staging `railway` database and production were not migrated. No staging email was sent.

The independent PostgreSQL backup worker and its current status are documented in [`postgres-independent-backup-runbook.md`](./postgres-independent-backup-runbook.md). Its .NET build and self-checks pass, but there is no configured R2 destination, real backup, or verified restore. This backup work does not remove the migration or deployment gates.

## Migration review and dependencies

The ten migrations present on the inspected `master` baseline are unrelated to the email outbox itself. The working tree adds two email-only migrations after them. The staging readiness response previously reported PostgreSQL reachable and 10 pending migrations; the live `__EFMigrationsHistory` contents and actual catalog were not queried. Therefore, the report does not establish that the database is empty, that those migrations are safe to apply, or that any migration was applied. In particular, do not infer database state from the pending count alone.

Apply in timestamp order only after comparing the actual staging schema and migration history against a verified backup. The migration source files contain the complete generated index and constraint identifiers and should be the authoritative review artifact.

| Migration | Dependency and affected objects | Indexes, constraints, and data changes | Risk / preflight |
| --- | --- | --- | --- |
| `20261222132617_IdentityAndOperationalSchema` | Initial schema: `ai_budget_accounts`, `ai_budget_reservations`, `ai_idempotency_records`, `ai_reconciliation_exceptions`, `ai_usage_records`, `AspNetRoles`, `AspNetUsers`, `platform_inbox_receipts`, `platform_notifications`, `platform_outbox_events`, `refresh_tokens`, `saved_carts`, `tutor_qualifications`, and the five ASP.NET Identity child tables. | 15 indexes, 6 Identity foreign keys, primary keys; no data SQL. | Baseline create-table migration. It will conflict if these tables already exist outside EF migration history. Inspect the catalog before any apply. |
| `20261222134843_PersistUserProfilePreferences` | Requires `AspNetUsers`; adds `Curriculum` and `PreferredLanguage`. | Both are non-null text columns with `''` defaults for existing rows; no indexes or constraints. | Existing users receive empty preferences. Check whether application behavior accepts empty values or needs a separately reviewed backfill. |
| `20261222175953_AddAccountSecurityTokens` | Creates `account_security_tokens`; later identity migration adds its user and role-assignment relationships. | Primary key on `TokenHash`; index `IX_account_security_tokens_UserId_Purpose_ExpiresAtUtc`; no foreign key or data SQL in this migration. | Additive, but review any pre-existing table before creation and verify the later foreign keys against actual data. |
| `20261222180332_AddParentLearnerLinks` | Creates `parent_learner_links`. | Primary key; indexes `IX_parent_learner_links_LearnerId_Status` and `IX_parent_learner_links_ParentId_Status`; no foreign keys or data SQL. | Additive. The migration itself does not enforce parent/learner user references. |
| `20261222194428_AddTutorApplications` | Creates `tutor_applications` and `tutor_application_reviews`; requires `AspNetUsers`. | 4 indexes, including unique `ux_tutor_applications_user`; 4 checks for experience, revision, application status, and verification statuses; 3 foreign keys; no data SQL. | New tables; verify unique-user assumptions and existing user references if similarly named tables already exist. |
| `20261223025817_AddIdentityAndCapsCurriculumSchema` | Creates 29 tables: `curriculum_policy_rules`, `curriculum_subject_records`, `identity_permissions`, `identity_roles`, `organisation_types`, `platform_departments`, `user_sessions`, `curriculum_learning_nodes`, `learner_additional_subject_interests`, `identity_role_permissions`, `organisations`, `curriculum_assessment_requirements`, `districts`, `institutions`, `organisation_relationships`, `organisation_units`, `security_audit_events`, `institution_departments`, `institution_subject_offerings`, `learner_subject_enrollments`, `user_permission_overrides`, `user_role_assignments`, `department_assignments`, `district_memberships`, `institution_memberships`, `resource_assignments`, `role_assignment_approvals`, `role_assignment_history`, and `membership_history`. Alters `refresh_tokens`, `AspNetUsers`, and `account_security_tokens`. | 77 indexes, 68 foreign keys, 4 checks. Seven `InsertData` batches seed curriculum policies/subjects, identity permissions/roles, organisation types, and role permissions; CAPS entries are marked provisional/unverified and are not approved for selection. Adds 8 columns; notably `refresh_tokens.SessionId` is non-null with `Guid.Empty` as its default, `AspNetUsers.AccountNumber` and `AccountStatus` are non-null with empty-string defaults. | **High risk.** The new `refresh_tokens.SessionId` foreign key targets `user_sessions`, but the migration has no backfill that creates matching sessions for existing tokens. Any existing refresh-token row receiving `Guid.Empty` can make FK creation fail. `IX_AspNetUsers_AccountNumber` is unique, so existing users receiving the same empty `AccountNumber` can make index creation fail; empty account numbers/statuses also need a reviewed backfill decision. The migration creates many indexes/FKs and may hold locks. Check row counts, existing values, and all FK/index preconditions on a restored clone first. |
| `20261223071005_AddReliablePlatformEventDeliverySchema` | Alters `platform_outbox_events`, `platform_notifications`, and `platform_inbox_receipts`; adds 16 delivery/lease/schema columns. | 3 indexes (`idx_outbox_dispatch`, `ux_outbox_aggregate_sequence`, `idx_notification_delivery`); checks `ck_outbox_aggregate_sequence`, `ck_outbox_lease_state`, `ck_outbox_processed_status`, `ck_outbox_retry_count`, `ck_outbox_schema_version`, `ck_outbox_status`, `ck_notification_delivery_attempts`, `ck_notification_delivery_status`. SQL maps existing `Processed` booleans to `Status` (`PROCESSED`/`PENDING`). `EventType` and `CorrelationId` are narrowed to 200 and 128 characters. | Check existing event/correlation lengths and status consistency before applying. The status/processed check depends on the transformation being correct for every existing row. |
| `20261223074827_AddClassroomWorkflowSchema` | Creates `classroom_sessions`, `tutor_learner_invitations`, `classroom_participants`, and `tutor_learner_assignments`; requires users and curriculum subjects. | 13 indexes, 17 checks, and 11 restrictive foreign keys; no data SQL. | Additive but broad referential and uniqueness constraints; verify prerequisite user/subject data and table-name collisions. |
| `20261223112132_AddClassroomLiveKitEvidence` | Adds nullable `RevocationReason` and `RevokedAtUtc` to participants; creates `livekit_webhook_events`. | 3 indexes, `ck_livekit_webhook_event_type`, `ck_livekit_webhook_payload_hash`, and one restrictive session foreign key; no data SQL. | Nullable additions are low risk; confirm session references and existing schema before creation. |
| `20261223150332_AddClassroomLiveKitReconciliation` | Adds nullable `TutorDisconnectedAtUtc` and `LastTokenExpiresAtUtc`; creates `classroom_room_provisionings`. | 2 indexes (including unique room index), 3 checks, and a restrictive session foreign key. SQL inserts a provisioning row for each currently `LIVE` session, sets it `READY`, and copies session timestamps. | Check live-session count and uniqueness. The backfill marks these rooms `READY` and sets `ProvisionedAtUtc` even though the migration does not verify the actual LiveKit room state; reconcile those rows against LiveKit before treating them as proof of provisioning. |
| `20261226181358_AddDurableEmailOutbox` *(local, not on inspected master)* | Email-only: creates `email_outbox` and `email_delivery_attempts`. | 3 indexes; unique idempotency key and unique `(EmailId, AttemptNumber)`; delivery attempts have a cascading FK to the outbox; no data SQL. | Required for durable outbound delivery. Additive, but must be applied before deploying code that writes or queries these tables. |
| `20261226182102_AddEmailTemplateVersion` *(local, not on inspected master)* | Requires the preceding email migration; adds `email_outbox.TemplateVersion`. | Non-null integer with default `1`; no index, check, or data SQL. | Required by current model; apply after the outbox table exists. |

The current working tree therefore has 12 migration source files: 10 baseline migrations and 2 local email migrations. Only the last two are email-specific. The email migrations do not justify applying the preceding ten blindly; reconcile the ten pending migrations and live schema first. The backend no longer runs `MigrateAsync` or `EnsureCreatedAsync` at startup. Setting the legacy `APPLY_DATABASE_MIGRATIONS=true` now fails startup instead of writing to the database.

## Railway status and blockers

The latest read-only staging check on 2026-12-27 found `lamp-wisdom-backend` online in `staging`; `/health/live` and `/health/ready` returned HTTP 200, PostgreSQL was reachable, and readiness reported 10 pending migrations. Recent backend logs contained PostgreSQL SQLSTATE `42P01` for the missing `platform_outbox_events` relation, so database reachability does not mean the deployed schema supports the active event dispatcher. No migration was applied.

A Railway variable-name check for the backend service found `EMAIL_ENABLED`, `EMAIL_ENCRYPTION_KEY`, `EMAIL_PUBLIC_BASE_URL`, and all four sender SMTP password variables absent. Values were not printed. The email implementation remains local and undeployed. Because the separate encryption key is validated unconditionally at startup, deploying this code without setting it first will crash the backend even while email is disabled. An authorized test mailbox has been supplied privately; no SMTP credentials or test delivery are verified.

Railway reports PostgreSQL PITR disabled, no backup schedule, and no existing on-demand backup. Creating a manual backup through the Railway CLI was rejected because manual backups are unavailable on the current workspace plan. No backup was created, no restore was tested, and no migration or deployment occurred. Do not enable email or claim delivery until the missing configuration, schema, backup/recovery, deployment, and real SMTP checks are resolved.

## Secret generation and Railway configuration

`EMAIL_ENCRYPTION_KEY` is consumed as its literal UTF-8 string; it is **not** Base64-decoded. It must contain at least 32 UTF-8 bytes. Generate high-entropy material with a cryptographic random-number generator and keep it separate from `JWT_SIGNING_KEY`. For example, in a trusted local PowerShell session, this generates 48 random bytes, Base64-encodes them as printable ASCII, and places the result only on the clipboard; it does not print the value:

```powershell
$key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
Set-Clipboard -Value $key
$key = $null
```

Paste directly into the Railway backend service's variable editor over the approved secure channel, then clear the clipboard. Do not put the value in a command argument, terminal transcript, source file, ticket, log, or chat. Configure a distinct persistent key per environment and preserve it across replicas, restarts, and deployments. Rotation can make queued encrypted payloads permanently unreadable; only rotate after a reviewed drain/re-encryption plan and explicit approval. Do not generate or set a key as part of this preparation.

Configure only the approved sender accounts. Code defaults are host `mail.lampofwisdom.com`, port `465` for `payments@lampofwisdom.com`, `accounts@lampofwisdom.com`, and `security@lampofwisdom.com`; `noreply@lampofwisdom.com` defaults to `s60.registerdomain.net.za:465`. Each uses SMTP username/password authentication and implicit TLS (`SslOnConnect`) with normal certificate validation. Do not use plaintext, a TLS-validation bypass, or assume STARTTLS/port 587 works. Each authenticated account must be authorized to send as its corresponding `EMAIL_*_FROM_ADDRESS`. Optional `EMAIL_*_FROM_NAME` defaults to `Lamp of Wisdom`.

The exact per-sender variables are `EMAIL_PAYMENTS_HOST`, `EMAIL_PAYMENTS_PORT`, `EMAIL_PAYMENTS_USERNAME`, `EMAIL_PAYMENTS_PASSWORD`, `EMAIL_PAYMENTS_FROM_ADDRESS`; corresponding `EMAIL_ACCOUNTS_*`, `EMAIL_NOREPLY_*`, and `EMAIL_SECURITY_*` variables use the same suffixes. Host/port/username/from-address have code defaults; the password has no default and is required for that sender to process messages. Never request a password in chat. Obtain it directly from the authorized mailbox operator and store it only in Railway's protected variable editor.

Before any authorized staging enablement, configure and privately verify:

1. A persistent staging-only `EMAIL_ENCRYPTION_KEY`, independent from JWT.
2. The required SMTP username/password and authorized from-address for each sender that will be used. Start with one approved test sender.
3. `EMAIL_PUBLIC_BASE_URL` pointing to the intended HTTPS frontend.
4. `EMAIL_ENABLED` left `false` until the database, queue, and test plan are explicitly approved.
5. All five commercial payment and payout switches left disabled.

## Backup, migration, and recovery gate

No authoritative PostgreSQL resource was identified by resource ID/name and no backup or restore was created or tested during this preparation. These are release blockers. Before any database write:

1. In Railway, read-only identify the PostgreSQL service/resource that supplies the backend's `DATABASE_URL`; confirm environment, region, service reference, and owner. Never print or paste the connection string.
2. Inspect `__EFMigrationsHistory` and the live catalog read-only. Compare existing tables, columns, indexes, constraints, row counts, and relevant value ranges with all ten pending migration `Up` methods. Resolve the high-risk `refresh_tokens.SessionId` backfill and all other mismatches on paper first.
3. With database-owner approval, create a provider-supported point-in-time recovery point/on-demand backup and a secure custom-format export outside the repository. Record the backup identifier and time in the change record without recording credentials.
4. Restore that backup to a separate isolated database and verify the restore and schema. Apply the reviewed migrations to the restored copy one at a time; check migration history, constraints, indexes, pending count, readiness, and representative application behavior. Never use staging as a test database and never overwrite the existing staging database to test restore.
5. Request explicit migration authorization only after review. Apply the approved migration bundle as a controlled operator-run job—not application startup. Verify successful migration IDs and zero pending migrations, then run backend smoke tests and health checks.
6. If any migration or post-migration check fails, stop further changes. Recover through the verified provider restore/PITR procedure into a separate database, validate it, and switch over only with owner approval. Do not run EF `Down` migrations as a production rollback; several remove tables or columns and can discard new data.

## Staging SMTP verification plan (approval required)

Do not run this plan until the database migration, secret configuration, sender ownership, and explicit activation are approved. Use an authorized mailbox controlled by the operator; never use a real learner's or parent's address.

1. Keep the email worker disabled while verifying the separate key, sender-variable presence, migration IDs, database readiness, and all five commercial gates.
2. With the operator's authorization, enable only the one test sender and `EMAIL_ENABLED` in staging. Send one controlled verification or welcome event and confirm the exact recipient receives it; correlate the Platform Owner delivery record by `EmailId` and confirm `SENT` and an attempt record. Do not log or export the body or recipient.
3. Trigger the same stable application event twice and verify a single outbox row due to the unique idempotency key. Separately test a transient SMTP error, verify scheduled retry, then restore service and verify eventual `SENT`.
4. Test a permanent SMTP rejection and exhausted transient retries; verify terminal `FAILED`/`DEAD_LETTER`, safe owner-only retry controls, and no credential or message-body leakage in logs.
5. Restart the backend while a delivery is leased and verify recovery after lease expiry. Observe the worker state/admin summary and database row state; HTTP health alone is not evidence.
6. Confirm the test mailbox receives no duplicate except where an SMTP accept/connection ambiguity is deliberately documented. SMTP has no exactly-once guarantee in this implementation.
7. Leave general activation off until the test record is reviewed. Preserve the commercial switches as disabled throughout.

## Monitoring, failure recovery, and rollback

- Use the Platform Owner email operations API to inspect aggregate status, attempts, and worker polling/delivery timestamps; do not expose recipient or body values.
- Treat `FAILED` and `DEAD_LETTER` as operator-action states. Inspect safe error type/status metadata, correct configuration or provider issues, and retry only after confirming the event remains valid. Do not manually edit status rows.
- During SMTP outage, leave durable jobs queued/retrying and keep the API running. Do not change the encryption key. If the key is suspected compromised, disable delivery, preserve the current key securely for recovery, and follow an approved payload re-encryption/queue-drain rotation plan.
- On backend rollback, first disable delivery and deploy only a code version compatible with the database schema. Do not remove the outbox tables while queued/attempt data exists. Use the verified database restore procedure only when schema incompatibility requires recovery and after explicit owner approval.
- Alert on old queued/retrying jobs, dead-letter growth, missing recent worker polls, sender misconfiguration, and failed health checks. Add alert delivery channels only after their own availability is verified; do not rely on email itself as the sole alert path.
