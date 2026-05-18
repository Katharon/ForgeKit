#!/usr/bin/env bash
set -euo pipefail
dotnet restore src/backend/Project.slnx
dotnet build src/backend/Project.slnx --no-restore
dotnet test src/backend/Project.slnx --no-build
cd src/frontend/web
pnpm install
pnpm lint
pnpm typecheck
pnpm test
