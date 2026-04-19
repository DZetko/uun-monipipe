# Big Data Pipeline Monitor - Specification

## About the project

An application for registering, running, and monitoring data pipelines over data sources, including run monitoring and problem alerts. This is a **simulation** of orchestration and monitoring (not a full data platform).

---

## Domain entities

| Entity | Description |
|---|---|
| **Dataset** | Metadata about a data source (name, description, owner, schemaVersion) |
| **Pipeline** | Data processing definition over a dataset (name, schedule, active) |
| **PipelineVersion** | Versioned pipeline configuration (engine, query, parameters) |
| **JobRun** | A specific pipeline execution (status, startedAt, finishedAt, recordsProcessed) |
| **JobRunStep** | Steps within a run - extract, transform, load (optional) |
| **AlertRule** | Definition of a condition that triggers an alert (condition, enabled) |
| **AlertEvent** | A specific alert occurrence linked to a run (message, severity) |
| **User** | User with role (admin, operator, viewer) |

---

## Main scenarios

1. **Create a dataset** - register metadata of a data source
2. **Create a pipeline** - define a process over an existing dataset
3. **View pipeline list** - main dashboard with status overview
4. **Manually trigger a pipeline** - create a JobRun, simulate execution
5. **Monitor a run** - track status, runtime, steps, errors
6. **Alert generation** - automatic notification on failure or limit breach

---

## Domain rules

- A pipeline must reference an existing dataset
- A pipeline can only be run if `active == true`
- A pipeline can have only one active version
- Run lifecycle: `pending -> running -> success/failed`
- An alert is triggered when `runtime > threshold` or `status == failed`
- On failure, `errorMessage` is stored and an AlertEvent is created

---

## Backend - API endpoints

### Datasets
- `POST /datasets` - create a dataset
- `GET /datasets` - list datasets
- `GET /datasets/:id` - dataset detail

### Pipelines
- `POST /pipelines` - create a pipeline (validates dataset existence)
- `GET /pipelines` - list pipelines
- `GET /pipelines/:id` - pipeline detail
- `POST /pipelines/:id/run` - trigger a pipeline (creates a JobRun)

### Runs
- `GET /runs` - list runs (filters: pipeline, status, date)
- `GET /runs/:id` - run detail
- `PATCH /runs/:id` - change status (success/failed)

### Alert Rules
- `POST /alert-rules` - create a rule
- `GET /alert-rules` - list rules
- `GET /alert-rules/:id` - rule detail
- `PATCH /alert-rules/:id` - edit a rule (optional)
- `DELETE /alert-rules/:id` - delete a rule (optional)

### Alerts
- `GET /alerts` - list alerts
- `GET /alerts/:id` - alert detail

### Backend requirements
- Input validation
- Error handling
- Separation of business logic from controllers

---

## Frontend - UI screens

### 1. Dashboard
Summary overview: number of datasets, pipelines, active pipelines, recent runs, failed runs, open alerts.

### 2. Dataset list
Table: name, owner, schemaVersion, createdAt. Actions: detail, create new.

### 3. Pipeline list
Table: name, dataset, schedule, active, last run, last status. Actions: detail, run, activate/deactivate.

### 4. Pipeline detail
Metadata, link to dataset, schedule, active state, list of runs, alert overview, run button. Statistics: successful/failed runs, average runtime.

### 5. Run list
Table: pipeline, status, startedAt, finishedAt, runtime, recordsProcessed. Filters: pipeline, status, date.

### 6. Run detail
Pipeline, version, status, start/finish, error message, records processed. Optionally steps (extract/transform/load).

### 7. Alert list
Table: pipeline, run, message, createdAt, severity, alert state.

### Frontend requirements
- Loading / empty / error states on all pages

---

## What the application DOES NOT do

- Does not perform real distributed computations
- Is not Spark/Airflow
- Does not handle physical cluster orchestration
- Does not need a real cron scheduler
- Does not work with real big data files
- Datasets are only metadata, runs are simulated
