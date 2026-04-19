import type { RunStatus } from '@/shared/types/dto';

const ALLOWED: Record<RunStatus, RunStatus[]> = {
  Pending: ['Running', 'Failed'],
  Running: ['Success', 'Failed'],
  Success: [],
  Failed: [],
};

export function allowedTransitions(status: RunStatus): RunStatus[] {
  return ALLOWED[status];
}
