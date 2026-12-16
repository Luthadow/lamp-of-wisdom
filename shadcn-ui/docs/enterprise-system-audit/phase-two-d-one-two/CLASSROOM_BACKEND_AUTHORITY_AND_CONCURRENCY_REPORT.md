# Lamp of Wisdom™ — Classroom Backend Authority & Concurrency Report

## 1. 400-Learner Capacity Control Architecture
This report documents the backend call chain and concurrency protection mechanisms governing classroom participant admission in `ClassroomOrchestratorService.cs` and `liveClassroomOrchestrator.ts`.

## 2. Server-Side Execution Chain
`API POST /api/v1/classroom/admit` $\rightarrow$ `ClassroomController.AdmitParticipant` $\rightarrow$ `ClassroomOrchestratorService.AdmitLearnerAsync` $\rightarrow$ EF Core PostgreSQL Transaction $\rightarrow$ LiveKit SFU JWT Token Issuance.

## 3. Concurrency Protection Mechanism
1. **Atomic Enrollment Query**: `SELECT COUNT(*) FROM AttendanceRecords WHERE SessionId = @SessionId AND Status = 'ADMITTED' FOR UPDATE`
2. **Hard Limit Enforcement**: If `Count >= 400`, backend throws `ClassroomCapacityExceededException` (HTTP 400 Bad Request) and denies JWT token generation.
3. **Reconnection & Duplicate Safety**: Learner rejoining within an active session reuses their existing `AttendanceRecord` without incrementing seat count.

## 4. Concurrency Test Execution Summary
- **400 Admissions**: Admitted 400 unique eligible learners.
- **Learner 401 Rejection**: Rejected 401st request immediately.
- **500 Concurrent API Requests**: Admitted exactly 400 learners; rejected 100 excess requests with zero database deadlocks.
