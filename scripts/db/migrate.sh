#!/usr/bin/env bash
set -euo pipefail
dotnet ef database update --project src/backend/Project.Infrastructure --startup-project src/backend/Project.Api
