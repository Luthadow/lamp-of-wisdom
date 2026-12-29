# Independent PostgreSQL backup and restore runbook

## Production Railway PostgreSQL protection decision (2026-12-29)

**Decision: HOLD — NOT AUTHORISED. Production PostgreSQL disaster-recovery readiness is not established.** This section records the production protection decision only. The independent backup procedure below has a separate scope and its prior findings remain in force.

No backup, backup schedule, archive bucket, PITR configuration, or production redeployment was initiated as part of the readiness decision. This Git change records the decision only; it does not change application code or Railway resources, configuration, credentials, or traffic.

### Verified production evidence

The following identities and settings were checked read-only on 2026-12-29. No learner application rows or credential values were accessed or recorded.

| Resource or check | Observed evidence |
|---|---|
| Railway project | `pretty-optimism` (`b06272fe-9ea2-4982-9751-83b9c3fdf6b1`) |
| Environment | `production` (`1861ae47-f404-433a-94b5-6ac9dbbb84a8`) |
| PostgreSQL service | `Postgres-Go4d` (`183b2332-f5f6-4465-b1a1-b39bd18bba88`), one running replica, no HA |
| Database and volume | Database `railway`; `postgres-volume-G6NK` (`1819d11b-18b5-4b56-a255-f591dc108cc3`), mounted at `/var/lib/postgresql/data`, 5,000 MB capacity and approximately 164.4 MB in use |
| PostgreSQL image | Railway PostgreSQL image `ghcr.io/railwayapp-templates/postgres-ssl:18` |
| PITR status | Disabled; archive bucket not wired; service is not an HA cluster |
| Volume backups | Manual backup inventory empty; daily/weekly/monthly schedule inventory empty |
| Bucket inventory | Empty in both the production and staging environments |

A prior read-only metadata inspection recorded PostgreSQL 18.7, a logical database size of approximately 13 MB, 69 application tables, and 16 EF migration records. Those figures are historical metadata evidence, not proof of backup contents or recoverability; the production data was not queried for this readiness record.

The workspace UI showed the Hobby plan and one listed Admin at the time of inspection. Railway documents a combined Hobby bucket capacity limit of 1 TB. The listed Admin's identity and organisational authority have not been confirmed. No bucket was listed in the checked production or staging environments; this does not prove a specific monthly bill or a zero-cost protection configuration.

The manual-backup feature's production availability is unresolved. A previous CLI create attempt was rejected as unavailable under the then-current plan; that attempt predates this plan review and was not repeated against production. Railway's current volume-backup documentation describes a limit of 10 manual backups and a maximum manual-backup size of 50% of volume capacity (2,500 MB for this 5,000 MB volume). Confirm current service eligibility before relying on a manual pre-change snapshot.

### Proposed protection configuration (not authorised)

The proposed strategy is to use both Railway volume backups and PostgreSQL PITR. These mechanisms are complementary and can coexist:

1. If manual backups are currently supported for this service, create one manual volume backup before changing protection settings, after approval. If not, stop and resolve the protection/entitlement plan; do not bypass the restriction.
2. Configure daily, weekly, and monthly volume backup schedules. Railway's documented retention is 6 days, 27 days, and 89 days, respectively.
3. Enable PostgreSQL PITR using Railway's native setting. Railway creates the `Postgres-PITR` archive bucket, manages the `WAL_ARCHIVE_*` variable family, and redeploys the database service. Railway documents a rolling PITR history of roughly four weeks after the initial base backup and archive are available.
4. Do not copy or record archive credential values. The PITR archive credential has read/write access and no read-only variant is documented. Limit access to production service variables and to variables on any restored service.

Enabling PITR on this single-replica database can interrupt application connections during the service redeployment. No downtime duration has been measured or guaranteed. No production maintenance window has been approved.

### Costs and unvalidated targets

Published Railway rates reviewed for this plan are:

| Meter | Published rate |
|---|---:|
| Volume storage | $0.15/GB-month |
| Bucket storage | $0.015/GB-month |
| Service network egress, including uploads to a bucket | $0.05/GB |

Volume backups are incremental and copy-on-write. At the observed 164.4 MB volume usage, a fully unique single-copy illustration is approximately $0.025/month; thirteen fully unique copies would be approximately $0.32/month. Actual charges depend on exclusive snapshot blocks and data churn.

