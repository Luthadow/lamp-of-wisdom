# Lamp of Wisdom™ — Cloud Hosting & Online Deployment Guide

**Target Platform:** Railway (`https://railway.app`) & Vercel / Render
**Topology:** 2-Tier Full-Stack Cloud Deployment with Managed PostgreSQL & LiveKit Cloud WebSockets SFU

---

## 1. Hosting Architecture Overview

To host the entire Lamp of Wisdom™ system online in production, the application is structured into two primary cloud services plus managed cloud dependencies:
1. **Backend API & Python FastAPI Service:** Hosted on Railway or Render using `ai_fastapi/Dockerfile`.
2. **Frontend React Web Workspace (`shadcn-ui`):** Hosted on Vercel, Netlify, or Railway (via `shadcn-ui/Dockerfile`).
3. **Managed PostgreSQL Database:** Hosted on Railway, Supabase, or Neon.
4. **LiveKit Cloud WebRTC SFU:** Hosted on LiveKit Cloud (`wss://...`) for 400-learner simultaneous live tutoring.

---

## 2. Step-by-Step Deployment Guide (Railway + Vercel)

### Step 1: Deploy Managed PostgreSQL Database
1. Create a project on [Railway](https://railway.app).
2. Add a **PostgreSQL** database service.
3. Copy the internal or public connection string (`DATABASE_URL`).

### Step 2: Deploy the Backend API (`ai_fastapi`)
1. Connect your repository to Railway as a new service using the root or `ai_fastapi/` folder (`ai_fastapi/Dockerfile`).
2. Configure environment variables in Railway:
   - `DATABASE_URL` = `<Your Managed PostgreSQL URL>`
   - `OPENAI_API_KEY` = `<Your OpenAI API Key>`
   - `LIVEKIT_API_KEY` = `<Your LiveKit API Key>`
   - `LIVEKIT_API_SECRET` = `<Your LiveKit API Secret>`
   - `LIVEKIT_URL` = `wss://your-project.livekit.cloud`
   - `ENVIRONMENT` = `production`
3. Deploy the backend service and verify the health check endpoint: `https://<your-backend-url>/api/v1/health`.

### Step 3: Deploy the Frontend Workspace (`shadcn-ui`)
1. Deploy the `shadcn-ui/` frontend to **Vercel** or **Netlify** (or as a second service on Railway using `shadcn-ui/Dockerfile`).
2. Set the build command: `pnpm build` (or `npm run build`).
3. Set the output directory: `dist`.
4. Configure frontend environment variables:
   - `VITE_API_BASE_URL` = `https://<your-backend-url>`
5. Deploy the frontend and access the live application URL.

---

## 3. Production Activation Safety Note

Per enterprise launch governance, all live payment, payout, and billing activation switches remain **strictly BLOCKED (`false`)** in cloud environment variables until explicit owner approval is granted.
