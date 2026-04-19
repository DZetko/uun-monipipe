import { Trash2 } from 'lucide-react';
import { useState } from 'react';
import { toast } from 'sonner';
import type { AlertRuleDto } from '@/shared/types/dto';
import {
  Button,
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from '@/shared/ui';
import { useDeleteAlertRuleMutation } from '../api/useDeleteAlertRuleMutation';

export function DeleteAlertRuleButton({ rule }: { rule: AlertRuleDto }) {
  const [open, setOpen] = useState(false);
  const mutation = useDeleteAlertRuleMutation();

  const onConfirm = async () => {
    try {
      await mutation.mutateAsync(rule.id);
      toast.success(`Alert rule "${rule.name}" deleted`);
      setOpen(false);
    } catch {
      // handled by global QueryCache onError
    }
  };

  return (
    <Dialog open={open} onOpenChange={setOpen}>
      <DialogTrigger asChild>
        <Button size="sm" variant="ghost" className="text-red-600">
          <Trash2 className="mr-2 h-4 w-4" />
          Delete
        </Button>
      </DialogTrigger>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Delete alert rule?</DialogTitle>
          <DialogDescription>
            This will remove "{rule.name}". Existing alert events are retained.
          </DialogDescription>
        </DialogHeader>
        <DialogFooter>
          <Button type="button" variant="ghost" onClick={() => setOpen(false)}>
            Cancel
          </Button>
          <Button
            type="button"
            onClick={onConfirm}
            disabled={mutation.isPending}
            className="bg-red-600 hover:bg-red-700"
          >
            Delete
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
