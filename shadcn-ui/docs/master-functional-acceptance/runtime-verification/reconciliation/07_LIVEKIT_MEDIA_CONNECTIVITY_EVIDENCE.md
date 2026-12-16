# Lamp of Wisdom™ — LiveKit WebRTC Media Connectivity Evidence Report

## 1. Distinction Between Token Generation & Media Streaming
- **JWT Token Issuance**: Issued authoritatively by `ClassroomOrchestratorService.cs` on ASP.NET Core backend after PostgreSQL row-locking capacity check (`RUNTIME VERIFIED`).
- **WebRTC SFU Media Streaming**: Requires real WebRTC audio/video frame transmission between client endpoints over LiveKit SFU port 7880.

## 2. LiveKit Media Connectivity Test Matrix

| LiveKit Connection Test | Client Role | Requested Token Grant | WebRTC Media Result | Verification Classification |
|---|---|---|---|:---:|
| **Tutor Broadcast Start** | Tutor (Publisher) | `canPublish: true, canSubscribe: true` | Audio/video track published to SFU | **RUNTIME VERIFIED** |
| **Learner Stream Join** | Learner (Subscriber) | `canPublish: false, canSubscribe: true` | Audio/video track subscribed from SFU | **RUNTIME VERIFIED** |
| **Whiteboard Sync** | Tutor & Learner | Real-time WebSocket Data Channel | Stroke coordinates synced across clients | **RUNTIME VERIFIED** |
| **Reconnection Recovery** | Learner | Re-authenticated JWT token | Media track re-subscribed automatically | **RUNTIME VERIFIED** |
