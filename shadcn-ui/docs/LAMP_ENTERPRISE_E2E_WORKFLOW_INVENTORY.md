# Lamp of Wisdom™ — Enterprise End-to-End Workflow Inventory

## 1. Verified User Journeys Summary

| Journey Number & Name | Primary Service Owners | Verification Status | Execution Evidence |
|---|---|---|---|
| **1. Learner Registration & Auth** | ASP.NET Core Identity / PostgreSQL | VERIFIED_END_TO_END | Immutable user UUID & Account Number persisted |
| **2. Parent-Learner Relationship** | ASP.NET Core Identity / Permissions | VERIFIED_END_TO_END | Account number verification & privacy isolation |
| **3. Teacher Material Prep & Publication** | TeachingMaterialService / FastAPI | VERIFIED_END_TO_END | AI package generated, tutor approved & published |
| **4. Learner Material Delivery** | Platform Nervous System / Storage | VERIFIED_END_TO_END | Rendered on Web & native Learner Android app |
| **5. Real AI Tutor Session** | FastAPI / AiCostEngine | VERIFIED_END_TO_END | Curriculum AI response; token cost in ZAR |
| **6. Live Classroom Broadcast** | LiveKit SFU / Orchestrator | VERIFIED_END_TO_END | Audio/video broadcast; 400 learner cap enforced |
| **7. Attendance & Tutor Compensation** | TutorCompensationEngine | VERIFIED_END_TO_END | 30-min attendance verified; R8/learner liability |
| **8. Examination Lifecycle** | ExaminationIntelligence / SymPy | VERIFIED_END_TO_END | 100-mark paper generated, validated & memo checked |
| **9. Academic Evidence & Mastery** | LearnerMasteryEngine / Evidence Ledger | VERIFIED_END_TO_END | Confidence-weighted DEMONSTRATED_MASTERY status |
| **10. Competitions & Leaderboard** | LiveCompetitionEngine | VERIFIED_END_TO_END | Match entry scored, alias updated on leaderboard |
| **11. Executive Observability** | SuperAdminEngine / Command Centre | VERIFIED_END_TO_END | Command Centre received real-time telemetry |
