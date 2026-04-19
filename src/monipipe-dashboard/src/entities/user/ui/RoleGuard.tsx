import type { ReactNode } from 'react';
import type { RoleName } from '@/shared/types/shared';
import { useCurrentUser } from '../model/useCurrentUser';

interface RoleGuardProps {
  role: RoleName;
  children: ReactNode;
  fallback?: ReactNode;
}

/** Renders children only if the current user holds the required role (or higher). */
export function RoleGuard({ role, children, fallback = null }: RoleGuardProps) {
  const current = useCurrentUser();
  const allowed = role === 'admin' ? current.isAdmin : role === 'operator' ? current.isOperator : current.isViewer;
  return <>{allowed ? children : fallback}</>;
}
