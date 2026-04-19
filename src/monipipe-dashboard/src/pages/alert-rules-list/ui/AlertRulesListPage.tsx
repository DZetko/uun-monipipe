import { RoleGuard } from '@/entities/user';
import { CreateAlertRuleDialog } from '@/features/alert-rules/create-alert-rule';
import { DeleteAlertRuleButton } from '@/features/alert-rules/delete-alert-rule';
import { UpdateAlertRuleDialog } from '@/features/alert-rules/update-alert-rule';
import { AlertRuleTable } from '@/widgets/alert-rule-table';

export function AlertRulesListPage() {
  return (
    <div className="space-y-6">
      <header className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold">Alert rules</h1>
        <RoleGuard role="admin">
          <CreateAlertRuleDialog />
        </RoleGuard>
      </header>
      <AlertRuleTable
        renderActions={(rule) => (
          <RoleGuard role="admin">
            <div className="flex justify-end gap-1">
              <UpdateAlertRuleDialog rule={rule} />
              <DeleteAlertRuleButton rule={rule} />
            </div>
          </RoleGuard>
        )}
      />
    </div>
  );
}
