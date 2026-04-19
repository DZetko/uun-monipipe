import { HttpResponse } from 'msw';
import type { ProblemDetails } from '@/shared/types/shared';

export function paginate<T>(items: T[], url: URL): { items: T[]; total: number; offset: number; limit: number } {
  const offset = Math.max(0, Number(url.searchParams.get('offset') ?? 0));
  const limit = Math.min(200, Math.max(1, Number(url.searchParams.get('limit') ?? 50)));
  return {
    items: items.slice(offset, offset + limit),
    total: items.length,
    offset,
    limit,
  };
}

export function problem(status: number, title: string, detail?: string, code?: string): Response {
  const body: ProblemDetails = {
    type: `https://httpstatuses.io/${status}`,
    title,
    status,
    detail,
    code,
  };
  return HttpResponse.json(body, {
    status,
    headers: { 'Content-Type': 'application/problem+json' },
  });
}

export function notFound(resource: string): Response {
  return problem(404, 'Not found', `${resource} was not found.`, `${resource.toLowerCase()}.not_found`);
}
