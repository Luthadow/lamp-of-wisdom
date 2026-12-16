# Lamp of Wisdom™ — Database and API Traceability

## 1. REST API Contracts & Endpoint Mapping

| Endpoint | Method | Payload / Response | Backend Service |
|---|---|---|---|
| `/api/v1/examination/blueprint` | `POST` | `AssessmentBlueprint` | `ExaminationIntelligenceEngine.cs` |
| `/api/v1/examination/generate` | `POST` | `QuestionPaperConfig` → `QuestionPaper` | `QuestionGenerator.cs` |
| `/api/v1/examination/validate` | `POST` | `QuestionPaper` → `ExaminationValidationReport` | `ExaminationIntelligenceEngine.cs` |
| `/api/v1/examination/moderate` | `PUT` | `status: 'APPROVED'` | `ExaminationIntelligenceEngine.cs` |
| `/api/v1/examination/publish` | `PUT` | `status: 'PUBLISHED'` | `ExaminationIntelligenceEngine.cs` |

## 2. Database Entity Traceability (PostgreSQL 15)
- `ExaminationBlueprints`: Primary key `id`, curriculum, subject, grade, total_marks, cognitive_distribution.
- `ExaminationPapers`: Primary key `id`, title, total_marks, status, version, created_by, moderated_by.
- `ExaminationQuestions`: Primary key `id`, paper_id, question_text, points, visual_svg, sympy_validated.
- `ExaminationMemorandums`: Primary key `id`, question_id, final_answer, step_by_step_json.
