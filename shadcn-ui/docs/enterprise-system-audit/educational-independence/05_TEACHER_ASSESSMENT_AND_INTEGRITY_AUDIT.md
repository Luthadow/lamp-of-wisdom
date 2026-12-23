# Teacher Assessment Authority, Integrity, and Privacy Audit

## Verdict

Teacher authority over assessment conditions is **not verified end to end**. The UI contains exam-preparation language and teacher moderation controls, but the inspected assessment endpoints are unavailable and the current data model does not persist assessment policies, paper versions, attempts, or marking decisions.

## Current findings

| Control area | Current source evidence | Required authority |
|---|---|---|
| Assessment ownership | `QuestionPaperGenerator.tsx` supplies a fixed `moderatorId` string from the client. | Derive actor identity from authenticated claims and verify teacher/institution ownership server-side. Never trust a client-supplied moderator identity. |
| Role enforcement | The paper controller has no feature-specific `[Authorize(Roles=...)]` attributes; global fallback requires authentication, but that is not teacher/learner authorization. The controller currently returns 503. | Add policy checks to each operation: teacher create/moderate/publish; learner view/attempt; owner-approved exceptions. Verify tenant and assignment ownership for every object. |
| Assessment mode | Teaching-mode scripts advertise “exam mode” and “no hints,” but this is conversational behavior, not an assignment policy. | Persist a versioned mode on the assessment and enforce it on server AI/assessment routes. |
| Memorandum visibility | Teacher-only UI conditionals hide the memo for learners. | UI hiding is not security. The download API must check learner, paper version, attempt, mark status, threshold, release time, and teacher exceptions on every request. |
| Marking | Frontend can display memorandum content and print it. No attempt/mark records or authoritative marking service were found. | Deterministic objective marking; explicit tolerance/unit rules; versioned method-mark rubrics; teacher review for subjective/uncertain items. |
| Retakes | No persisted retry policy or attempt history found. | Immutable attempt records, configured retake limits, no overwrite of prior submissions, and an auditable teacher exception. |
| AI collaboration | No persisted disclosure or assessment-mode enforcement found. | Record permitted assistance and learner disclosure; do not treat AI logs as conclusive misconduct evidence. |
| Accessibility | No connected accommodation or exception workflow was found in the assessment implementation. | Teacher-authorized accommodation, accessible input/submission modalities, and an appeal path. |

## Assessment modes to implement

1. **Independent Work:** disable permitted AI assistance for the assigned assessment through server-side policy. State clearly what technical controls can and cannot prevent when a PDF can be read offline.
2. **Guided Learning:** allow configured hints/explanations; record assistance category, not unnecessary full conversation contents.
3. **AI Collaboration:** allow AI, require disclosure and learner explanation, and assess independent transfer separately.
4. **Research Assignment:** require source provenance, evidence, methodology, analysis, and citations.
5. **Oral Defence:** require teacher-defined criteria and an authorized result record; recordings require explicit policy, consent, retention, and access controls.

Every mode is bound to an immutable assignment/paper version. Changing a policy creates a new version and does not silently alter an in-progress attempt.

## Question-paper and memorandum integrity

Apply the learner policy specified for this product:

- PDF and digital assessment render from one immutable paper version and authoritative question sequence.
- Record availability time on the learner-paper assignment; release delay starts at first availability.
- Score by marks awarded, not number of questions answered.
- The default qualifying threshold in the supplied design is 60%, configurable by the teacher.
- Eligibility requires both the mark threshold and release condition. For a delay, the release time is `availableAt + configuredDelay`; the memorandum becomes eligible only when both conditions are true.
- Keep subjective/unverified items `PENDING_MARKING`. Do not treat an unverified AI score as an official result.
- A below-threshold result should trigger constructive practice recommendations and a configured retry path, not permanent exclusion.
- Memorandum access is an authenticated server decision. Use private storage and a learner-specific watermark; never expose a public URL or client-only unlock.
- Memorandum eligibility and academic mastery remain separate outcomes.

## Privacy and safeguarding

The repository's educational surfaces can handle data about minors, assessments, uploaded images, voice, and learning behavior. This audit did not establish a complete data-protection review. Before launch:

- Minimize collection; do not retain raw voice/image/chat data unless necessary and explicitly governed.
- Define lawful purpose, consent/guardian handling, retention, deletion, correction, export, and breach procedures appropriate to POPIA and applicable jurisdictions.
- Restrict teacher, parent, school, and district access to verified relationships and tenant boundaries.
- Treat AI assistance records as contextual learning data, not proof of cheating.
- Provide accessibility accommodations and a human review/appeal path for marks and flags.
- Redact secrets and personal data from logs and avoid sending unnecessary learner data to AI/email providers.

## Acceptance criteria

- Learner cannot access an unpublished paper, another learner's attempt, or any memorandum before server eligibility.
- Forged `moderatorId`, `learnerId`, or paper IDs do not bypass authorization.
- Every attempt is immutable and references exact paper/rubric versions.
- Subjective marking remains pending until authorized review.
- Changing release policy affects only the intended version/assignment.
- Teacher exceptions include actor, reason, timestamp, and immutable audit reference.

