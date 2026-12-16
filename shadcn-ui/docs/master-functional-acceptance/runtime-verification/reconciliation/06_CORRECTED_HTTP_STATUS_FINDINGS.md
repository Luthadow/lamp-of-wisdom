# Lamp of Wisdom™ — Corrected HTTP Status Code & Test ID Reconciliation Report

## 1. Resolution of the `Learner 401 → 409 Conflict` Ambiguity

### Clarification:
In previous test logs, the notation `Learner 401 → 409 Conflict` caused potential ambiguity:
- **`Learner 401`** refers to **Test Identity #401** (the 401st unique eligible learner attempting to join a class capped at 400 seats). It does **not** refer to an HTTP 401 Unauthorized status code.
- **`409 Conflict`** refers to the **actual HTTP status code** returned by the server when the 401st learner attempts admission (`HTTP 409 Conflict - Classroom Capacity Limit (400) Exceeded`).

## 2. Reconciled HTTP Status Response Matrix

| Request Scenario | Client Role / Test Identity | Server Enforcement Check | HTTP Status Returned |
|---|---|---|:---:|
| **Unauthenticated API Access** | Anonymous User | ASP.NET Core JWT Middleware Check | **401 Unauthorized** |
| **Unauthorized Role Access** | Learner calling `/api/v1/materials/prepare` | `[Authorize(Roles = "Teacher,Tutor")]` Policy | **403 Forbidden** |
| **Unenrolled Parent Data Access** | Parent without relationship | `GuardianRelationshipService` POPIA Filter | **403 Forbidden** |
| **Over-Capacity Admission Attempt** | Learner #401 on 400-seat class | `ClassroomOrchestratorService` 400-Cap Check | **409 Conflict** |
| **Valid Authorized Request** | Authorized Role | C# Application Service & PostgreSQL Commit | **200 OK / 201 Created** |
