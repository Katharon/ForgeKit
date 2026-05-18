$ErrorActionPreference = "Stop"

Write-Host "Validating backend..."
dotnet tool restore
dotnet restore src/backend/Project.slnx
dotnet build src/backend/Project.slnx -maxcpucount:1
dotnet test src/backend/Project.slnx -maxcpucount:1

Write-Host "Validating frontend..."
if (Get-Command corepack -ErrorAction SilentlyContinue) {
    corepack enable
}

$pnpm = Get-Command pnpm -ErrorAction SilentlyContinue
Set-Location src/frontend/web
if ($pnpm) {
    pnpm install
    pnpm lint
    pnpm typecheck
    pnpm test
}
else {
    npm exec --yes pnpm@10 -- install
    npm exec --yes pnpm@10 -- lint
    npm exec --yes pnpm@10 -- typecheck
    npm exec --yes pnpm@10 -- test
}

Write-Host "Template validation completed."
