# 使用 Debian glibc 建置基底以相容 Vite 8 / Rolldown 原生二進位（最終產物仍採極輕量 Nginx Alpine）
FROM node:22-bookworm-slim AS build
WORKDIR /app

COPY package.json ./
# 依目標容器架構解析原生相依，避免跨 OS lockfile 觸發 npm/cli#4828 缺漏 Vite 8 / Rolldown 綁定
RUN npm install --no-audit --no-fund

COPY . .
# 明確鎖定生產模式打包，禁止帶入 VITE_USE_MOCK
ENV VITE_USE_MOCK=false
RUN npm run build

FROM nginx:1.27-alpine AS runtime
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html

EXPOSE 80

HEALTHCHECK --interval=15s --timeout=5s --start-period=10s --retries=3 \
    CMD wget -q --spider http://127.0.0.1:80/ || exit 1

CMD ["nginx", "-g", "daemon off;"]
