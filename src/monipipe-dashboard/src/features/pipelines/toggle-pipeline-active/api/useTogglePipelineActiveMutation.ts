import { useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';
import type { PipelineDto } from '@/shared/types/dto';

export function useTogglePipelineActiveMutation(pipelineId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (isActive: boolean) =>
      apiClient.post<PipelineDto>(`/pipelines/${pipelineId}/${isActive ? 'deactivate' : 'activate'}`),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: qk.pipelines.all });
      queryClient.invalidateQueries({ queryKey: qk.pipelines.detail(pipelineId) });
    },
  });
}
