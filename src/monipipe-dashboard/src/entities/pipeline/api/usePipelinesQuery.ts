import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk, type PipelineListParams } from '@/shared/config/queryKeys';
import type { PipelineDto } from '@/shared/types/dto';
import type { Paginated } from '@/shared/types/shared';

export function usePipelinesQuery(params: PipelineListParams = {}) {
  return useQuery({
    queryKey: qk.pipelines.list(params),
    queryFn: ({ signal }) =>
      apiClient.get<Paginated<PipelineDto>>('/pipelines', { signal, query: params }),
  });
}
