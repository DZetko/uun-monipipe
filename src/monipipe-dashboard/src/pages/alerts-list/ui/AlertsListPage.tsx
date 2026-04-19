import { AlertTable } from '@/widgets/alert-table';

export function AlertsListPage() {
  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-semibold">Alerts</h1>
      <AlertTable />
    </div>
  );
}
