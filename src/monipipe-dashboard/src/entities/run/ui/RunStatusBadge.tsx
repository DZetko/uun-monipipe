import { cn } from '@/shared/lib/cn';
import type { RunStatus } from '@/shared/types/dto';
import { Badge } from '@/shared/ui';

const STYLES: Record<RunStatus, string> = {
  Pending: 'bg-slate-200 text-slate-800 hover:bg-slate-200',
  Running: 'bg-blue-500 text-white animate-pulse hover:bg-blue-500',
  Success: 'bg-emerald-500 text-white hover:bg-emerald-500',
  Failed: 'bg-red-500 text-white hover:bg-red-500',
};

export function RunStatusBadge({ status }: { status: RunStatus }) {
  return <Badge className={cn(STYLES[status])}>{status}</Badge>;
}