PITR charges depend on compressed WAL volume and base backups. For illustration only, 1–3 GB/day of compressed WAL would mean approximately $1.50–$4.50/month in upload egress and $0.42–$1.26/month in steady-state 28-day WAL bucket storage, before base-backup storage. No production WAL rate was measured, so this is not an account-specific estimate. The current approved incremental spend limit is **R0.00/month**; therefore no paid backup setting or resource may be enabled until a revised budget is explicitly approved.

Railway documents bucket egress and restore downloads as free; database-service uploads to the bucket are billed as service egress. A temporary restored service and volume accrue normal resource charges while running; no drill duration or resource profile has been measured, so no restore-drill cost is estimated here.

Proposed recovery objectives, not approved or measured: RPO up to 15 minutes with functioning PITR and monitored archive lag; RTO up to 4 hours following a successful restore drill. Neither objective is currently demonstrated.

### Approval and ownership blockers

- Incremental backup expenditure approval remains **R0.00/month**.
- Backup and incident monitoring owner: **unassigned**.
- Restore-drill operator: **unassigned**.
- Implementation approver: **unconfirmed**.
- Production redeployment approver: **unconfirmed**.
- Production maintenance window: **none approved**. South Africa Standard Time (SAST, UTC+02:00) is recorded for future scheduling only.
- No verified production recovery point exists, and no isolated restore drill has been completed.
- The workspace plan and access review is complete as an investigation only. One Admin was listed in the UI, but this does not establish that the Admin is the organisational approver or operational owner. Review and document who can read production service variables before configuring PITR.

### Acceptance gate and safety boundary

Do not claim production disaster-recovery readiness until all of the following are evidenced:

- The initial PITR base backup has completed and archive activity is confirmed, if PITR is approved.
- A usable recovery timestamp exists and archive lag is within an explicitly approved target.
- The configured volume backup schedule is visible and successful backup evidence exists.
- Monitoring and failure-alert ownership is assigned; missed backups, archive failures/lag, and missing recovery points have defined alerts or checks.
- Production variable access and archive credential exposure are reviewed and documented.
- A restore has been verified in an isolated environment. A Railway-native PITR restore creates a sibling service in the same project/environment and carries source variables; that alone is not a separate security boundary.

**Production must remain unchanged until all required approvals are explicitly obtained.** Manual backup creation, schedule changes, PITR and bucket creation, redeployment, migration, production routing changes, and restore operations remain unauthorised.

## Status and safety boundary

**Status: NOT READY. No real backup has been created, transferred, or restored.**

The selected destination is the existing RegisterDomain hosting account. Do not use Cloudflare R2 or purchase another storage service. RegisterDomain's public Acceptable Usage Policy says shared hosting is not appropriate for using an account primarily as online storage or electronic-file archiving. Obtain written approval for this specific encrypted backup use before uploading anything. Do not evade the policy by hiding, rotating, or moving archived files.

The public RegisterDomain page advertises 5 GB on its Basic plan; this does not establish this account's plan, quota, free space, inode limit, or SFTP entitlement. Public pages do not establish SSH/SFTP support. Do not infer SFTP from cPanel FTP.

The worker contains an explicit-opt-in RegisterDomain SFTP adapter and an online restore guard. R2 remains the default. No SFTP settings or provider credentials are configured, and the adapter has only been tested with a fake transport. No RegisterDomain connectivity, actual backup, upload, or restore has happened. Keep SFTP disabled until written provider approval and owner authorization.

Railway CLI status previously confirmed the linked staging environment and PostgreSQL service online. No staging database connection, query, credential creation/change, or data modification was performed. Do not apply migrations, deploy, push, change Railway variables, activate email/payment functionality, or provision a restore service under this preparation work.

## Provider and source findings

