# OpenAPI Client Generation

## Goal

Keep backend and frontend contracts aligned.

## Recommended Options

Use one of:

```text
openapi-typescript
orval
NSwag
```

## Flow

```text
Backend exposes OpenAPI
CI exports OpenAPI document
Frontend generates typed client
Frontend compile fails if contract is incompatible
```

## Rule

Do not hand-maintain large duplicated API types if client generation is stable for the project.
