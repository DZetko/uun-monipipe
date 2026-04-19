# Backend - Technical Specification (MoniPipe API)

## 1. Stack

- **.NET 10** Web API (C# 14, `Nullable` enabled)
- **MongoDB** as the primary data store (driver: `MongoDB.Driver`)
- **Keycloak** for authentication (OIDC / JWT bearer)
- **FluentValidation** for request and command validation
- **Scrutor** for decorator registration on command handlers
- **Cronos** for parsing cron expressions used by the scheduler
- **Microsoft.AspNetCore.OpenApi** (already referenced) + **Scalar.AspNetCore** for a Swagger-like UI
- **xUnit + FluentAssertions + NSubstitute** for tests

---

## 2. Architecture

**Domain Driven Design + Clean Architecture**, four layered class-library projects plus one web host. Dependency flows inward: outer layers depend on inner layers, never the reverse.

```
┌─────────────────────────────────────────────┐
│  MoniPipe.Api           (HTTP host)         │   <- references Application, Infrastructure
├─────────────────────────────────────────────┤
│  MoniPipe.Infrastructure (Mongo, Keycloak,  │   <- references Application, Domain
│                           workers, mocks)   │
├─────────────────────────────────────────────┤
│  MoniPipe.Application    (use cases, DTOs,  │   <- references Domain
│                           abstractions)     │
├─────────────────────────────────────────────┤
│  MoniPipe.Domain         (entities, VOs,    │   <- no references
│                           domain events)    │
└─────────────────────────────────────────────┘
```

### Proposed solution layout

```
src/MoniPipe/
├── MoniPipe.sln
├── global.json
├── Directory.Build.props              # common settings (XML doc, nullable, TreatWarningsAsErrors)
├── MoniPipe.Domain/
├── MoniPipe.Application/
├── MoniPipe.Infrastructure/
├── MoniPipe.Api/                      # current MoniPipe project renamed
└── MoniPipe.Tests/
    ├── Domain.Tests/
    ├── Application.Tests/
    └── Api.IntegrationTests/
```

`Directory.Build.props` sets `<GenerateDocumentationFile>true</GenerateDocumentationFile>` and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` for the whole solution so XML docs are always generated.

---

## 3. Domain layer (`MoniPipe.Domain`)

Pure C# — no framework dependencies. All types are documented with XML comments.

### Aggregate roots

| Aggregate    | Notes                                                                                                                      |
| ------------ | -------------------------------------------------------------------------------------------------------------------------- |
| `Dataset`    | Name is globally unique. Carries `SchemaVersion` (increments on schema change).                                            |
| `Pipeline`   | References `DatasetId`. Owns a collection of `PipelineVersion` entities. Has `IsActive`.                                   |
| `JobRun`     | References `PipelineId` + `PipelineVersionNumber`. Owns a collection of `JobRunStep` entities. Enforces the state machine. |
| `AlertRule`  | References `PipelineId`. Holds a parsed `AlertCondition` value object.                                                     |
| `AlertEvent` | References `AlertRuleId` + `JobRunId`. Immutable once created.                                                             |
| `User`       | Synced from Keycloak token on first login. Holds email, role, Keycloak sub.                                                |

### Value objects

- `RunStatus` — strongly typed smart enum with transition rules (`Pending`, `Running`, `Success`, `Failed`).
- `Schedule` — wraps a cron expression (validates with Cronos). Exposes `NextOccurrence(DateTimeOffset after)`.
- `AlertCondition` — parsed AST of the condition DSL (see §9).
- `Duration` — wraps `TimeSpan` with parse helpers (`10m`, `1h`, `30s`).
- `PipelineVersionNumber` — int wrapper, must be `>= 1`.

### Domain events (raised by aggregates, dispatched after persistence)

- `RunStartedEvent(runId, pipelineId, startedAt)`
- `RunCompletedEvent(runId, status, runtime, recordsProcessed)`
- `RunFailedEvent(runId, errorMessage, runtime)`
- `AlertTriggeredEvent(alertEventId, ruleId, runId)`
- `PipelineActivatedEvent(pipelineId)`
- `PipelineDeactivatedEvent(pipelineId)`

### Domain rules (enforced in aggregates)

- A `Pipeline` can only be run when `IsActive == true` — otherwise `Pipeline.TriggerRun(...)` returns `Result.Failure(DomainErrors.Pipeline.NotActive)`.
- A `Pipeline` has at most one `PipelineVersion` with `IsActive == true`.
- `JobRun.TransitionTo(status)` enforces: `Pending→Running`, `Running→Success`, `Running→Failed`. Invalid transitions return `Result.Failure(DomainErrors.Run.InvalidTransition)`.
- `AlertRule.Evaluate(run)` returns true if the parsed condition matches the given run snapshot.

### Repository interfaces (in Domain, implemented in Infrastructure)

`IDatasetRepository`, `IPipelineRepository`, `IJobRunRepository`, `IAlertRuleRepository`, `IAlertEventRepository`, `IUserRepository`. Methods return domain objects, never Mongo documents.

### Result pattern for domain operation return values

Domain operations that can fail for **business-rule reasons** return a `Result` or `Result<T>` instead of throwing. Exceptions are reserved for genuinely exceptional conditions (infrastructure failures, programmer bugs) — never for expected domain outcomes.

#### Types

Defined in `Domain/Common/`:

```csharp
public readonly record struct Error(string Code, string Message, ErrorType Type);

public enum ErrorType { Validation, NotFound, Conflict, DomainRule, Forbidden }

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }           // only meaningful when IsFailure
    public static Result Success();
    public static Result Failure(Error error);
}

