# Frontend - Technical Specification (monipipe-dashboard)

## 1. Stack

- **Bun** as package manager & runtime
- **Vite 8** as dev server / bundler
- **React 19 + TypeScript**
- **Tailwind CSS + shadcn/ui** for styling and primitive components
- **React Router v7** for routing
- **TanStack Query v5** for server state (caching, refetching, background updates)
- **Zustand** (only if needed) for local UI state
- **React Hook Form + Zod** for forms and validation
- **react-oidc-context + oidc-client-ts** for Keycloak OIDC/PKCE flow
- **openapi-typescript** to generate API types from the backend's `openapi.json`
- **Vitest + React Testing Library** for tests

---

## 2. Architecture — Feature Sliced Design

Layers from top (composition) to bottom (primitives). A layer may only import from layers **below** it. Segments within each slice (`ui`, `model`, `api`, `lib`, `config`) enforce the "public API via `index.ts`" rule — nothing outside the slice should deep-import into its internals.

```
app/        →  providers, router, entry point
pages/      →  one module per route
widgets/    →  composite UI blocks reused across pages
features/   →  user-facing interactions that change state
entities/   →  domain nouns (dataset, pipeline, run, alert, user) — display + API hooks
shared/     →  UI kit, API transport, config, utils, types
```

Every slice exposes its public surface via `index.ts` (Public API). Importing `features/pipelines/run-pipeline/ui/RunPipelineButton` from outside the feature is forbidden; the lint rule enforces this.

---

## 3. Folder structure

```
src/monipipe-dashboard/
├── public/
├── src/
│   ├── app/
│   │   ├── providers/          # QueryClientProvider, AuthProvider, ThemeProvider
│   │   ├── router/             # route table
│   │   ├── styles/             # global.css (Tailwind entry)
│   │   └── main.tsx            # entry point (replaces current main.tsx)
│   ├── pages/
│   │   ├── dashboard/
│   │   ├── datasets-list/
│   │   ├── dataset-detail/
│   │   ├── pipelines-list/
│   │   ├── pipeline-detail/
│   │   ├── runs-list/
│   │   ├── run-detail/
│   │   ├── alerts-list/
│   │   ├── alert-rules-list/
│   │   └── not-found/
│   ├── widgets/
│   │   ├── dashboard-summary/
│   │   ├── pipeline-table/
│   │   ├── run-table/
│   │   ├── alert-table/
│   │   ├── run-steps-timeline/
│   │   └── app-sidebar/
│   ├── features/
│   │   ├── auth/
│   │   │   ├── login-with-keycloak/
│   │   │   └── logout/
│   │   ├── datasets/create-dataset/
│   │   ├── pipelines/
│   │   │   ├── create-pipeline/
│   │   │   ├── run-pipeline/
│   │   │   └── toggle-pipeline-active/
│   │   ├── runs/update-run-status/
│   │   └── alert-rules/
│   │       ├── create-alert-rule/
│   │       ├── update-alert-rule/
│   │       └── delete-alert-rule/
│   ├── entities/
│   │   ├── dataset/            # model, api/queries, ui (DatasetRow, DatasetBadge)
│   │   ├── pipeline/
│   │   ├── run/                # RunStatusBadge lives here
│   │   ├── alert/
│   │   ├── alert-rule/
│   │   └── user/               # current-user store, useCurrentUser()
│   └── shared/
│       ├── ui/                 # shadcn components (button, table, dialog, sheet, ...)
│       ├── api/                # apiClient (fetch wrapper), query client
│       ├── config/             # env, routes constants, query keys
│       ├── lib/                # date utilities, formatters, hooks
│       └── types/              # generated OpenAPI types, shared type aliases
├── index.html
├── package.json
├── vite.config.ts
├── tsconfig.json
├── tailwind.config.ts
├── components.json             # shadcn config
└── README.md
```

An ESLint rule (`eslint-plugin-boundaries` or a custom rule) enforces the layer import direction.

---

## 4. Shared layer

### `shared/api/apiClient.ts`

A thin `fetch` wrapper that:

