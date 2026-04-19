import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';
import type { PipelineDto } from '@/shared/types/dto';

export function usePipelineQuery(id: string | undefined) {
  return useQuery({
    queryKey: qk.pipelines.detail(id ?? ''),
    queryFn: ({ signal }) => apiClient.get<PipelineDto>(`/pipelines/${id}`, { signal }),
    enabled: Boolean(id),
  });
}
