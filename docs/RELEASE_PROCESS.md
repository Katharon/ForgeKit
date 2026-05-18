# Release Process

## Versioning

Use semantic versioning where appropriate:

```text
MAJOR.MINOR.PATCH
```

Example:

```text
v1.4.2
```

## Artifacts

A release may include:

- API container image
- Worker container image
- Web container image
- SBOM
- changelog
- deployment manifests
- database migration notes

## Promotion

Recommended:

```text
build once
scan once
promote same artifact through environments
```

Do not rebuild different images for Staging and Production from different source states.

## Production Approval

Production deployment should require manual approval or protected environment rules.
