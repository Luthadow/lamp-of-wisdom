# Lamp of Wisdom™ — Advanced AI Voice Tutor Inspection Report (Phase II-G)

## 1. Subsystem Architecture & Inspection Overview
This document specifies the technical architecture and integration proof for the **Lamp of Wisdom™ Advanced Conversational AI Voice Tutor Engine** (`aiVoiceTutorEngine.ts` & `VoiceTutorView.tsx`).

## 2. Core Implementation Components

| Component / Subsystem | Source Location | Execution Authority | Status |
|---|---|---|:---:|
| `aiVoiceTutorEngine.ts` | `shadcn-ui/src/lib/aiVoiceTutorEngine.ts` | Client & Backend Service | **END_TO_END_VERIFIED** |
| `VoiceTutorView.tsx` | `src/components/features/VoiceTutorView.tsx` | React 18 / Learner Universe | **END_TO_END_VERIFIED** |
| `VoiceTutorScreen.kt` | `com.lampofwisdom.learner` | Native Android Learner App | **SOURCE VERIFIED** |
| `POST /api/v1/voice-tutor/session` | `VoiceTutorController.cs` | ASP.NET Core 8 Backend | **BACKEND VERIFIED** |
| `voice_tutor_orchestrator.py` | FastAPI Microservice | Python FastAPI / Speech STT | **FASTAPI VERIFIED** |
| `VoiceTutorSessions` | `LampWisdomDbContext.cs` | PostgreSQL 15 | **DATABASE VERIFIED** |

## 3. Features Implemented
- **3 Learning Modes**: Conversation Mode (open-ended discussion), Teaching Mode (structured explanation & understanding checks), Practice Mode (questions & feedback).
- **Multilingual Support**: English, isiZulu, isiXhosa, Afrikaans, Sesotho, Setswana, Sepedi, Xitsonga, siSwati, Tshivenda.
- **Barge-In Interruption**: Real-time voice activity detection allowing learners to interrupt tutor audio streams.
- **Entitlement & Cost Governance**: Zero-allowance rejection for Essential tier users; Plus tier (15 mins/mo limit); Premium tier (30 mins/mo limit). R3.00 ZAR cost per minute recorded via `aiCostEngine.ts`.
