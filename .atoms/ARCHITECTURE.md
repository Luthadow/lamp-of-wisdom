---
last_updated: 2026-11-25T15:06:21Z
---

# Architecture Design

## System Overview

Lamp Of Wisdom is a client-side React single-page learning platform delivered as a static Vite build. Learners register or sign in, then use six protected workspaces: Dashboard, Study Room, Voice Chat (AI tutors Ralph & Melisa), Content Manager, Photo Solver, and Question Generator.

There is no Atoms Cloud backend in this project. Accounts and sessions are persisted in `localStorage`, and AI/OCR behaviour runs in the browser behind the service modules in `src/lib`.

## Tech Stack

| Layer | Choice |
|-------|--------|
| Build | Vite 5 + TypeScript |
| UI | React 18, shadcn/ui (Radix primitives), Tailwind CSS |
| Routing | react-router-dom (BrowserRouter) |
| Notifications | sonner |
| Browser APIs | Web Speech API (SpeechRecognition / SpeechSynthesis) |
| Optional libs | firebase, tesseract.js, @supabase/supabase-js (present in package.json) |

## Module Design
| Module | Responsibility | Key Files |
|--------|---------------|-----------|
| Entry & routing | Providers, layout shell, protected/public route guards | `src/App.tsx` |
| Auth | Register/login/logout, account store, session persistence | `src/contexts/AuthContext.tsx` |
| Study state | Session tracking and stats | `src/contexts/StudyContext.tsx` |
| Marketing | Landing page and demo entry | `src/pages/Index.tsx` |
| Auth pages | Sign in, sign up | `src/pages/Login.tsx`, `src/pages/Register.tsx` |
| Workspaces | Dashboard, StudyRoom, VoiceChat, ContentManager | `src/pages/*` |
| AI features | Photo solving, question paper generation | `src/components/features/*` |
| Domain libs | Curriculum, question generation, OCR, gamification, voice | `src/lib/*` |

## Tech Decisions
| Decision | Choice | Rationale |
|----------|--------|-----------|
| Auth storage | `localStorage` account list + session key | No backend provisioned; keeps the requested sign-up/sign-in flow working end to end |
| Route guards | `ProtectedRoute` / `PublicRoute` wrappers in `App.tsx` | Single place enforcing session rules |
| Layout shell | Header + fixed Sidebar defined inside `App.tsx` | Avoided repeated missing-module build failures |
| Speech | Native Web Speech API behind structural types | No paid TTS/STT dependency; works offline in Chrome/Edge |

## File Tree Plan
```
src/
  App.tsx                     # providers, layout, route guards
  contexts/AuthContext.tsx    # accounts, login/register/logout
  contexts/StudyContext.tsx   # study session state
  pages/
    Index.tsx Login.tsx Register.tsx Dashboard.tsx
    StudyRoom.tsx VoiceChat.tsx ContentManager.tsx NotFound.tsx
  components/features/PhotoSolver.tsx QuestionPaperGenerator.tsx
  components/ui/*             # shadcn design system + logo.tsx
  lib/*                       # aiTutor, questionGenerator, ocrProcessor, ...
```

## Implementation Guide

- Accounts: `lampofwisdom_accounts` (array of accounts incl. built-in demo), session: `lampofwisdom_user`.
- Demo credentials: `demo@lampofwisdom.com` / `demo123`.
- Registering signs the learner in immediately and routes to `/dashboard`.
- Adding a workspace requires: page under `src/pages`, a protected route in `App.tsx`, and a sidebar entry.
- Validate with `pnpm run lint && pnpm run build` before delivery.