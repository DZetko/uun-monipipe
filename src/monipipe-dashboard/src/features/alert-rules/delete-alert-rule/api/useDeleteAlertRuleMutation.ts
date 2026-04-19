import { useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';

export function useDeleteAlertRuleMutation() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (ruleId: string) => apiClient.del(`/alert-rules/${ruleId}`),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: qk.alertRules.all }),
  });
}
