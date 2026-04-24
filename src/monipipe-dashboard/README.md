# MoniPipe Dashboard

React 19 + Vite + TypeScript dashboard for the MoniPipe data-pipeline monitoring platform.
Follows the [Feature-Sliced Design](https://feature-sliced.design/) architecture with strict layer boundaries enforced by `eslint-plugin-boundaries`.

## Prerequisites

- [Bun](https://bun.sh/) ≥ 1.1
- The MoniPipe backend running on `VITE_API_URL` (optional — the app ships with an MSW mock server that matches the real API contract)

## Scripts

| Command | Purpose |
| --- | --- |
| `bun run dev` | Start Vite dev server on `:5173`. Set `VITE_ENABLE_MSW=true` to serve everything from mocks. |
| `bun run build` | Type-check (`tsc -b`) + production build into `dist/`. |
| `bun run lint` | ESLint across the project (boundaries, React, TypeScript). |
| `bun run test` | Vitest in watch mode. |
| `bun run test:ci` | Single-shot run with coverage report. |
| `bun run codegen` | Regenerate `src/shared/types/api.generated.ts` from the running backend's Swagger at `https://localhost:7075/swagger/v1/swagger.json`. |
| `bun run codegen:snapshot` | Same, but from a local `openapi.snapshot.json` checked into the repo. |
| `bun run ci` | Aggregate: lint → typecheck → tests → build. |

## Feature-Sliced Design

Layers, from highest (can import from everything below) to lowest:

```
app      →  providers, router, root layout, global styles
pages    →  route targets (thin compositions)
widgets  →  cross-feature UI blocks (tables, sidebar, dashboard summary)
features →  user-facing actions (dialogs, mutations, buttons)
entities →  business objects (query hooks, rows, badges, domain helpers)
shared   →  primitives: ui kit, api client, config, lib, types
```

Import direction is strictly top-down. Sibling slices inside one layer (e.g., two features) may not import each other, with one exception: features sharing the same slice prefix (e.g., `features/alert-rules/create-*` and `features/alert-rules/update-*`) can. Violations fail lint.

## Adding a shadcn component

The UI kit under `src/shared/ui/` is shadcn-style: hand-written around Radix primitives using `cn()` + Tailwind. To add a new component:

```bash
bunx shadcn@latest add <component>
```

Then move the emitted file into `src/shared/ui/`, re-export from `src/shared/ui/index.ts`, and adjust imports to project conventions (`@/shared/lib/cn` instead of `@/lib/utils`).

## Regenerating OpenAPI types

1. Start the backend: `dotnet run --project src/MoniPipe.Api`.
2. `bun run codegen` — overwrites `src/shared/types/api.generated.ts`.
3. Update `src/shared/types/dto.ts` only if the hand-written contract drifts from the generated one. The hand-written DTOs remain the runtime source of truth for MSW handlers.

## Mocking with MSW

MSW handlers (`src/shared/api/mocks/handlers/`) mirror every backend endpoint using a faker-seeded in-memory store (`db.ts`) with deterministic data for reproducible snapshots.

- **Development:** Mocks activate when `VITE_ENABLE_MSW=true` (see `.env.development` to toggle).
- **Tests:** Vitest boots `setupServer` via `src/test/setup.ts` — every test file automatically has MSW running.
- **Force-enable in a dev run:** `VITE_ENABLE_MSW=true bun run dev`.

## Environment variables

Copy `.env.example` to `.env.local` and adjust. All vars are validated at import time via Zod in `src/shared/config/env.ts`.

| Variable | Purpose |
| --- | --- |
| `VITE_API_URL` | Backend base URL. |
| `VITE_OIDC_AUTHORITY` | Keycloak realm URL. |
| `VITE_OIDC_CLIENT_ID` | Public Keycloak client (PKCE). |
| `VITE_OIDC_REDIRECT_URI` | Must match Keycloak's registered redirect URI. |
| `VITE_ENABLE_MSW` | `true` to intercept network calls with mocks. |

## Smoke pass

Before pushing a release branch:

1. Fresh `bun install` in `src/monipipe-dashboard/`.
2. `bun run ci` — all green.
3. `bun run dev` — log in via Keycloak (or with `VITE_ENABLE_MSW=true` for offline), then click through `/dashboard`, `/pipelines`, `/datasets`, `/runs`, `/alerts`, `/alert-rules`, one detail page each. No console errors.
