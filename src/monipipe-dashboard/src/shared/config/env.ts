import { z } from 'zod';

const schema = z.object({
  VITE_API_URL: z.string().url(),
  VITE_OIDC_AUTHORITY: z.string().url(),
  VITE_OIDC_CLIENT_ID: z.string().min(1),
  VITE_OIDC_REDIRECT_URI: z.string().url(),
  VITE_ENABLE_MSW: z.enum(['true', 'false']).optional().default('false'),
});

const parsed = schema.safeParse(import.meta.env);
if (!parsed.success) {
  console.error('Invalid environment variables', parsed.error.format());
  throw new Error('Environment validation failed');
}

export const env = {
  apiUrl: parsed.data.VITE_API_URL,
  oidcAuthority: parsed.data.VITE_OIDC_AUTHORITY,
  oidcClientId: parsed.data.VITE_OIDC_CLIENT_ID,
  oidcRedirectUri: parsed.data.VITE_OIDC_REDIRECT_URI,
  enableMsw: parsed.data.VITE_ENABLE_MSW === 'true',
} as const;
