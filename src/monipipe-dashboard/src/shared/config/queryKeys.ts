export interface OffsetLimit {
  offset?: number;
  limit?: number;
}

export interface RunListParams extends OffsetLimit {
  pipelineId?: string;
  status?: string;
  from?: string;
  to?: string;
}

export interface PipelineListParams extends OffsetLimit {
  datasetId?: string;
  active?: boolean;
}

export interface AlertListParams extends OffsetLimit {
  pipelineId?: string;
  severity?: string;
}

export const qk = {
  datasets: {
    all: ['datasets'] as const,
    list: (params: OffsetLimit = {}) => ['datasets', 'list', params] as const,
    detail: (id: string) => ['datasets', 'detail', id] as const,
  },
  pipelines: {
    all: ['pipelines'] as const,
    list: (params: PipelineListParams = {}) => ['pipelines', 'list', params] as const,
    detail: (id: string) => ['pipelines', 'detail', id] as const,
  },
  runs: {
    all: ['runs'] as const,
    list: (params: RunListParams = {}) => ['runs', 'list', params] as const,
    detail: (id: string) => ['runs', 'detail', id] as const,
  },
  alerts: {
    all: ['alerts'] as const,
    list: (params: AlertListParams = {}) => ['alerts', 'list', params] as const,
    detail: (id: string) => ['alerts', 'detail', id] as const,
  },
  alertRules: {
    all: ['alertRules'] as const,
    list: (params: OffsetLimit & { pipelineId?: string } = {}) =>
      ['alertRules', 'list', params] as const,
    detail: (id: string) => ['alertRules', 'detail', id] as const,
  },
  dashboard: {
    summary: ['dashboard', 'summary'] as const,
  },
} as const;
