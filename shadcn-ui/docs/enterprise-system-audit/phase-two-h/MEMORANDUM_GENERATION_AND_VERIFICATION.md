# Lamp of Wisdom™ — Memorandum Generation and Verification

## 1. Marking Memorandum Structure
Every generated examination paper includes an independently generated, step-by-step marking memorandum (`MarkingMemorandum`):

- `questionId`: Unique question identifier link.
- `finalAnswer`: Concise, unambiguous final correct answer.
- `stepByStepSolutions`: Array of discrete steps with individual mark allocations (`MarkingStep`).
- `totalMarksAllocated`: Sum of step marks (`SUM(step marks) = question points`).
- `partialCreditRules`: Explicit rules for awarding partial credit.
- `commonMisconceptions`: Pedagogical warnings detailing typical student errors.

## 2. Independent Verification Rules
1. **Mark Sum Consistency**: `SUM(memorandum step marks)` must equal `question.points`.
2. **Answer Equivalence**: SymPy independent verification confirms final answer accuracy.
3. **Partial Credit Transparency**: Clear guidance provided for working steps.
