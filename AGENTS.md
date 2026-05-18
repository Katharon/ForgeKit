# Agent Instructions

This repository is designed to be used by humans and AI coding agents.

## Required Reading Order

Before changing code, read:

1. `README.md`
2. `docs/PROJECT_STRUCTURE.md`
3. `docs/ARCHITECTURE.md`
4. `docs/BACKEND_FOLDER_STRUCTURE.md`
5. `docs/DEVELOPMENT_WORKFLOW.md`
6. `docs/TESTING.md`
7. `docs/DEPENDENCIES.md`
8. `docs/SCRIPTS_AND_DEPLOY.md`
9. `docs/CODEX_WORKFLOW.md`
10. `docs/VALIDATION.md`
11. relevant existing files for the requested feature

## Hard Architecture Rules

- Domain must not reference Application, Infrastructure, Composition, Api, Worker, or Web.
- Application may reference Domain only.
- Application must not reference Infrastructure.
- Infrastructure may reference Application and Domain.
- Composition may reference Application and Infrastructure.
- Api and Worker should reference Application and Composition.
- Api must not directly use EF Core, DbContext, repositories, external provider implementations, SSH clients, process runners, or secret storage implementations.
- Worker handles background and long-running work.
- Frontend communicates with backend through HTTP APIs only.
- Do not bypass Application from Api or Worker.
- Do not add unused abstractions.
- Do not log secrets.

## Feature Folder Rule

Where useful, organize by feature:

```text
Application/_FeatureTemplate/Commands
Application/_FeatureTemplate/Queries
Application/_FeatureTemplate/DTOs
Application/_FeatureTemplate/Validators
Application/_FeatureTemplate/Services

Api/Endpoints/Feature
Api/Contracts/Feature

Infrastructure/Persistence/Configurations/Feature
Infrastructure/Persistence/Repositories/Feature
```

`Feature` is a placeholder. Rename it to the real feature area.

## Standard Backend Validation

```bash
dotnet restore src/backend/Project.slnx
dotnet build src/backend/Project.slnx
dotnet test src/backend/Project.slnx
```

## Standard Frontend Validation

```bash
cd src/frontend/web
pnpm install
pnpm lint
pnpm typecheck
pnpm test
pnpm e2e
```

## Agent Rules

Do not perform broad rewrites unless explicitly requested.

Work in vertical feature slices.

Always update tests when changing behavior.

Always update docs when changing architecture, configuration, folder conventions, or workflow.

Prefer explicit small changes over large hidden rewrites.


## DevSecOps Rules

- Do not commit real `.env` files.
- Commit only `.env.example` files.
- Do not add plaintext secrets to appsettings files.
- Use environment variables, user secrets, Kubernetes Secrets, External Secrets, SOPS, Vault/OpenBao, or CI environment secrets.
- Production deployments must not rely on local `.env` files.
- Kubernetes manifests must use non-root containers where possible.
- Container images should be scanned and signed in real production pipelines.

## Frontend UI Rule

Tailwind CSS is the default styling system.

Do not add MUI, Bootstrap, Chakra, Mantine, or another component framework unless the feature explicitly requires it and the decision is documented.

Prefer local reusable components in `src/shared/ui/`.
