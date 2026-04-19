# Big Data Pipeline Monitor

A simulation of a data-pipeline orchestration and monitoring platform — backend in **ASP.NET 10** and frontend in **React 19 + Vite + Bun**. MongoDB for storage, Keycloak for authentication.

Inspired by systems like Apache Airflow, Databricks Jobs, and AWS Glue, but scoped as a school project: **no real distributed compute** — runs are simulated.

## Documents

- [`SPEC.md`](./SPEC.md) — high-level functional spec
- [`BE.md`](./BE.md) — backend technical spec (architecture, domain model, endpoints, OpenAPI, auth, mocks)
- [`FE.md`](./FE.md) — frontend technical spec (Feature Sliced Design, pages, features, entities)

---

## Prerequisites

| Tool | Version | Purpose |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.x | Backend |
| [Bun](https://bun.sh/) | ≥ 1.1 | Frontend package manager + runtime |
| [Docker](https://www.docker.com/) + Compose | latest | MongoDB & Keycloak |

---

## Quick start

```bash
# 1. Boot infrastructure (MongoDB + Keycloak + mongo-express)
docker compose up -d

# 2. Wait for Keycloak to come up at http://localhost:8080
#    (admin console: admin / admin — only needed if you want to manage the realm)

# 3. Backend
cd src/MoniPipe
dotnet run --project MoniPipe.Api
# API:           http://localhost:5000
# OpenAPI JSON:  http://localhost:5000/openapi/v1.json
# Scalar UI:     http://localhost:5000/scalar/v1

# 4. Frontend (new terminal)
cd src/monipipe-dashboard
bun install
bun run dev
# Dashboard:     http://localhost:5173
```

Log in with one of the seeded Keycloak users:

| Username | Password | Role |
|---|---|---|
| `admin` | `admin` | admin — full access |
| `operator` | `operator` | operator — can run pipelines and change run status |
| `viewer` | `viewer` | viewer — read-only |

---

## Project layout

```
PipelineMonitor/
├── docker-compose.yml          # MongoDB + Keycloak + mongo-express
├── infra/
│   └── keycloak/
│       └── realm-monipipe.json # pre-configured realm with clients, roles, users
├── src/
│   ├── MoniPipe/               # backend (.NET 10 solution)
│   └── monipipe-dashboard/     # frontend (React + Vite + Bun)
├── SPEC.md
├── BE.md
├── FE.md
└── README.md
```

---

## Using the app

1. **Dashboard** (`/dashboard`) — high-level counters: datasets, pipelines, recent runs, failed runs, open alerts.
2. **Create a dataset** — admins only. Register metadata: name, description, owner, schemaVersion.
3. **Create a pipeline over the dataset** — admins only. Choose a dataset, name the pipeline, set a cron schedule, mark active.
4. **Trigger a run** — operators or admins hit "Run pipeline" on the pipeline detail or list. The backend creates a `JobRun` in `Pending`, then the background worker transitions it through `Running → Success/Failed` with simulated runtime and record counts.
5. **Monitor runs** — the Runs page shows all runs with filters by pipeline, status, and date range. Click a run to see steps (extract / transform / load), runtime, and any error message.
6. **Set up alert rules** — admins create rules per pipeline with a condition string:
   - `runtime > 10m` — alert when a run takes longer than 10 minutes
   - `status == failed` — alert on every failed run
   - `runtime > 30s && status == failed` — combine
7. **Review alerts** — the Alerts page lists triggered `AlertEvent`s with links back to the offending run.

The simulated scheduler also runs on its own: every 30 seconds it wakes up and triggers any active pipeline whose cron expression has come due, so you can leave the dashboard open and watch runs appear.

---

## Development workflow

### Backend
```bash
cd src/MoniPipe
dotnet build                        # compile all projects
dotnet test                         # run unit + integration tests
dotnet format                       # format code
```

### Frontend
```bash
cd src/monipipe-dashboard
bun run dev                         # dev server with HMR
bun run build                       # production build
bun run lint                        # ESLint
bun run codegen                     # regenerate API types from backend OpenAPI
bun test                            # Vitest
```

### Regenerating OpenAPI types on the frontend

Backend must be running on port 5000. From `src/monipipe-dashboard`:
```bash
bun run codegen
```
Generated file: `src/shared/types/api.generated.ts`. Commit the change.

---

## Ports summary

| Port | Service |
|---|---|
| 5000 | Backend API |
| 5173 | Frontend dev server |
| 8080 | Keycloak |
| 8081 | mongo-express (Mongo admin UI) |
| 27017 | MongoDB |

---

## Simplifications (scope notes)

- Datasets are **metadata only** — no real data storage.
- Pipeline runs are **simulated** by a background worker. Record counts and durations are randomized.
- Email/Slack notification on alerts is **mocked** — the backend logs the message.
- The scheduler is a simple in-process `IHostedService`, not a real distributed scheduler.
