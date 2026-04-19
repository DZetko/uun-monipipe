import { DatasetRow, useDatasetsQuery } from '@/entities/dataset';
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

export function DatasetTable() {
  const query = useDatasetsQuery();
  const items = query.data?.items ?? [];

  return (
    <Table>
      <TableHeader>
        <TableRow>
          <TableHead>Name</TableHead>
          <TableHead>Description</TableHead>
          <TableHead>Schema</TableHead>
          <TableHead>Created</TableHead>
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
              <EmptyState title="No datasets" description="Create one to start ingesting data." />
            </td>
          </TableRow>
        ) : (
          items.map((d) => <DatasetRow key={d.id} dataset={d} />)
        )}
      </TableBody>
    </Table>
  );
}