public class Result<T> : Result
{
    public T Value { get; }               // only meaningful when IsSuccess
    public static Result<T> Success(T value);
    public new static Result<T> Failure(Error error);
}
```

#### Error catalogue

A static `DomainErrors` class groups all domain error constants so callers get discoverable, typed errors:

```csharp
public static class DomainErrors
{
    public static class Pipeline
    {
        public static readonly Error NotActive =
            new("pipeline.not_active", "Pipeline is not active.", ErrorType.DomainRule);
        public static readonly Error DatasetMissing =
            new("pipeline.dataset_missing", "Referenced dataset does not exist.", ErrorType.NotFound);
    }
    public static class Run
    {
        public static readonly Error InvalidTransition =
            new("run.invalid_transition", "Invalid status transition.", ErrorType.DomainRule);
    }
    public static class AlertCondition
    {
        public static readonly Error ParseFailed =
            new("alert_condition.parse_failed", "Alert condition could not be parsed.", ErrorType.Validation);
    }
}
```

#### Rules

- Aggregate factories (`Pipeline.Create(...)`, `JobRun.Create(...)`) return `Result<T>` — constructors stay private and are called only from inside the factory after invariants pass.
- Mutation methods that can fail (`TransitionTo`, `TriggerRun`, `Activate`) return `Result` or `Result<T>`.
- Value object parsers (`AlertCondition.Parse`, `Schedule.Parse`) return `Result<T>` instead of throwing.
- Pure queries that cannot fail (`AlertRule.Evaluate`, `JobRun.Duration`) return plain values — don't wrap trivially-successful operations.

#### Propagation in the Application layer

Handlers chain Results and short-circuit on the first failure:

```csharp
public async Task<Result<JobRunDto>> HandleAsync(RunPipelineCommand cmd, CancellationToken ct)
{
    var pipeline = await _pipelines.GetByIdAsync(cmd.PipelineId, ct);
    if (pipeline is null) return Result<JobRunDto>.Failure(DomainErrors.Pipeline.DatasetMissing);

    var runResult = pipeline.TriggerRun(_clock.UtcNow);
    if (runResult.IsFailure) return Result<JobRunDto>.Failure(runResult.Error);

    await _runs.AddAsync(runResult.Value, ct);
    return Result<JobRunDto>.Success(runResult.Value.ToDto());
}
```

#### Translation to HTTP in the API layer

Controllers convert `Result<T>` to HTTP responses through a shared extension:

- `Success` → `200 OK` / `201 Created` / `202 Accepted` / `204 No Content` (action-dependent)
- `Failure` with `ErrorType.Validation` → `400 ProblemDetails`
- `Failure` with `ErrorType.NotFound` → `404 ProblemDetails`
- `Failure` with `ErrorType.Conflict` → `409 ProblemDetails`
- `Failure` with `ErrorType.DomainRule` → `422 ProblemDetails`
- `Failure` with `ErrorType.Forbidden` → `403 ProblemDetails`

The `ProblemDetails` body includes `error.Code` under `type` and `error.Message` under `detail`. `ExceptionHandlingMiddleware` still exists as a safety net for genuinely exceptional cases — but on the happy and expected-sad paths, it never fires.

#### Why

Domain rule violations are expected business outcomes, not control-flow emergencies. Results make failures part of the method signature, force callers to handle them, keep stack traces for real bugs, and map cleanly onto HTTP semantics without try/catch webs.

---

## 4. Application layer (`MoniPipe.Application`)

### CQRS via plain handlers

Each command and query has its own handler interface — `ICommandHandler<TCommand, TResult>` and `IQueryHandler<TQuery, TResult>` — defined in `Application/Abstractions/`. Controllers inject the concrete handler directly; there is no mediator pipeline. Cross-cutting concerns (validation, logging) are added via decorators registered with Scrutor's `.Decorate<>()`.

**Commands** (state-changing):

- `CreateDatasetCommand`
- `CreatePipelineCommand`
- `ActivatePipelineCommand` / `DeactivatePipelineCommand`
- `RunPipelineCommand` → returns `JobRunDto`
- `UpdateRunStatusCommand` — for manual state transitions and the background worker
- `CreateAlertRuleCommand`
- `UpdateAlertRuleCommand`
- `DeleteAlertRuleCommand`

**Queries** (read-only):

- `GetDatasetsQuery` / `GetDatasetByIdQuery`
- `GetPipelinesQuery` / `GetPipelineByIdQuery`
- `GetRunsQuery(pipelineId?, status?, fromDate?, toDate?, offset, limit)` → `PagedResult<JobRunDto>`
- `GetRunByIdQuery`
- `GetAlertRulesQuery` / `GetAlertRuleByIdQuery`
- `GetAlertsQuery(pipelineId?, severity?, offset, limit)` / `GetAlertByIdQuery`
- `GetDashboardSummaryQuery`

Each handler is a separate class (`CreateDatasetCommandHandler : ICommandHandler<CreateDatasetCommand, DatasetId>`). XML-documented.

### DTOs

`DatasetDto`, `PipelineDto`, `PipelineVersionDto`, `JobRunDto`, `JobRunStepDto`, `AlertRuleDto`, `AlertEventDto`, `DashboardSummaryDto`. Mapped via hand-written extension methods (`ToDto()`) — no AutoMapper.

### Validators (FluentValidation)

One validator per command, registered via assembly scan. Validation runs inside a `ValidatingCommandHandler<TCommand, TResult>` decorator (registered via Scrutor's `.Decorate<>()`) so handlers stay clean. API request DTOs also carry DataAnnotations attributes (`[Required]`, `[StringLength]`, `[RegularExpression]`) for simple constraints that ASP.NET's model binder enforces automatically — these surface in OpenAPI.

### Application-level abstractions (implemented in Infrastructure)

- `IClock` — wraps `DateTimeOffset.UtcNow`. **Mocked in tests, real implementation returns system time.**
- `IPipelineExecutionEngine` — **Mocked service.** Accepts a `JobRun` and produces a `JobRunOutcome` (status, recordsProcessed, errorMessage). Real implementation would submit to Spark/Airflow; our impl randomly succeeds/fails with fake metrics.
- `INotificationService` — **Mocked service.** Fires when an alert is created. Real impl would email/Slack; our impl logs `"[mock] Would notify: {message}"`.
- `IScheduler` — **Mocked service.** Wraps `Cronos` to compute next occurrences. Uses `IClock`.
- `ICurrentUserAccessor` — reads the current principal from `IHttpContextAccessor` and exposes user id, email, roles.
- `IUnitOfWork` — optional; if transactional behavior is not needed, we rely on single-document atomicity in Mongo.

---

## 5. Infrastructure layer (`MoniPipe.Infrastructure`)

### MongoDB

- One collection per aggregate: `datasets`, `pipelines`, `jobRuns`, `alertRules`, `alertEvents`, `users`.
- Document classes live in `Infrastructure/Persistence/Documents/` with BSON attributes. Mapped to/from domain objects via `ToDocument()` / `ToDomain()` extensions.
- Indexes:
    - `datasets.name` unique
    - `pipelines.datasetId`
    - `jobRuns.pipelineId`, `jobRuns.status`, `jobRuns.startedAt` (descending)
    - `alertEvents.createdAt` (descending)
- Connection config via `appsettings.json → Mongo:ConnectionString` + `Mongo:Database`.
- Repositories live in `Infrastructure/Persistence/Repositories/`.

### Background workers (IHostedService)

- **`SchedulerHostedService`** — every 30s: loads active pipelines, checks if `Schedule.NextOccurrence(lastRunStartedAt ?? createdAt) <= now`, enqueues a `RunPipelineCommand` for each due pipeline.
- **`PipelineExecutionWorker`** — subscribes to a channel fed by `RunPipelineCommandHandler` when a run is created. Pulls runs with `Pending` status, transitions them to `Running`, calls `IPipelineExecutionEngine`, advances steps one by one with artificial delays, transitions to final status. Fires domain events so the alert evaluator can pick them up.
- **`AlertEvaluator`** — handles `RunCompletedEvent` and `RunFailedEvent`; loads matching `AlertRule`s for the pipeline, evaluates each, creates `AlertEvent`s, invokes `INotificationService`.

### Keycloak integration

- `JwtBearer` authentication configured with `Authority = http://localhost:8080/realms/monipipe`.
- Role claims mapped from Keycloak's `realm_access.roles` into standard role claims.
- Three roles used: `admin`, `operator`, `viewer`. See §7 for endpoint authorization table.
- On first authenticated request, `ICurrentUserAccessor` upserts the user in Mongo from the token claims.

