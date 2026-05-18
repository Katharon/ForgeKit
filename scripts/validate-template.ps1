$ErrorActionPreference = "Stop"

Write-Host "Validating backend..."
dotnet tool restore
dotnet restore src/backend/Project.slnx
dotnet build src/backend/Project.slnx
dotnet test src/backend/Project.slnx

Write-Host "Validating frontend..."
corepack enable
Set-Location src/frontend/web
pnpm install
pnpm lint
pnpm typecheck
pnpm test

Write-Host "Template validation completed."
