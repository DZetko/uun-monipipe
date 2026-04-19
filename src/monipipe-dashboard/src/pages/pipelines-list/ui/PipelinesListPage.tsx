import { RoleGuard } from '@/entities/user';
import { CreatePipelineDialog } from '@/features/pipelines/create-pipeline';
import { PipelineTable } from '@/widgets/pipeline-table';

export function PipelinesListPage() {
  return (
    <div className="space-y-6">
      <header className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold">Pipelines</h1>
        <RoleGuard role="admin">
          <CreatePipelineDialog />
        </RoleGuard>
      </header>
      <PipelineTable />
    </div>
  );
}
