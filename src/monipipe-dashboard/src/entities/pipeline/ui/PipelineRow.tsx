import { Link } from 'react-router';
import { ROUTES } from '@/shared/config/routes';
import { formatUtcIso } from '@/shared/lib/date';
import type { PipelineDto } from '@/shared/types/dto';
import { Badge, TableCell, TableRow } from '@/shared/ui';
import { latestVersion } from '../model/pipeline';

export function PipelineRow({ pipeline }: { pipeline: PipelineDto }) {
  const version = latestVersion(pipeline);
  return (
    <TableRow>
      <TableCell className="font-medium">
        <Link to={ROUTES.pipelines.detail(pipeline.id)} className="hover:underline">
          {pipeline.name}
        </Link>
      </TableCell>
      <TableCell>
        <Badge variant={pipeline.isActive ? 'default' : 'outline'}>
          {pipeline.isActive ? 'Active' : 'Inactive'}
        </Badge>
      </TableCell>
      <TableCell className="font-mono text-xs text-muted-foreground">
        {version?.schedule ?? '—'}
      </TableCell>
      <TableCell className="text-muted-foreground">{formatUtcIso(pipeline.createdAt)}</TableCell>
    </TableRow>
  );
}
