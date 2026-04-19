import { useState } from 'react';
import { PipelineRow, usePipelinesQuery } from '@/entities/pipeline';
import type { PipelineListParams } from '@/shared/config/queryKeys';
import {
  EmptyState,
  ErrorState,
  Input,
  LoadingRows,
  Table,
  TableBody,
  TableHead,
  TableHeader,
  TableRow,
} from '@/shared/ui';

const COLUMNS = 5;

interface PipelineTableProps {
  params?: PipelineListParams;
}

export function PipelineTable({ params }: PipelineTableProps) {
  const [search, setSearch] = useState('');
  const query = usePipelinesQuery(params);

  const filtered = (query.data?.items ?? []).filter((p) =>
    search ? p.name.toLowerCase().includes(search.toLowerCase()) : true,
  );

  return (
    <div className="space-y-4">
      <Input
        placeholder="Search pipelines…"
        value={search}
        onChange={(e) => setSearch(e.target.value)}
        className="max-w-sm"
      />
      <Table>
        <TableHeader>
          <TableRow>
            <TableHead>Name</TableHead>
            <TableHead>Status</TableHead>
            <TableHead>Schedule</TableHead>
            <TableHead>Created</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {query.isLoading ? (
            <LoadingRows columns={COLUMNS - 1} />
          ) : query.error ? (
            <TableRow>
              <td colSpan={COLUMNS}>
                <ErrorState error={query.error} onRetry={() => query.refetch()} />
              </td>
            </TableRow>
          ) : filtered.length === 0 ? (
            <TableRow>
              <td colSpan={COLUMNS}>
                <EmptyState title="No pipelines" description="Create one to get started." />
              </td>
            </TableRow>
          ) : (
            filtered.map((pipeline) => <PipelineRow key={pipeline.id} pipeline={pipeline} />)
          )}
        </TableBody>
      </Table>
    </div>
  );
}
