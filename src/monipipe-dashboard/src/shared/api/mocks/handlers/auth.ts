import { HttpResponse, http } from 'msw';
import { env } from '@/shared/config/env';

/**
 * Keycloak is not running under MSW; we only stub the health endpoint so the dashboard
 * can ping the API while the user is configuring OIDC.
 */
export const authHandlers = [
  http.get(`${env.apiUrl}/health`, () => HttpResponse.json({ status: 'ok' })),
];
