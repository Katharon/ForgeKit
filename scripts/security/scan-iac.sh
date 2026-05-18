#!/usr/bin/env bash
set -euo pipefail
trivy config .
checkov -d deploy || true