---

## 6. API layer (`MoniPipe.Api`)

Attribute-routed controllers inheriting from `ControllerBase`. All endpoints:

- Have XML `///` documentation on method and parameters.
- Use `[ProducesResponseType(typeof(T), StatusCodes.Status200OK)]` for every possible response.
- Return `ProblemDetails` for errors via the global exception middleware.
- Use `[Authorize(Roles = "...")]` for authorization (see §7).

### Controllers

| Controller             | Base route                  | Purpose                                                                        |
| ---------------------- | --------------------------- | ------------------------------------------------------------------------------ |
| `DatasetsController`   | `/api/v1/datasets`          | Dataset CRUD (no delete in minimum scope)                                      |
| `PipelinesController`  | `/api/v1/pipelines`         | Pipelines + `POST /{id}/run` + `POST /{id}/activate` + `POST /{id}/deactivate` |
| `RunsController`       | `/api/v1/runs`              | List, detail, `PATCH` status                                                   |
| `AlertRulesController` | `/api/v1/alert-rules`       | Rule CRUD                                                                      |
| `AlertsController`     | `/api/v1/alerts`            | Alert events (read-only)                                                       |
| `DashboardController`  | `/api/v1/dashboard/summary` | Aggregated counters                                                            |

### Endpoint table (authoritative)

