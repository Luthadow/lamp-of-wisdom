# Independent Learning Intelligence — Existing Engine Assessment and Integrated Architecture

## Executive decision

Do **not** create a parallel mastery or academic-intelligence engine. The repository already contains the beginnings of those concepts:

- `../../../src/lib/learnerMasteryEngine.ts` defines evidence and mastery types and a confidence/status calculation.
- `../../../../backend/Services/AcademicIntelligenceService.cs` exposes academic/profile/assessment-oriented service methods.
- `../../../../backend/Controllers/AcademicController.cs` exposes academic routes.

Those components are not currently an authoritative, connected learning-evidence system. The frontend mastery engine is process-local. The backend academic service includes static and in-memory state and default data. No durable academic evidence entity or corresponding mastery controller was found in the current `LampDbContext`/controllers. The correct path is to evolve these existing concepts behind one authoritative backend service and PostgreSQL model, not to ship a second scoring system.

## Existing implementation and root gaps

| Existing concept | Current behavior | Required correction |
|---|---|---|
| Academic evidence shape | `AcademicEvidenceItem` contains source, topic, outcome and score fields. | Add provenance, paper/version/attempt IDs, assistance mode, marking method, reviewer, confidence, and verification state. |
| Mastery status | Status is based on average percentage thresholds; confidence is based only on evidence count. | Use dimension-specific criteria, evidence quality, recency, independent performance, and transparent confidence. Do not infer independence from score or AI usage. |
| Persistence | `LearnerMasteryEngine` stores evidence/profile in arrays/maps. | Store immutable evidence and auditable evaluation versions in PostgreSQL. |
| Academic API | `AcademicController` often checks ownership but delegates to a service with static/in-memory behavior. | Keep authorization at the API boundary and use persisted domain records, not client-supplied defaults or process memory. |
| Recommendations | Existing services generate generic or hard-coded recommendations. | Base each recommendation on named, reviewable evidence and expose why it was chosen. |

## Proposed integrated components

1. **Evidence intake in existing domain services**  
   Assessment, study, research, live-class, language, and teacher-review workflows emit a typed evidence record only after their authoritative operation commits. A chat message or AI usage event is not itself proof of learning.

2. **Immutable `LearningEvidence` records**  
   Each record should include:
   - learner, subject, topic, outcome, and source-system identifiers;
   - exact artifact/version/attempt/submission references;
   - observed performance, maximum marks, rubric version, marking method, and reviewer;
   - whether work was independent, guided, AI-assisted, teacher-reviewed, or unresolved;
   - provenance, timestamps, confidence, and correction/supersession references.
   Store source artifacts or protected references according to privacy/retention policy, not unnecessary raw chat transcripts.

3. **One versioned mastery evaluator**  
   Evolve the existing mastery concept into an application service that evaluates six dimensions separately: independent problem-solving, research capability, critical thinking, conceptual understanding, knowledge application, and self-directed learning. The evaluator should return evidence references, criteria version, status, confidence, and missing evidence—not a black-box overall score.

4. **Transparent statuses**  
   Use `NOT_ENOUGH_EVIDENCE`, `DEVELOPING`, `PROGRESSING`, and `DEMONSTRATED` only when their explicit criteria are satisfied. If evidence is insufficient, keep the result insufficient; do not convert absence of evidence into low ability.

5. **Teacher and learner projections**  
   Teacher views should show source evidence, marking method, assistance conditions, confidence, and review controls. Learners should see the skill demonstrated, evidence considered, next practice opportunity, and how to request support or appeal an incorrect record.

6. **Context-aware AI assistance selector**  
   Reuse existing Ralph/Melisa and Academic Intelligence services. Provide a limited, privacy-filtered context packet with learner-selected help preference, current assessment policy, verified evidence, and relevant curriculum outcome. Select explanation/hint/independent challenge based on evidence sufficiency and the learner's stated needs. Always permit an appropriate direct explanation for a new concept or when the learner asks for one; assistance should not be punitive.

7. **Transactional event integration**  
   Write evidence and its outbox event in one database transaction. Dispatch only after commit; track attempts, delivery state, retry schedule, and dead-letter/replay controls. Make consumers idempotent and preserve correlation and provenance IDs.

## Six-dimension evidence model

| Dimension | Evidence examples | Evidence that is insufficient on its own |
|---|---|---|
| Independent problem-solving | Correct or partially correct unseen problem, with method and assessment conditions recorded. | Time in Study Room, number of AI chats, or copied answer. |
| Research capability | Research question, source provenance, credibility evaluation, synthesis, and teacher-reviewed defence. | AI-generated bibliography or source list without verification. |
| Critical thinking | Comparison of claims, explicit assumptions, counter-evidence, and justified conclusion. | A high language-model similarity score. |
| Conceptual understanding | Learner explanation, error diagnosis, or conceptual transfer under recorded support conditions. | Correct final answer alone. |
| Knowledge application | Novel situation/problem and rubric-based reasoning. | Repeating a familiar question from the same paper. |
| Self-directed learning | Learner identifies a gap, chooses a strategy, monitors outcome, and reflects. | Study minutes, XP, or scheduled sessions marked complete. |

## Assessment and memorandum integration

The user's question-paper design fits this architecture without conflating memorandum access and mastery:

- `MemorandumEligibility` is a policy decision for a specific immutable paper version and learner attempt. It requires the mark threshold, all required marking to be complete, and the release-time/teacher condition.
- `AcademicMastery` is a separate evaluation based on quality and independence of evidence. A qualifying 60% result unlocks a memo when policy allows; it does not by itself prove mastery.
- Objective items can be automatically marked with versioned deterministic keys. Numerical items require explicit tolerance/unit rules. Method-marked mathematics requires a versioned rubric. Essays, research, diagrams, proofs, and uncertain responses remain pending teacher review where confidence is insufficient.

## Non-functional requirements

- PostgreSQL constraints enforce ownership, version links, uniqueness/idempotency, and immutable history.
- No public object URL for answers or memoranda; each download rechecks authorization and eligibility.
- Keep independent-assessment rules server-enforced and auditable.
- Minimize learner data, especially minors' records; establish retention, access, export, correction, and deletion policies.
- Never label model-derived confidence as an official result without teacher-approved validation.

## Acceptance criteria

- Evidence survives service restarts and is visible only to authorized learner/teacher/parent roles.
- A new paper version cannot mutate an existing attempt or its memorandum.
- Assisted performance cannot silently count as independent evidence.
- Insufficient evidence remains explicitly insufficient.
- Replaying an outbox event does not duplicate evidence or notifications.
- A teacher can inspect why every status or recommendation was produced.