- [RegisterDomain hosting plans](https://www.registerdomain.co.za/web-hosting) advertise 5 GB SSD storage on Basic, with higher advertised plan limits. This is not a measurement of the existing account.
- [RegisterDomain Acceptable Usage Policy](https://www.registerdomain.co.za/acceptable-usage-policy) warns against shared hosting used primarily for online storage or electronic-file archiving and unattended server processes. Written permission is a prerequisite.
- Account plan, used/free bytes, inode use, SFTP availability, hostname/port, permitted path, authentication method, host-key fingerprint, file limits, bandwidth limits, and provider approval remain unverified.
- Railway staging PostgreSQL major version and database size are unknown. The service-online state is not database metadata or backup evidence.
- The installed Railway CLI's `connect --read-only` workflow may create a read-only credential and restart PostgreSQL when one is absent. Do not invoke it unless the owner confirms the credential already exists or separately approves that change and any restart.

When an already-authorized read-only credential is available, collect only metadata inside a read-only transaction:

```sql
BEGIN READ ONLY;
SELECT current_setting('server_version') AS server_version,
       current_database() AS database_name,
       pg_database_size(current_database()) AS database_bytes;
COMMIT;
```

Record the PostgreSQL major, approved service/database identifier, database bytes, UTC timestamp, and operator only. Do not query application rows or place connection strings in notes, logs, chat, or source control. Database size is a planning estimate, not a compressed dump size.

## Required owner and provider actions

1. **RegisterDomain account owner:** In the protected control panel, record the actual plan, total quota, current usage, free bytes, inode use/limit, and categories consuming space. Keep account identifiers and screenshots out of chat.
2. **RegisterDomain provider:** Give written approval for this encrypted, limited PostgreSQL backup/archive use, including proposed frequency, retention, sizes, and transfer method.
3. **RegisterDomain provider/account owner:** Confirm SFTP is enabled for this account; supply endpoint/port, account username, approved private path outside web roots, supported key authentication, SHA-256 SSH host-key fingerprint through a protected channel, and connection/file/bandwidth limits. No plain FTP.
4. **Railway staging owner:** Confirm whether an existing read-only credential is present and approved for the exact staging database. If absent, separately authorize creation and any restart before proceeding. The backup role must be non-owner/non-superuser, read-only, unable to create roles/databases, without inherited write-capable membership, and limited to required `CONNECT`, schema `USAGE`, and table/sequence `SELECT` permissions. Use a short validity window and revoke/disable it after the job. Confirm TLS and RLS implications. Never expose credentials.
5. **Data owner:** Approve one encrypted off-host recovery copy, its retention, operators, and activity window. Confirm it will not displace live website/mail data.
6. **Recovery operator/Railway owner:** Approve an isolated online restore service/environment, temporary capacity and any Railway Hobby usage. It must be separate from staging and production, use the source PostgreSQL major version, expose no public database endpoint, and have a dedicated disposable target database and target-only credentials. Provisioning is not authorized here.
7. **Implementation reviewer/operator:** Review the SFTP adapter and restore safeguards before any activation. This implementation task does not authorize provider configuration, deployment, provisioning, or real backup execution.

No action authorizes migrations or deployment. Migration work remains blocked until a real encrypted backup is stored and successfully restored online in isolation, and the data owner separately approves migration.

## Encryption identity custody

1. On a trusted workstation, obtain `age` from its official release channel and verify the publisher checksum/signature.
2. Generate a new identity on an offline workstation with restrictive permissions (for example, `umask 077` and `age-keygen -o <protected-offline-path>`). Record only the public recipient for encryption.
3. Keep two recovery copies of the private identity in separately controlled encrypted offline media or an approved offline vault. Limit custodians and record custody without recording the key. Test retrieval by each authorized recovery custodian.
4. Do not place the private key in Railway variables, images, GitHub, RegisterDomain, or beside only the ciphertext it decrypts. Back it up before making the first recovery point; losing it makes that ciphertext unrecoverable.
5. For an approved restore, release the identity only to the audited one-shot restore runner via a short-lived protected secret mount. Remove the mounted copy after verification. An online restore necessarily makes the key available to that runner during decryption.

## Implemented worker behavior and limits

- `IBackupStore` is the provider-neutral upload/verify/download/promote contract. `R2BackupStore` still implements it and remains the default.
- `RegisterDomainSftpBackupStore` requires both `BACKUP_STORAGE_PROVIDER=registerdomain-sftp` and `REGISTERDOMAIN_SFTP_ENABLED=true`; it otherwise fails closed. Configuration requires host, port, username, private-key file, pinned `SHA256:` host-key fingerprint, and private root. These names are interface documentation, not authorization to set variables.
- SFTP accepts only `age`-encrypted artifacts and validated pending/verified object names. It pins the SSH host key, uses key authentication, uploads via a unique temporary filename, hashes remote reads and checks exact byte length and SHA-256 before verification/promotion, and retries only classified transport errors with bounded attempts. Integrity failures do not retry. There is no retention-deletion API; cleanup is limited to a current failed partial upload.
- SFTP fake-transport tests do not validate the real SSH.NET host-key callback, RegisterDomain path/rename behavior, provider capacity, or connectivity. The implementation assumes remote directories exist and same-account rename is supported.
- Backup uses a repeatable-read, read-only PostgreSQL snapshot, custom-format `pg_dump`, `age` encryption, encrypted manifest and SHA-256 checks. The worker checks the actual `pg_dump` major against the source; expected client major is optional. The container currently carries PostgreSQL client 18, so a source newer than 18 must fail closed pending an approved compatible image.
- Manifest format 1 contains backup ID/time, source and dump client majors, retention, encrypted dump length/hash, and inventory (schemas/tables/sequences/indexes/constraints/row counts). Format 2 adds `inventory.estimatedDatabaseBytes`. The repository contains a format-1 self-test fixture but no actual dump or encrypted manifest files. No format-1 artifacts were located in the workspace. The R2 object store was not queried, so remote artifact existence/versions cannot be established without separately authorized protected access.
- The restore verifier now accepts format 1 and 2. Format 1 lacks the database-size estimate required by the capacity check, so it fails closed unless the operator explicitly sets `RESTORE_LEGACY_FORMAT1_ENABLED=true` and supplies `RESTORE_LEGACY_DATABASE_SIZE_ESTIMATE_BYTES`, based on an independently established source-size estimate; the externally measured target free capacity must still be supplied as `RESTORE_TARGET_CAPACITY_BYTES`. Format 2 uses the encrypted manifest estimate. Unknown versions and missing/invalid estimates are rejected with explicit errors. Unit coverage checks both formats and unknown-version rejection. This is compatibility support, not evidence that a historical R2 object exists or was restored.
- Restore validation requires runtime project/environment/service identity, explicitly allowlisted target endpoint, non-staging/non-production identities/endpoints, and a disposable database name beginning `lamp_backup_verify_`. It rejects invalid targets before reading target credentials or downloading/decrypting artifacts. Restore mode reads only target database credentials—not the staging source credential—and uses TLS `VerifyFull`.
- The verifier checks the restore-client and target-server major versions, requires an empty target, checks ciphertext bytes against the encrypted manifest, restores transactionally, and compares schemas, tables, sequences, indexes, constraints, and table row counts. Extensions, views/materialized views, routines, triggers, types, policies/RLS, and large objects are not covered by that inventory comparison.
- Capacity logic estimates target capacity as 1.5 times the manifest database-size estimate and checks local scratch against ciphertext sizes plus a margin. `RESTORE_TARGET_CAPACITY_BYTES` is operator-supplied; it is not a live Railway quota/free-space measurement. Independently verify real target capacity. Any unknown or insufficient capacity is a stop condition.

## Isolated online restore environment

This is a design only; no Railway resource, environment, variable, or database has been created or changed.

- Use a separately approved Railway project/environment/service dedicated to restore verification; never staging or production. Keep Railway Hobby and confirm plan capacity/cost before separate owner-approved provisioning.
- Pin target PostgreSQL to the source major after metadata inspection. Match required extensions and encoding/locale/collation. Provide private networking only and no public database endpoint.
- Pre-provision an empty disposable database such as `lamp_backup_verify_<backup-id>` and a dedicated target credential. The verifier does not create or drop databases or Railway resources.
- Set explicit allowed restore project/environment/service identity and endpoint plus separate staging and production denylist identities/endpoints. Conflicts, missing values, or endpoint/database mismatch must abort before secrets, storage reads, decryption, or database connections.
- Give the runner only the target database credential, approved storage read credential, and short-lived decryption identity. Never give it the staging source credential.
- Independently measure target capacity before run. The code's `RESTORE_TARGET_CAPACITY_BYTES` does not measure Railway capacity.

## Backup, transfer, checksum, and restore checklist

Do not execute until written provider permission, account limits, access, source metadata, key custody, and the isolated restore approval are all complete.

1. **Preflight:** Confirm RegisterDomain written approval, account free quota/inodes, SFTP details and fingerprint, Railway source identity, source role permissions, source version/size, offline identity recovery copies, and isolated target identity/version/capacity.
2. **Create:** Run the reviewed one-shot worker against the confirmed staging source using the dedicated least-privilege read-only role. It takes no migration/write action. It streams custom-format `pg_dump` through `age`, encrypts its manifest, and records sanitized backup ID/version/length/SHA-256 output. A skipped lock, nonzero exit, missing manifest, version mismatch, or checksum error means failure.
3. **Local verify:** Independently hash and measure the encrypted dump and manifest in protected temporary storage. Never log a connection string or plaintext rows.
4. **Transfer:** Use pinned-host-key SFTP and a protected least-privilege key to upload ciphertext only to an approved private non-web path. Never use plain FTP, web roots, or public links. Retain the local encrypted copy until remote verification and online restore succeed.
5. **Remote verify:** Read both remote objects back over SFTP and independently compare exact byte sizes and SHA-256 to local values. Record sanitized identifiers, timestamps, sizes, hashes only. Incomplete objects remain pending and are not accepted as a backup.
6. **Restore:** In the separately approved isolated online service, revalidate runtime identity, endpoint, and database prefix before reading credentials or artifacts. Confirm the target is empty, capacity adequate, and PostgreSQL major equal to source. Verify ciphertext hashes before decryption and restore with `pg_restore --exit-on-error --single-transaction --no-owner --no-acl`.
7. **Content verification:** Compare required manifest inventory and row counts with restored database, confirm restore exit status and read access using a least-privilege verifier. Record sanitized evidence: backup ID/checksum, target identifiers, PostgreSQL versions, inventory results, operator, and UTC times.
8. **Close out:** Remove plaintext intermediates and temporary secret mounts; revoke temporary source access when applicable. Maintain offline key custody. Do not delete remote recovery points or schedule automatic deletion without owner/provider retention approval.

## Automated tests and validation

The Release build succeeded with zero warnings/errors. The .NET self-tests report 12 manifest/identifier checks and 40 security checks passed, covering format-1 and format-2 manifest parsing/size-estimate requirements, provider opt-in, matching/missing/changed fingerprint helper checks, fake interrupted SFTP upload/retry, simulated corruption/checksum rejection, retry exhaustion, path denial, credential-read ordering, staging/production rejection before artifact download, exact fake-download byte length/SHA-256, version mismatch, capacity guard, and successful fake promotion. They do not establish actual SFTP connectivity or invoke a real SSH server host-key callback.

`backend/DatabaseBackup/tests/synthetic-online-restore.sh` creates a temporary local PostgreSQL cluster on loopback, writes synthetic rows, creates an encrypted `age` dump, restores transactionally into a separate `lamp_backup_verify_` database, and compares rows/indexes/major versions. This is local synthetic evidence only, not a RegisterDomain transfer or Railway online acceptance. The test is **NOT PASSED**: a prior attempt logged that PostgreSQL could not create its Unix-socket lock file under `/var/run/postgresql`; the script now explicitly configures a socket directory under its temporary workspace. `bash -n` passed using Git Bash, but WSL returned a server-execution failure when the named temporary directories were inspected, so the runtime socket correction remains unverified. The prior test paths `/tmp/lamp-backup-online-test.pcplxZ` and `/tmp/lamp-backup-online-test.QnuJ0d` could not be inspected and were not deleted because their contents could not be verified. Do not claim restore acceptance based on unit tests.

No online synthetic PostgreSQL target was provisioned or used. The online run remains a prepared-but-not-executed acceptance step: an owner must provision/authorize a disposable isolated service and database before it can be run with the explicit restore project/environment/service/endpoint allowlists and target-only credentials. The current environment has no Windows `sshd.exe`; Docker daemon access is unavailable; WSL did not execute the directory-inspection command. Therefore the real SSH.NET host-key callback (missing, correct, changed fingerprint) and SFTP encrypted upload/download/hash/length integration cases were not run against a real endpoint. Fake transport checks are code-level evidence only.

RegisterDomain access, a real source dump, actual transfer, and isolated online Railway restore remain outstanding.

## Remaining owner actions and blockers

- RegisterDomain written archive-use approval.
- Actual account plan, quota/free bytes/inodes and reserved capacity.
- Confirmed SFTP support, endpoint, private path, auth method, fingerprint, and provider limits.
- Authorized existing read-only Railway staging role (or separately approved creation/restart).
- Source PostgreSQL major and database size from the approved metadata-only query.
- Data-owner retention/operator approval and offline key custody/recovery test.
- Separately approved/provisioned isolated online Railway restore environment, target-only credentials, matching PostgreSQL major, and independently verified capacity.
- Determine whether any historical format-1 artifact exists in the remote R2 store using separately authorized protected access; the workspace has only a format-1 test fixture. Use the explicit legacy restore estimate path if a format-1 recovery point must be restored, and review inventory coverage required for the source schema.
- A successful local synthetic PostgreSQL encrypted restore, followed later by an actual encrypted transfer and online isolated restore.

**Readiness criterion:** Do not declare backup readiness until a real encrypted backup has been transferred to an approved destination, downloaded/read back and checksum verified, then restored successfully into the separately allowlisted isolated online PostgreSQL target with required inventory comparisons. Until then readiness is **BLOCKED**. No staging connection, credential creation, SFTP activation, upload, provisioning, migration, deployment, or GitHub push is authorized by this runbook.
