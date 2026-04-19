export const ROUTES = {
  dashboard: '/dashboard',
  datasets: {
    list: '/datasets',
    detail: (id: string) => `/datasets/${id}`,
  },
  pipelines: {
    list: '/pipelines',
    detail: (id: string) => `/pipelines/${id}`,
  },
  runs: {
    list: '/runs',
    detail: (id: string) => `/runs/${id}`,
  },
  alerts: {
    list: '/alerts',
  },
  alertRules: {
    list: '/alert-rules',
  },
  login: '/login',
  authCallback: '/auth/callback',
  notFound: '*',
} as const;
