import { HttpResponse, http } from 'msw';
import { env } from '@/shared/config/env';
import type { UpdateRunStatusRequest } from '@/shared/types/dto';
import { runs } from '../db';
import { notFound, paginate, problem } from '../util';

const base = `${env.apiUrl}/runs`;

export const runHandlers = [
  http.get(base, ({ request }) => {
    const url = new URL(request.url);
    const pipelineId = url.searchParams.get('pipelineId');
    const status = url.searchParams.get('status');
    const from = url.searchParams.get('from');
    const to = url.searchParams.get('to');
    let filtered = runs;
    if (pipelineId) filtered = filtered.filter((r) => r.pipelineId === pipelineId);
    if (status) filtered = filtered.filter((r) => r.status === status);
    if (from) filtered = filtered.filter((r) => r.createdAt >= from);
    if (to) filtered = filtered.filter((r) => r.createdAt <= to);
    return HttpResponse.json(paginate(filtered, url));
  }),

  http.get(`${base}/:id`, ({ params }) => {
    const item = runs.find((r) => r.id === params.id);
    if (!item) return notFound('Run');
    return HttpResponse.json(item);
  }),

  http.post(`${base}/:id/status`, async ({ params, request }) => {
    const item = runs.find((r) => r.id === params.id);
    if (!item) return notFound('Run');
    const body = (await request.json()) as UpdateRunStatusRequest;
    const terminal = item.status === 'Success' || item.status === 'Failed';
    if (terminal) {
      return problem(422, 'Invalid transition', 'Run is already in a terminal state.', 'run.status.terminal');
    }
    item.status = body.status;
    if (body.status === 'Running' && !item.startedAt) item.startedAt = new Date().toISOString();
    if (body.status === 'Success' || body.status === 'Failed') {
      item.completedAt = new Date().toISOString();
      item.recordsProcessed = body.recordsProcessed ?? item.recordsProcessed;
      item.errorMessage = body.errorMessage ?? null;
    }
    return HttpResponse.json(item);
  }),
];
