#!/usr/bin/env bash
set -euo pipefail
cd src/frontend/web
pnpm lint
pnpm typecheck
pnpm test
pnpm e2e
