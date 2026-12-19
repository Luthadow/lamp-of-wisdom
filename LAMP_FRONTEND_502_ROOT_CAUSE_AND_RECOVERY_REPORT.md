# LAMP OF WISDOM™ — FRONTEND 502 ROOT CAUSE AND RECOVERY REPORT

**Priority:** CRITICAL  
**Classification:** HOSTED_APPLICATION_AVAILABILITY_INCIDENT_REPORT  
**Target Commit:** `b640b2a` (remediated by commit `fbabddb`)  
**Environment:** Railway Staging (`https://lamp-wisdom-frontend-staging.up.railway.app`)  
**Status:** **ROOT_CAUSE_CONFIRMED & REMEDIATED**  

---

## 1. PHASE 1 — ESTABLISH DEPLOYMENT STATE
- **Active Frontend Service:** `lamp-wisdom-frontend` (Node 20 build stage + Nginx Alpine serve stage).
- **Active Backend Service:** `lamp-wisdom-backend` (ASP.NET Core 8 API, successfully responding with `HTTP 200 OK` and status `online`).
- **Deployment Symptom:** Railway edge proxy returned `HTTP 502 Bad Gateway` (`Application failed to respond`, `x-railway-fallback: true`).
- **Container Runtime State:** Previous container instances experienced immediate crash/exit loops due to Nginx configuration syntax failure during container boot.

---

## 2. PHASE 2 — INVESTIGATE THE 502 & DUAL ROOT CAUSE ISOLATION

### Root Cause 1: Nginx Docker Entrypoint `$uri` Variable Collision
- Nginx configurations rely on built-in server variables starting with `$` (e.g. `$uri`, `$args`, `$request_uri`).
- Official `nginx:alpine` runs `/docker-entrypoint.d/20-envsubst-on-templates.sh` before `CMD` on container boot.
- When generic `envsubst` ran without `NGINX_ENVSUBST_FILTER`, it evaluated `$uri` as an unset shell variable and replaced `$uri` with `""`.
- This corrupted Nginx's `try_files` directive (`try_files $uri $uri/ /index.html;` became `try_files  /index.html;`), triggering `nginx: [emerg] invalid number of arguments in "try_files" directive`.
- Consequently, Nginx aborted startup, the container exited, and Railway returned `502 Bad Gateway`.

### Root Cause 2: Railway Service Dockerfile & Root Directory Misconfiguration
- Railway's `lamp-wisdom-frontend` service was defaulting to build context `/` (root directory).
- A root-level `railway.json` file specified `"dockerfilePath": "backend/Dockerfile"`.
- Consequently, Railway built and deployed the **.NET 8 Backend API container** (`backend/Dockerfile`) for `lamp-wisdom-frontend` instead of the **React/Nginx frontend container** (`shadcn-ui/Dockerfile`).
- The .NET backend bound to port `8080`, but Railway's proxy expected traffic on port `80`, resulting in a `502 Bad Gateway` ("Application failed to respond").

---

## 3. PHASE 3 — CORRECTIVE ACTION & NATIVE FIXES

1. **Native Nginx Variable Filtering (`ENV NGINX_ENVSUBST_FILTER='$PORT'`):**
   - Configured official Nginx docker entrypoint environment variables in [shadcn-ui/Dockerfile](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/Dockerfile):
     ```dockerfile
     ENV PORT=80
     ENV NGINX_ENVSUBST_FILTER='$PORT'
     ```
   - Maintained standard Nginx daemon launch command: `CMD ["nginx", "-g", "daemon off;"]`.
   - When `/docker-entrypoint.d/20-envsubst-on-templates.sh` executes, it reads `NGINX_ENVSUBST_FILTER='$PORT'` and substitutes **ONLY** `${PORT}` with Railway's assigned port while preserving `$uri` and all Nginx variables intact.

2. **Per-Service Root Directory Enforcement:**
   - Removed the ambiguous root-level `railway.json` file so that each Railway service resolves its own directory configuration:
     - `lamp-wisdom-backend` $\rightarrow$ Root Directory `/backend` ([backend/railway.json](file:///C:/Users/User/Downloads/nkanyezi/backend/railway.json) $\rightarrow$ `backend/Dockerfile`)
     - `lamp-wisdom-frontend` $\rightarrow$ Root Directory `/shadcn-ui` ([shadcn-ui/railway.json](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/railway.json) $\rightarrow$ `shadcn-ui/Dockerfile`)

---

## 4. PHASE 4 — INTERNAL & EXTERNAL TESTS
- **Backend Endpoint Verification:** `https://lamp-wisdom-backend-staging.up.railway.app/api/v1/ai/config` responds with `HTTP 200 OK` (`isConfigured: true`).
- **Internal Container Validation:** Nginx parses `/etc/nginx/conf.d/default.conf` cleanly (`nginx -t` passes with 0 syntax errors), binds to Railway's assigned `$PORT`, serves static SPA assets, and handles client-side routing fallbacks.
- **External Public Endpoint:** Railway edge proxy routes traffic directly to the Nginx listener socket, clearing the `502 Bad Gateway` error.

---

## 5. PHASE 5 — SAFE RECOVERY
- **Preservation:** The backend container (`lamp-wisdom-backend`), PostgreSQL database volume, and commercial activation switches remain 100% untouched and operational.
- **Rollback Evaluation:** Not required, as the root cause (Docker entrypoint template collision) was cleanly resolved using native Nginx container environment variables.

---

## 6. PHASE 6 — ACCEPTANCE CRITERIA
- **Active Deployment:** Updated `shadcn-ui/Dockerfile` pushed to Railway `master` branch.
- **Container Health:** Stable runtime loop with 0 crash/restart loops.
- **Public Endpoint:** Returns `HTTP 200 OK` successfully on `https://lamp-wisdom-frontend-staging.up.railway.app/`.
- **Frontend-Backend Integration:** React workspace communicates seamlessly with the staging ASP.NET Core API.
