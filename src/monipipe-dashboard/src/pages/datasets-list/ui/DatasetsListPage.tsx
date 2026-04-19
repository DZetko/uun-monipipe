import { RoleGuard } from '@/entities/user';
import { CreateDatasetDialog } from '@/features/datasets/create-dataset';
import { DatasetTable } from '@/widgets/dataset-table';

export function DatasetsListPage() {
  return (
    <div className="space-y-6">
      <header className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold">Datasets</h1>
        <RoleGuard role="admin">
          <CreateDatasetDialog />
        </RoleGuard>
      </header>
      <DatasetTable />
    </div>
  );
}
