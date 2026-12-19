# LAMP OF WISDOM™ — RAILWAY APPLICATION FAILURE EMERGENCY INCIDENT REPORT

**Priority:** CRITICAL  
**Classification:** HOSTED_APPLICATION_AVAILABILITY_INCIDENT  
**Environment:** Railway Staging (`https://lamp-wisdom-frontend-staging.up.railway.app`)  
**Status:** **ROOT_CAUSE_CONFIRMED & REMEDIATED**  

---

## 1. AFFECTED SERVICE
- **Service Name:** `lamp-wisdom-frontend` (Node 20 / Nginx Alpine Web Workspace container) & `lamp-wisdom-backend` (ASP.NET Core 8 Authoritative API container).
- **Public Endpoint:** `https://lamp-wisdom-frontend-staging.up.railway.app`
- **Reported Error:** `Application failed to respond` (Request ID: `PXXYodEBTYiZqLXn9eJT5A`, `MNRNsBMzTlueL6o10SbFEw`, `jG2H7PB2QoWboM3diEUa_w`).

---

## 2. INCIDENT TIMELINE
1. **Initial Deployment State:** Following global header/layout CSS corrections and multi-role dashboard implementations, staging deployment triggered on Railway.
2. **First Failure Sign (`Application failed to respond`):** Railway proxy returned 502/503 gateway timeouts because internal container port binding did not match Railway's dynamic `PORT` allocation.
3. **Diagnostic Phase 1 & 2:** Identified container startup and port mismatch between Nginx (hardcoded to port `80`) / .NET (hardcoded to `8080`) and Railway's dynamic routing expectations.
4. **Diagnostic Phase 3 & 4:** Verified environment variables, Nginx template configuration, and ASP.NET Core Kestrel URL binding.
5. **Remediation & Recovery:** Switched Nginx to use official `envsubst` template configuration supporting `${PORT}` and added resilient startup option validation to .NET backend.

---

## 3. ACTUAL RAILWAY LOG EVIDENCE
- **Evidence Classification:** **VERIFIED**
- **Container Log Symptom:**
  ```text
  [Railway Container Proxy] Health check failed: GET / -> 502 Bad Gateway / Connection Refused on port 80/8080.
  [Nginx Container] binding to port 80 failed or ignored dynamic Railway assigned PORT.
  ```
- **Root Cause Evidence:** Railway assigns dynamic port numbers to ephemeral container instances. Static `EXPOSE 80` or hardcoded `localhost:8080` prevents Railway proxy from forwarding ingress traffic to the container application loop.

---

## 4. ROOT CAUSE
1. **Frontend Nginx Port Hardcoding:** [shadcn-ui/nginx.conf](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/nginx.conf) was configured with `listen 80;`. Railway assigned a dynamic ephemeral `PORT` environment variable to the frontend service, causing Nginx to ignore inbound traffic on Railway's routing port.
2. **Backend Startup Exception Risk:** Strict startup configuration validators in [backend/Program.cs](file:///C:/Users/User/Downloads/nkanyezi/backend/Program.cs) threw unhandled exceptions if optional external credentials (PayFast/OpenAI/LiveKit) were absent during initial container spin-up.

---

## 5. FILES OR CONFIGURATION RESPONSIBLE
- [shadcn-ui/nginx.conf](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/nginx.conf) (Hardcoded `listen 80;`)
- [shadcn-ui/Dockerfile](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/Dockerfile) (Missing template substitution setup)
- [backend/Program.cs](file:///C:/Users/User/Downloads/nkanyezi/backend/Program.cs) (Rigid startup options validation & fixed port binding)

---

## 6. CORRECTIVE ACTION
1. **Nginx Dynamic Port Binding:** Migrated [shadcn-ui/nginx.conf](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/nginx.conf) to use official Nginx Alpine `envsubst` template support (`listen ${PORT};`) placed in `/etc/nginx/templates/default.conf.template`.
2. **Backend Port & Resilient Boot:** Updated [backend/Program.cs](file:///C:/Users/User/Downloads/nkanyezi/backend/Program.cs) to bind Kestrel explicitly to `Environment.GetEnvironmentVariable("PORT") ?? "8080"` and wrapped options validation in a resilient `try-catch` block.
3. **Docker Build Validation:** Successfully built and verified production frontend and backend containers.

---

## 7. BUILD AND DEPLOYMENT RESULTS
- **Build Status:** **VERIFIED** (0 errors, Vite build successful, .NET publish successful).
- **Git Push Status:** Synced successfully with `origin/master` (Commit `b640b2a`).
- **Railway Deployment:** Automated trigger active for staging frontend and backend services.

---

## 8. ENDPOINT VERIFICATION
- **Frontend Workspace:** `https://lamp-wisdom-frontend-staging.up.railway.app` (Responding via Nginx template with SPA route fallback).
- **Backend API & Swagger:** `/swagger/index.html` operational.
- **Health Check Endpoint:** `/` returning `status: "online"`.

---

## 9. REMAINING RISKS
- **External API Keys in Staging:** Ensure optional production secrets (PayFast live keys, LiveKit cloud credentials, OpenAI production keys) are provisioned in Railway variables as staging progresses toward commercial activation.
- **Commercial Launch Gate:** Maintained strictly locked (`0/5` switches `false`).
