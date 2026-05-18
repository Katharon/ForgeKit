# DevSecOps

This template is designed to support DevSecOps from the beginning.

## Goals

- secure defaults;
- fast feedback;
- repeatable local development;
- environment separation;
- test automation;
- supply-chain visibility;
- Kubernetes readiness;
- observable services;
- documented operational procedures.

## Pipeline Stages

Recommended stages:

```text
validate
test
security
build
package
scan
release
deploy-development
deploy-staging
deploy-production
```

## Required Checks

- .NET restore/build/test
- frontend install/lint/typecheck/test
- architecture tests
- dependency scanning
- secret scanning
- CodeQL/SAST
- container scanning
- IaC scanning
- SBOM generation
- E2E smoke tests for critical paths
- deployment approval for Production

## Environments

Use:

```text
Development
Staging
Production
```

Development is for local and internal developer feedback.

Staging should be production-like.

Production is live.

## Deployment Promotion

Recommended flow:

```text
main branch
  -> build artifact
  -> scan artifact
  -> deploy to Development
  -> deploy to Staging
  -> manual approval
  -> deploy to Production
```

## Secrets

Never commit real secrets.

Use:

- local user secrets and local `.env` files for Development;
- CI/CD environment secrets for pipelines;
- Kubernetes Secrets or External Secrets for clusters;
- SOPS/age, Vault/OpenBao, or cloud secret managers for stronger setups.
