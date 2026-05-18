FROM node:22-alpine AS deps
WORKDIR /app
RUN corepack enable
COPY package.json pnpm-lock.yaml pnpm-workspace.yaml ./
COPY src/frontend/web/package.json ./src/frontend/web/package.json
COPY src/frontend/web/.npmrc ./src/frontend/web/.npmrc
RUN pnpm install --frozen-lockfile

FROM node:22-alpine AS build
WORKDIR /app
RUN corepack enable
COPY --from=deps /app/node_modules ./node_modules
COPY --from=deps /app/src/frontend/web/node_modules ./src/frontend/web/node_modules
COPY package.json pnpm-lock.yaml pnpm-workspace.yaml ./
COPY src/frontend/web ./src/frontend/web
WORKDIR /app/src/frontend/web
RUN pnpm build

FROM node:22-alpine AS runtime
WORKDIR /app
ENV NODE_ENV=production
ENV PORT=3000
RUN addgroup --system --gid 1001 nodejs && adduser --system --uid 1001 nextjs
COPY --from=build /app/src/frontend/web/public ./src/frontend/web/public
COPY --from=build /app/src/frontend/web/.next/static ./src/frontend/web/.next/static
COPY --from=build --chown=nextjs:nodejs /app/src/frontend/web/.next/standalone ./
USER nextjs
EXPOSE 3000
CMD ["node", "src/frontend/web/server.js"]
