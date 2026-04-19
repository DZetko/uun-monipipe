import { env } from '@/shared/config/env';
import type { ProblemDetails } from '@/shared/types/shared';
import { ApiError } from './apiError';

type TokenProvider = () => string | null | undefined;

let tokenProvider: TokenProvider = () => null;

/** Injected by AppProviders after auth is ready. */
export function setTokenProvider(provider: TokenProvider): void {
  tokenProvider = provider;
}

type QueryValue = string | number | boolean | undefined | null;

interface RequestOptions {
  signal?: AbortSignal;
  query?: Record<string, QueryValue> | object;
}

function buildUrl(path: string, query?: RequestOptions['query']): string {
  const url = new URL(path.startsWith('/') ? path : `/${path}`, env.apiUrl);
  if (query) {
    for (const [key, value] of Object.entries(query as Record<string, QueryValue>)) {
      if (value !== undefined && value !== null) {
        url.searchParams.set(key, String(value));
      }
    }
  }
  return url.toString();
}

async function request<T>(
  method: string,
  path: string,
  body: unknown,
  options: RequestOptions = {},
): Promise<T> {
  const token = tokenProvider();
  const headers: Record<string, string> = {
    Accept: 'application/json',
  };
  if (body !== undefined) headers['Content-Type'] = 'application/json';
  if (token) headers.Authorization = `Bearer ${token}`;

  const response = await fetch(buildUrl(path, options.query), {
    method,
    headers,
    body: body === undefined ? undefined : JSON.stringify(body),
    signal: options.signal,
  });

  const correlationId = response.headers.get('X-Correlation-Id');

  if (!response.ok) {
    let problem: ProblemDetails = { title: response.statusText, status: response.status };
    const text = await response.text();
    if (text) {
      try {
        problem = JSON.parse(text);
      } catch {
        problem = { title: text, status: response.status };
      }
    }
    throw new ApiError(response.status, problem, correlationId);
  }

  if (response.status === 204) return undefined as T;
  const text = await response.text();
  if (!text) return undefined as T;
  return JSON.parse(text) as T;
}

export const apiClient = {
  get: <T>(path: string, options?: RequestOptions) => request<T>('GET', path, undefined, options),
  post: <T, B = unknown>(path: string, body?: B, options?: RequestOptions) =>
    request<T>('POST', path, body, options),
  patch: <T, B = unknown>(path: string, body?: B, options?: RequestOptions) =>
    request<T>('PATCH', path, body, options),
  put: <T, B = unknown>(path: string, body?: B, options?: RequestOptions) =>
    request<T>('PUT', path, body, options),
  del: <T = void>(path: string, options?: RequestOptions) =>
    request<T>('DELETE', path, undefined, options),
};
