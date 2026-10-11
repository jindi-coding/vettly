import type { ReactNode } from "react";

import { EmptyState } from "@/components/states/EmptyState";
import { LoadingState } from "@/components/states/LoadingState";
import { cn } from "@/lib/utils";

export type DataTableColumn<TData> = {
  id: string;
  header: string;
  cell: (row: TData) => ReactNode;
  className?: string;
  mobileLabel?: string;
  hideOnMobile?: boolean;
};

type DataTableProps<TData> = {
  columns: DataTableColumn<TData>[];
  data: TData[];
  getRowId: (row: TData) => string;
  isLoading?: boolean;
  emptyTitle?: string;
  emptyDescription?: string;
};

export function DataTable<TData>({
  columns,
  data,
  getRowId,
  isLoading,
  emptyTitle = "No records found",
  emptyDescription = "Try changing filters or creating a new record."
}: DataTableProps<TData>) {
  if (isLoading) {
    return <LoadingState />;
  }

  if (!data.length) {
    return <EmptyState title={emptyTitle} description={emptyDescription} />;
  }

  return (
    <div className="overflow-hidden rounded-md border">
      <div className="divide-y md:hidden">
        {data.map((row) => {
          const visibleColumns = columns.filter((column) => !column.hideOnMobile);
          const [primaryColumn, ...detailColumns] = visibleColumns;

          return (
            <article className="bg-card p-4" key={getRowId(row)}>
              {primaryColumn ? <div className="text-sm">{primaryColumn.cell(row)}</div> : null}
              {detailColumns.length ? (
                <dl className="mt-4 grid gap-3 text-sm">
                  {detailColumns.map((column) => (
                    <div className="grid grid-cols-[7.5rem_minmax(0,1fr)] gap-3" key={column.id}>
                      <dt className="text-muted-foreground">
                        {column.mobileLabel ?? column.header}
                      </dt>
                      <dd className="min-w-0 text-right font-medium">{column.cell(row)}</dd>
                    </div>
                  ))}
                </dl>
              ) : null}
            </article>
          );
        })}
      </div>
      <div className="hidden overflow-x-auto md:block">
        <table className="w-full min-w-[720px] text-sm">
          <thead className="bg-muted text-left text-muted-foreground">
            <tr>
              {columns.map((column) => (
                <th
                  className={cn("px-4 py-3 font-medium", column.className)}
                  key={column.id}
                  scope="col"
                >
                  {column.header}
                </th>
              ))}
            </tr>
          </thead>
          <tbody className="divide-y">
            {data.map((row) => (
              <tr className="bg-card" key={getRowId(row)}>
                {columns.map((column) => (
                  <td className={cn("px-4 py-3", column.className)} key={column.id}>
                    {column.cell(row)}
                  </td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
