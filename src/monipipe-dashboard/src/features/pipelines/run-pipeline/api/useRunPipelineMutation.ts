import { useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';
import type { JobRunDto } from '@/shared/types/dto';

export function useRunPipelineMutation(pipelineId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: () => apiClient.post<JobRunDto>(`/pipelines/${pipelineId}/run`),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: qk.runs.all });
      queryClient.invalidateQueries({ queryKey: qk.pipelines.detail(pipelineId) });
    },
  });
}