- Reads the base URL from `VITE_API_URL` env var.
- Injects `Authorization: Bearer <token>` from `react-oidc-context`.
- Parses JSON, throws `ApiError` with `status`, `problemDetails`, and a correlation id.
- Provides typed helpers `get<T>`, `post<T, B>`, `patch<T, B>`, `del`.

Generated API types come from `shared/types/api.generated.ts` (produced by `bun run codegen` via `openapi-typescript`).

### `shared/api/queryClient.ts`

TanStack Query client with defaults:
- `staleTime: 30_000`
- `refetchOnWindowFocus: false`
- Centralised error toast via global `onError`.

### `shared/config/routes.ts`

Single source of truth for all route paths. Pages import `ROUTES.pipelines.detail(id)` — never raw strings.

### `shared/ui/`

shadcn-generated components installed on demand: `button`, `table`, `dialog`, `sheet`, `dropdown-menu`, `input`, `select`, `badge`, `toast`, `skeleton`, `tabs`, `card`, `form`, `pagination`.

---

## 5. Entities layer

Each entity slice has the same shape:

```
entities/<name>/
├── model/            # zod schemas + TS types, status helpers
├── api/              # TanStack Query hooks: useXxxQuery, useXxxMutation
├── ui/               # pure display components (no side effects)
└── index.ts          # public API
```

### Examples

- `entities/run/ui/RunStatusBadge.tsx` — shadcn `Badge` coloured by status (`Pending`=grey, `Running`=blue animated, `Success`=green, `Failed`=red).
- `entities/run/api/useRunsQuery.ts` — `useInfiniteQuery` or `useQuery` with `offset/limit`.
- `entities/pipeline/model/pipeline.ts` — Zod schema, `Pipeline` type, `isRunnable(pipeline)` helper.

Entities own **no mutations that make sense as features** — they own the read queries and the small display primitives. Anything a user *does* is a feature.

---

## 6. Features layer

Each feature is self-contained: UI trigger + mutation hook + optional dialog/form.

### `features/pipelines/run-pipeline/`

- `ui/RunPipelineButton.tsx` — shadcn `Button`, disabled when pipeline inactive, shows loading state.
- `api/useRunPipelineMutation.ts` — calls `POST /pipelines/:id/run`, invalidates `['runs']` and `['pipelines', id]` on success, shows toast on failure.
- `index.ts` — exports `RunPipelineButton`.

### `features/alert-rules/create-alert-rule/`

- `ui/CreateAlertRuleDialog.tsx` — shadcn `Dialog` with a Zod+RHF form. Fields: pipeline (select), name, condition (free-text with live preview), severity, enabled.
- `model/alertRuleSchema.ts` — Zod schema; `condition` field runs through a **client-side mirror of the DSL grammar** for fast feedback (backend is authoritative).

All other features follow this pattern.

---

## 7. Widgets layer

Composite, reusable blocks. Example: `widgets/pipeline-table/` imports `entities/pipeline/ui/PipelineRow`, `entities/run/ui/RunStatusBadge`, and `features/pipelines/run-pipeline` → `RunPipelineButton`, composing them into a full data table with pagination + filters.

Widgets are where **loading / empty / error states** live. Each table widget uses shadcn `Skeleton` for loading, a dedicated empty-state card, and an error state showing `ApiError.problemDetails.detail`.

---

## 8. Pages

Thin — they compose widgets + features and wire URL params:

```tsx
// pages/pipeline-detail/ui/PipelineDetailPage.tsx
export function PipelineDetailPage() {
  const { id } = useParams();
  const { data, isLoading } = usePipelineQuery(id);
  return (
    <>
      <PipelineHeader pipeline={data} />
      <Tabs>
        <TabsContent value="runs"><RunsTable pipelineId={id} /></TabsContent>
        <TabsContent value="alerts"><AlertsTable pipelineId={id} /></TabsContent>
        <TabsContent value="rules"><AlertRulesList pipelineId={id} /></TabsContent>
      </Tabs>
      <RunPipelineButton pipelineId={id} />
    </>
  );
}
```

---

## 9. Routing table

Wrapped in a protected layout that enforces authentication + role-based access where relevant.

