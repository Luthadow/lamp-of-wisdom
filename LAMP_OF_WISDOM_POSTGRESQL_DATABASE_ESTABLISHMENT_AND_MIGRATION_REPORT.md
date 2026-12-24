# Lamp of Wisdom™ PostgreSQL Database Establishment and Migration Report

**Review date:** 2026-12-23
**Scope:** Source and environment review, static migration review, and isolated PostgreSQL integration execution
**Execution status:** All current migrations and classroom PostgreSQL tests ran against a newly initialized, loopback-only PostgreSQL 16 test cluster. No existing schema, application data, or migration history was changed; the temporary `kfms` connection grant and inspection role were removed.

## Executive summary

A fresh PostgreSQL 16 test cluster was initialized separately from the existing WSL cluster. All eight current EF migrations applied successfully to its new database, and the opt-in classroom integration suite passed all eight schema/concurrency/rollback checks. The test database is `lamp_classroom_test_1e33dba4`, hosted on `127.0.0.1:5433` in cluster `classroomtest`.

This verifies the migration chain and tested classroom behavior on a clean PostgreSQL database; it does **not** verify compatibility with an existing or production database. A separately authorized, metadata-only inspection classified WSL database `kfms` as **UNRELATED DATABASE**: it has a facilities-management/Prisma schema, no EF migration history, and none of the expected Lamp identity, curriculum, or classroom tables. No application rows were read; the existing cluster is stopped. Docker is stopped, and no LiveKit credentials or server are configured; actual LiveKit API connectivity and participant joining remain unverified.

Migration `20261223025817_AddIdentityAndCapsCurriculumSchema` was generated and statically reviewed, then applied only as part of the full chain on the fresh, empty test database. It is **not safe to apply to an unknown or populated database as written**. In particular:

- Existing users receive an empty `AccountNumber`, followed by a unique index on that column.
- Existing refresh tokens receive an all-zero `SessionId`, followed by a foreign key to a newly created, initially empty `user_sessions` table.
- Added user/token foreign keys can fail if legacy rows are orphaned.

The correct baseline, schema, migration history, backup recoverability, and legacy-data policy for any existing database are unknown. Applying migrations to an existing/shared database remains blocked pending those facts and explicit owner approval. The wider platform data model and production/load verification are also incomplete.

## Evidence classifications

| Classification | Finding |
|---|---|
| `VERIFIED_IN_SOURCE` | ASP.NET Core uses EF Core with Npgsql; connection configuration, migration gate, DbContext, migrations, tests, and Compose configuration were inspected. |
| `VERIFIED_BY_BUILD` | `dotnet ef migrations script 0` built the backend and generated a 614,791-byte review script without connecting to a database. |
| `VERIFIED_BY_UNIT_TEST` | The existing curriculum test harness exited successfully. It uses EF Core InMemory, not PostgreSQL. |
| `VERIFIED_BY_POSTGRESQL_TEST` | All eight current migrations applied to a fresh isolated PostgreSQL 16 database; the classroom integration suite passed all eight checks. This is not evidence about any existing database. |
| `VERIFIED_BY_RESTORE_TEST` | None. No backup restore was performed or verified. |
| `VERIFIED_BY_APPLICATION_RESTART` | None. Database-backed persistence across a real application restart was not tested. |
| `PARTIALLY_IMPLEMENTED` | Identity/organisation and CAPS data models and several EF-backed workflows exist; multiple required platform domains have no authoritative persistence model in the inspected `LampDbContext`. |
| `BLOCKED` | Applying Lamp migrations to `kfms` is not appropriate; it is unrelated. The actual Lamp database baseline and backup/restore status remain unknown. |
| `NOT_IMPLEMENTED` | Production migration compatibility, backup/restore verification, and production capacity/resilience tests remain unverified. |

## Environment and configuration findings

### PostgreSQL availability

