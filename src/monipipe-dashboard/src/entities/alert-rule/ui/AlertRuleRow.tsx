import type { ReactNode } from 'react';
import type { AlertRuleDto } from '@/shared/types/dto';
import { Badge, TableCell, TableRow } from '@/shared/ui';

interface AlertRuleRowProps {
  rule: AlertRuleDto;
  actions?: ReactNode;
}

export function AlertRuleRow({ rule, actions }: AlertRuleRowProps) {
  return (
    <TableRow>
      <TableCell className="font-medium">{rule.name}</TableCell>
      <TableCell className="font-mono text-xs text-muted-foreground">{rule.condition}</TableCell>
      <TableCell>
        <Badge variant="outline">{rule.severity}</Badge>
      </TableCell>
      <TableCell>
        <Badge variant={rule.isEnabled ? 'default' : 'outline'}>
          {rule.isEnabled ? 'Enabled' : 'Disabled'}
        </Badge>
      </TableCell>
      {actions ? <TableCell className="text-right">{actions}</TableCell> : null}
    </TableRow>
  );
}
