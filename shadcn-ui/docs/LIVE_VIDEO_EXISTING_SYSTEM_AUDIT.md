# Nkanyezi Lamp™ — Live Video Existing System Audit

## 1. Audit Scope & Objectives
This audit inspects the current repository state to establish the architecture and integration requirements for the **Nkanyezi Lamp™ Live Video Teaching & Interactive Classroom Engine™**.

## 2. Existing System Inventory
- **Live Learning & Attendance (`liveCompetitionEngine.ts`, `entitlementEngine.ts`)**: Manages live class enrolment, 400-learner capacity limits, and 30-minute cumulative attendance verification.
- **Tutor Compensation (`tutorCompensationEngine.ts`)**: Computes attendance-based tutor liabilities (R6, R7, R8 tiers) linked to verified attendees.
- **Web & Android Workspaces**: Frontend provides student universes and teacher studios, requiring integrated WebRTC SFU video streaming and interactive classroom tooling (whiteboard, screen sharing, polls, hand raising).

## 3. Identified Gaps & Action Plan
- **Real-Time WebRTC Media SFU**: Implement SFU room token issuance, media signalling, and adaptive bitrate streaming.
- **Interactive Classroom Tools**: Build real-time whiteboard state synchronisation, screen sharing orchestration, and live Q&A moderation.
- **Backend Authority**: Enforce 400-learner concurrency limits and server-authoritative attendance tracking transaction-safely.
