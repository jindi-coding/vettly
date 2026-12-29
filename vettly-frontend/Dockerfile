# dependencies stage
FROM node:20-alpine AS deps
WORKDIR /app

# Install all dependencies (including dev) — needed to build (tailwindcss etc.)
COPY vettly-frontend/package*.json ./
RUN npm ci

# builder stage
FROM node:20-alpine AS builder
WORKDIR /app

ENV NEXT_TELEMETRY_DISABLED=1
ENV NODE_ENV=production

# NEXT_PUBLIC_* are inlined into the client bundle at build time, so they must
# be present BEFORE `npm run build`. Pass them via --build-arg / compose build.args.
ARG NEXT_PUBLIC_APP_NAME=Vettly
ARG NEXT_PUBLIC_APP_URL
# localhost default is dev-only — override via build-arg for prod.
ARG NEXT_PUBLIC_API_BASE_URL=https://localhost:7108/api/v1
ARG NEXT_PUBLIC_GOOGLE_CLIENT_ID=717403915287-bjkg50rko5ev09rnp6hi4nvdto4kq0tp.apps.googleusercontent.com
ARG NEXT_PUBLIC_GOOGLE_MAPS_API_KEY=AIzaSyB3qx8ASmr8vTbliDRjCjxddhBg9pof-P0
ARG NEXT_PUBLIC_ENABLE_MOCKS=false
ENV NEXT_PUBLIC_APP_NAME=$NEXT_PUBLIC_APP_NAME \
    NEXT_PUBLIC_APP_URL=$NEXT_PUBLIC_APP_URL \
    NEXT_PUBLIC_API_BASE_URL=$NEXT_PUBLIC_API_BASE_URL \
    NEXT_PUBLIC_GOOGLE_CLIENT_ID=$NEXT_PUBLIC_GOOGLE_CLIENT_ID \
    NEXT_PUBLIC_GOOGLE_MAPS_API_KEY=$NEXT_PUBLIC_GOOGLE_MAPS_API_KEY \
    NEXT_PUBLIC_ENABLE_MOCKS=$NEXT_PUBLIC_ENABLE_MOCKS

# Copy installed dependencies from deps stage
COPY --from=deps /app/node_modules ./node_modules
COPY vettly-frontend/. .

# Build Next.js application
RUN npm run build

# runner stage
FROM node:20-alpine AS runner
WORKDIR /app

ENV NODE_ENV=production
ENV NEXT_TELEMETRY_DISABLED=1

# Create non-root user for security
RUN addgroup --system --gid 1001 nodejs && \
    adduser --system --uid 1001 --ingroup nodejs nextjs

# Copy built application. Standalone output does NOT include public/ — without
# this copy, /marketing/photos/*, /favicon.ico and the rest of the static
# assets 500 inside the container.
COPY --from=builder /app/.next/standalone ./
COPY --from=builder /app/.next/static ./.next/static
COPY --from=builder /app/public ./public

# Set ownership
RUN chown -R nextjs:nodejs /app

USER nextjs

EXPOSE 3000

ENV PORT=3000
ENV HOSTNAME="0.0.0.0"

CMD ["node", "server.js"]
