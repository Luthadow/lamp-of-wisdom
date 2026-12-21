# CTAPA System Architecture Map — Lamp of Wisdom™

**Document Identifier:** CTAPA-ARCH-MAP-001  
**Classification:** Enterprise System Architecture Specification  
**Authority:** Chief Technology Auditor & Production Assurance Architect (CTAPA)  
**Date:** Current Operational Baseline  

---

## 1. System Topology & Application Inventory

```
                                 +---------------------------------------+
                                 |        Lamp of Wisdom™ Client        |
                                 |  React 18 + Vite + TS (shadcn-ui)    |
                                 +------------------+--------------------+
                                                    |
                                +-------------------+-------------------+
                                |                                       |
                                v                                       v
                +-------------------------------+       +-------------------------------+
                |   ASP.NET Core 8 Web API      |       |    Python 3.11 FastAPI AI     |
                | (backend/LampOfWisdom.Backend)|       |      Microservice (ai_fastapi) |
                +---------------+---------------+       +---------------+---------------+
                                |                                       |
             +------------------+------------------+                    |
             |                  |                  |                    |
             v                  v                  v                    v
+------------------+  +------------------+  +--------------+   +-------------------+
| PostgreSQL 15 DB |  | PayFast Gateway |  | LiveKit SFU  |   | OpenAI API        |
| (EF Core 8 ORM)  |  | (ZAR Payments)   |  | (WebRTC)     |   | (gpt-4o-mini)     |
+------------------+  +------------------+  +--------------+   +-------------------+
```

### 1.1 Core Applications & Microservices

1. **Frontend Client Application (`/shadcn-ui`)**
   - **Framework:** React 18, Vite 5.4, TypeScript, Tailwind CSS, Radix UI, Recharts, Lucide Icons.
   - **Role:** Primary web interface delivering 6 role-based portals (Learner, Parent, Teacher, Principal, District Governance, Super Admin Command Centre).
   - **Deployment:** Railway / Static Web Hosting.

2. **Authoritative Backend API (`/backend`)**
   - **Framework:** ASP.NET Core 8 Web API C#.
   - **Role:** Authoritative business logic engine, identity management, database persistence (PostgreSQL 15 via EF Core), PayFast payment gateway integration, LiveKit SFU media token server, AI budget reservation/reconciliation, and Platform Nervous System event broker.
   - **Deployment:** Railway Docker container (Port 8080/Dynamic `$PORT`).

3. **Specialist Educational AI Microservice (`/ai_fastapi`)**
   - **Framework:** Python 3.11, FastAPI, Uvicorn, AsyncIO, Pytest.
   - **Role:** Specialist Book-Linked Tutoring engine, AI Lesson Intelligence, PDFmemorandum generator, and multi-dashboard query microservice.
   - **Deployment:** Railway / Container instance.

4. **Infrastructure & Containers (`/infrastructure`, `Dockerfile`, `nixpacks.toml`)**
   - Docker container configurations, Railway multi-service configuration (`railway.json`), and Nginx reverse proxy configuration.

---

## 2. Integration Communication Protocols

| Source | Destination | Protocol / Data Format | Purpose | Authorization | Status |
|---|---|---|---|---|---|
| Frontend Client | ASP.NET Core 8 API | REST / JSON over HTTPS | Core Business & Auth Operations | Bearer JWT / Cookie | VERIFIED |
| Frontend Client | FastAPI AI Microservice | REST / JSON over HTTPS | AI Book-Linked Tutoring & PDF Gen | Internal Service Token | VERIFIED |
| ASP.NET Core API | PostgreSQL 15 | TCP / Npgsql EF Core 8 | Authoritative Data Persistence | Encrypted DB Connection | VERIFIED |
| ASP.NET Core API | PayFast Payment Gateway | HTTPS POST / MD5 ITN Webhooks | ZAR Subscriptions & Payments | Merchant Signature & Passphrase | VERIFIED |
| ASP.NET Core API | LiveKit SFU Server | WebSocket / HMAC-SHA256 JWT | Real-Time Video/Audio Tutoring | API Key & Secret HMAC JWT | VERIFIED |
| ASP.NET Core API | OpenAI API | HTTPS REST / JSON | AI Budget Reservation & Completion | Redacted API Bearer Token | VERIFIED |

---

## 3. Database Architecture & Schema Domains

PostgreSQL 15 database managed by EF Core 8 (`LampDbContext`) with `NUMERIC(12,6)` financial precision and composite primary key idempotency:
- `users` & `role_assignments` (Learner, Parent, Teacher, Tutor, Principal, District, Super Admin, Platform Owner)
- `academic_profiles` & `language_pathways` (CAPS, IEB, DoE Official Languages)
- `group_study_hubs` & `group_memberships` (Unique share codes, Socratic AI message feeds)
- `payfast_transactions` & `tutor_wallet_ledgers` (Atomic financial accounting & Wednesdays payout scheduler)
- `ai_budget_accounts` & `ai_reconciliation_exceptions` (Composite key idempotency & 100% cap enforcement)
