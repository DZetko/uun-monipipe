import { RunRow, useRunsQuery } from '@/entities/run';
import type { RunListParams } from '@/shared/config/queryKeys';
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

export function RunTable({ params }: { params?: RunListParams }) {
  const query = useRunsQuery(params);
  const items = query.data?.items ?? [];

  return (
    <Table>
      <TableHeader>
        <TableRow>
          <TableHead>Run</TableHead>
          <TableHead>Status</TableHead>
          <TableHead>Created</TableHead>
          <TableHead>Duration</TableHead>
          <TableHead>Records</TableHead>
        </TableRow>
      </TableHeader>
      <TableBody>
        {query.isLoading ? (
          <LoadingRows columns={5} />
        ) : query.error ? (
          <TableRow>
            <td colSpan={5}>
              <ErrorState error={query.error} onRetry={() => query.refetch()} />
            </td>
          </TableRow>
        ) : items.length === 0 ? (
          <TableRow>
            <td colSpan={5}>
              <EmptyState title="No runs" description="Trigger a pipeline to see runs here." />
            </td>
          </TableRow>
        ) : (
          items.map((run) => <RunRow key={run.id} run={run} />)
        )}
      </TableBody>
    </Table>
  );
}
