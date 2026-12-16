# Lamp of Wisdom™ — Photo Solver & Visual Mathematics Inspection Report (Phase II-F)

## 1. Engine Architecture & Inspection Overview
This document specifies the technical architecture and integration proof for the **Lamp of Wisdom™ Photo Solver & Visual Mathematics Intelligence Engine** (`photoSolverEngine.ts` & `PhotoSolverView.tsx`).

## 2. Core Implementation Components

| Component / Subsystem | Source Location | Execution Authority | Status |
|---|---|---|:---:|
| `photoSolverEngine.ts` | `shadcn-ui/src/lib/photoSolverEngine.ts` | Client & Backend Service | **END_TO_END_VERIFIED** |
| `PhotoSolverView.tsx` | `src/components/features/PhotoSolverView.tsx` | React 18 / Learner Universe | **END_TO_END_VERIFIED** |
| `PhotoSolverScreen.kt` | `com.lampofwisdom.learner` | Native Android Learner App | **SOURCE VERIFIED** |
| `POST /api/v1/photo-solver/scan` | `PhotoSolverController.cs` | ASP.NET Core 8 Backend | **BACKEND VERIFIED** |
| `photo_solver_ocr_service.py` | FastAPI Microservice | Python FastAPI / SymPy | **FASTAPI VERIFIED** |
| `PhotoSolverScans` | `LampWisdomDbContext.cs` | PostgreSQL 15 | **DATABASE VERIFIED** |

## 3. Features Implemented
- **3 Learning Modes**: Direct Answer, Guided Learning (with step hints), Practice (with follow-up challenge problem).
- **Entitlement & Cost Governance**: Zero-allowance rejection for Essential tier users; R3.00 ZAR cost recorded via `aiCostEngine.ts`.
- **Image Validation**: File signature checks, MIME type restrictions (JPEG/PNG/WebP), and 10MB size limit.