| Method | Route                               | Auth              | 200 response                 | Other status codes                  |
| ------ | ----------------------------------- | ----------------- | ---------------------------- | ----------------------------------- |
| POST   | `/api/v1/datasets`                  | `admin`           | `DatasetDto` (201 Created)   | 400, 409 (name taken)               |
| GET    | `/api/v1/datasets`                  | authenticated     | `PagedResult<DatasetDto>`    | -                                   |
| GET    | `/api/v1/datasets/{id}`             | authenticated     | `DatasetDto`                 | 404                                 |
| POST   | `/api/v1/pipelines`                 | `admin`           | `PipelineDto` (201)          | 400, 404 (dataset), 409             |
| GET    | `/api/v1/pipelines`                 | authenticated     | `PagedResult<PipelineDto>`   | -                                   |
| GET    | `/api/v1/pipelines/{id}`            | authenticated     | `PipelineDto`                | 404                                 |
| POST   | `/api/v1/pipelines/{id}/run`        | `admin, operator` | `JobRunDto` (202 Accepted)   | 404, 409 (not active)               |
| POST   | `/api/v1/pipelines/{id}/activate`   | `admin`           | `PipelineDto`                | 404                                 |
| POST   | `/api/v1/pipelines/{id}/deactivate` | `admin`           | `PipelineDto`                | 404                                 |
| GET    | `/api/v1/runs`                      | authenticated     | `PagedResult<JobRunDto>`     | -                                   |
| GET    | `/api/v1/runs/{id}`                 | authenticated     | `JobRunDto`                  | 404                                 |
| PATCH  | `/api/v1/runs/{id}`                 | `admin, operator` | `JobRunDto`                  | 400 (invalid transition), 404       |
| POST   | `/api/v1/alert-rules`               | `admin`           | `AlertRuleDto` (201)         | 400 (bad condition), 404 (pipeline) |
| GET    | `/api/v1/alert-rules`               | authenticated     | `PagedResult<AlertRuleDto>`  | -                                   |
| GET    | `/api/v1/alert-rules/{id}`          | authenticated     | `AlertRuleDto`               | 404                                 |
| PATCH  | `/api/v1/alert-rules/{id}`          | `admin`           | `AlertRuleDto`               | 400, 404                            |
| DELETE | `/api/v1/alert-rules/{id}`          | `admin`           | `204 No Content`             | 404                                 |
| GET    | `/api/v1/alerts`                    | authenticated     | `PagedResult<AlertEventDto>` | -                                   |
| GET    | `/api/v1/alerts/{id}`               | authenticated     | `AlertEventDto`              | 404                                 |
| GET    | `/api/v1/dashboard/summary`         | authenticated     | `DashboardSummaryDto`        | -                                   |