- **Windows:** No `psql` executable, PostgreSQL Windows service, or listener on port 5432 was found.
- **WSL Ubuntu:** Existing PostgreSQL 16 `main` cluster on port 5432 was briefly started with its stored configuration for database-name inventory. That configuration binds `listen_addresses='*'` and contains broad host authentication rules (`0.0.0.0/0` and `::/0`); the cluster was stopped as soon as this was observed. For the authorized `kfms` metadata inspection, it was restarted with a runtime-only `127.0.0.1` listener override, then stopped. External reachability was not tested; no configuration was persisted. The temporary `CONNECT` grant and non-superuser role were removed; no application rows, schema, or migration history were changed. A separate PostgreSQL 16 `classroomtest` cluster was created on port 5433, bound only to `127.0.0.1`; it remains online with the fresh test database.
- **Docker:** Docker CLI version 29.6.1 is installed, but `com.docker.service` is stopped and no Docker Desktop process is running. Docker was not started.
- **LiveKit:** No local LiveKit server binary, running service, or configured `LIVEKIT_API_KEY` / `LIVEKIT_API_SECRET` / `LIVEKIT_URL` was available. Token-only checks pass; server connectivity and participant joining were skipped.
- **Frontend classroom helper:** the former placeholder-JWT and in-memory admission implementation has been removed. The frontend now requests persisted session actions and admission from the authenticated backend; actual LiveKit server acceptance and participant joining remain unverified.
- **Repository target:** [`infrastructure/local/docker-compose.yml`](./infrastructure/local/docker-compose.yml) pins `postgres:15-alpine` and declares a persistent `postgres_data` volume. This is the repository's stated local Compose target, not evidence that a running database exists.
- **Version decision:** The integration suite passed on PostgreSQL 16; Compose pins PostgreSQL 15. Confirm the supported deployment version separately. Do not use `kfms` for Lamp or upgrade the existing `main` cluster as part of this review.
- **Connection status:** The read-only `kfms` inspection is complete and it is classified as unrelated. No existing Lamp application database has been identified.

### Read-only inspection of `kfms`

- **Identity:** Database `kfms`, PostgreSQL 16.14 on Ubuntu, one application schema (`public`).
- **Inventory:** 34 tables, 5 sequences, 376 columns, 81 constraints (34 primary keys and 47 foreign keys), and 47 indexes. No views were listed. The table inventory includes `Client`, `Property`, `Building`, `Room`, `Asset`, `MaintenanceJob`, `WorkOrder`, `Contractor`, `Invoice`, `Quotation`, `User`, `RefreshToken`, and `_prisma_migrations`.
- **Relationships:** The schema models facilities operations, including clients and properties, buildings/rooms/assets, maintenance jobs, work orders, contractors, quotations, and invoices. For example, `MaintenanceJob` references client/property/building/room/asset/user records; `WorkOrder` references jobs/projects/quotations; `RefreshToken` references `User`.
- **Migration history:** `public."__EFMigrationsHistory"` is absent. A Prisma `_prisma_migrations` table exists; its contents were not read because only EF migration identifiers were in scope. Therefore no EF migration IDs can be established for `kfms`.
- **Lamp compatibility:** All checked Lamp tables are missing: `AspNetUsers`, `curriculum_subject_records`, `identity_roles`, `tutor_applications`, `learner_subject_enrollments`, `security_audit_events`, `tutor_learner_invitations`, `tutor_learner_assignments`, `classroom_sessions`, and `classroom_participants`. The existing `User`/`RefreshToken` tables do not satisfy the EF model's named tables and relationships.
- **Access/safety:** Inspection used a temporary `NOSUPERUSER`, non-creating role with loopback TCP and a read-only transaction. Since the EF history table was absent, it had no application-table `SELECT` privilege. The temporary role and its `CONNECT` grant were removed; the `main` cluster was stopped. No application rows were queried.
- **Recommendation: `UNRELATED DATABASE`.** Do not apply Lamp migrations to `kfms` or repurpose it. Its schema is structurally incompatible with the current Lamp EF migration chain.

### Application configuration

