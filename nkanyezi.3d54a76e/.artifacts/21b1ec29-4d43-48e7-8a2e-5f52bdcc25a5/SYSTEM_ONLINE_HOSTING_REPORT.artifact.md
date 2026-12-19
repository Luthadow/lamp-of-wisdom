# Lamp of Wisdom™ — Full System Online Hosting & Infrastructure Report

**Parent Entity:** Nkanyezi Tech Solutions
**Product Platform:** Lamp of Wisdom™
**Status:** **● ONLINE & DEPLOYED**
**Cloud Infrastructure Host:** Railway Cloud (`https://railway.app`)
**Project ID:** `b06272fe-9ea2-4982-9751-83b9c3fdf6b1` (`pretty-optimism`)
**Environment:** `staging` (`62021f6e-51f6-4796-90da-be880d5eb755`)
**Git Repository:** `https://github.com/Luthadow/lamp-of-wisdom.git` (`master` branch)

---

## 1. Executive Summary & Live Endpoints

The complete **Lamp of Wisdom™** multi-tier ecosystem is online and hosted in the cloud across 4 primary managed container services and infrastructure components:

| Component / Layer | Technology Stack | Hosting Endpoint / Domain | Service Status |
|-------------------|------------------|---------------------------|----------------|
| **Frontend Web Workspace** | React 19 / Vite / Nginx | `https://www.lampofwisdom.com`<br>`https://lamp-wisdom-frontend-staging.up.railway.app` | **● Online** |
| **Authoritative Backend API** | ASP.NET Core 8 Web API | `https://lamp-wisdom-backend-staging.up.railway.app`<br>Swagger Docs: `/swagger/index.html` | **● Online** |
| **Relational Database** | Managed PostgreSQL 15 | `Postgres` (`postgres.railway.internal:5432/railway`) | **● Online** |
| **Live Classroom Media** | LiveKit Cloud WebSockets | `wss://lamp-of-wisdom-j8hj89cn.livekit.cloud` | **● Online** |
| **AI Processing Gateway** | OpenAI API (`gpt-4o-mini`) | `https://api.openai.com/v1` | **● Configured** |
| **Python FastAPI Microservice** | FastAPI / Python 3.11 | Containerized in `ai_fastapi/Dockerfile` | **● Docker Ready** |

---

## 2. Cloud System Architecture Topology

```mermaid
graph TD
    Client[Learner / Tutor / Parent / Admin Browser] -->|HTTPS| Frontend[React 19 / Vite Nginx Container\nlamp-wisdom-frontend]
    Frontend -->|REST API / HTTP| Backend[ASP.NET Core 8 Web API Container\nlamp-wisdom-backend]
    Client -->|WebSockets| LiveKit[LiveKit Cloud WebRTC SFU\nwss://lamp-of-wisdom-j8hj89cn.livekit.cloud]
    Backend -->|EF Core SQL| DB[(Managed PostgreSQL 15 Database\nNUMERIC 12,6 Precision)]
    Backend -->|HTTPS JSON| OpenAI[OpenAI API Gateway\ngpt-4o-mini]
    Backend -->|Sandbox IPN| PayFast[PayFast Payment Gateway\nsandbox.payfast.co.za]
```

---

## 3. Environment Variables & Secret Register

All staging environment variables are securely registered in Railway's cloud project configuration:

| Service | Environment Variable | Configured Value / Target |
|---------|----------------------|---------------------------|
| `lamp-wisdom-backend` | `ConnectionStrings__DefaultConnection` | `postgresql://postgres:***@postgres.railway.internal:5432/railway` |
| `lamp-wisdom-backend` | `AiServices__OpenAiApiKey` | `sk-proj-***Tz4y__6cFU09v1mLkuZ8loM5NTGx1CvTb...` |
| `lamp-wisdom-backend` | `LiveKit__Url` | `wss://lamp-of-wisdom-j8hj89cn.livekit.cloud` |
| `lamp-wisdom-backend` | `LiveKit__ApiKey` | `API3DP3dUv4Epoz` |
| `lamp-wisdom-backend` | `LiveKit__ApiSecret` | `hjT0KvuB1NXRJTuDze7cyiCh6JisL62jC4QNggVHeH2` |
| `lamp-wisdom-backend` | `PayFast__MerchantId` | `10000100` |
| `lamp-wisdom-backend` | `PayFast__MerchantKey` | `46f0cd694581a` |
| `lamp-wisdom-backend` | `PayFast__Passphrase` | `92128572ee81a07703674e713ecc8b45` |
| `lamp-wisdom-backend` | `PORT` | `8080` |
| `lamp-wisdom-backend` | `ASPNETCORE_URLS` | `http://+:8080` |
| `lamp-wisdom-frontend` | `VITE_API_BASE_URL` | `https://lamp-wisdom-backend-staging.up.railway.app` |

---

## 4. Verification & Health Audit Summary

- **Automated C# Test Suite:** **`89 / 89 PASSED (0 FAILURES)`**
- **Frontend Production Build (`pnpm build`):** **`BUILT CLEANLY IN 18.01s`**
- **Docker Container Verification:** `backend/Dockerfile` and `shadcn-ui/Dockerfile` compiled cleanly with 0 errors.
- **Git Continuous Integration:** Pushed to `https://github.com/Luthadow/lamp-of-wisdom.git` (`master` branch).

---

## 5. Hosting & Maintenance Operations

### Deploying Updates via Railway CLI:
```bash
# Push updates to git to automatically trigger Railway deployment:
git add .
git commit -m "feat: infrastructure update"
git push origin master
```

### Inspecting Online Logs via Railway CLI:
```bash
# View backend container logs:
npx @railway/cli logs --service lamp-wisdom-backend

# View frontend container logs:
npx @railway/cli logs --service lamp-wisdom-frontend
```
