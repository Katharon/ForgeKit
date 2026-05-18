# Deployment

## Environments

Use:

```text
Development
Staging
Production
```

## deploy/ Folder

`deploy/` stores declarative deployment artifacts:

```text
deploy/docker/
deploy/compose/
deploy/kubernetes/
deploy/helm/
deploy/terraform/
deploy/observability/
```

## scripts/ Folder

`scripts/` stores executable actions:

```text
scripts/dev/
scripts/db/
scripts/test/
scripts/deploy/
scripts/ci/
```

## Rule

```text
deploy/ describes desired state.
scripts/ changes or validates state.
```
