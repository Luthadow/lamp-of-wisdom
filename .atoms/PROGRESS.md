---
last_updated: 2026-11-25T15:06:21Z
---

# Requirements & Progress

## Requirements Overview

Lamp Of Wisdom: an AI study platform with a landing page, working registration/login, and six learner workspaces (Dashboard, Study Room, Voice Chat tutors Ralph & Melisa, Content Manager, Photo Solver, Question Generator).

## User Stories

- As a visitor I can read the landing page and open sign in / sign up.
- As a new learner I can register with my grade and subjects and land directly in the dashboard.
- As a returning learner I can sign in with my registered email and password.
- As a learner I can talk to Ralph or Melisa by voice or text.
- As a learner I can upload a math photo and receive a step-by-step solution.
- As a learner I can generate a question paper for my subject and grade.

## Task Breakdown
| ID | Task | Assignee | Status | Deps |
|----|------|----------|--------|------|
| 1 | Landing page + navigation | Alex | done | - |
| 2 | Registration/login flows | Alex | done | - |
| 3 | Auth session persistence + route guards | Alex | done | 2 |
| 4 | Dashboard layout, header, sidebar | Alex | done | 3 |
| 5 | Study Room and Content Manager | Alex | done | 4 |
| 6 | Voice Chat with Ralph & Melisa | Alex | done | 4 |
| 7 | Photo Solver (upload + step solutions) | Alex | done | 4 |
| 8 | Question Paper Generator | Alex | done | 4 |
| 9 | Fix register -> dashboard authentication bug | Alex | done | 2 |
| 10 | Zero lint errors and clean production build | Alex | done | 9 |
| 11 | Validate rendering (UI check, grade 4) | Alex | done | 10 |

## Progress Log

- 2026-11-25: Repaired auth: registration previously called `login(userData)` with an email/password signature, so no session was created and the dashboard guard bounced users back to login. Added a persisted account store with real register/login/logout.
- 2026-11-25: Rewrote `src/pages/Register.tsx` and `src/pages/Login.tsx` to use the new auth API; demo credentials now `demo@lampofwisdom.com` / `demo123`.
- 2026-11-25: Landing page "Try Demo" now signs in with the demo account instead of navigating to the removed `/demo` route.
- 2026-11-25: Removed all remaining TypeScript `any` lint errors in curriculumSystem, ocrProcessor, questionGenerator, VoiceChat; fixed `prefer-const` in gamificationSystem.
- 2026-11-25: `pnpm run lint` clean and `pnpm run build` succeeds (2503 modules); UI render check passed.
- 2026-11-25: Local run test found a blank dashboard: `Dashboard`/`StudyRoom` read `progress`, `studySessions`, `getTodayReminders`, `getLastStudySession`, `startStudySession`, `endStudySession` from `useStudy()`, but `StudyContext` only exposed a few session helpers, so `progress.filter` threw. Rewrote `StudyContext` with the full contract plus per-user localStorage persistence and demo seed data.
- 2026-11-25: Verified locally on the Vite dev server: landing page, demo sign-in -> `/dashboard`, dashboard stats/reminders/progress, voice tutors, photo solver all render.
- 2026-11-25: Full local walkthrough on http://127.0.0.1:5173: landing "Try Demo" -> `/dashboard`; dashboard shows seeded stats/reminders/progress; Study Room, Voice Chat, Photo Solver, Question Generator, Content Manager all render with sidebar navigation. `pnpm run lint` and `pnpm run build` pass.
- 2026-12-11: Adapted four supplied Nkanyezi Lamp specifications to Lamp Of Wisdom branding into `shadcn-ui/docs/`: master system architecture, conversational AI voice tutor, intelligent visual question paper engine, and Future Pathways. Each keeps one provenance line crediting the original spec.
- 2026-12-11: Added the fifth adapted spec: `LAMP_OF_WISDOM_TUTOR_LIVE_LEARNING_ECOSYSTEM.md` (tutor registration, AI lesson authoring, Tutor Studio, 400-learner live classroom, Learner Universe, attendance and analytics).