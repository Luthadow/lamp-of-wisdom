# Lamp of Wisdom™ — Teacher Moderation and Publication

## 1. Human Teacher Moderation Mandate
AI-generated assessment papers are assigned `status = 'DRAFT'` upon initial generation. The platform strictly prohibits publishing AI-generated assessments to learners without explicit human teacher moderation and approval.

## 2. Moderation & Workflow Actions

| Action | Prerequisite | Result State |
|---|---|:---:|
| **Generate Paper** | Blueprint Configuration | `DRAFT` |
| **Validate QA** | System Validation Pipeline | `TECHNICAL_VALIDATION` |
| **Teacher Review & Edit** | Human Teacher Authoring | `ACADEMIC_MODERATION` |
| **Approve Paper** | Teacher Moderation Review | `APPROVED` |
| **Publish Assessment** | `APPROVED` Status | `PUBLISHED` |
| **Withdraw / Archive** | Authorised Admin | `ARCHIVED` |

## 3. Version Control & Auditability
Any modification to an already published assessment creates an immutable new version (e.g., `version = 2`), recording `moderatedBy`, `moderatedAt`, and timestamp.
