import { Link } from 'react-router';
import { ROUTES } from '@/shared/config/routes';
import { formatUtcIso } from '@/shared/lib/date';
import type { DatasetDto } from '@/shared/types/dto';
import { TableCell, TableRow } from '@/shared/ui';

export function DatasetRow({ dataset }: { dataset: DatasetDto }) {
  return (
    <TableRow>
      <TableCell className="font-medium">
        <Link to={ROUTES.datasets.detail(dataset.id)} className="hover:underline">
          {dataset.name}
        </Link>
      </TableCell>
      <TableCell className="text-muted-foreground">
        {dataset.description ?? <span className="italic">No description</span>}
      </TableCell>
      <TableCell>v{dataset.schemaVersion}</TableCell>
      <TableCell className="text-muted-foreground">{formatUtcIso(dataset.createdAt)}</TableCell>
    </TableRow>
  );
}
