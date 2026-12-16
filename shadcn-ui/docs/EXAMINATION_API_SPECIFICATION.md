# Nkanyezi Lamp Examination Intelligence™ — API Specification

## 1. Learner Endpoints
- `POST /api/v1/examinations/generate`: Generate a practice examination paper based on learner config (50, 100, 150 marks).
- `GET /api/v1/examinations/generation/{jobId}`: Check asynchronous generation job status.
- `GET /api/v1/examinations/{id}`: Retrieve a generated examination paper and memorandum.
- `GET /api/v1/examinations/history`: Retrieve learner examination and practice attempt history.
- `POST /api/v1/examinations/{id}/attempts`: Submit learner attempt responses.

## 2. Teacher Endpoints
- `POST /api/v1/teacher/examination-blueprints`: Create or modify assessment blueprints.
- `POST /api/v1/teacher/examinations/generate`: Generate an official school examination paper.
- `POST /api/v1/teacher/examinations/{id}/validate`: Trigger independent academic quality validation.
- `POST /api/v1/teacher/examinations/{id}/approve`: Approve examination for moderation or publication.
- `POST /api/v1/teacher/examinations/{id}/publish`: Publish exam for student enrolment.

## 3. Question Bank & Visual Endpoints
- `GET /api/v1/questions`: Search version-controlled question bank.
- `POST /api/v1/questions/similarity-check`: Run question uniqueness and semantic fingerprint comparison.
- `POST /api/v1/examination-visuals/generate`: Generate SVG/diagram assets for technical questions.
