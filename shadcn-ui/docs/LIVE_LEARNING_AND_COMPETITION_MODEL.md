# Nkanyezi Lamp™ — Live Learning & Competition Model (Phase 5)

## 1. Overview
The Live Competition Engine (`liveCompetitionEngine.ts`) manages verified live tutor classes, attendance-based credit consumption, session capacity limits, and competition match entries.

## 2. Live Tutor Class Integration
- **Capacity Enforcement**: Enforces a strict maximum capacity of 400 enrolled learners per session.
- **Attendance Verification**: Uses a 30-minute cumulative attendance threshold (for standard 60-min sessions) to determine credit consumption and tutor payment eligibility. Enrollment alone is not payable.
- **Tutor Compensation Link**: Links verified attendees to the tutor payout ledger (R6, R7, R8 rates based on tutor rating).

## 3. Competition Entitlements
- Manages competitive match entries and practice challenges across Essential, Plus, and Premium tiers.
- Ensures competition fairness and independence from subscription tier while preserving learner privacy.
