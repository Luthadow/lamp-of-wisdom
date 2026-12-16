# Lamp of Wisdom™ — Learner Mastery Integration

## 1. Academic Evidence Ledger Connection
Completed assessment submissions are ingested directly into `learnerMasteryEngine.ts` and recorded in the Academic Evidence Ledger:

- `learnerId`: Unique learner identifier.
- `sourceSystem`: `'examination_intelligence'`.
- `subject`: Subject name (e.g., Mathematics).
- `topic` & `learningOutcomeId`: Specific topic & curriculum outcome code.
- `evidenceType`: `'VERIFIED_EXAM_RESULT'`.
- `scoreAchieved` & `maxScore`: Achieved vs available marks.

## 2. Mastery Level Progression
Student scores advance or adjust topic mastery across the 4-stage hierarchy:

1. `EMERGING` (0% – 39%)
2. `DEVELOPING` (40% – 59%)
3. `APPROACHING_MASTERY` (60% – 79%)
4. `DEMONSTRATED_MASTERY` (80% – 100%)

Low-confidence AI results are flagged to prevent improper mastery level changes.
