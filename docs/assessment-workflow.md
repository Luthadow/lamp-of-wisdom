# CAPS assessment workflow

## Lifecycle

1. Import an official CAPS learning map through the curriculum-map governance workflow and submit it for review by a different administrator.
2. An educator with an active institution membership selects an approved institution subject offering, learning map, and approved learning outcomes.
3. Paper generation uses only those selected outcome records. The generated paper and its memorandum are stored separately; new papers start as `DRAFT`.
4. A different educator at the institution must approve the draft with moderation notes. An educator can then publish the approved version.
5. A learner can list and open published papers only for their official subject enrolment at that institution and academic year. Attempts and saved answers are stored server-side; saved answers are finalized when the server-enforced time limit expires.
6. On submission, supported objective and exact-answer questions are marked. The response exposes the marking memorandum only after submission. A learner cannot retrieve another learner's attempt or unlock a memorandum with an unrelated attempt ID. Educators who are active institution members can access published memorandums.

The paper stores the curriculum version, selected outcome IDs, and a fingerprint of the complete approved map content. Publication is blocked if the approved source content no longer matches that fingerprint.

Assessment and curriculum extraction requests use the configured `AiServices__DefaultModel`. The protected provider credential must be supplied through `AiServices__OpenAiApiKey` or `OPENAI_API_KEY`; do not place it in source, appsettings, or build logs. Requests are process-rate-limited by `AiServices__RequestsPerMinute` and `AiServices__MaxConcurrentRequests`. Retry limits are bounded by `AiServices__MaxRetries`; caller cancellation and ambiguous transport failures are not retried.

The assessment entities (`AssessmentPaperEntity`, `AssessmentAttemptEntity`) and curriculum map entities are owned by `LampDbContext`. Use explicit EF context/project arguments when listing or generating migrations:

```powershell
dotnet ef migrations list --context LampDbContext --project backend\LampOfWisdom.Backend.csproj --startup-project backend\LampOfWisdom.Backend.csproj --no-connect
dotnet ef migrations has-pending-model-changes --context LampDbContext --project backend\LampOfWisdom.Backend.csproj --startup-project backend\LampOfWisdom.Backend.csproj
dotnet ef migrations add <MigrationName> --context LampDbContext --project backend\LampOfWisdom.Backend.csproj --startup-project backend\LampOfWisdom.Backend.csproj --output-dir Data\Migrations
```

The design-time factory prefers `STAGING_TEST_DATABASE_URL`, then `DATABASE_URL`, then `ConnectionStrings__DefaultConnection`. EF design-time operations require `LAMP_EXPECTED_DATABASE` to explicitly match the configured database, and verify `current_database()` before returning the context. Every EF connection is checked again before migration commands execute, including an explicit `--connection` override. The only currently authorized migration target is `lamp_staging_migration_test_20261229`; the default `railway` database and `lamp_staging_test` are rejected. Missing or mismatched configuration fails closed; there is no default-database fallback.

`CapsCurriculumSeed` currently assigns `DateTime.UtcNow` to seeded `LastVerifiedAtUtc` fields. Consequently, `has-pending-model-changes` can report changes on each fresh process. Do not apply generated seed-timestamp updates; reconcile those timestamps with authoritative provenance before treating migration validation as clean.

## API

- `GET /api/v1/academic/paper/institutions`
- `GET /api/v1/academic/paper/maps?institutionId={id}&academicYear={year}`
- `POST /api/v1/academic/paper/generate`
- `GET /api/v1/academic/paper/moderation/queue`
- `POST /api/v1/academic/paper/approve`
- `POST /api/v1/academic/paper/publish`
- `GET /api/v1/academic/paper/subject/{subjectId}`
- `GET /api/v1/academic/paper/{paperId}`
- `POST /api/v1/academic/paper/{paperId}/attempts`
- `GET /api/v1/academic/paper/attempts/{attemptId}`
- `PUT /api/v1/academic/paper/attempts/{attemptId}/answers`
- `POST /api/v1/academic/paper/attempts/{attemptId}/submit`
- `GET /api/v1/academic/paper/{paperId}/memorandum?attemptId={id}`
- `GET /api/v1/academic/paper/{paperId}/documents/{documentType}[?attemptId={id}]`

Question generation validates structured provider output and supports objective formats including
`MULTIPLE_CHOICE`, `NUMERIC`, `SHORT_ANSWER`, `MULTI_SELECT`, and `FILL_IN_GAP`. Rubric-marked
formats include `TRUE_FALSE_JUSTIFICATION`, `MATCHING`, `ORDERING`, `TABLE_INTERPRETATION`,
`GRAPH_INTERPRETATION`, `DIAGRAM_LABEL`, `SOURCE_BASED`, `CASE_STUDY`, `ESSAY`, `PROOF`,
`PRACTICAL_DRAWING`, and `EXTENDED_RESPONSE`. Numeric answers support an optional tolerance;
multiple-select answers compare the exact selected option set. Similar prompts for the same
subject, year, and learning outcome are rejected before a paper is persisted.

Rubric-marked answers require educator confirmation. AI marking proposals are stored separately
and never become final marks without human review. Submitted attempts enforce the server-side
memorandum score and delay policy. Blank submissions are rejected rather than used to unlock
memorandums. Authorized question, memorandum, marked-paper, and feedback PDFs are generated
server-side on demand and carry a SHA-256 integrity header.

## Verified content and deployment

Paper generation intentionally fails with `VERIFIED_MAP_REQUIRED` if no approved map and outcomes exist. The official DBE CAPS index is <https://www.education.gov.za/Curriculum/CurriculumAssessmentPolicyStatements(CAPS).aspx>; its phase pages link to the source documents. Source documents still need to be imported and independently reviewed in this deployment. This change does not add fabricated map content or bypass that review gate.

Migration `AddAssessmentWorkflow` creates the durable paper and attempt tables. It has not been applied to any database or deployed. Follow the established backup, migration review, and restore safeguard before applying it.
