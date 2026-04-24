import { useMemo } from 'react';
import { useAuth } from 'react-oidc-context';
import type { RoleName } from '@/shared/types/shared';
import { selectCurrentUser, type CurrentUser } from './currentUser';

interface CurrentUserResult {
  user: CurrentUser | null;
  isAuthenticated: boolean;
  isAdmin: boolean;
  isOperator: boolean;
  isViewer: boolean;
  accessToken: string | null;
}

const ROLE_PRIORITY: RoleName[] = ['admin', 'operator', 'viewer'];

function decodeJwtPayload(token: string): Record<string, unknown> | null {
  const segment = token.split('.')[1];
  if (!segment) return null;
  const b64 = segment.replace(/-/g, '+').replace(/_/g, '/');
  const padded = b64.padEnd(b64.length + ((4 - (b64.length % 4)) % 4), '=');
  try {
    const binary = atob(padded);
    const bytes = Uint8Array.from(binary, (c) => c.charCodeAt(0));
    return JSON.parse(new TextDecoder().decode(bytes)) as Record<string, unknown>;
  } catch {
    return null;
  }
}

function rolesFromAccessToken(token: string | undefined): RoleName[] {
  if (!token) return [];
  const claims = decodeJwtPayload(token);
  const realmAccess = claims && typeof claims === 'object' ? (claims as { realm_access?: { roles?: unknown } }).realm_access : undefined;
  const roles = realmAccess?.roles;
  if (!Array.isArray(roles)) return [];
  return ROLE_PRIORITY.filter((r) => roles.includes(r));
}

export function useCurrentUser(): CurrentUserResult {
  const auth = useAuth();
  return useMemo(() => {
    const base = auth.user ? selectCurrentUser(auth.user.profile) : null;
    const accessTokenClaims = auth.user?.access_token ? decodeJwtPayload(auth.user.access_token) : null;
    const accessTokenRoles = rolesFromAccessToken(auth.user?.access_token);
    const user: CurrentUser | null = base
      ? { ...base, roles: accessTokenRoles.length > 0 ? accessTokenRoles : base.roles }
      : null;
    const has = (r: RoleName) => user?.roles.includes(r) ?? false;

    console.log('[auth] id_token claims (profile):', auth.user?.profile);
    console.log('[auth] access_token raw:', auth.user?.access_token);
    console.log('[auth] access_token claims (decoded):', accessTokenClaims);
    console.log('[auth] current user:', user);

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
