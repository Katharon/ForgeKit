# Package Manager

## Default: pnpm

This template uses `pnpm` by default because it is fast, workspace-friendly, and disk-space efficient.

Use:

```bash
corepack enable
pnpm install
pnpm dev
pnpm test
```

## npm Alternative

If the team prefers npm, replace:

```text
pnpm-workspace.yaml
pnpm-lock.yaml
pnpm commands
```

with:

```text
package-lock.json
npm workspaces
npm commands
```

Typical command mapping:

| pnpm | npm |
|---|---|
| `pnpm install` | `npm install` |
| `pnpm dev` | `npm run dev` |
| `pnpm lint` | `npm run lint` |
| `pnpm typecheck` | `npm run typecheck` |
| `pnpm test` | `npm test` |
| `pnpm --dir src/frontend/web <script>` | `npm --prefix src/frontend/web run <script>` |

## Lockfile Rule

Commit the generated lockfile.

Do not keep the placeholder lockfile after project initialization.

After creating a real repository, run:

```bash
pnpm install
```

Then commit the generated `pnpm-lock.yaml`.
