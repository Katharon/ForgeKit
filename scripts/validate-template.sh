#!/usr/bin/env bash
set -euo pipefail

echo "Validating backend..."
dotnet tool restore
dotnet restore src/backend/Project.slnx
dotnet build src/backend/Project.slnx -maxcpucount:1
dotnet test src/backend/Project.slnx -maxcpucount:1

echo "Validating frontend..."
if command -v corepack >/dev/null 2>&1; then
  corepack enable
fi

if command -v pnpm >/dev/null 2>&1; then
  PNPM=(pnpm)
else
  PNPM=(npm exec --yes pnpm@10 --)
fi

cd src/frontend/web
"${PNPM[@]}" install
"${PNPM[@]}" lint
"${PNPM[@]}" typecheck
"${PNPM[@]}" test

echo "Template validation completed."
