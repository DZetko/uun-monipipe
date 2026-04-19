import { HttpResponse, http } from 'msw';
import { env } from '@/shared/config/env';
import type { DashboardSummaryDto, DailyRunCount } from '@/shared/types/dto';
import { alertEvents, mockNow, pipelines, runs } from '../db';

function formatDate(d: Date): string {
  return d.toISOString().slice(0, 10);
}

export const dashboardHandlers = [
  http.get(`${env.apiUrl}/dashboard/summary`, () => {
    const today = formatDate(mockNow);
    const runsToday = runs.filter((r) => r.createdAt.startsWith(today));
    const history: DailyRunCount[] = Array.from({ length: 7 }, (_, idx) => {
      const day = new Date(mockNow.getTime() - (6 - idx) * 86400_000);
      const dayKey = formatDate(day);
      const dayRuns = runs.filter((r) => r.createdAt.startsWith(dayKey));
      return {
        date: dayKey,
        total: dayRuns.length,
        failed: dayRuns.filter((r) => r.status === 'Failed').length,
      };
    });
    const summary: DashboardSummaryDto = {
      totalPipelines: pipelines.length,
      activePipelines: pipelines.filter((p) => p.isActive).length,
      runsToday: runsToday.length,
      failedRunsToday: runsToday.filter((r) => r.status === 'Failed').length,
      openAlertsToday: alertEvents.filter((a) => a.createdAt.startsWith(today)).length,
      runHistory: history,
    };
    return HttpResponse.json(summary);
  }),
];
