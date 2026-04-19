import { HttpResponse, http } from 'msw';
import { env } from '@/shared/config/env';
import { alertEvents } from '../db';
import { notFound, paginate } from '../util';

const base = `${env.apiUrl}/alerts`;

export const alertHandlers = [
  http.get(base, ({ request }) => {
    const url = new URL(request.url);
    const pipelineId = url.searchParams.get('pipelineId');
    const severity = url.searchParams.get('severity');
    let filtered = alertEvents;
    if (pipelineId) filtered = filtered.filter((a) => a.pipelineId === pipelineId);
    if (severity) filtered = filtered.filter((a) => a.severity === severity);
    return HttpResponse.json(paginate(filtered, url));
  }),

  http.get(`${base}/:id`, ({ params }) => {
    const item = alertEvents.find((a) => a.id === params.id);
    if (!item) return notFound('Alert');
    return HttpResponse.json(item);
  }),
];
