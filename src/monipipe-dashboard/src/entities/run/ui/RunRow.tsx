import { Link } from 'react-router';
import { ROUTES } from '@/shared/config/routes';
import { formatUtcIso, humanizeDuration } from '@/shared/lib/date';
import { formatRecordsCount } from '@/shared/lib/formatters';
import type { JobRunDto } from '@/shared/types/dto';
import { TableCell, TableRow } from '@/shared/ui';
import { RunStatusBadge } from './RunStatusBadge';

function durationOf(run: JobRunDto): string {
  if (!run.startedAt) return '—';
  const end = run.completedAt ? new Date(run.completedAt).getTime() : Date.now();
  return humanizeDuration(end - new Date(run.startedAt).getTime());
}

export function RunRow({ run }: { run: JobRunDto }) {
  return (
    <TableRow>
      <TableCell className="font-mono text-xs">
        <Link to={ROUTES.runs.detail(run.id)} className="hover:underline">
          {run.id.slice(0, 8)}
        </Link>
      </TableCell>
      <TableCell>
        <RunStatusBadge status={run.status} />
      </TableCell>
      <TableCell className="text-muted-foreground">{formatUtcIso(run.createdAt)}</TableCell>
      <TableCell>{durationOf(run)}</TableCell>
      <TableCell>{formatRecordsCount(run.recordsProcessed)}</TableCell>
    </TableRow>
  );
}
