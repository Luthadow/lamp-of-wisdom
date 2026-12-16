# Lamp of Wisdom™ — Tutor Compensation Backend & Ledger Report

## 1. Executive Compensation Architecture
This report documents the backend calculation, eligibility verification, idempotency protection, and PostgreSQL ledger persistence for tutor earnings.

## 2. Server-Side Execution & Eligibility Rules
- **Execution Chain**: `API POST /api/v1/tutor/accrue-compensation` $\rightarrow$ `TutorCompensationController` $\rightarrow$ `TutorCompensationService.AccrueEarningsAsync` $\rightarrow$ PostgreSQL `TutorCompensationLedger`.
- **Attendance Eligibility Threshold**: 60-minute classes require at least **30 cumulative minutes of verified learner attendance**.
- **Tutor Rating Rates**:
  - **Standard**: R6.00 per eligible attendee ($< 4.50$ rating or $< 20$ reviews).
  - **Advanced**: R7.00 per eligible attendee ($4.50 - 4.79$ rating and $\ge 20$ reviews).
  - **Elite**: R8.00 per eligible attendee ($4.80 - 5.00$ rating and $\ge 20$ reviews).
- **Idempotency Protection**: Unique database constraint on `IdempotencyKey`. Duplicate requests return the existing ledger record without double-accrual.
- **Payout Controls**: Tutor payout execution remains strictly **BLOCKED** server-side (`tutorPayoutActivation = false`).
