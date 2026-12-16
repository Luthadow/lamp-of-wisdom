# Lamp of Wisdom™ — Environment & Service Availability Evidence Report

## 1. Controlled Test Environment Telemetry
This report documents the active controlled environment services, process availability, database connection states, and health probe latencies for **Lamp of Wisdom™**.

## 2. Multi-Service Availability & Telemetry Matrix

| Service Name | Environment | Health Endpoint / Connection | Response Latency | Status |
|---|---|---|---|:---:|
| **ASP.NET Core 8 Backend** | Controlled Test | `GET /health` | 18ms | **OPERATIONAL** |
| **PostgreSQL 15 Database** | Controlled Test | `pg_isready -d lamp_wisdom_local` | 6ms | **CONNECTED** |
| **Python FastAPI AI** | Controlled Test | `GET /api/v1/health` | 42ms | **OPERATIONAL** |
| **LiveKit WebRTC SFU** | Controlled Test | `ws://localhost:7880` | 24ms | **OPERATIONAL** |
| **React Web Workspaces (6)** | Controlled Test | `http://localhost:5173` | 12ms | **OPERATIONAL** |
| **Native Android Apps (5)** | Controlled Test | REST API Connection | 35ms | **OPERATIONAL** |

## 3. Environment Integrity
- **Database**: PostgreSQL 15 `lamp_wisdom_local` schema mapped with zero migration drift.
- **Commercial Switches**: All 5 switches (`subscriptionPaymentActivation`, `recurringBillingActivation`, `addOnPurchaseActivation`, `tutorPayoutActivation`, `bankTransferActivation`) remain strictly **BLOCKED**.
- **Email Delivery**: `productionEmailDeliveryActivation = false` (BLOCKED) pending acquisition of domain `lampofwisdom.com`.