`viewer` role implicitly includes every `authenticated` endpoint. REST conventions: POST creates (returns 201 + `Location`), PATCH partially updates, DELETE returns 204, the async `/run` endpoint returns 202 Accepted with the created run resource.

### Pagination & filtering

List endpoints accept `?offset=0&limit=20` (bounds: `limit` ∈ [1,100], `offset` ≥ 0). Response shape:

```json
{
  "items": [ ... ],
  "total": 137,
  "offset": 0,
  "limit": 20
}
```

Filters per endpoint:

- `/runs`: `pipelineId`, `status`, `from` (ISO date), `to`
- `/alerts`: `pipelineId`, `severity`
- `/pipelines`: `datasetId`, `active`

### Global error handling

Expected failures flow through the **Result pattern** (see §3) and are translated to `ProblemDetails` by a controller extension — not by the middleware.

`ExceptionHandlingMiddleware` is the safety net for everything that's *not* an expected outcome. It maps leftover exceptions to RFC 7807 `ProblemDetails`:

- `ValidationException` (FluentValidation — still thrown by the validation pipeline) → 400
- `DuplicateKeyException` (Mongo infra-level) → 409
- Anything else → 500 with `traceId`

Domain-rule failures (`PipelineNotActive`, `InvalidRunTransition`, bad alert condition) do **not** reach this middleware — they're returned as `Result.Failure(...)` and translated to `400/404/409/422` directly by the API layer.

---

## 7. Authentication & authorization

Keycloak hosts realm `monipipe` with:

- Client `monipipe-api` — bearer-only (backend validates its tokens)
- Client `monipipe-dashboard` — public OIDC client with PKCE (frontend)
- Realm roles: `admin`, `operator`, `viewer`
- Seed users: `admin/admin`, `operator/operator`, `viewer/viewer` (created by a realm import file mounted into the Keycloak container — see `docker-compose.yml`).

ASP.NET configuration:

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.Authority = builder.Configuration["Keycloak:Authority"];
        options.Audience = "monipipe-api";
        options.RequireHttpsMetadata = false; // dev only
    });
