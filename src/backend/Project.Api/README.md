# Project.Api

The Api project contains HTTP host concerns.

Allowed:

- endpoints/controllers
- request/response mapping
- auth middleware
- authorization policies
- OpenAPI/Scalar
- CORS
- ProblemDetails
- API versioning

Forbidden:

- business logic
- direct EF Core/DbContext access
- repository implementation access
- long-running job execution
- secret resolution
- direct Infrastructure usage

## Folder Strategy

Prefer feature-based endpoint folders:

```text
Endpoints/
  _FeatureTemplate/

Contracts/
  _FeatureTemplate/
```

Copy and rename `_FeatureTemplate` to the actual feature area.
