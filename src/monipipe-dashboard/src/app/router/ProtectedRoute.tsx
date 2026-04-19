import { useAuth } from 'react-oidc-context';
import { Navigate, Outlet, useLocation } from 'react-router';
import { ROUTES } from '@/shared/config/routes';

export function ProtectedRoute() {
  const auth = useAuth();
  const location = useLocation();

  if (auth.isLoading) {
    return (
      <div className="flex min-h-screen items-center justify-center text-sm text-muted-foreground">
        Authenticating…
      </div>
    );
  }

  if (!auth.isAuthenticated) {
    const from = `${location.pathname}${location.search}`;
    return <Navigate to={`${ROUTES.login}?from=${encodeURIComponent(from)}`} replace />;
  }

  return <Outlet />;
}
