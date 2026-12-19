#!/bin/sh
PORT="${PORT:-80}"
export PORT
echo "Substituting PORT=$PORT into Nginx template (preserving Nginx \$uri variables)..."
envsubst '$PORT' < /etc/nginx/templates/default.conf.template > /etc/nginx/conf.d/default.conf
exec nginx -g 'daemon off;'
