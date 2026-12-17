# Lamp of Wisdom™ — Production Deployment Architecture Report

**Hosting Platform Target:** Railway (`https://railway.app`)  
**Target Initial Capacity:** 500 Registered Learners / 400 Simultaneous Live Classroom Capacity  
**Architecture Pattern:** 2-Service Railway Application Topology + Cloud Managed Dependencies

---

## 1. Production Topology Overview

```text
                                [ Registered Learners & Tutors ]
                                                │
                                                ├──► [ React Web Workspace (shadcn-ui Container) ]
                                                └──► [ 5 Native Android Jetpack Compose Apps ]
                                                                │
                                                                ▼ (REST API / HTTP)
                                                [ ASP.NET Core 8 Backend API Container ]
                                                                │
                 ┌──────────────────────────────────────────────┼──────────────────────────────────────────────┐
                 ▼                                              ▼                                              ▼
  [ Managed PostgreSQL 15 Database ]             [ LiveKit Cloud WebSockets SFU ]              [ OpenAI Provider API Gateway ]
(LampDbContext NUMERIC 12,6 Precision)          (wss://lamp-of-wisdom-j8hj89cn...)                (https://api.openai.com/v1)
```

---

## 2. Service Component Specifications

| Railway Service / Dependency | Image / Runtime | Port / Protocol | Environment Variables Required |
|---|---|---|---|
| **`backend` Service** | .NET 8.0 SDK (`backend/Dockerfile`) | 5000 (HTTP) | `ConnectionStrings__DefaultConnection`, `AiServices__OpenAiApiKey`, `LiveKit__ApiKey`, `LiveKit__ApiSecret`, `PayFast__MerchantId`, `PayFast__MerchantKey` |
| **`shadcn-ui` Service** | Node 20 / Nginx (`shadcn-ui/Dockerfile`) | 80 (HTTP) | `VITE_API_BASE_URL` |
| **Managed PostgreSQL 15** | PostgreSQL 15 Alpine | 5432 (PostgreSQL) | `POSTGRES_DB=lamp_wisdom_local`, `POSTGRES_USER`, `POSTGRES_PASSWORD` |
| **LiveKit Cloud SFU** | LiveKit WebSockets Cloud | `wss://` (WebSockets) | `LIVEKIT_URL=wss://lamp-of-wisdom-j8hj89cn.livekit.cloud` |

---

## 3. High Availability & Scaling Parameters

- **Backend Horizontal Scaling**: 2 replica instances of `backend` connected to Managed PostgreSQL 15.
- **Database Connection Pool**: EF Core Npgsql connection pool max connections = 100.
- **Media Capacity**: LiveKit Cloud handles up to 400 simultaneous audio/video learner streams per classroom room.
- **Secret Management**: All production credentials stored strictly in Railway environment variables. Zero API keys committed to Git or exposed to client JavaScript/APK builds.
