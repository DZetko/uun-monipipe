import { ChevronDown } from 'lucide-react';
import { toast } from 'sonner';
import type { JobRunDto, RunStatus } from '@/shared/types/dto';
import {
  Button,
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@/shared/ui';
import { useUpdateRunStatusMutation } from '../api/useUpdateRunStatusMutation';
import { allowedTransitions } from '../model/transitions';

export function UpdateRunStatusMenu({ run }: { run: JobRunDto }) {
  const mutation = useUpdateRunStatusMutation(run.id);
  const transitions = allowedTransitions(run.status);
  const disabled = transitions.length === 0 || mutation.isPending;

  const transition = async (status: RunStatus) => {
    try {
      await mutation.mutateAsync({ status });
      toast.success(`Run marked ${status}`);
    } catch {
      // handled by global QueryCache onError
    }
  };

  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <Button size="sm" variant="outline" disabled={disabled}>
          Transition <ChevronDown className="ml-2 h-4 w-4" />
        </Button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end">
        {transitions.map((next) => (
          <DropdownMenuItem key={next} onSelect={() => void transition(next)}>
            Mark {next}
          </DropdownMenuItem>
        ))}
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