- [`backend/Program.cs`](./backend/Program.cs) requires `DATABASE_URL` or `ConnectionStrings__DefaultConnection`; [`backend/Extensions/DatabaseConnectionString.cs`](./backend/Extensions/DatabaseConnectionString.cs) accepts a PostgreSQL URL or a standard Npgsql connection string.
- [`backend/Program.cs`](./backend/Program.cs) registers `LampDbContext` with `UseNpgsql`. Npgsql connection pooling uses its default behavior; no explicit pool configuration was found.
- [`backend/appsettings.json`](./backend/appsettings.json) and [`backend/appsettings.Development.json`](./backend/appsettings.Development.json) contain no database connection setting. Environment-based configuration is used, avoiding a committed connection string.
- [`infrastructure/local/docker-compose.yml`](./infrastructure/local/docker-compose.yml) passes `POSTGRES_PASSWORD` through environment configuration. Its health-check command hardcodes the default database/user, and dependent services do not wait on `service_healthy`; those details can become inconsistent when the Compose database/user variables are overridden.
- `APPLY_DATABASE_MIGRATIONS` is required to enable startup migration execution; it is disabled by default and logs that reviewed migrations should be applied through an approved process. If explicitly enabled, relational providers run `MigrateAsync`; non-relational providers run `EnsureCreatedAsync`.
- The anonymous `/` route reports the API as online without checking database connectivity. `/health/live` reports process liveness and `/health/ready` checks database connectivity and reports pending migrations when automatic migration is disabled; liveness alone does not establish database readiness.
- A root-level SQLite file is present in the repository. It was not opened or treated as PostgreSQL, a PostgreSQL backup, or evidence of durable PostgreSQL persistence.

## DbContext and migration inventory

[`backend/Data/LampDbContext.cs`](./backend/Data/LampDbContext.cs) declares 56 explicit application `DbSet` properties in addition to the tables inherited from `IdentityDbContext<LampUser>`.

The migration directory contains these eight migrations, in order:

1. [`20261222132617_IdentityAndOperationalSchema.cs`](./backend/Data/Migrations/20261222132617_IdentityAndOperationalSchema.cs)
2. [`20261222134843_PersistUserProfilePreferences.cs`](./backend/Data/Migrations/20261222134843_PersistUserProfilePreferences.cs)
3. [`20261222175953_AddAccountSecurityTokens.cs`](./backend/Data/Migrations/20261222175953_AddAccountSecurityTokens.cs)
4. [`20261222180332_AddParentLearnerLinks.cs`](./backend/Data/Migrations/20261222180332_AddParentLearnerLinks.cs)
5. [`20261222194428_AddTutorApplications.cs`](./backend/Data/Migrations/20261222194428_AddTutorApplications.cs)
6. [`20261223025817_AddIdentityAndCapsCurriculumSchema.cs`](./backend/Data/Migrations/20261223025817_AddIdentityAndCapsCurriculumSchema.cs)
7. [`20261223071005_AddReliablePlatformEventDeliverySchema.cs`](./backend/Data/Migrations/20261223071005_AddReliablePlatformEventDeliverySchema.cs) — applied to the fresh isolated test database only.
8. [`20261223074827_AddClassroomWorkflowSchema.cs`](./backend/Data/Migrations/20261223074827_AddClassroomWorkflowSchema.cs) — applied to the fresh isolated test database only.

The EF model snapshot and designer files are present. Generating a script from migration `0` produced 52 `CREATE TABLE` operations and no `DROP TABLE` or `DROP COLUMN` operations in its forward path. That script represents a fresh migration chain; it does not prove the actual database has that baseline or that any migration has been applied. Migration `Down` methods do drop tables/columns and would destroy corresponding data if used to roll back.

### Earlier identity/curriculum migration review

The [identity/curriculum migration](./backend/Data/Migrations/20261223025817_AddIdentityAndCapsCurriculumSchema.cs) combines identity, organisational, security, and CAPS schema/data changes. Its forward SQL adds columns and tables, inserts seed data, creates indexes, and adds foreign keys. It was applied only as part of the full migration chain on the fresh isolated test database; no SQL was executed against an existing database.

**Blocking data risks for a populated database:**

1. `AspNetUsers.AccountNumber` is added `NOT NULL DEFAULT ''`, then receives a unique index. With two or more existing users, the common empty default collides; even a single existing user would receive a non-authoritative blank account number.
2. `refresh_tokens.SessionId` is added `NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000'`. The migration creates `user_sessions` empty and subsequently adds a restrictive foreign key. Existing refresh-token rows will reference no session and fail the constraint unless valid sessions are deliberately backfilled.
3. New foreign keys from existing refresh/security-token rows to users and role assignments can fail if legacy references are orphaned or do not map to the new role-assignment model.
4. The earlier profile-preferences migration also populates existing users' non-null `Curriculum` and `PreferredLanguage` columns with empty strings. Whether that is acceptable for the actual data is unknown.
5. The migration history of any target database is unknown. A script from `0` is not suitable for blindly applying to a database with existing tables or a different baseline.

