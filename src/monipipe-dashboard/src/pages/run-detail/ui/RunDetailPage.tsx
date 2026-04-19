import { Link, useParams } from 'react-router';
import { RunStatusBadge, useRunQuery } from '@/entities/run';
import { RoleGuard } from '@/entities/user';
import { UpdateRunStatusMenu } from '@/features/runs/update-run-status';
import { ROUTES } from '@/shared/config/routes';
import { formatUtcIso, humanizeDuration } from '@/shared/lib/date';
import { formatRecordsCount } from '@/shared/lib/formatters';
import { ErrorState, Skeleton } from '@/shared/ui';
import { RunStepsTimeline } from '@/widgets/run-steps-timeline';

function durationLabel(startedAt: string | null, completedAt: string | null): string {
  if (!startedAt) return '—';
  const end = completedAt ? new Date(completedAt).getTime() : Date.now();
  return humanizeDuration(end - new Date(startedAt).getTime());
}

export function RunDetailPage() {
  const { id } = useParams<{ id: string }>();
  const query = useRunQuery(id, { pollWhileActive: true });

  if (query.isLoading) return <Skeleton className="h-24 w-full" />;
  if (query.error) return <ErrorState error={query.error} onRetry={() => query.refetch()} />;
  if (!query.data) return null;

  const run = query.data;
  return (
    <div className="space-y-6">
      <header className="flex flex-col gap-4 md:flex-row md:items-start md:justify-between">
        <div className="space-y-1">
          <div className="flex items-center gap-2">
            <h1 className="font-mono text-xl">{run.id}</h1>
            <RunStatusBadge status={run.status} />
          </div>
          <p className="text-sm text-muted-foreground">
            <Link to={ROUTES.pipelines.detail(run.pipelineId)} className="hover:underline">
              Pipeline {run.pipelineId.slice(0, 8)}…
            </Link>{' '}
            · version {run.pipelineVersionNumber}
          </p>
          <dl className="grid grid-cols-2 gap-x-6 gap-y-1 text-sm md:grid-cols-4">
            <div>
              <dt className="text-xs text-muted-foreground">Created</dt>
              <dd>{formatUtcIso(run.createdAt)}</dd>
            </div>
            <div>
              <dt className="text-xs text-muted-foreground">Duration</dt>
              <dd>{durationLabel(run.startedAt, run.completedAt)}</dd>
            </div>
            <div>
              <dt className="text-xs text-muted-foreground">Records</dt>
              <dd>{formatRecordsCount(run.recordsProcessed)}</dd>
            </div>
            <div>
              <dt className="text-xs text-muted-foreground">Completed</dt>
              <dd>{run.completedAt ? formatUtcIso(run.completedAt) : '—'}</dd>
            </div>
          </dl>
          {run.errorMessage ? (
            <p className="rounded-md border border-red-200 bg-red-50 p-2 text-sm text-red-700">
              {run.errorMessage}
            </p>
          ) : null}
        </div>
        <RoleGuard role="operator">
          <UpdateRunStatusMenu run={run} />
        </RoleGuard>
      </header>
      <section className="space-y-3">
        <h2 className="text-lg font-medium">Steps</h2>
        <RunStepsTimeline steps={run.steps} />
      </section>
    </div>
  );
}
