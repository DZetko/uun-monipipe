import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';
import type { JobRunDto } from '@/shared/types/dto';

interface Options {
  pollWhileActive?: boolean;
}

export function useRunQuery(id: string | undefined, options: Options = {}) {
  return useQuery({
    queryKey: qk.runs.detail(id ?? ''),
    queryFn: ({ signal }) => apiClient.get<JobRunDto>(`/runs/${id}`, { signal }),
    enabled: Boolean(id),
    refetchInterval: (query) => {
      if (!options.pollWhileActive) return false;
      const status = query.state.data?.status;
      return status === 'Pending' || status === 'Running' ? 2000 : false;
    },
  });
}
