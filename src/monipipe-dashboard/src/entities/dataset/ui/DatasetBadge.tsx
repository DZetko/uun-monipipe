import { Badge } from '@/shared/ui';

interface DatasetBadgeProps {
  name: string;
  schemaVersion: number;
}

export function DatasetBadge({ name, schemaVersion }: DatasetBadgeProps) {
  return (
    <Badge variant="secondary">
      {name} <span className="ml-1 text-xs opacity-70">v{schemaVersion}</span>
    </Badge>
  );
}
