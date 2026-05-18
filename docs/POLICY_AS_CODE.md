# Policy as Code

## Goal

Move security and architecture rules from documentation into executable checks.

## Recommended Tools

```text
conftest
OPA
Kyverno
Checkov
kube-linter
Trivy config scan
```

## Example Rules

- containers must run as non-root;
- no privileged containers;
- resource limits required;
- readiness/liveness probes required;
- no plaintext secrets in manifests;
- API must not reference Infrastructure directly;
- Application must not reference Infrastructure.
