# --- Build stage: install deps and produce the static bundle ---
FROM node:22-alpine AS build
WORKDIR /app

# Copy manifests first so the install layer caches when only source changes.
COPY package.json package-lock.json ./
RUN npm ci

COPY . .
RUN npm run build -- --configuration production

# --- Runtime stage: nginx serving the bundle + proxying /api and /images ---
FROM nginx:alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
# Angular's application builder emits to dist/<project>/browser
COPY --from=build /app/dist/frontend/browser /usr/share/nginx/html
EXPOSE 80
