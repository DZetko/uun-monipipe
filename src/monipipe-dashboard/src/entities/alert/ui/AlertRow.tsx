import { Link } from 'react-router';
import { ROUTES } from '@/shared/config/routes';
import { formatUtcIso } from '@/shared/lib/date';
import type { AlertEventDto } from '@/shared/types/dto';
import { TableCell, TableRow } from '@/shared/ui';
import { SeverityBadge } from './SeverityBadge';

export function AlertRow({ alert }: { alert: AlertEventDto }) {
  return (
    <TableRow>
      <TableCell>
        <SeverityBadge severity={alert.severity} />
      </TableCell>
      <TableCell className="font-mono text-xs">
        <Link to={ROUTES.runs.detail(alert.jobRunId)} className="hover:underline">
          {alert.jobRunId.slice(0, 8)}
        </Link>
      </TableCell>
      <TableCell>{alert.message}</TableCell>
      <TableCell className="text-muted-foreground">{formatUtcIso(alert.createdAt)}</TableCell>
    </TableRow>
  );
}