The migration's `Down` method drops many new identity, organisational, and curriculum tables and removes account/token columns. It must not be used as a recovery strategy on a populated database.

### Keep or split the migration

The current pending migration mixes identity/security/organisation and curriculum work. Whether it has been applied anywhere is unknown. Do **not** rewrite or split it until every target's migration history has been checked and the owner confirms it is unpublished/unapplied. If it is confirmed not to have been applied to any shared database, review a split before release so identity backfills and curriculum schema/seed data can be deployed and diagnosed independently. If it has been applied anywhere, preserve its history and use a forward corrective migration instead.

## Proposed SQL review procedure

Run these **read-only checks only against an owner-approved, isolated restore**, after confirming the actual schema and table names. The statements below do not contain backfill policy and do not apply schema changes.

```sql
SELECT version(), current_database(), current_user;

SELECT "MigrationId"
FROM "__EFMigrationsHistory"
ORDER BY "MigrationId";

SELECT count(*) AS user_count FROM "AspNetUsers";
SELECT count(*) AS refresh_token_count FROM refresh_tokens;
SELECT count(*) AS security_token_count FROM account_security_tokens;

SELECT count(*) AS orphan_refresh_tokens
FROM refresh_tokens AS rt
LEFT JOIN "AspNetUsers" AS u ON u."Id" = rt."UserId"
WHERE u."Id" IS NULL;

SELECT count(*) AS orphan_security_tokens
FROM account_security_tokens AS st
LEFT JOIN "AspNetUsers" AS u ON u."Id" = st."UserId"
WHERE u."Id" IS NULL;
```

If the database has the columns already, also check `AccountNumber` nulls/duplicates and whether existing session/role relationships can be mapped. Do not select or publish personal data in the report.

**Candidate migration shape only; not executable as-is and not approved for application:**

```sql
-- On an isolated restored clone only:
-- 1. Add new required identity/token columns as nullable.
ALTER TABLE "AspNetUsers" ADD COLUMN "AccountNumber" varchar(40);
ALTER TABLE "AspNetUsers" ADD COLUMN "AccountStatus" varchar(32);
ALTER TABLE refresh_tokens ADD COLUMN "SessionId" uuid;

-- 2. Backfill with an owner-approved, deterministic account-number/status policy.
--    Map legacy refresh tokens to deliberately created sessions, or revoke them
--    according to an approved token-compatibility policy. Do not invent values.

-- 3. Validate that all required fields are populated, AccountNumber is unique,
--    and every token reference has a valid target before adding constraints.

-- 4. Only after validation, make columns NOT NULL and add unique indexes/FKs.
```

No values, policy, account-number format, or token revocation behavior should be guessed. The appropriate backfill is a required design decision before writing a corrective migration. Compare generated SQL on the restored clone and review locks, indexes, constraints, and duration before obtaining explicit approval for any target migration.

## Schema and persistence coverage

### Implemented or partially implemented in the inspected source

- **Identity/security:** ASP.NET Identity users/roles, custom role assignments/permissions, sessions, refresh/security tokens, and security audit events are represented. Separate persisted MFA-method/recovery-code lifecycle tables were not identified.
- **Organisations:** Organisation types/relationships, districts, institutions, memberships, units, departments, resource assignments, and membership history are represented.
- **Curriculum:** Subject records, policy rules, learning nodes, assessment requirements, institution offerings, official learner enrolments, and additional interests are represented. CAPS seed rows remain pending verification and not approved for official selection. The data is not a fully normalized hierarchy of separate country, education-system, version, phase, grade, language-pathway, topic, and assessment-standard tables.
- **Durable service paths:** EF-backed use was found for user registration/authentication, role assignment, parent/learner links, tutor applications/reviews, security audit, curriculum catalogue/enrolment, and platform outbox/inbox/notifications. AI-budget service methods accept an optional `LampDbContext`, but production request-to-database wiring was not established by this inspection.

### Missing or not demonstrated as authoritative relational persistence

