# Clean Architecture Full-Stack Template

A professional repository template for full-stack applications using:

- .NET backend
- Next.js frontend
- Clean Architecture
- Domain-driven design practices
- vertical feature slices
- test-first development where valuable
- open-source-first infrastructure and observability
- human + AI-assisted development workflows

This template is designed for both humans and coding agents.

## Template Goals

This template should make the following things explicit:

- architecture boundaries;
- project references;
- feature-slice workflow;
- testing strategy;
- dependency management;
- local development setup;
- Development / Staging / Production configuration;
- deployment artifact layout;
- scripts vs deployment artifacts;
- observability baseline;
- security baseline;
- Codex/agent prompting conventions;
- pull request and review standards.

## Repository Layout

```text
.
├── .devcontainer/
├── .github/
│   ├── ISSUE_TEMPLATE/
│   └── workflows/
├── .template.config/
├── .vscode/
├── docs/
│   ├── examples/
│   └── slices/
├── src/
│   ├── backend/
│   └── frontend/
├── tests/
│   ├── backend/
│   └── e2e/
├── deploy/
│   ├── compose/
│   ├── docker/
│   ├── helm/
│   ├── kubernetes/
│   ├── observability/
│   └── terraform/
├── scripts/
│   ├── ci/
│   ├── db/
│   ├── deploy/
│   ├── dev/
│   ├── template/
│   └── test/
└── tools/
```

## Environment Names

Use these environment names consistently:

```text
Development
Staging
Production
```

Short names are allowed in filenames and commands:

```text
dev
staging
prod
```

Examples:

```text
appsettings.Development.json
appsettings.Staging.json
appsettings.Production.json
docker-compose.dev.yml
values-development.yaml
values-staging.yaml
values-production.yaml
```

## deploy/ vs scripts/

Use `deploy/` for deployment artifacts and desired state.

Use `scripts/` for executable automation.

Rule:

```text
deploy/ describes what should exist.
scripts/ performs actions.
```

Examples:

```text
deploy/helm/project/values-staging.yaml
scripts/deploy/deploy-staging.sh
```

## Backend Projects

```text
Project.Domain
Project.Application
Project.Infrastructure
Project.Composition
Project.Api
Project.Worker
```

## Test Projects

```text
Project.Domain.Tests
Project.Application.Tests
Project.Infrastructure.Tests
Project.Api.Tests
Project.Worker.Tests
Project.Architecture.Tests
Project.E2E.Tests
```

Use separate test projects for serious applications. Use one test project only for small exercises or prototypes.

## Main Workflow

```text
Once:
Architecture frame + domain map + slice plan.

Per feature slice:
Refine domain
Write domain tests
Implement domain
Write application tests
Implement application
Implement infrastructure
Test infrastructure
Implement API
Test API
Implement frontend
Test frontend/E2E
Smoke test
Refactor
Review
Merge
```

## First Steps After Creating a Repository

1. Rename `Project` to your real product name.
2. Review `docs/TEMPLATE_USAGE.md`.
3. Run template rename script from `scripts/template/`.
4. Generate/validate package lock files.
5. Run backend build/tests.
6. Run frontend install/lint/typecheck/tests.
7. Commit the initialized baseline.


## Backend Folder Convention

Backend folders include placeholder `Feature` folders where feature-specific code belongs.

Example:

```text
Project.Application/
  _FeatureTemplate/
    Commands/
    Queries/
    DTOs/
    Validators/
    Services/
```

Rename `Feature` to real feature areas such as `Customers`, `ManagedHosts`, `Secrets`, or `JobRuns`.

See `docs/BACKEND_FOLDER_STRUCTURE.md`.

## Scripts and Deployment

Environment-specific deployment scripts are available under:

```text
scripts/deploy/development/
scripts/deploy/staging/
scripts/deploy/production/
```

Deployment artifacts remain under `deploy/`.

See `docs/SCRIPTS_AND_DEPLOY.md`.


## DevSecOps Baseline

This template includes GitHub Actions and GitLab CI examples for:

- build and tests;
- dependency scanning;
- secret detection;
- CodeQL/SAST-style scanning;
- container scanning;
- IaC scanning;
- SBOM generation;
- release and deployment skeletons.

See:

```text
docs/DEVSECOPS.md
docs/SECRETS_AND_ENVIRONMENTS.md
docs/SUPPLY_CHAIN_SECURITY.md
docs/KUBERNETES_READY.md
docs/ASPIRE.md
```

## Code Style

This template uses a strict modern analyzer setup:

```text
.editorconfig
.NET analyzers
TreatWarningsAsErrors
StyleCop.Analyzers
Meziantou.Analyzer
```

See:

```text
docs/CODE_STYLE_AND_ANALYZERS.md
```

## Aspire

Aspire AppHost is included as an optional Development orchestration path:

```bash
scripts/dev/aspire.sh
```

Docker Compose remains available:

```bash
scripts/dev/up.sh
```

See:

```text
docs/ASPIRE.md
```

## Frontend UI Default

This template uses Tailwind CSS by default.

MUI is not included by default because Tailwind gives more control over the final visual identity and avoids the typical component-framework look.

See:

```text
docs/FRONTEND_ARCHITECTURE.md
```

## Package Manager

The default package manager is pnpm.

npm is still possible; see:

```text
docs/PACKAGE_MANAGER.md
```

## GitOps

GitOps skeletons for Argo CD and Flux are included under:

```text
deploy/gitops/
```

See:

```text
docs/GITOPS.md
```

## Final Hardening

This v8 template includes:

```text
docs/VALIDATION.md
docs/TEMPLATE_STATUS.md
pinned frontend package versions
pre-commit config
more complete Helm skeleton
Kubernetes ingress/service accounts
Terraform environment skeletons
template validation scripts
```

Before using it as a real project baseline, run:

```bash
scripts/validate-template.sh
```

## v9 Status

v9 is the hardened public-template candidate.

It corrects the main v8 audit findings around:

```text
StyleCop default strictness
OpenTelemetry endpoint wiring
OpenTelemetry logging
Health check separation
Docker Compose env-file usage
Next.js standalone Docker output
Kubernetes serviceAccountName usage
Kubernetes image tag defaults
NetworkPolicy opt-in hardening
GitHub repository publishing docs
GitLab CI rules
```

See:

```text
docs/GITHUB_REPOSITORY_SETUP.md
docs/TEMPLATE_STATUS.md
docs/VALIDATION.md
```
