import { alertHandlers } from './alerts';
import { alertRuleHandlers } from './alert-rules';
import { authHandlers } from './auth';
import { dashboardHandlers } from './dashboard';
import { datasetHandlers } from './datasets';
import { pipelineHandlers } from './pipelines';
import { runHandlers } from './runs';

export const handlers = [
  ...authHandlers,
  ...dashboardHandlers,
  ...datasetHandlers,
  ...pipelineHandlers,
  ...runHandlers,
  ...alertHandlers,
  ...alertRuleHandlers,
];
