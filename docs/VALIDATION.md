# Validation

This document defines how to validate the template and projects created from it.

## Important Status

This repository template is designed to be buildable, but the generated ZIP artifact itself has not run `dotnet build` or `pnpm install` inside the artifact creation environment.

After creating a real repository, run the full validation commands below and commit any generated lockfiles.

## Prerequisites

Required:

```text
.NET SDK 10
Node.js 22.13+
Corepack or npm for pnpm bootstrapping
pnpm 10+
Docker
Git
```

Recommended:

```text
kubectl
helm
terraform
trivy
checkov
gitleaks
syft
cosign
```

## First-Time Validation

```bash
corepack enable # optional when Corepack is available
dotnet tool restore
dotnet restore src/backend/Project.slnx
dotnet build src/backend/Project.slnx -maxcpucount:1
dotnet test src/backend/Project.slnx -maxcpucount:1

cd src/frontend/web
pnpm install
pnpm lint
pnpm typecheck
pnpm test
pnpm e2e
```

## Backend Validation

```bash
dotnet restore src/backend/Project.slnx
dotnet build src/backend/Project.slnx -maxcpucount:1
dotnet test src/backend/Project.slnx -maxcpucount:1
dotnet format src/backend/Project.slnx --verify-no-changes
```

## Frontend Validation

```bash
cd src/frontend/web
pnpm install
pnpm lint
pnpm typecheck
pnpm test
pnpm e2e
```

## Security Validation

```bash
scripts/security/scan-secrets.sh
scripts/security/scan-iac.sh
scripts/security/generate-sbom.sh
```

## Kubernetes Validation

```bash
kubectl kustomize deploy/kubernetes/overlays/development
kubectl kustomize deploy/kubernetes/overlays/staging
kubectl kustomize deploy/kubernetes/overlays/production
```

## Helm Validation

```bash
helm lint deploy/helm/project
helm template project deploy/helm/project
```

## Terraform Validation

```bash
cd deploy/terraform/environments/development
terraform init
terraform validate
```

## Aspire Validation

```bash
dotnet run --project src/backend/Project.AppHost
```

## Docker Compose Validation

```bash
scripts/dev/up.sh
scripts/dev/down.sh
```

## Release Candidate Checklist

Before declaring a template version final:

- [ ] backend restore/build/test passes
- [ ] frontend install/lint/typecheck/test passes
- [ ] Aspire AppHost compiles
- [ ] Docker Compose starts
- [ ] scripts are executable
- [ ] secret scan passes
- [ ] IaC scan is reviewed
- [ ] Kubernetes manifests render
- [ ] Helm chart lints
- [ ] `.env` files are ignored
- [ ] `.env.example` files are committed
- [ ] docs are consistent

## Important v9 Note

The ZIP artifact is generated, not built in this environment.

The first real repository initialization should run:

```bash
scripts/validate-template.sh
```

If the frontend lockfile is still the placeholder, run:

```bash
corepack enable
pnpm install
git add pnpm-lock.yaml
git commit -m "Generate frontend lockfile"
```


## Known SLNX Validation Error

If you see:

```text
Solution folder path '/src' must start and end with '/'.
```

then your `src/backend/Project.slnx` still contains invalid folder entries like:

```xml
<Folder Name="/src" />
<Folder Name="/tests" />
```

Fix by removing those folder entries or using valid SLNX folder paths. v10 removes them entirely.
