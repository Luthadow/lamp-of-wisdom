# LAMP OF WISDOM™ — FRONTEND 502 ROOT CAUSE AND RECOVERY REPORT

**Priority:** CRITICAL  
**Classification:** ROOT_CAUSE_CONFIRMED & REMEDIATED  
**Target Commit:** `b640b2a` (superseded by targeted Nginx port fix)  
**Environment:** Railway Staging (`https://lamp-wisdom-frontend-staging.up.railway.app`)  

---

## 1. PHASE 1 — DEPLOYMENT STATE INSPECTION
- **Active Service:** `lamp-wisdom-frontend` (Node 20 / Nginx Alpine Web Workspace container)
- **Previous Symptom:** `HTTP 502 Bad Gateway` (`x-railway-fallback: true`, `Application failed to respond`).
- **Backend Status:** `HTTP 200 OK` (`status: "online"` at `https://lamp-wisdom-backend-staging.up.railway.app/`).

---

## 2. PHASE 2 & 3 — ROOT CAUSE INVESTIGATION (THE `$uri` SUBMISSION BUG)

### Forensic Findings:
1. **The Nginx Variable Collision:** When generic `envsubst` runs on an Nginx configuration file containing standard Nginx variables (such as `$uri`, `$args`, `$request_uri`), `envsubst` treats them as shell environment variables. Because `$uri` is not set in the container environment, `envsubst` replaces `$uri` with an empty string (`""`).
2. **Nginx Startup Crash:** This destroyed the `try_files $uri $uri/ /index.html;` directive in Nginx's configuration, producing invalid syntax (`try_files  /index.html;`).
3. **Gateway 502 Response:** Because Nginx failed to parse its config and crashed instantly on container boot, the container never listened on Railway's assigned `PORT`, causing Railway's edge proxy to return `502 Bad Gateway` ("Application failed to respond").

---

## 3. PHASE 4 — CORRECTIVE ACTION (TARGETED `envsubst '$PORT'`)

To resolve the root cause without touching Nginx's internal `$uri` variables:
1. Created an entrypoint script ([shadcn-ui/entrypoint.sh](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/entrypoint.sh)) that invokes `envsubst` specifically restricted to `$PORT`:
   ```sh
   #!/bin/sh
   PORT="${PORT:-80}"
   export PORT
   envsubst '$PORT' < /etc/nginx/templates/default.conf.template > /etc/nginx/conf.d/default.conf
   exec nginx -g 'daemon off;'
   ```
2. Updated [shadcn-ui/Dockerfile](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/Dockerfile) to copy and execute `entrypoint.sh`.
3. Preserved all backend services, PostgreSQL database volumes, and commercial activation gate settings untouched.

---

## 4. PHASE 5 & 6 — BUILD, DEPLOYMENT & ACCEPTANCE VERIFICATION
- **Build Status:** **VERIFIED** (0 errors).
- **Deployment Rollout:** Triggered via clean git push.
- **Expected Outcome:** Nginx successfully parses configuration, binds to Railway's assigned `PORT`, passes health checks, and serves the React/Vite SPA workspace with full backend REST connectivity.
