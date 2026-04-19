import { AlertTriangle, BarChart3, Database, GitBranch, PlayCircle, ShieldAlert } from 'lucide-react';
import { NavLink } from 'react-router';
import { useCurrentUser } from '@/entities/user';
import { LogoutButton } from '@/features/auth/logout';
import { cn } from '@/shared/lib/cn';
import { ROUTES } from '@/shared/config/routes';
import { Separator } from '@/shared/ui';

const NAV = [
  { to: ROUTES.dashboard, label: 'Dashboard', icon: BarChart3 },
  { to: ROUTES.pipelines.list, label: 'Pipelines', icon: GitBranch },
  { to: ROUTES.datasets.list, label: 'Datasets', icon: Database },
  { to: ROUTES.runs.list, label: 'Runs', icon: PlayCircle },
  { to: ROUTES.alerts.list, label: 'Alerts', icon: AlertTriangle },
  { to: ROUTES.alertRules.list, label: 'Alert rules', icon: ShieldAlert },
];

export function AppSidebar() {
  const current = useCurrentUser();
  return (
    <aside className="hidden w-60 shrink-0 flex-col border-r bg-card md:flex">
      <div className="flex h-14 items-center border-b px-4 font-semibold">MoniPipe</div>
      <nav className="flex-1 space-y-1 p-2">
        {NAV.map(({ to, label, icon: Icon }) => (
          <NavLink
            key={to}
            to={to}
            className={({ isActive }) =>
              cn(
                'flex items-center gap-2 rounded-md px-3 py-2 text-sm transition-colors',
                isActive
                  ? 'bg-secondary text-secondary-foreground'
                  : 'text-muted-foreground hover:bg-muted hover:text-foreground',
              )
            }
          >
            <Icon className="h-4 w-4" />
            {label}
          </NavLink>
        ))}
      </nav>
      <Separator />
      <div className="space-y-2 p-4">
        <div className="text-xs">
          <div className="font-medium">{current.user?.username ?? 'Unknown user'}</div>
          <div className="text-muted-foreground">
            {current.user?.roles.join(', ') ?? 'no roles'}
          </div>
        </div>
        <LogoutButton className="w-full justify-start" />
      </div>
    </aside>
  );
}
