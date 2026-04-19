import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';
import type { DashboardSummaryDto } from '@/shared/types/dto';

export function useDashboardSummaryQuery() {
  return useQuery({
    queryKey: qk.dashboard.summary,
    queryFn: ({ signal }) => apiClient.get<DashboardSummaryDto>('/dashboard/summary', { signal }),
    refetchInterval: 15_000,
  });
}
