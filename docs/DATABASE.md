# Database

## Baseline

Use PostgreSQL and EF Core by default.

## Migration Rules

- Commit migrations.
- Review migrations.
- Avoid destructive migrations without explicit approval.
- Prefer additive changes where possible.
- Document production migration strategy.

## Domain vs Database

Domain design and database design are related but not identical.

Domain models behavior, rules, and invariants.

Database models persistence, constraints, indexing, and query efficiency.

Domain should lead. EF Core mapping should follow.
