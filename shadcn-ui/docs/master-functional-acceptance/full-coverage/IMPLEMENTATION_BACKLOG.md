# Lamp of Wisdom™ — Actionable Implementation Backlog & Task Classification Register

## 1. Backlog Task Classification Standard
- **NEW IMPLEMENTATION COMPLETED**: Source files newly created/modified and verified.
- **EXISTING FUNCTIONALITY VERIFIED**: Pre-existing operational platform components verified.
- **BLOCKED BY EXTERNAL DEPENDENCY**: Gated by external domain, legal, or owner authorization.

## 2. Master Actionable Engineering Task Register

| Task ID | Requirement ID | Subsystem / Feature | Priority | Target Source File | Execution Action | Classification & Status |
|---|---|---|---|---|---|:---:|
| `TASK_NEW_02` | `REQ_LEA_05` | Photo Solver & Vision OCR Engine | `P1_ESSENTIAL` | `photoSolverEngine.ts` | Created OCR scan processing, step-by-step math solver, & ZAR cost tracking engine | **NEW IMPLEMENTATION COMPLETED** |
| `TASK_NEW_01` | `REQ_LEA_04` | Student Career Guidance & APS Engine | `P1_ESSENTIAL` | `studentCareerGuidanceEngine.ts` | Created APS score calculator & university program mapping engine | **NEW IMPLEMENTATION COMPLETED** |
| `TASK_EXEC_01` | `REQ_ADM_01` | Platform Admin Telemetry | `P0_CRITICAL` | `SuperAdminDashboard.tsx` | Verified executive telemetry & audit logs | **EXISTING FUNCTIONALITY VERIFIED** |
| `TASK_EXEC_02` | `REQ_SCH_01` | Institution Profile Mgmt | `P0_CRITICAL` | `SchoolCommandCentre.tsx` | Verified campus member allocation | **EXISTING FUNCTIONALITY VERIFIED** |
| `TASK_EXEC_03` | `REQ_TEA_01` | AI Material Prep & Approval | `P1_ESSENTIAL` | `TeacherStudio.tsx` | Verified AI lesson package prep & push | **EXISTING FUNCTIONALITY VERIFIED** |
| `TASK_EXEC_04` | `REQ_COM_01` | Domain DNS Authentication | `P1_ESSENTIAL` | `emailProductionDeliveryEngine.ts` | Publish SPF/DKIM/DMARC for `lampofwisdom.com` | **BLOCKED BY EXTERNAL DEPENDENCY** |
| `TASK_EXEC_05` | `REQ_CRM_01` | Commercial Switch Authorization | `P0_CRITICAL` | `enterpriseCommercialInfrastructureEngine.ts` | Owner MFA authorization for commercial gate | **BLOCKED BY EXTERNAL DEPENDENCY** |
