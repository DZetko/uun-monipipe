import { useMemo } from 'react';
import { useAuth } from 'react-oidc-context';
import { selectCurrentUser, type CurrentUser } from './currentUser';

interface CurrentUserResult {
  user: CurrentUser | null;
  isAuthenticated: boolean;
  isAdmin: boolean;
  isOperator: boolean;
  isViewer: boolean;
  accessToken: string | null;
}

export function useCurrentUser(): CurrentUserResult {
  const auth = useAuth();
  return useMemo(() => {
    const user = auth.user ? selectCurrentUser(auth.user.profile) : null;
    const has = (r: 'admin' | 'operator' | 'viewer') => user?.roles.includes(r) ?? false;
    return {
      user,
      isAuthenticated: auth.isAuthenticated,
      isAdmin: has('admin'),
      isOperator: has('operator') || has('admin'),
      isViewer: has('viewer') || has('operator') || has('admin'),
      accessToken: auth.user?.access_token ?? null,
    };
  }, [auth.isAuthenticated, auth.user]);
}
