import { faker } from '@faker-js/faker';
import type {
  AlertEventDto,
  AlertRuleDto,
  DatasetDto,
  JobRunDto,
  JobRunStepDto,
  PipelineDto,
  RunStatus,
} from '@/shared/types/dto';

faker.seed(20260419);

const now = new Date('2026-04-19T10:00:00.000Z');

function isoAgo(hours: number): string {
  return new Date(now.getTime() - hours * 3600_000).toISOString();
}

function pickRunStatus(index: number): RunStatus {
  if (index === 0) return 'Running';
  if (index % 7 === 0) return 'Failed';
  if (index % 5 === 0) return 'Pending';
  return 'Success';
}

function buildSteps(status: RunStatus, startedAt: string | null): JobRunStepDto[] {
  const names = ['Extract', 'Transform', 'Validate', 'Load'];
  return names.map((name, idx) => {
    const completed = status === 'Success' || (status === 'Failed' && idx < names.length - 1);
    return {
      name,
      status: status === 'Failed' && idx === names.length - 1 ? 'Failed' : completed ? 'Success' : status === 'Running' && idx < 2 ? 'Success' : 'Pending',
      startedAt: startedAt && (completed || idx < 2) ? new Date(new Date(startedAt).getTime() + idx * 60_000).toISOString() : null,
      completedAt: startedAt && completed ? new Date(new Date(startedAt).getTime() + (idx + 1) * 60_000).toISOString() : null,
      errorMessage: status === 'Failed' && idx === names.length - 1 ? 'Load stage timed out' : null,
    };
  });
}

export const datasets: DatasetDto[] = Array.from({ length: 6 }, (_, i) => ({
  id: faker.string.uuid(),
  name: `${faker.commerce.department()} dataset`,
  description: faker.lorem.sentence(),
  schemaVersion: 1 + (i % 3),
  createdAt: isoAgo(240 + i * 12),
}));

export const pipelines: PipelineDto[] = Array.from({ length: 8 }, (_, i) => {
  const datasetId = datasets[i % datasets.length]!.id;
  const createdAt = isoAgo(180 - i * 8);
  return {
    id: faker.string.uuid(),
    name: `${faker.hacker.verb()}-${faker.hacker.noun()}`.toLowerCase(),
    description: faker.company.catchPhrase(),
    datasetId,
    isActive: i % 3 !== 0,
    createdAt,
    versions: [
      { number: 1, schedule: '0 */15 * * * *', isActive: false, createdAt },
      { number: 2, schedule: '0 0 * * * *', isActive: i % 3 !== 0, createdAt: isoAgo(72 - i * 4) },
    ],
  };
});

export const runs: JobRunDto[] = Array.from({ length: 40 }, (_, i) => {
  const pipeline = pipelines[i % pipelines.length]!;
  const status = pickRunStatus(i);
  const createdAt = isoAgo(i * 1.5);
  const startedAt = status === 'Pending' ? null : createdAt;
  const completedAt = status === 'Success' || status === 'Failed' ? new Date(new Date(createdAt).getTime() + 5 * 60_000).toISOString() : null;
  return {
    id: faker.string.uuid(),
    pipelineId: pipeline.id,
    pipelineVersionNumber: 2,
    status,
    createdAt,
    startedAt,
    completedAt,
    recordsProcessed: status === 'Success' ? faker.number.int({ min: 1000, max: 50000 }) : 0,
    errorMessage: status === 'Failed' ? 'Downstream service returned 503' : null,
    steps: buildSteps(status, startedAt),
  };
});

export const alertRules: AlertRuleDto[] = Array.from({ length: 5 }, (_, i) => {
  const pipeline = pipelines[i % pipelines.length]!;
  return {
    id: faker.string.uuid(),
    pipelineId: pipeline.id,
    name: `${pipeline.name} failure alert`,
    condition: 'status == "Failed"',
    severity: i % 3 === 0 ? 'Critical' : i % 2 === 0 ? 'Warning' : 'Info',
    isEnabled: i % 4 !== 0,
    createdAt: isoAgo(300 - i * 20),
  };
});

export const alertEvents: AlertEventDto[] = runs
  .filter((r) => r.status === 'Failed')
  .slice(0, 6)
  .map((run, i) => {
    const rule = alertRules[i % alertRules.length]!;
    return {
      id: faker.string.uuid(),
      alertRuleId: rule.id,
      pipelineId: run.pipelineId,
      jobRunId: run.id,
      severity: rule.severity,
      message: `Pipeline run failed: ${run.errorMessage ?? 'unknown'}`,
      createdAt: run.completedAt ?? run.createdAt,
    };
  });

export const mockNow = now;
