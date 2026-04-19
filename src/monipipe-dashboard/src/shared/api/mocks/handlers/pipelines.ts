import { HttpResponse, http } from 'msw';
import { env } from '@/shared/config/env';
import type { CreatePipelineRequest, JobRunDto, PipelineDto } from '@/shared/types/dto';
import { datasets, pipelines, runs } from '../db';
import { notFound, paginate, problem } from '../util';

const base = `${env.apiUrl}/pipelines`;

export const pipelineHandlers = [
  http.get(base, ({ request }) => {
    const url = new URL(request.url);
    const datasetId = url.searchParams.get('datasetId');
    const active = url.searchParams.get('active');
    let filtered = pipelines;
    if (datasetId) filtered = filtered.filter((p) => p.datasetId === datasetId);
    if (active !== null) filtered = filtered.filter((p) => p.isActive === (active === 'true'));
    return HttpResponse.json(paginate(filtered, url));
  }),

  http.get(`${base}/:id`, ({ params }) => {
    const item = pipelines.find((p) => p.id === params.id);
    if (!item) return notFound('Pipeline');
    return HttpResponse.json(item);
  }),

  http.post(base, async ({ request }) => {
    const body = (await request.json()) as CreatePipelineRequest;
    if (!body.name?.trim()) return problem(400, 'Validation failed', 'Name is required.', 'pipeline.name.required');
    if (!datasets.some((d) => d.id === body.datasetId)) return notFound('Dataset');
    const createdAt = new Date().toISOString();
    const created: PipelineDto = {
      id: crypto.randomUUID(),
      name: body.name,
      description: body.description ?? null,
      datasetId: body.datasetId,
      isActive: false,
      createdAt,
      versions: [{ number: 1, schedule: body.cronExpression, isActive: false, createdAt }],
    };
    pipelines.unshift(created);
    return HttpResponse.json(created, { status: 201 });
  }),

  http.post(`${base}/:id/activate`, ({ params }) => {
    const item = pipelines.find((p) => p.id === params.id);
    if (!item) return notFound('Pipeline');
    item.isActive = true;
    item.versions.forEach((v, i, arr) => (v.isActive = i === arr.length - 1));
    return HttpResponse.json(item);
  }),

  http.post(`${base}/:id/deactivate`, ({ params }) => {
    const item = pipelines.find((p) => p.id === params.id);
    if (!item) return notFound('Pipeline');
    item.isActive = false;
    item.versions.forEach((v) => (v.isActive = false));
    return HttpResponse.json(item);
  }),

  http.post(`${base}/:id/run`, ({ params }) => {
    const pipeline = pipelines.find((p) => p.id === params.id);
    if (!pipeline) return notFound('Pipeline');
    if (!pipeline.isActive) {
      return problem(422, 'Cannot run', 'Pipeline must be active to trigger a run.', 'pipeline.not_active');
    }
    const now = new Date().toISOString();
    const run: JobRunDto = {
      id: crypto.randomUUID(),
      pipelineId: pipeline.id,
      pipelineVersionNumber: pipeline.versions.at(-1)?.number ?? 1,
      status: 'Pending',
      createdAt: now,
      startedAt: null,
      completedAt: null,
      recordsProcessed: 0,
      errorMessage: null,
      steps: ['Extract', 'Transform', 'Validate', 'Load'].map((name) => ({
        name,
        status: 'Pending',
        startedAt: null,
        completedAt: null,
        errorMessage: null,
      })),
    };
    runs.unshift(run);
    return HttpResponse.json(run, { status: 202 });
  }),
];
