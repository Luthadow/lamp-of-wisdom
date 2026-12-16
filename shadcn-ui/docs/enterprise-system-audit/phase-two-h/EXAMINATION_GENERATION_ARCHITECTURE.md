# Lamp of Wisdom™ — Examination Generation Architecture

## 1. System Component Design
The Phase II-H AI Question Generator architecture extends existing platform services without duplicating engines:

```
+-----------------------------------------------------------------------------------+
|                            TEACHER STUDIO UI WORKSPACE                            |
|                     [QuestionPaperGenerator.tsx (React Web)]                      |
+-----------------------------------------------------------------------------------+
                                          |
                                          v
+-----------------------------------------------------------------------------------+
|                            EXAMINATION INTELLIGENCE                               |
|                  [examinationIntelligence.ts / questionGenerator.ts]              |
|  - 50/100/150-Mark Blueprint Balancing     - Visual SVG Diagram Generator        |
|  - SymPy Math Equivalence Verification     - Multi-Signal Duplicate QA            |
|  - Step-by-step Memorandum Verification    - Teacher Approval Workflow            |
+-----------------------------------------------------------------------------------+
                 |                                                |
                 v                                                v
+-----------------------------------+          +------------------------------------+
|       AI COST & ENTITLEMENT       |          |      LEARNER MASTERY ENGINE        |
|       [aiCostEngine.ts]           |          |      [learnerMasteryEngine.ts]    |
| - Token usage recording in ZAR    |          | - Ingests assessment evidence      |
| - Entitlement access check        |          | - Updates 4-stage mastery levels   |
+-----------------------------------+          +------------------------------------+
```

## 2. State Workflow Lifecycle
1. `DRAFT`: AI paper generated based on blueprint configuration.
2. `TECHNICAL_VALIDATION`: Mark totals, section balancing, and SymPy math verified automatically.
3. `ACADEMIC_MODERATION`: Paper presented to authorised teacher for review, editing, or section regeneration.
4. `APPROVED`: Human teacher explicitly approves assessment paper.
5. `PUBLISHED`: Assessment paper available for learner universe assignments and timed practice.
