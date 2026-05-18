# Frontend Architecture

## Default Stack

- Next.js
- React
- TypeScript
- Tailwind CSS
- React Hook Form
- Zod
- TanStack Query
- Vitest
- React Testing Library
- Playwright

## Why Tailwind by Default?

Tailwind is the default in this template because it supports highly customized modern UI without making the application look like a standard component framework.

MUI is still acceptable for admin-heavy enterprise applications, but it often creates a recognizable framework look unless heavily customized.

Recommended approach:

```text
Tailwind CSS as styling foundation
small local UI components
optional shadcn/ui-style component copying
Radix UI only when complex accessible primitives are needed
```

## Structure

```text
src/app/          routing and pages
src/features/     feature-specific UI and logic
src/shared/api/   HTTP client and generated clients
src/shared/ui/    shared UI providers and components
src/shared/lib/   shared utilities
src/test/         test setup
```

## Rules

- Validate forms with Zod for UX.
- Backend validation remains authoritative.
- Access backend only through API client functions/hooks.
- Keep feature code inside feature folders.
- Keep shared code generic.
- Do not put secrets into `NEXT_PUBLIC_*`.
