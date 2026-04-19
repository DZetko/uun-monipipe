import { z } from 'zod';
import type { RoleName } from '@/shared/types/shared';

const ROLE_PRIORITY: RoleName[] = ['admin', 'operator', 'viewer'];

const profileSchema = z
  .object({
    sub: z.string(),
    preferred_username: z.string().optional(),
    email: z.string().email().optional(),
    realm_access: z.object({ roles: z.array(z.string()) }).optional(),
  })
  .passthrough();

export interface CurrentUser {
  sub: string;
  username: string;
  email: string | null;
  roles: RoleName[];
}

/** Extracts our domain user from react-oidc-context `AuthUser.profile`. */
export function selectCurrentUser(profile: unknown): CurrentUser | null {
  const parsed = profileSchema.safeParse(profile);
  if (!parsed.success) return null;
  const realmRoles = parsed.data.realm_access?.roles ?? [];
  const roles = ROLE_PRIORITY.filter((r) => realmRoles.includes(r));
  return {
    sub: parsed.data.sub,
    username: parsed.data.preferred_username ?? parsed.data.sub,
    email: parsed.data.email ?? null,
    roles,
  };
}
