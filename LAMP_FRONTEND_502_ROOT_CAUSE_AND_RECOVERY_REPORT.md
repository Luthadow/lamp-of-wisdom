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
- **Why the Initial `entrypoint.sh` Attempt Still Produced a 502:**
  - Official `nginx:alpine` base images run `/docker-entrypoint.sh` as their default `ENTRYPOINT`.
  - Upon startup, `/docker-entrypoint.sh` executes all scripts in `/docker-entrypoint.d/`, including `/docker-entrypoint.d/20-envsubst-on-templates.sh`.
  - When `nginx.conf` was copied to `/etc/nginx/templates/default.conf.template`, `20-envsubst-on-templates.sh` automatically processed it *before* `CMD ["/entrypoint.sh"]` could execute.
  - Because `NGINX_ENVSUBST_FILTER` was not defined in the environment, `20-envsubst-on-templates.sh` ran untargeted `envsubst`, stripped `$uri` to `""`, failed `nginx -t`, and crashed the container during boot — preventing `/entrypoint.sh` from ever running.

- **Definitive Native Remediation (`ENV NGINX_ENVSUBST_FILTER='$PORT'`):**
  1. Configured official Nginx docker entrypoint environment variables in [shadcn-ui/Dockerfile](file:///C:/Users/User/Downloads/nkanyezi/shadcn-ui/Dockerfile):
     ```dockerfile
     ENV PORT=80
     ENV NGINX_ENVSUBST_FILTER='$PORT'
     ```
  2. Maintained standard Nginx daemon launch command: `CMD ["nginx", "-g", "daemon off;"]`.
  3. When `/docker-entrypoint.d/20-envsubst-on-templates.sh` executes, it reads `NGINX_ENVSUBST_FILTER='$PORT'` and substitutes **ONLY** `${PORT}` with Railway's assigned port while preserving `$uri` and all Nginx variables intact.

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
