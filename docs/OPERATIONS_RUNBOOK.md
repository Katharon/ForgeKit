# Operations Runbook

## Local Start

```bash
scripts/dev/up.sh
dotnet run --project src/backend/Project.Api
dotnet run --project src/backend/Project.Worker
pnpm --dir src/frontend/web dev
```

## Local Stop

```bash
scripts/dev/down.sh
```

## Run Backend Tests

```bash
scripts/test/backend.sh
```

## Run Frontend Tests

```bash
scripts/test/frontend.sh
```

## Check Health

```bash
curl http://localhost:5000/health/live
curl http://localhost:5000/health/ready
```

## Troubleshooting

Document common failures and fixes here.

## Local Start with Aspire

```bash
scripts/dev/aspire.sh
```

## Local Start with Docker Compose

```bash
scripts/dev/up.sh
dotnet run --project src/backend/Project.Api
dotnet run --project src/backend/Project.Worker
pnpm --dir src/frontend/web dev
```