```

Role extraction from JWT's `realm_access.roles` claim is handled in a `JwtBearerEvents.OnTokenValidated` callback that adds one `ClaimTypes.Role` per Keycloak role.

---

## 8. Mocked services

Interfaces live in `Application`, fake impls live in `Infrastructure/Mocks/`. Registered with `services.AddScoped<IService, FakeService>()` so they're easy to swap out later.

| Interface                  | Mock behavior                                                                                                                                                                             |
| -------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `IPipelineExecutionEngine` | `Task<JobRunOutcome> ExecuteAsync(JobRun run, CancellationToken ct)` — sleeps 2-5s, 80% success / 20% failure, random `recordsProcessed` ∈ [1000, 100000]. Emits step progression events. |
| `INotificationService`     | Logs `"[mock notify] {recipient}: {message}"` at Info level.                                                                                                                              |
| `IClock`                   | Real impl: `DateTimeOffset.UtcNow`. Test impl: `FakeClock` with advanceable time.                                                                                                         |
| `IScheduler`               | Uses Cronos to compute next occurrence from a cron string. Not really "mocked" — thin wrapper — but behind an interface for testability.                                                  |

---

## 9. AlertCondition DSL

Conditions are sent as strings in the request payload and parsed server-side into a typed AST. Invalid conditions → 400.

### Grammar

```
condition   := expression (AND expression)*
expression  := runtimeExpr | statusExpr
runtimeExpr := "runtime" COMP duration
statusExpr  := "status" EQ statusLiteral
COMP        := ">" | "<" | ">=" | "<="
EQ          := "=="
duration    := NUMBER ("s" | "m" | "h")
statusLiteral := "pending" | "running" | "success" | "failed"
AND         := "&&"
```

### Examples

- `runtime > 10m` — alert if a run took longer than 10 minutes
- `status == failed` — alert on every failed run
- `runtime > 30s && status == failed` — alert if a run failed AND lasted more than 30s

### Implementation

- `AlertCondition` is a value object in Domain. Constructed via `AlertCondition.Parse(string)` which returns `Result<AlertCondition>` (`DomainErrors.AlertCondition.ParseFailed` on invalid input).
- Persisted as the original string alongside the parsed structure for human readability.
- Recursive-descent parser in `Domain/Alerts/Parsing/`. No external parsing library.
- `AlertCondition.Evaluate(JobRun run): bool` walks the AST.

---

## 10. OpenAPI specification

- `Microsoft.AspNetCore.OpenApi` (already referenced) generates `/openapi/v1.json` at runtime.
- `Scalar.AspNetCore` provides a UI at `/scalar/v1` in development.
- `ProducesResponseType` attributes drive response schemas.
- XML documentation files are consumed by `AddOpenApi(options => options.AddDocumentTransformer<XmlDocsTransformer>())` so summaries show up in the generated spec.
- The spec is also checked in at `docs/openapi.json` (regenerated by a `dotnet run --project MoniPipe.Api -- --dump-openapi` switch) so the frontend's type generator can consume it offline.

---

## 11. Testing

- **Domain.Tests** — pure unit tests for aggregates, value objects, DSL parser.
- **Application.Tests** — handler tests with `NSubstitute`-faked repositories and an in-memory `FakeClock`.
- **Api.IntegrationTests** — `WebApplicationFactory<Program>` + Testcontainers MongoDB + mocked Keycloak validation (override `JwtBearerOptions` to accept test tokens).

Coverage target: ≥ 70% on Domain and Application.

---

## 12. Configuration & secrets

`appsettings.json`:

```json
{
    "Mongo": {
        "ConnectionString": "mongodb://localhost:27017",
        "Database": "monipipe"
    },
    "Keycloak": {
        "Authority": "http://localhost:8080/realms/monipipe",
        "Audience": "monipipe-api"
    },
    "Scheduler": { "TickIntervalSeconds": 30 },
    "PipelineExecution": {
        "MinDurationSeconds": 2,
        "MaxDurationSeconds": 5,
        "FailureRate": 0.2
    }
}
```

All settings have strongly-typed `IOptions<T>` classes with `[Required]` attributes validated at startup.
