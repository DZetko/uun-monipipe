import { RunStatusBadge } from '@/entities/run';
import { humanizeDuration } from '@/shared/lib/date';
import type { JobRunStepDto } from '@/shared/types/dto';

function stepDuration(step: JobRunStepDto): string {
  if (!step.startedAt) return '—';
  const end = step.completedAt ? new Date(step.completedAt).getTime() : Date.now();
  return humanizeDuration(end - new Date(step.startedAt).getTime());
}

export function RunStepsTimeline({ steps }: { steps: JobRunStepDto[] }) {
  if (steps.length === 0) {
    return <p className="text-sm text-muted-foreground">No steps recorded.</p>;
  }
  return (
    <ol className="space-y-3">
      {steps.map((step, idx) => (
        <li key={step.name} className="flex items-start gap-3 rounded-md border p-3">
          <div className="mt-0.5 w-6 text-xs font-semibold text-muted-foreground">{idx + 1}</div>
          <div className="flex-1 space-y-1">
            <div className="flex items-center gap-2">
              <span className="font-medium">{step.name}</span>
              <RunStatusBadge status={step.status} />
              <span className="text-xs text-muted-foreground">{stepDuration(step)}</span>
            </div>
            {step.errorMessage ? (
              <p className="text-xs text-red-600">{step.errorMessage}</p>
            ) : null}
          </div>
        </li>
      ))}
    </ol>
  );
}
