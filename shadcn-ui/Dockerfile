# Build stage
FROM node:20-alpine AS build
WORKDIR /app

# Copy root or subdirectory dependency manifests
COPY package.json* pnpm-lock.yaml* ./
COPY shadcn-ui/package.json* shadcn-ui/pnpm-lock.yaml* ./

RUN npm install -g pnpm && pnpm install --frozen-lockfile

# Copy all source files
COPY . .

# Normalize root vs subdirectory context structure
RUN if [ -d "shadcn-ui" ]; then cp -rn shadcn-ui/* . ; fi

RUN pnpm build

# Serve stage with nginx
FROM nginx:alpine AS final
ENV PORT=80
ENV NGINX_ENVSUBST_FILTER='$PORT'

COPY --from=build /app/dist /usr/share/nginx/html
COPY --from=build /app/nginx.conf /etc/nginx/templates/default.conf.template

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
