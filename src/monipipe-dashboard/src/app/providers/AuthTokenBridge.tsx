import { useEffect } from 'react';
import { useAuth } from 'react-oidc-context';
import { setTokenProvider } from '@/shared/api/apiClient';

/**
 * Wires `apiClient` to read the access token from react-oidc-context. Mounted once
 * inside AuthProvider's subtree; updating the closure via `useEffect` keeps the provider
 * in sync with silent renew.
 */
export function AuthTokenBridge() {
  const auth = useAuth();
  useEffect(() => {
    setTokenProvider(() => auth.user?.access_token ?? null);
  }, [auth.user]);
  return null;
}
