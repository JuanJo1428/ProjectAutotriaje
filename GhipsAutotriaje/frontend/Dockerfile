# syntax=docker/dockerfile:1

FROM node:24-alpine AS compilacion
WORKDIR /codigo
COPY package.json package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY . .
RUN npm run build

# Sirve el front y le pasa a la API lo que empieza por /api. Corre con un usuario sin privilegios.
FROM nginxinc/nginx-unprivileged:stable-alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=compilacion /codigo/dist/ghips-autotriaje/browser /usr/share/nginx/html
EXPOSE 8080
