import { Skeleton } from './skeleton';
import { TableCell, TableRow } from './table';

interface LoadingRowsProps {
  rows?: number;
  columns: number;
}

/** Renders N skeleton table rows matching a columns count. */
export function LoadingRows({ rows = 6, columns }: LoadingRowsProps) {
  return (
    <>
      {Array.from({ length: rows }).map((_, i) => (
        <TableRow key={i}>
          {Array.from({ length: columns }).map((__, j) => (
            <TableCell key={j}>
              <Skeleton className="h-4 w-full" />
            </TableCell>
          ))}
        </TableRow>
      ))}
    </>
  );
}
