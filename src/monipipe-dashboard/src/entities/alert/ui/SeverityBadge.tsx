import { cn } from '@/shared/lib/cn';
import type { AlertSeverity } from '@/shared/types/dto';
import { Badge } from '@/shared/ui';

const STYLES: Record<AlertSeverity, string> = {
  Info: 'bg-slate-200 text-slate-800 hover:bg-slate-200',
  Warning: 'bg-amber-500 text-white hover:bg-amber-500',
  Critical: 'bg-red-600 text-white hover:bg-red-600',
};

export function SeverityBadge({ severity }: { severity: AlertSeverity }) {
  return <Badge className={cn(STYLES[severity])}>{severity}</Badge>;
}
