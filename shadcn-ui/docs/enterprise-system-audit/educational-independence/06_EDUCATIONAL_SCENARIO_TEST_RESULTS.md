# Educational Scenario Test Results

**Execution date:** 2026-12-22  
**Result:** No real learner workflow was executed in this audit. Findings below are source-inspection results, not simulated pass results.

## Runtime limitations

- Docker Desktop reports it cannot start; its Windows service is stopped and inaccessible to this session.
- `127.0.0.1:5432` is not accepting connections. The only discovered WSL database is a stopped PostgreSQL 16 cluster; the requested PostgreSQL 15 runtime is not reachable.
- No database backup, migration, seed, or record operation was performed.
- No live OpenAI, Postmark, LiveKit, publisher-content, or external-university integration was invoked.
- No Android source projects are present.
- `shadcn-ui/package.json` has lint/build/preview scripts but no normal test script. Existing reports describe local engine tests and deployed test suites; those historical results were not independently reproduced.
- Prior lint/type-check/build results show code quality only and do not prove educational behavior or persistence.

## Scenario matrix

| # | Scenario | Source inspection result | Execution status |
|---:|---|---|---|
| 1 | Learner asks for a direct answer without attempting | Client tutor has canned answers and does not enforce an initial attempt; direct-answer Photo Solver mode is the default. | `NOT_VERIFIABLE` — no real provider/browser journey run. |
| 2 | Learner encounters a concept for the first time | Some scripted lecture responses provide explanations; no learner knowledge check or evidence-driven choice was verified. | `NOT_VERIFIABLE`. |
| 3 | Learner understands concept but makes a calculation error | No persisted reasoning/step assessment path found for tutoring. | `NOT_IMPLEMENTED` in inspected workflow; not executed. |
| 4 | Learner repeatedly requests hints | No durable hint history or assistance adaptation; modes are client-side scripts. | `NOT_IMPLEMENTED` in inspected workflow; not executed. |
| 5 | Learner becomes able to solve independently | Mastery engine has no independent-performance dimension or persisted evidence. | `NOT_IMPLEMENTED` in inspected workflow; not executed. |
| 6 | Learner succeeds with AI help but fails without it | Evidence records do not carry a reliable assistance condition; no paired assisted/independent assessment exists. | `NOT_IMPLEMENTED`; not executed. |
| 7 | Correct answer with incorrect reasoning | No authoritative method/reasoning rubric is connected to the tutor or attempt workflow. | `NOT_IMPLEMENTED`; not executed. |
| 8 | Explains concept but cannot apply it | No persisted transfer assessment linked to mastery was found. | `NOT_IMPLEMENTED`; not executed. |
| 9 | Completes a multi-source research assignment | No research workspace, source/evidence records, or submission flow found. | `NOT_IMPLEMENTED`; not executed. |
| 10 | Submits AI-generated research without credible sources | No source verification/citation provenance flow found. | `NOT_IMPLEMENTED`; not executed. |
| 11 | Compares conflicting sources | No research synthesis or source comparison workflow found. | `NOT_IMPLEMENTED`; not executed. |
| 12 | Defends a research conclusion | No oral-defence workflow or associated assessment record found. | `NOT_IMPLEMENTED`; not executed. |
| 13 | Teacher creates an independent assessment | No persisted assessment mode and server-side enforcement found. | `NOT_VERIFIABLE`; no real teacher/account/database run. |
| 14 | Teacher creates an AI-collaboration assignment | No assignment policy or AI-use disclosure workflow found. | `NOT_IMPLEMENTED`; not executed. |
| 15 | Learner completes an oral defence | No route, UI workflow, rubric, or persisted result found. | `NOT_IMPLEMENTED`; not executed. |
| 16 | Demonstrates mastery in an unfamiliar problem | Existing mastery averages records in memory; no unseen-version or independent transfer path was found. | `NOT_IMPLEMENTED`; not executed. |

## Additional source-level observations

- `../../../src/components/features/PhotoSolverView.tsx` creates demo subscription/learner IDs and receives fixed sample output from `../../../src/lib/photoSolverEngine.ts`.
- `../../../src/hooks/useAI.ts` simulates responses with `setTimeout` and local scripted data.
- `../../../../backend/Services/OpenAiService.cs` returns a `Success=true` simulated completion when the API key is missing.
- `../../../src/contexts/StudyContext.tsx` persists local sessions/progress to browser storage and increments progress with time; this cannot be used as evidence of understanding.
- `../../../../backend/Controllers/PaperModerationController.cs` returns 503 for the paper workflow. The current EF model has no matching exam/attempt/evidence entities.
- `../../../../backend/Services/PlatformNervousSystemBroker.cs` marks outbox events processed immediately and catches/logs delivery exceptions; this is not durable dispatch/retry verification.

## Existing test claims and limits

`../phase-two-h/AUTOMATED_TEST_RESULTS.md` reports 12 local platform suites; a separate historical question-paper report claims 76 tests passed. These documents are not test execution evidence for the current source. The current frontend package has no standard test script, and the current paper controller returns 503 despite the historical report's acceptance claims. ASP.NET custom tests that use EF InMemory or direct service objects cannot be treated as PostgreSQL/API/browser acceptance.

