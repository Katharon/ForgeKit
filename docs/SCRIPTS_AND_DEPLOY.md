# scripts/ and deploy/

## Rule

```text
deploy/ describes desired state.
scripts/ performs actions.
```

## deploy/

Use `deploy/` for deployment artifacts:

```text
deploy/compose/
deploy/docker/
deploy/kubernetes/
deploy/helm/
deploy/terraform/
deploy/observability/
```

Environment-specific deployment state belongs here:

```text
deploy/kubernetes/overlays/development/
deploy/kubernetes/overlays/staging/
deploy/kubernetes/overlays/production/

deploy/helm/project/values-development.yaml
deploy/helm/project/values-staging.yaml
deploy/helm/project/values-production.yaml

deploy/terraform/environments/development/
deploy/terraform/environments/staging/
deploy/terraform/environments/production/
```

## scripts/

Use `scripts/` for executable automation:

```text
scripts/dev/
scripts/db/
scripts/test/
scripts/ci/
scripts/template/
scripts/deploy/
```

Environment-specific deployment scripts may live under:

```text
scripts/deploy/development/
scripts/deploy/staging/
scripts/deploy/production/
```

Do not duplicate all `dev/staging/prod` folders under every script category unless they actually contain different executable logic.

Good:

```text
scripts/deploy/staging/deploy.sh
```

Bad:

```text
scripts/staging/random-one-off-command.sh
```

## Local Development

Local developer scripts belong under:

```text
scripts/dev/
```

They normally target the Development environment only.


## Environment Files

Example environment files are stored in:

```text
env/
deploy/compose/.env.example
src/frontend/web/.env.local.example
src/backend/Project.Api/.env.example
src/backend/Project.Worker/.env.example
```

Commit only `.example` files.
