import { HttpResponse, http } from 'msw';
import { env } from '@/shared/config/env';
import type { CreateDatasetRequest, DatasetDto } from '@/shared/types/dto';
import { datasets } from '../db';
import { notFound, paginate, problem } from '../util';

const base = `${env.apiUrl}/datasets`;

export const datasetHandlers = [
  http.get(base, ({ request }) => HttpResponse.json(paginate(datasets, new URL(request.url)))),

  http.get(`${base}/:id`, ({ params }) => {
    const item = datasets.find((d) => d.id === params.id);
    if (!item) return notFound('Dataset');
    return HttpResponse.json(item);
  }),

  http.post(base, async ({ request }) => {
    const body = (await request.json()) as CreateDatasetRequest;
    if (!body.name?.trim()) return problem(400, 'Validation failed', 'Name is required.', 'dataset.name.required');
    if (datasets.some((d) => d.name.toLowerCase() === body.name.toLowerCase())) {
      return problem(409, 'Conflict', 'A dataset with this name already exists.', 'dataset.name.duplicate');
    }
    const created: DatasetDto = {
      id: crypto.randomUUID(),
      name: body.name,
      description: body.description ?? null,
      schemaVersion: 1,
      createdAt: new Date().toISOString(),
    };
    datasets.unshift(created);
    return HttpResponse.json(created, { status: 201 });
  }),
];
