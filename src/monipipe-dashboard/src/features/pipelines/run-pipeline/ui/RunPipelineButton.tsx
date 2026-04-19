import { Play } from 'lucide-react';
import { toast } from 'sonner';
import { isRunnable } from '@/entities/pipeline';
import type { PipelineDto } from '@/shared/types/dto';
import { Button } from '@/shared/ui';
import { useRunPipelineMutation } from '../api/useRunPipelineMutation';

export function RunPipelineButton({ pipeline }: { pipeline: PipelineDto }) {
  const mutation = useRunPipelineMutation(pipeline.id);
  const disabled = !isRunnable(pipeline) || mutation.isPending;

  return (
    <Button
      size="sm"
      variant="outline"
      disabled={disabled}
      onClick={async () => {
        try {
          await mutation.mutateAsync();
          toast.success('Run triggered');
        } catch {
          // handled by global QueryCache onError
        }
      }}
    >
      <Play className="mr-2 h-4 w-4" />
      Run now
    </Button>
  );
}
