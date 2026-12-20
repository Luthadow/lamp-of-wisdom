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
RUN if [ -d "shadcn-ui/src" ]; then cp -rf shadcn-ui/* . ; fi

RUN pnpm build

# Serve stage with nginx
FROM nginx:alpine AS final
ENV PORT=80

COPY --from=build /app/dist /usr/share/nginx/html
COPY --from=build /app/nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
