import type { ReactNode } from 'react';
import { AlertRuleRow, useAlertRulesQuery } from '@/entities/alert-rule';
import type { AlertRuleDto } from '@/shared/types/dto';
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

interface AlertRuleTableProps {
  renderActions?: (rule: AlertRuleDto) => ReactNode;
}

export function AlertRuleTable({ renderActions }: AlertRuleTableProps = {}) {
  const query = useAlertRulesQuery();
  const items = query.data?.items ?? [];
  const columns = renderActions ? 5 : 4;

  return (
    <Table>
      <TableHeader>
        <TableRow>
          <TableHead>Name</TableHead>
          <TableHead>Condition</TableHead>
          <TableHead>Severity</TableHead>
          <TableHead>State</TableHead>
          {renderActions ? <TableHead className="text-right">Actions</TableHead> : null}
        </TableRow>
      </TableHeader>
      <TableBody>
        {query.isLoading ? (
          <LoadingRows columns={columns} />
        ) : query.error ? (
          <TableRow>
            <td colSpan={columns}>
              <ErrorState error={query.error} onRetry={() => query.refetch()} />
            </td>
          </TableRow>
        ) : items.length === 0 ? (
          <TableRow>
            <td colSpan={columns}>
              <EmptyState title="No alert rules" description="Create one to receive alerts." />
            </td>
          </TableRow>
        ) : (
          items.map((rule) => (
            <AlertRuleRow
              key={rule.id}
              rule={rule}
              {...(renderActions ? { actions: renderActions(rule) } : {})}
            />
          ))
        )}
      </TableBody>
    </Table>
  );
}
