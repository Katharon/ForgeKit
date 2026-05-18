# Kubernetes Ready Baseline

This template is Kubernetes-ready, not Kubernetes-complete.

It provides folders and baseline manifests that should be completed per project.

## Recommended Kubernetes Objects

For each service:

```text
Deployment
Service
Ingress or Gateway API route
ConfigMap
Secret reference
ServiceAccount
NetworkPolicy
PodDisruptionBudget
HorizontalPodAutoscaler
```

## Security Defaults

Use:

```yaml
securityContext:
  runAsNonRoot: true
  allowPrivilegeEscalation: false
  readOnlyRootFilesystem: true
```

Set:

```text
resources.requests
resources.limits
readinessProbe
livenessProbe
startupProbe where needed
```

## Environments

Use overlays:

```text
deploy/kubernetes/overlays/development/
deploy/kubernetes/overlays/staging/
deploy/kubernetes/overlays/production/
```

## Secrets

Do not commit Kubernetes Secret values.

Use:

- External Secrets Operator
- SOPS/age
- Sealed Secrets
- Vault/OpenBao
- cloud secret manager integration
- CI/CD protected environment variables
