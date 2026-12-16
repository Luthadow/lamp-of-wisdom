# Lamp of Wisdom™ — Complete Data Flow & Information Feed Map

## 1. End-to-End Examination & Assessment Data Flow

```
1. Teacher selects Curriculum & Subject (Teacher Studio)
   ↓
2. Request dispatched to ASP.NET Core Backend (/api/v1/examination/blueprint)
   ↓
3. Backend calls Python FastAPI AI Service for Question Blueprinting
   ↓
4. FastAPI executes SymPy Mathematical Verification & Question Generation
   ↓
5. Teacher reviews and approves paper in Teacher Studio
   ↓
6. ASP.NET Core persists approved Paper & Memo in PostgreSQL 15
   ↓
7. Platform Nervous System emits EXAMINATION_PUBLISHED event
   ↓
8. Learner Universe & Learner Android App receive notification
   ↓
9. Learner completes paper; score submitted to Backend
   ↓
10. Backend ingests score into Academic Evidence Ledger
   ↓
11. Learner Mastery Engine recalculates confidence-weighted status (DEMONSTRATED_MASTERY)
   ↓
12. Executive Command Centre receives updated telemetry feed
```

## 2. End-to-End Live Video Classroom & Attendance Data Flow

```
1. Tutor starts Live Session in Lamp of Wisdom Tutor / Teacher Studio
   ↓
2. ASP.NET Backend validates Tutor authorization & issues LiveKit SFU JWT Token
   ↓
3. Tutor broadcasts video/audio stream via LiveKit SFU (Port 7880)
   ↓
4. Learners join session (400 learner hard capacity cap enforced by Backend)
   ↓
5. Interactive Whiteboard strokes & Polls synced via LiveInteractiveEngine
   ↓
6. Session ends; Backend aggregates cumulative verified learner attendance (30-min threshold)
   ↓
7. TutorCompensationEngine accrues liability entry in PostgreSQL (R6/R7/R8 rates)
   ↓
8. Event dispatched to Executive Command Centre financial monitoring
```
