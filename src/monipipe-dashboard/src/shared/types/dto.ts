/**
 * Hand-written DTOs mirroring MoniPipe.Api contracts. Replaced by api.generated.ts once
 * `bun run codegen` is executed against a running backend.
 */

export type RunStatus = 'Pending' | 'Running' | 'Success' | 'Failed';
export type AlertSeverity = 'Info' | 'Warning' | 'Critical';

export interface DatasetDto {
  id: string;
  name: string;
  description: string | null;
  schemaVersion: number;
  createdAt: string;
}

export interface PipelineVersionDto {
  number: number;
  schedule: string;
  isActive: boolean;
  createdAt: string;
}

export interface PipelineDto {
  id: string;
  name: string;
  description: string | null;
  datasetId: string;
  isActive: boolean;
  createdAt: string;
  versions: PipelineVersionDto[];
}

export interface JobRunStepDto {
  name: string;
  status: RunStatus;
  startedAt: string | null;
  completedAt: string | null;
  errorMessage: string | null;
}

export interface JobRunDto {
  id: string;
  pipelineId: string;
  pipelineVersionNumber: number;
  status: RunStatus;
  createdAt: string;
  startedAt: string | null;
  completedAt: string | null;
  recordsProcessed: number;
  errorMessage: string | null;
  steps: JobRunStepDto[];
}

export interface AlertRuleDto {
  id: string;
  pipelineId: string;
  name: string;
  condition: string;
  severity: AlertSeverity;
  isEnabled: boolean;
  createdAt: string;
}

export interface AlertEventDto {
  id: string;
  alertRuleId: string;
  pipelineId: string;
  jobRunId: string;
  severity: AlertSeverity;
  message: string;
  createdAt: string;
}

export interface DailyRunCount {
  date: string;
  total: number;
  failed: number;
}

export interface DashboardSummaryDto {
  totalPipelines: number;
  activePipelines: number;
  runsToday: number;
  failedRunsToday: number;
  openAlertsToday: number;
  runHistory: DailyRunCount[];
}

export interface CreateDatasetRequest {
  name: string;
  description?: string | null;
}

export interface CreatePipelineRequest {
  name: string;
  description?: string | null;
  datasetId: string;
  cronExpression: string;
}

export interface CreateAlertRuleRequest {
  pipelineId: string;
  name: string;
  condition: string;
  severity: AlertSeverity;
}

export interface UpdateAlertRuleRequest {
  name: string;
  condition: string;
  severity: AlertSeverity;
  isEnabled: boolean;
}

export interface UpdateRunStatusRequest {
  status: RunStatus;
  recordsProcessed?: number | null;
  errorMessage?: string | null;
}
