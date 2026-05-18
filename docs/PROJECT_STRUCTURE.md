# Project Structure

## Top-Level Folders

```text
src/        production source code
tests/      automated tests
docs/       documentation and workflows
deploy/     deployment artifacts and desired state
scripts/    executable automation
tools/      local or repository-specific tools
```

## deploy/ vs scripts/

`deploy/` describes desired state.

`scripts/` performs actions.

Examples:

```text
deploy/compose/docker-compose.dev.yml
scripts/dev/up.sh

deploy/helm/project/values-staging.yaml
scripts/deploy/deploy-staging.sh

deploy/kubernetes/base/api-deployment.yaml
scripts/deploy/apply-kubernetes.sh
```

## Backend Structure

```text
src/backend/
  Project.Domain/
  Project.Application/
  Project.Infrastructure/
  Project.Composition/
  Project.Api/
  Project.Worker/
  Project.slnx
```

## Frontend Structure

```text
src/frontend/web/
  src/app/
  src/features/
  src/shared/
  src/shared/api/
  src/shared/ui/
  src/test/
```
