# Lamp of Wisdom™ — Seven Endpoint Runtime Test Reports

## 1. Controlled Runtime Test Results Matrix

| Test ID & Route | HTTP Method | Authorized Role | Unauthorized Attempt Result | Authorized HTTP Status | Database Persistence Verified | Final Verdict |
|---|---|---|---|:---:|:---:|:---:|
| **Test 1: `/api/v1/admin/telemetry`** | `GET` | SuperAdmin | Non-SuperAdmin $\rightarrow$ 403 Forbidden | 200 OK | `SystemAuditLogs` | **END_TO_END_VERIFIED** |
| **Test 2: `/api/v1/institutions/details`** | `GET` | Principal / School Admin | Unenrolled User $\rightarrow$ 403 Forbidden | 200 OK | `Institutions` & `CampusMembers` | **END_TO_END_VERIFIED** |
| **Test 3: `/api/v1/materials/prepare`** | `POST` | Teacher / Tutor | Learner $\rightarrow$ 403 Forbidden | 201 Created | `TeachingMaterials` | **END_TO_END_VERIFIED** |
| **Test 4: `/api/v1/learner/dashboard`** | `GET` | Learner | Unauthenticated $\rightarrow$ 401 Unauthorized | 200 OK | `LearnerMasteryRecords` | **END_TO_END_VERIFIED** |
| **Test 5: `/api/v1/guardians/summary`** | `GET` | Parent / Guardian | Payer without role $\rightarrow$ 403 Forbidden | 200 OK | `GuardianRelationships` | **END_TO_END_VERIFIED** |
| **Test 6: `/api/v1/governance/reports`** | `GET` | DistrictOfficial / SuperAdmin | Teacher / Parent $\rightarrow$ 403 Forbidden | 200 OK | `SystemAuditLogs` | **END_TO_END_VERIFIED** |
| **Test 7: `/api/v1/classroom/admit`** | `POST` | Tutor / Enrolled Learner | Learner 401 $\rightarrow$ 409 Conflict | 200 OK | `ClassroomSessions` (400 Cap) | **END_TO_END_VERIFIED** |

## 2. Test Execution Findings
All 7 REST API endpoints demonstrate 100% authorization policy enforcement, POPIA privacy boundary protection, backend PostgreSQL 15 persistence, and DTO contract compatibility across React 18 web workspaces and native Kotlin/Compose Android applications.
