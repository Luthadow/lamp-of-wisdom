# Research & Investigation Workspace — Existing Capability and Integrated Proposal

## Finding

No end-to-end research project workflow was found in the inspected frontend, ASP.NET backend, EF model, or AI service. The current `DigitalLibrary` screen offers fallback book and chapter content, and its AI assistant response is a timed client-side string. The backend Digital Library endpoints return 503. These capabilities do not constitute source discovery, evidence management, citation, research synthesis, or an assessed oral defence.

The platform needs a **Research & Investigation Workspace**, integrated with the existing Digital Library, Academic Intelligence, Teacher Studio, AI Tutor, and assessment surfaces. It should not create a second catalogue or duplicate academic engine.

## Proposed learner journey

1. Teacher creates a research assignment with curriculum outcome, scope, permitted assistance, source requirements, due dates, submission format, and rubric.
2. Learner writes a researchable question, prior-knowledge statement, and investigation plan.
3. Learner discovers library resources and approved external sources; each source has verifiable metadata and rights/availability status.
4. Learner records claims and evidence excerpts/notes linked to source locations. The application preserves provenance and quotation boundaries.
5. Learner compares sources, evaluates credibility, notes disagreement/limitations, and distinguishes fact, opinion, and unsupported claims.
6. Learner drafts an argument or artefact with citations generated from verified source records—not model-invented references.
7. Learner submits a final report/presentation and reflection identifying AI assistance and what they independently concluded.
8. Teacher evaluates methodology, evidence, analysis, citations, and oral defence against a versioned rubric.
9. Academic Intelligence receives verified evidence events and produces transparent, limited recommendations.

## Architecture

### Integrate existing systems

- **Digital Library:** authoritative catalogue, licensed content, search, reader entitlements, and permitted AI access.
- **Academic Intelligence:** curricula, outcomes, learner profile, and recommendations; it should consume research evidence rather than own duplicate research records.
- **Teacher Studio:** assignment configuration, rubric versioning, review, feedback, oral-defence scheduling, and exception handling.
- **AI Tutor:** Socratic support, query refinement, search strategy, and source comparison. It must not fabricate or silently claim verification of sources.
- **Group Study:** collaboration only when assignment policy permits it; clearly distinguish collaborative notes from each learner's submitted evidence.
- **Platform Nervous System:** assignment/submission/review events via transactional outbox.

### New bounded records

Recommended records (names are design proposals, not existing entities):

- `ResearchAssignment` and immutable `ResearchAssignmentVersion`
- `ResearchProject` and learner-owned `ResearchQuestionRevision`
- `ResearchPlan`
- `ResearchSource` (catalogue/source IDs, bibliographic metadata, retrieval date, rights status, verification state)
- `ResearchEvidenceNote` (claim, source locator, learner annotation, quotation/paraphrase type)
- `ResearchSynthesis` (comparison, counter-evidence, limitations)
- `ResearchSubmissionVersion`
- `ResearchRubricVersion`, `ResearchReview`, `OralDefenceRecord`
- `ResearchAssistanceDisclosure`

Store references and the minimum necessary text. Respect publisher contracts and copyright; do not copy licensed book contents into AI prompts or evidence records unless the licence permits it.

## Source trust and AI safeguards

- A reference is not verified because an AI generated plausible bibliographic text.
- Resolve catalogue sources to the library's verified record; external URLs require explicit fetch/provenance checks before being called verified.
- Show verification state: `UNVERIFIED`, `METADATA_VERIFIED`, `CONTENT_ACCESS_VERIFIED`, or `SOURCE_UNAVAILABLE`.
- Track the specific claim supported by a source and whether the source actually supports it; a citation's presence alone is not proof.
- AI output is a suggestion, not evidence. Keep learner-authored synthesis distinct from generated text.
- Do not use interaction telemetry alone to infer cheating or authorship.

## Teacher and safeguarding controls

- Teacher-owned assignment and rubric versions, with school/tenant authorization.
- Assignment-level policies for independent work, guided learning, AI collaboration, research, and oral defence.
- Accessibility accommodations and teacher-approved exceptions.
- Role-limited sharing of learner drafts; private notes are not exposed to parents or groups by default.
- Appropriate retention and access controls for minors' research artifacts and recordings.

## Minimum acceptance tests

- A learner completes a multi-source project and each claim can be traced to an accessible, verified source.
- A fabricated citation is rejected or visibly marked unverified.
- Conflicting sources remain visible and can be compared without one being silently discarded.
- Teacher rubric feedback and oral-defence result are persisted and tied to the exact submission version.
- Group collaboration does not overwrite individual evidence.
- AI-assisted material is disclosed and is not counted as independent reasoning without separate assessment evidence.

## Current evidence

- Library UI: `../../../src/pages/DigitalLibrary.tsx`.
- Library ASP.NET API: `../../../../backend/Controllers/DigitalLibraryController.cs`.
- Academic APIs/service: `../../../../backend/Controllers/AcademicController.cs`, `../../../../backend/Services/AcademicIntelligenceService.cs`.
- Current EF entities: `../../../../backend/Data/LampDbContext.cs`.
- Research-oriented source search found no research-project, source-credibility, citation, evidence-collection, or oral-defence workflow in the inspected application code.

