# Codex Workflow

## Standard Prompt Template

```text
Implement this feature slice using the project architecture.

Read first:
- AGENTS.md
- README.md
- docs/PROJECT_STRUCTURE.md
- docs/ARCHITECTURE.md
- docs/DEVELOPMENT_WORKFLOW.md
- docs/TESTING.md
- relevant files for this feature

Goal:
<feature goal>

Acceptance criteria:
- <criterion 1>
- <criterion 2>

Architecture rules:
- Domain must not reference Application, Infrastructure, Api, Worker, Composition, or Web.
- Application may reference Domain only.
- Infrastructure may implement Application interfaces.
- Composition wires Application and Infrastructure.
- Api must not contain business logic or direct EF Core access.
- Worker handles background and long-running work.
- Frontend calls the API through existing API client/query conventions.

Implementation process:
1. Refine affected domain concepts.
2. Add/update Domain unit tests.
3. Implement minimal Domain changes.
4. Add/update Application unit tests.
5. Implement Application use case.
6. Implement Infrastructure adapter.
7. Add Infrastructure tests where needed.
8. Add/update API endpoint and API integration tests.
9. Add/update Frontend and tests if user-facing.
10. Run validation.
11. Refactor only after tests pass.

Non-goals:
- Do not redesign unrelated features.
- Do not add unused abstractions.
- Do not bypass Application from Api.
- Do not log secrets.

Validation:
- dotnet test src/backend/Project.slnx
- pnpm --dir src/frontend/web lint
- pnpm --dir src/frontend/web typecheck
- pnpm --dir src/frontend/web test
- pnpm --dir src/frontend/web e2e, if E2E changed

Commit:
git add .
git commit -m "<message>"
```
