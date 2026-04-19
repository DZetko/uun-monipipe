import { useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';
import type { JobRunDto, UpdateRunStatusRequest } from '@/shared/types/dto';

export function useUpdateRunStatusMutation(runId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (body: UpdateRunStatusRequest) =>
      apiClient.post<JobRunDto, UpdateRunStatusRequest>(`/runs/${runId}/status`, body),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: qk.runs.all });
      queryClient.invalidateQueries({ queryKey: qk.runs.detail(runId) });
    },
  });
}
