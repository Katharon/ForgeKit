# Development Workflow

## One-Time Setup

1. Clarify product goal and MVP scope.
2. Define architecture frame.
3. Create repository structure.
4. Create backend solution and frontend workspace.
5. Define dependency rules.
6. Define test strategy.
7. Define CI validation commands.
8. Create MVP domain map.
9. Create glossary.
10. Define vertical feature slices.
11. Prioritize feature slices.
12. Assign ownership.

## Per Feature Slice

1. Select feature slice.
2. Define acceptance criteria.
3. Refine domain for this slice.
4. Write Domain unit tests.
5. Implement minimal Domain changes.
6. Write Application unit tests.
7. Implement Application use case.
8. Implement Infrastructure adapter.
9. Write Infrastructure unit/integration tests.
10. Implement API endpoint.
11. Write API integration tests.
12. Implement Frontend.
13. Write component/E2E tests.
14. Run smoke test.
15. Refactor.
16. Update docs/domain map.
17. Review and merge.

## Team Workflow

Prefer vertical ownership.

Good:

```text
Person A: Customer slice
Person B: Managed Hosts slice
Person C: Secrets slice
Person D: Job Runs slice
```

Avoid:

```text
Person A: all Domain
Person B: all API
Person C: all Frontend
```
