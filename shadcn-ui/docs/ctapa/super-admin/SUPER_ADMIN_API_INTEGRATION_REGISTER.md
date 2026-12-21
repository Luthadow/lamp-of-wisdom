# Lamp of Wisdom™ — Super Admin API Integration Register

## 1. Authoritative Backend Endpoints (`SuperAdminEnterpriseController.cs`)
- `GET /api/v1/admin/health`: Returns live authoritative subsystem health telemetry.
- `POST /api/v1/admin/preflight`: Executes real pre-flight diagnostics across backend, database, LiveKit SFU, OpenAI, and PayFast.
- `GET /api/v1/admin/launch-gate`: Returns launch gate status and switch states.
- `POST /api/v1/admin/launch-gate/signoff`: Records server-authoritative owner sign-off on launch requirements.
- `POST /api/v1/admin/execute-action`: Executes certified enterprise executive actions (Sync, Integrity Verify, Audit).
- `GET /api/v1/admin/audit-logs`: Retrieves immutable server-side audit records from PostgreSQL ledger.
