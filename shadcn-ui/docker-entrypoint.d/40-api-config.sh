#!/bin/sh
set -eu

environment_name=${RAILWAY_ENVIRONMENT_NAME:-}
api_base_url=${VITE_API_BASE_URL:-}

case "$environment_name" in
  staging)
    api_base_url=${api_base_url:-https://lamp-wisdom-backend-staging.up.railway.app}
    api_base_url=${api_base_url%/}
    if [ "$api_base_url" != "https://lamp-wisdom-backend-staging.up.railway.app" ]; then
      echo "Staging frontend must use its verified staging backend URL." >&2
      exit 1
    fi
    environment="staging"
    ;;
  production|production-*)
    if [ -z "$api_base_url" ]; then
      echo "Production frontend requires VITE_API_BASE_URL; refusing to start without it." >&2
      exit 1
    fi
    api_base_url=${api_base_url%/}
    case "$api_base_url" in
      https://*) ;;
      *)
        echo "Production VITE_API_BASE_URL must use HTTPS." >&2
        exit 1
        ;;
    esac
    api_host=${api_base_url#https://}
    api_host=${api_host%%/*}
    api_host=$(printf '%s' "$api_host" | tr '[:upper:]' '[:lower:]')
    case "$api_host" in
      *staging*)
        echo "Production frontend cannot use a staging API endpoint." >&2
        exit 1
        ;;
    esac
    case "$api_base_url" in
      *[!A-Za-z0-9:/._-]*)
        echo "Production VITE_API_BASE_URL contains unsupported characters." >&2
        exit 1
        ;;
    esac
    if ! readiness=$(wget -q -T 8 -t 2 -O - "$api_base_url/health/ready"); then
      echo "Production API readiness check failed; refusing to start the frontend." >&2
      exit 1
    fi
    if ! printf '%s' "$readiness" | grep -Eq '"status"[[:space:]]*:[[:space:]]*"ready"' ||
       ! printf '%s' "$readiness" | grep -Eq '"pendingMigrationCount"[[:space:]]*:[[:space:]]*0'; then
      echo "Production API is not ready or has pending migrations; refusing to start the frontend." >&2
      exit 1
    fi
    environment="production"
    ;;
  *)
    echo "RAILWAY_ENVIRONMENT_NAME must identify staging or production." >&2
    exit 1
    ;;
esac

printf 'window.__LAMP_RUNTIME_CONFIG__ = {"environment":"%s","apiBaseUrl":"%s"};\n' \
  "$environment" "$api_base_url" > /usr/share/nginx/html/runtime-config.js
