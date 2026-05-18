# GitOps

This template is GitOps-ready.

## Goal

Git is the source of truth for deployment state.

A GitOps controller reconciles the cluster toward the desired state in the repository.

Recommended tools:

```text
Argo CD
Flux
```

## Repository Layout

```text
deploy/
  kubernetes/
    base/
    overlays/
      development/
      staging/
      production/
  helm/
    project/
  gitops/
    argocd/
    flux/
```

## Recommended Flow

```text
main branch
  -> build and scan images
  -> push immutable image tag
  -> update environment overlay or Helm values
  -> GitOps controller syncs target environment
```

## Important Rules

- Do not deploy mutable `latest` images to Production.
- Use immutable tags or digests.
- Protect Production environment changes.
- Require review for Production deployment PRs.
- Keep secrets out of Git unless encrypted with SOPS/SealedSecrets/etc.
