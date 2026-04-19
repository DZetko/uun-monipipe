import { HttpResponse, http } from 'msw';
import { env } from '@/shared/config/env';
import type { AlertRuleDto, CreateAlertRuleRequest, UpdateAlertRuleRequest } from '@/shared/types/dto';
import { alertRules, pipelines } from '../db';
import { notFound, paginate, problem } from '../util';

const base = `${env.apiUrl}/alert-rules`;

export const alertRuleHandlers = [
  http.get(base, ({ request }) => HttpResponse.json(paginate(alertRules, new URL(request.url)))),

  http.get(`${base}/:id`, ({ params }) => {
    const item = alertRules.find((a) => a.id === params.id);
    if (!item) return notFound('AlertRule');
    return HttpResponse.json(item);
  }),

  http.post(base, async ({ request }) => {
    const body = (await request.json()) as CreateAlertRuleRequest;
    if (!body.name?.trim()) return problem(400, 'Validation failed', 'Name is required.', 'alertRule.name.required');
    if (!pipelines.some((p) => p.id === body.pipelineId)) return notFound('Pipeline');
    const created: AlertRuleDto = {
      id: crypto.randomUUID(),
      pipelineId: body.pipelineId,
      name: body.name,
      condition: body.condition,
      severity: body.severity,
      isEnabled: true,
      createdAt: new Date().toISOString(),
    };
    alertRules.unshift(created);
    return HttpResponse.json(created, { status: 201 });
  }),

  http.put(`${base}/:id`, async ({ params, request }) => {
    const item = alertRules.find((a) => a.id === params.id);
    if (!item) return notFound('AlertRule');
    const body = (await request.json()) as UpdateAlertRuleRequest;
    item.name = body.name;
    item.condition = body.condition;
    item.severity = body.severity;
    item.isEnabled = body.isEnabled;
    return HttpResponse.json(item);
  }),

  http.delete(`${base}/:id`, ({ params }) => {
    const idx = alertRules.findIndex((a) => a.id === params.id);
    if (idx === -1) return notFound('AlertRule');
    alertRules.splice(idx, 1);
    return new HttpResponse(null, { status: 204 });
  }),
];
