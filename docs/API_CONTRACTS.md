# API Contracts

## Style

Use consistent REST-style endpoints unless the project explicitly chooses another style.

## Errors

Prefer RFC 7807 ProblemDetails for errors.

## DTOs

Do not expose Domain entities directly as API responses.

Use request/response DTOs.

## OpenAPI

Expose OpenAPI and Scalar in Development.

## Frontend Contracts

Frontend should consume API through a small API client layer.

Generated clients are allowed if OpenAPI generation is stable and reviewed.
