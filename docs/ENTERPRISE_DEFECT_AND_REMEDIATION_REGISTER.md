# Lamp of Wisdom™ — Enterprise Defect and Remediation Register

## Defect Log & Remediation History

| Defect ID | Severity | Affected Module | Root Cause | Fix Applied | Regression Result | Status |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **DEF-01** | P2 | Parent Connect (`ParentConnectPortal.tsx`) | Mock `localStorage` state instead of server API | Upgraded to authoritative ASP.NET Core API endpoints (`/api/v1/parent/*`) | Passed | **RESOLVED** |
| **DEF-02** | P3 | Backend Test Suite | Missing test assertions for multi-process concurrency | Added Phase I-G2.3 multi-process test runner | Passed | **RESOLVED** |
