import { Pause, Play } from 'lucide-react';
import { toast } from 'sonner';
import type { PipelineDto } from '@/shared/types/dto';
import { Button } from '@/shared/ui';
import { useTogglePipelineActiveMutation } from '../api/useTogglePipelineActiveMutation';

export function TogglePipelineActiveButton({ pipeline }: { pipeline: PipelineDto }) {
  const mutation = useTogglePipelineActiveMutation(pipeline.id);
  const label = pipeline.isActive ? 'Deactivate' : 'Activate';
  const Icon = pipeline.isActive ? Pause : Play;

  return (
    <Button
      size="sm"
      variant="outline"
      disabled={mutation.isPending}
      onClick={async () => {
        try {
          await mutation.mutateAsync(pipeline.isActive);
          toast.success(`${label}d "${pipeline.name}"`);
        } catch {
          // handled by global QueryCache onError
        }
      }}
    >
      <Icon className="mr-2 h-4 w-4" />
      {label}
    </Button>
  );
}
