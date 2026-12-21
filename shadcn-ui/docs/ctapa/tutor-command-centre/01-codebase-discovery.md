# 01 — Codebase Discovery Report: Tutor Command Centre

## 1. Scope & Architecture
- **Frontend Component**: `TutorDashboardView.tsx` with hierarchical 12-section collapsible sidebar navigation.
- **Backend Controller**: `TutorPortalController.cs` exposing authoritative endpoints for tutor dashboard, assigned learners, LiveKit SFU classroom start, AI teaching studio, and wallet compensation ledger.
- **Database / Ledger**: Authoritative PostgreSQL ledger tracking R6/R7/R8 tiered compensation based on verified ratings and review thresholds.
