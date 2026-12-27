# Build stage
FROM node:20-alpine AS build
WORKDIR /app

# Copy dependency manifests
COPY package.json* pnpm-lock.yaml* ./

# Copy all source files
COPY . .

# Normalize root vs subdirectory context structure if built from repository root
RUN if [ -d "shadcn-ui" ]; then \
      cp -r shadcn-ui/* . && \
      rm -rf shadcn-ui backend ai_fastapi .artifacts; \
    fi

RUN npm install -g pnpm@9.15.9 && pnpm install --frozen-lockfile

RUN pnpm build

# Serve stage with nginx
FROM nginx:alpine AS final
ENV PORT=80
ENV NGINX_ENVSUBST_FILTER='$PORT'

COPY --from=build /app/dist /usr/share/nginx/html
COPY --from=build /app/nginx.conf /etc/nginx/conf.d/default.conf
COPY docker-entrypoint.d/40-api-config.sh /docker-entrypoint.d/40-api-config.sh
RUN chmod +x /docker-entrypoint.d/40-api-config.sh

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
