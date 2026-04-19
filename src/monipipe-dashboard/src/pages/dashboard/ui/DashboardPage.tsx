import { DashboardSummary } from '@/widgets/dashboard-summary';

export function DashboardPage() {
  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-semibold">Dashboard</h1>
      <DashboardSummary />
    </div>
  );
}
