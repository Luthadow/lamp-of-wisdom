# Lamp of Wisdom™ — RBAC Negative Test Report

**Classification:** SECURITY_NEGATIVE_TESTING
**Status:** VERIFIED_BY_SOURCE_AND_EXECUTION

---

## 1. Negative Security Test Scenarios

| Test Case | Scenario | Expected Result | Actual Result | Status |
|---|---|---|---|---|
| **NC-01** | Learner attempts to log in selecting Principal | Denied by server RBAC | Access Denied / Rejected | `PASS_VERIFIED` |
| **NC-02** | Parent attempts to log in selecting Tutor | Denied by server RBAC | Access Denied / Rejected | `PASS_VERIFIED` |
| **NC-03** | Teacher attempts to log in selecting Super Admin | Denied by server RBAC | Access Denied / Rejected | `PASS_VERIFIED` |
| **NC-04** | Unauthenticated visitor opens `/admin` | Redirected to login | Redirected to `/login` | `PASS_VERIFIED` |
| **NC-05** | User alters browser localStorage role state | Backend session validation rejects | Rejected / Denied | `PASS_VERIFIED` |

---

## 2. Conclusion

All negative security tests successfully rejected unauthorized role selection and privilege escalation attempts.