| Path | Page | Allowed roles |
|---|---|---|
| `/login` | `LoginPage` (triggers Keycloak redirect) | public |
| `/` | redirects to `/dashboard` | authenticated |
| `/dashboard` | `DashboardPage` | authenticated |
| `/datasets` | `DatasetsListPage` | authenticated |
| `/datasets/:id` | `DatasetDetailPage` | authenticated |
| `/pipelines` | `PipelinesListPage` | authenticated |
| `/pipelines/:id` | `PipelineDetailPage` | authenticated |
| `/runs` | `RunsListPage` | authenticated |
| `/runs/:id` | `RunDetailPage` | authenticated |
| `/alerts` | `AlertsListPage` | authenticated |
| `/alert-rules` | `AlertRulesListPage` | authenticated (edit/delete gated inside features to `admin`) |
| `*` | `NotFoundPage` | - |

A `ProtectedRoute` component from `features/auth` checks `useAuth().isAuthenticated`. Admin-only actions (create dataset, create pipeline, toggle active, CRUD alert rules) are hidden via a `<RoleGuard role="admin">` component from `entities/user`.

---

## 10. Authentication flow

1. User hits any route except `/login` without a token → redirected to `/login`.
2. `LoginPage` calls `auth.signinRedirect()` from `react-oidc-context` → Keycloak authorization code + PKCE.
3. Keycloak redirects back to `/auth/callback` → library exchanges code for tokens → stores them in sessionStorage.
4. `AuthProvider` exposes `useAuth()` returning `{ user, isAuthenticated, login, logout, token }`.
5. `apiClient` reads `token` on every request.
6. Token refresh happens automatically via the library; if refresh fails the user is redirected to `/login`.

Keycloak client config (public, PKCE):
- `Client ID: monipipe-dashboard`
- `Valid redirect URIs: http://localhost:5173/*`
- `Web origins: http://localhost:5173`

---

## 11. Type generation

Script in `package.json`:
```json
"codegen": "openapi-typescript http://localhost:5000/openapi/v1.json -o src/shared/types/api.generated.ts"
```

CI fails if checked-in generated types drift from the backend spec (run `codegen`, `git diff --exit-code`).

---

## 12. Dashboard summary

`widgets/dashboard-summary` renders shadcn `Card`s, one per metric, driven by `GET /dashboard/summary`:

- Datasets count
- Pipelines total / active
- Runs last 24h / failed last 24h
- Open alerts
- Mini sparkline of runs per hour (optional; uses `recharts`)

Data is refetched every 15 seconds while the tab is active (TanStack Query `refetchInterval`).

---

## 13. Loading / empty / error handling

Enforced convention: every query-backed widget renders three distinct views.

- **Loading** — shadcn `Skeleton` rows (same shape as final content) — no spinners.
- **Empty** — `<EmptyState icon={...} title="No pipelines yet" cta={<CreatePipelineButton />}/>` component lives in `shared/ui`.
- **Error** — `<ErrorState problem={apiError.problemDetails} onRetry={refetch}/>` component lives in `shared/ui`.

---

## 14. Code documentation

All non-trivial functions, hooks, and components carry JSDoc:

```ts
/**
 * Mutation hook for triggering a pipeline run.
 *
 * On success, invalidates the `['runs']` list cache and the
 * single pipeline cache so UI refreshes without manual refetch.
 *
 * @returns TanStack mutation with `mutate(pipelineId)`.
 */
export function useRunPipelineMutation() { ... }
```

Public APIs (anything exported from a slice's `index.ts`) must have a JSDoc block. Internal helpers document the *why*, not the *what*.

---

## 15. Testing

- **Unit**: Vitest for utilities, hooks (with `@testing-library/react-hooks` wrapper), model schemas.
- **Component**: React Testing Library + MSW for mocked HTTP.
- **Smoke E2E**: Playwright (optional) covering login → list pipelines → run one → see it in run list.

---

## 16. Environment variables

`.env.development`:
```
VITE_API_URL=http://localhost:5000/api/v1
VITE_OIDC_AUTHORITY=http://localhost:8080/realms/monipipe
VITE_OIDC_CLIENT_ID=monipipe-dashboard
VITE_OIDC_REDIRECT_URI=http://localhost:5173/auth/callback
```

Validated at app boot via a Zod schema in `shared/config/env.ts` — startup fails fast on missing vars.