- **Learning:** Tutor conversations, learning evidence, mastery, study plans, homework, practice/question papers, assessment attempts/marking, and academic reports.
- **Digital Library:** Relational book/publisher/licensing catalogue, curriculum/topic mappings, rental records, durable entitlements, reading progress, bookmarks/notes, and secure reading sessions.
- **Teaching/collaboration:** Durable timetables/scheduling, attendance, study groups/rooms, collaborative activity, and tutor compensation records.
- **Commercial/finance:** Durable subscriptions, orders, payment/provider and webhook records, refunds, invoices/receipts, wallets, immutable financial ledger, and reconciliation. Existing payment DTOs/services do not by themselves establish persistence.
- **Competitions/intelligence:** Durable competition/challenge definitions, participation, matchmaking, leaderboards, achievements, and academic analytics.

These are gaps in the inspected EF model/persistence paths, not proof that no other external service stores equivalent data. No placeholder tables were added.

## Test and verification results

- **Build / migration generation — `VERIFIED_BY_BUILD`:** `dotnet ef migrations script 0` succeeded and generated SQL from source using a dummy design-time connection string. The command did not connect to that address.
- **Curriculum unit harness — `VERIFIED_BY_UNIT_TEST`:** `dotnet run --project backend/LampOfWisdom.Backend.csproj --no-restore -- --test-curriculum-catalogue` exited successfully. The test implementation in [`backend/Tests/CurriculumCatalogueTests.cs`](./backend/Tests/CurriculumCatalogueTests.cs) uses EF Core InMemory.
- **Existing purported PostgreSQL tests — not PostgreSQL integration evidence:** `AiPostgresAuthoritativeTests`, `AiPostgresDistributedTests`, `AiHardeningTests`, `TutorApplicationWorkflowTests`, and curriculum tests use `UseInMemoryDatabase`/`EnsureCreated`.
- **Fresh PostgreSQL migration/schema/concurrency/rollback checks — `VERIFIED_BY_POSTGRESQL_TEST`:** migrations applied successfully and the classroom integration suite passed on the isolated test database. This was not a restored copy of an existing database.
- **Existing-database compatibility — `BLOCKED`:** `kfms` was inspected metadata-only and classified as unrelated. No actual Lamp application database was identified, so no claim is made about an existing Lamp database's migration history or schema compatibility.
- **LiveKit server connectivity and real participant joining — `BLOCKED`:** credentials and a running server were unavailable; connectivity checks were skipped.
- **Backup/restore and restart tests — `BLOCKED`:** no owner-approved backup or isolated restored database was provided or verified.
- **Payment collection, tutor payout, and production email:** not enabled or changed.

## Exact files modified in this task

- [`LAMP_OF_WISDOM_POSTGRESQL_DATABASE_ESTABLISHMENT_AND_MIGRATION_REPORT.md`](./LAMP_OF_WISDOM_POSTGRESQL_DATABASE_ESTABLISHMENT_AND_MIGRATION_REPORT.md) — this report.
- [`backend/Program.cs`](./backend/Program.cs) — added Npgsql retry/command-timeout configuration and anonymous liveness/readiness endpoints that expose database reachability and migration status only.
- [`infrastructure/local/docker-compose.yml`](./infrastructure/local/docker-compose.yml) — made PostgreSQL readiness govern dependent local service startup and made the database health check use the configured database/user variables.
- [`.env.example`](./.env.example) — added a guarded placeholder for an optional isolated PostgreSQL integration-test database URL.
- [`backend/Tests/ClassroomPostgresIntegrationTests.cs`](./backend/Tests/ClassroomPostgresIntegrationTests.cs) — verified expected PostgreSQL schema, concurrency, capacity, revocation, and rollback behavior; the `AspNetUsers` primary-key assertion now matches PostgreSQL's quoted identifier output.

No migration was applied to an existing/shared database. The current migration chain was applied only to the newly initialized `classroomtest` cluster's empty, isolated database; no existing database, migration history, or user data was changed. No commit or push was made during this task.

## Post-remediation verification

