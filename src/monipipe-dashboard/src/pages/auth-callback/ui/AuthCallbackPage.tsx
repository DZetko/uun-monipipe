import { useEffect } from 'react';
import { useAuth } from 'react-oidc-context';
import { Navigate } from 'react-router';
import { ROUTES } from '@/shared/config/routes';

export function AuthCallbackPage() {
  const auth = useAuth();

  useEffect(() => {
    if (auth.error) {
      console.error('OIDC callback error', auth.error);
    }
  }, [auth.error]);

  if (auth.isLoading) {
    return (
      <div className="flex min-h-screen items-center justify-center text-sm text-muted-foreground">
        Finishing sign-in…
      </div>
    );
  }

  const target = typeof auth.user?.state === 'string' ? auth.user.state : ROUTES.dashboard;
  return <Navigate to={target} replace />;
}
