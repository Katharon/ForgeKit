#!/usr/bin/env bash
set -euo pipefail

echo "Checking required tools..."

check() {
  if command -v "$1" >/dev/null 2>&1; then
    echo "OK: $1 -> $($1 --version 2>/dev/null | head -n 1 || true)"
  else
    echo "MISSING: $1"
  fi
}

check dotnet
check node
check corepack
check docker
check git

echo "Optional tools:"
for tool in pnpm kubectl helm terraform trivy checkov gitleaks syft cosign; do
  if command -v "$tool" >/dev/null 2>&1; then
    echo "OK: $tool"
  else
    echo "optional missing: $tool"
  fi
done
