# Supply Chain Security

## Goals

- know what dependencies and artifacts are shipped;
- detect vulnerable dependencies;
- detect leaked secrets;
- scan containers;
- scan IaC;
- generate SBOMs;
- sign release artifacts where appropriate.

## Recommended Tools

Open source or commonly available tools:

```text
GitHub Dependabot
GitHub Dependency Review
GitHub CodeQL
Gitleaks
Trivy
Syft
Cosign
Checkov
kube-linter
conftest / OPA
```

## SBOM

Generate a Software Bill of Materials for releases.

Recommended formats:

```text
CycloneDX
SPDX
```

## Container Scanning

Scan built images before deployment.

Fail production deployment on critical vulnerabilities unless explicitly waived.

## Image Signing

For production-grade Kubernetes deployments, sign container images with Cosign and verify signatures during deployment or admission.

## IaC Scanning

Scan:

```text
Dockerfiles
docker-compose files
Kubernetes manifests
Helm charts
Terraform
```

## Secret Scanning

Use multiple layers:

- pre-commit hooks if the team agrees;
- CI secret detection;
- GitHub secret scanning / push protection where available;
- GitLab Secret Detection where GitLab is used.

## Pre-commit Hooks

Optional local setup:

```bash
pip install pre-commit
pre-commit install
pre-commit run --all-files
```

The template includes `.pre-commit-config.yaml` for secret scanning and basic hygiene.
