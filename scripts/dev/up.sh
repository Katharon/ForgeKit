#!/usr/bin/env bash
set -euo pipefail

ENV_FILE="deploy/compose/.env"

if [ ! -f "$ENV_FILE" ]; then
  ENV_FILE="deploy/compose/.env.example"
fi

docker compose --env-file "$ENV_FILE" -f deploy/compose/docker-compose.dev.yml up -d
