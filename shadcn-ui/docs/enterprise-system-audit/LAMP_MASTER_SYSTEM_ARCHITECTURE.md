# Lamp of Wisdom™ — Master System Architecture

## 1. High-Level Architectural Topology

```mermaid
graph TD
    ClientWeb["React 18 Web Workspaces (6 Workspaces)"]
    ClientAndroid["Native Kotlin/Compose Android Apps (5 Apps)"]
    BackendAspNet["ASP.NET Core 8 Authoritative Backend"]
    DatabasePg["PostgreSQL 15 Persistent Database"]
    AiFastApi["Python FastAPI AI Orchestration Service"]
    LiveKitSfu["LiveKit WebRTC SFU Media Server"]
    NervousSystem["Platform Nervous System Event Bus"]
    CommandCentre["Super Admin Executive Command Centre"]

    ClientWeb -->|REST APIs & JWT| BackendAspNet
    ClientAndroid -->|REST APIs & JWT| BackendAspNet
    ClientWeb -->|WebSockets / RTC| LiveKitSfu
    ClientAndroid -->|WebSockets / RTC| LiveKitSfu
    BackendAspNet -->|SQL / EF Core| DatabasePg
    BackendAspNet -->|Secure Internal REST| AiFastApi
    BackendAspNet -->|JWT Room Tokens| LiveKitSfu
    BackendAspNet -->|Event Telemetry| NervousSystem
    NervousSystem -->|Telemetry Feeds| CommandCentre
```

## 2. Core Service Boundaries
- **Backend Authority**: ASP.NET Core 8 & PostgreSQL 15 manage all identity, role permissions, commercial entitlements, tax invoicing, financial ledgers, and audit logs.
- **AI Processing**: Python FastAPI handles LLM token generation, SymPy mathematical verification, OCR processing, and question blueprinting.
- **Media Streaming**: LiveKit SFU handles WebRTC audio/video broadcasting with 400-learner class capacity enforcement.
- **Client Interfaces**: 6 web workspaces and 5 Android applications consume identical backend REST APIs.
