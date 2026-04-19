import { useParams } from 'react-router';
import { useDatasetQuery } from '@/entities/dataset';
import { formatUtcIso } from '@/shared/lib/date';
import { ErrorState, LoadingRows, Table, TableBody, TableHead, TableHeader, TableRow } from '@/shared/ui';
import { PipelineTable } from '@/widgets/pipeline-table';

export function DatasetDetailPage() {
  const { id } = useParams<{ id: string }>();
  const query = useDatasetQuery(id);

  if (query.isLoading) {
    return (
      <Table>
        <TableHeader>
          <TableRow>
            <TableHead>Loading…</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          <LoadingRows columns={1} />
        </TableBody>
      </Table>
    );
  }
  if (query.error) return <ErrorState error={query.error} onRetry={() => query.refetch()} />;
  if (!query.data) return null;

  const d = query.data;
  return (
    <div className="space-y-6">
      <header className="space-y-1">
        <h1 className="text-2xl font-semibold">{d.name}</h1>
        <p className="text-sm text-muted-foreground">{d.description ?? 'No description'}</p>
        <p className="text-xs text-muted-foreground">
          Schema v{d.schemaVersion} · created {formatUtcIso(d.createdAt)}
        </p>
      </header>
      <section className="space-y-3">
        <h2 className="text-lg font-medium">Pipelines using this dataset</h2>
        <PipelineTable params={{ datasetId: d.id }} />
      </section>
    </div>
  );
}
