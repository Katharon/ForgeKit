# Template Status

## Version

v8 final-hardening candidate

## Status

This template is intended as a production-ready baseline, not a finished production application.

It includes:

- Clean Architecture project layout
- .NET backend skeleton
- Next.js frontend skeleton
- Tailwind UI baseline
- Aspire Development AppHost
- Docker Compose development stack
- Kubernetes base and overlays
- Helm skeleton
- Terraform skeleton
- GitOps skeleton for Argo CD and Flux
- GitHub Actions
- GitLab CI
- DevSecOps scanning templates
- Observability baseline
- Secret management conventions
- Strict analyzer and style setup
- Vertical feature slice workflow
- Codex/AI-agent workflow documentation

## Still Project-Specific

Every real project must still define:

- product/domain model
- authentication/authorization model
- tenant model
- real database schema
- real API contracts
- real Kubernetes ingress/TLS/cert-manager strategy
- real secret provider
- real backup/restore strategy
- real observability dashboards
- real alerting thresholds
- real deployment target
- real SLO/SLA requirements

## Finalization Rule

A concrete repository created from this template is not considered initialized until:

```bash
dotnet build src/backend/<Name>.slnx
dotnet test src/backend/<Name>.slnx
pnpm --dir src/frontend/web install
pnpm --dir src/frontend/web lint
pnpm --dir src/frontend/web typecheck
pnpm --dir src/frontend/web test
```

all pass.

## v9 Hardening Notes

v9 fixes known v8 inconsistencies:

- StyleCop documentation rules are pedantic opt-in, not default build blockers.
- OTLP endpoint configuration is actually applied.
- OpenTelemetry logging is wired.
- Health checks separate live and ready checks.
- Docker Compose uses environment interpolation.
- Next.js uses standalone output for container self-hosting.
- Kubernetes base no longer includes a self-blocking default-deny NetworkPolicy.
- Kubernetes service accounts are actually referenced by pods.
- Kubernetes images no longer use `latest`.
- GitLab CI uses `rules` instead of legacy `only`.
- GitHub repository setup is documented.


## v10 Validation Fix Notes

v10 fixes the first validation blocker found in a real repository:

- removed invalid SLNX folder entries (`/src`, `/tests`) that were rejected by the .NET SLNX parser;
- updated local .NET tools (`dotnet-ef` and `reportgenerator`) to current .NET 10-compatible patch versions;
- updated `postcss` to resolve the initial Dependabot security alert;
- grouped Dependabot updates to reduce PR noise;
- kept ESLint major updates for manual review because frontend tooling major versions should not be auto-adopted blindly.
