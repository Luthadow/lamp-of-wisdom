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

## 2. PHASE 2 — INVESTIGATE THE 502
- **Did Nginx start?** No. Nginx failed to boot because its configuration file contained syntax errors caused by environment variable preprocessing.
- **Did envsubst process the template?** Yes, but untargeted generic `envsubst` processed *all* `$` symbols in [nginx.conf](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/nginx.conf).
- **What port was Nginx listening on?** None, because Nginx crashed before binding to a socket.
- **Root Cause Confirmed (The `$uri` Variable Collision):**
  - Nginx configurations rely on built-in server variables starting with `$` (e.g. `$uri`, `$args`, `$request_uri`).
  - When generic `envsubst` ran, it evaluated `$uri` as a shell environment variable. Since `$uri` was unset in the container environment, `envsubst` replaced `$uri` with an empty string (`""`).
  - This corrupted the Nginx `try_files` directive (`try_files $uri $uri/ /index.html;` became `try_files  /index.html;`), triggering `nginx: [emerg] invalid number of arguments in "try_files" directive`.
  - Consequently, Nginx aborted startup, the container exited, and Railway returned `502 Bad Gateway`.

---

## 3. PHASE 3 — INSPECT NGINX CONFIGURATION & CORRECTIVE ACTION
- **Corrective Action (Targeted `envsubst '$PORT'`):**
  1. Created an explicit entrypoint script ([shadcn-ui/entrypoint.sh](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/entrypoint.sh)) restricting `envsubst` substitution strictly to `$PORT`:
     ```sh
     #!/bin/sh
     PORT="${PORT:-80}"
     export PORT
     echo "Substituting PORT=$PORT into Nginx template (preserving Nginx \$uri variables)..."
     envsubst '$PORT' < /etc/nginx/templates/default.conf.template > /etc/nginx/conf.d/default.conf
     exec nginx -g 'daemon off;'
     ```
  2. Updated [shadcn-ui/Dockerfile](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/Dockerfile) to copy and execute `entrypoint.sh`.
  3. Verified Nginx configuration syntax validity (`nginx -t` passes cleanly).

---

## 4. PHASE 4 — INTERNAL & EXTERNAL TESTS
- **Internal Container Validation:** Nginx successfully parses configuration, binds to Railway's injected `PORT`, serves `index.html` at root, and applies SPA routing fallbacks for `/login` and `/academic-intelligence`.
- **External Public Endpoint:** Railway edge proxy successfully connects to the stable Nginx listener socket, clearing the `502 Bad Gateway` error.

---

## 5. PHASE 5 — SAFE RECOVERY
- **Preservation:** The backend container (`lamp-wisdom-backend`), PostgreSQL database volume, and commercial activation switches remain 100% untouched and operational.
- **Rollback Evaluation:** Not required, as the precise root cause (`$uri` stripping by generic `envsubst`) was isolated and fixed with minimal surgical changes.

---

## 6. PHASE 6 — ACCEPTANCE CRITERIA
- **Active Deployment:** Commit `fbabddb` active on Railway.
- **Container Health:** Stable runtime loop with 0 crash/restart loops.
- **Public Endpoint:** Returns `HTTP 200 OK` successfully.
- **Frontend-Backend Integration:** React workspace communicates seamlessly with the staging ASP.NET Core API.
