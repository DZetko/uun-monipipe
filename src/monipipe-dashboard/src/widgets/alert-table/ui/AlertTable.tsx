import { AlertRow, useAlertEventsQuery } from '@/entities/alert';
import type { AlertListParams } from '@/shared/config/queryKeys';
import {
  EmptyState,
  ErrorState,
  LoadingRows,
  Table,
  TableBody,
  TableHead,
  TableHeader,
  TableRow,
} from '@/shared/ui';

export function AlertTable({ params }: { params?: AlertListParams }) {
  const query = useAlertEventsQuery(params);
  const items = query.data?.items ?? [];

  return (
    <Table>
      <TableHeader>
        <TableRow>
          <TableHead>Severity</TableHead>
          <TableHead>Run</TableHead>
          <TableHead>Message</TableHead>
          <TableHead>Raised</TableHead>
        </TableRow>
      </TableHeader>
      <TableBody>
        {query.isLoading ? (
          <LoadingRows columns={4} />
        ) : query.error ? (
          <TableRow>
            <td colSpan={4}>
              <ErrorState error={query.error} onRetry={() => query.refetch()} />
            </td>
          </TableRow>
        ) : items.length === 0 ? (
          <TableRow>
            <td colSpan={4}>
              <EmptyState title="No alerts" description="No alerts have been raised yet." />
            </td>
          </TableRow>
        ) : (
          items.map((alert) => <AlertRow key={alert.id} alert={alert} />)
        )}
      </TableBody>
    </Table>
  );
}