- `dotnet build backend/LampOfWisdom.Backend.csproj --no-restore` succeeded after the database diagnostics changes. The build reported six existing async-method warnings in `AiCostGovernanceService`; no build error remains.
- `dotnet run --project backend/LampOfWisdom.Backend.csproj --no-build -- --test-curriculum-catalogue` completed successfully. This is a custom InMemory/POCO test harness, not PostgreSQL evidence.
- Static EF migration SQL was regenerated to `lamp_migrations_from_zero.sql` in the session artifact directory using a dummy design-time connection string. The 614,791-byte script was generated without opening a database connection.
- The backend was started locally with an intentionally unreachable dummy PostgreSQL target. `/health/live` returned HTTP 200 and `/health/ready` returned HTTP 503 with `database: unreachable`; this verified the endpoint behavior without starting or modifying PostgreSQL.
- The existing WSL `main` cluster was briefly started with its stored all-interface listener for database-name inventory, then stopped after the bind/authentication settings were observed. It was started again with a loopback-only runtime override for the authorized read-only `kfms` inspection and stopped afterward. No configuration was persisted; the temporary role and `CONNECT` grant were removed. The separate `classroomtest` cluster is online and loopback-only.
- All current migrations applied to the new test database. `ClassroomPostgresIntegrationTests` passed all eight checks: schema, concurrent acceptance, capacity, duplicate admission, token claims, revocation serialization, concurrent session transitions, and transactional rollback.
- `LiveKitIntegrationTests` passed all 10 configured local/token checks; its two tests requiring configured credentials and a reachable server were skipped. No real participant join was tested. The frontend self-test now reports PostgreSQL/LiveKit admission as unexecuted until an authenticated persisted session and configured LiveKit test project are available.
- Docker remained stopped.

## Reliable event delivery and operations — isolated-test status

The following implementation is present in source. Its schema migration was applied only to the isolated fresh test database; event-dispatch behavior is not yet verified against PostgreSQL:

- Event producers use a scoped broker and the same `LampDbContext` as their business writes, so `SaveChanges` can persist those records and their outbox event together.
- The dispatcher includes PostgreSQL `FOR UPDATE SKIP LOCKED` claiming, worker leases and renewal, retry/backoff, aggregate ordering when a sequence is supplied, and consumer-specific inbox receipts. Database consumers run with the receipt in the same transaction; external consumers must honor the event ID as their idempotency key.
- Platform-owner operations expose queue summaries, dead letters, and audited retry controls without returning event payloads. The System Health UI uses live readiness and queue endpoints rather than fabricated readings.
- The additive migration `20261223071005_AddReliablePlatformEventDeliverySchema` backfills the new status from the existing `Processed` flag and adds dispatch/delivery indexes and state constraints. Static SQL generation succeeded; the forward script contains no `DROP TABLE`, `DROP COLUMN`, or `DROP INDEX` operations. It was applied to the isolated fresh test database only.
- Event dispatch remains disabled by default in [`backend/appsettings.json`](./backend/appsettings.json), and no event consumers are registered. No notification delivery worker/provider exists; persisted notifications remain explicitly pending.

**Verification completed:** backend build and existing reported harnesses passed; frontend production build and ESLint passed; `dotnet ef migrations has-pending-model-changes` reported no model/snapshot drift. All current migrations applied successfully to a fresh isolated PostgreSQL 16 database, and the classroom PostgreSQL suite passed. SQL for the migrations was also generated and inspected locally.

**Still unverified or blocked:** compatibility with any existing database; SQL claim/lease and multi-worker event-dispatch behavior; transient database retry behavior; real consumer idempotency; notification delivery; end-to-end operations UI behavior; backup/restore; load and resilience. Event dispatch remains disabled until the migration is approved for the target and real consumers are registered and tested.

## Required approvals and next safe steps

1. Do not use `kfms` for Lamp; it is structurally unrelated. Identify the actual Lamp application database and its owner.
2. Confirm the target PostgreSQL version and inspect the actual Lamp database's schema and migration history read-only before any migration planning.
3. Obtain an owner-approved full backup, verify it, restore it into an isolated database, and verify representative tables/records and counts.
4. On that restored clone, run the read-only preflight SQL, generate/review a script from the database's actual migration state, and agree on account-number/status and legacy-session/token backfill behavior.
5. Obtain explicit owner approval for the reviewed migration. Keep startup migration disabled.
6. Configure an isolated LiveKit test server/project and run API-connectivity and actual-participant-join tests. Do not paste credentials into chat.
7. Run backup/restore, application-restart, load, and resilience tests before making production-readiness claims.
8. Implement and verify the missing domain persistence paths before claiming the complete enterprise database architecture is operational.
