import { RunTable } from '@/widgets/run-table';

export function RunsListPage() {
  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-semibold">Runs</h1>
      <RunTable />
    </div>
  );
}
