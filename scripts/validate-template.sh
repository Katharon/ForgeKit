#!/usr/bin/env bash
set -euo pipefail

echo "Validating backend..."
dotnet tool restore
dotnet restore src/backend/Project.slnx
dotnet build src/backend/Project.slnx
dotnet test src/backend/Project.slnx

echo "Validating frontend..."
corepack enable
cd src/frontend/web
pnpm install
pnpm lint
pnpm typecheck
pnpm test

echo "Template validation completed."
