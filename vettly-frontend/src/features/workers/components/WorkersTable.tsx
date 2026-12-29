import { DataTable, type DataTableColumn } from "@/components/tables/DataTable";
import { WorkerStatusBadge } from "@/features/workers/components/WorkerStatusBadge";
import type { Worker } from "@/features/workers/types/worker.types";

const columns: DataTableColumn<Worker>[] = [
  {
    id: "name",
    header: "Worker",
    cell: (worker) => (
      <div>
        <div className="font-medium">{worker.fullName}</div>
        <div className="text-muted-foreground">{worker.email}</div>
      </div>
    )
  },
  {
    id: "skill",
    header: "Primary skill",
    cell: (worker) => worker.primarySkill
  },
  {
    id: "status",
    header: "Verification",
    cell: (worker) => <WorkerStatusBadge status={worker.verificationStatus} />
  },
  {
    id: "documents",
    header: "Documents",
    cell: (worker) => worker.documentsCount
  },
  {
    id: "rating",
    header: "Rating",
    cell: (worker) => worker.rating.toFixed(1)
  }
];

type WorkersTableProps = {
  workers: Worker[];
  isLoading?: boolean;
};

export function WorkersTable({ workers, isLoading }: WorkersTableProps) {
  return (
    <DataTable
      columns={columns}
      data={workers}
      emptyDescription="Workers will appear after profile creation or import."
      emptyTitle="No workers found"
      getRowId={(worker) => worker.id}
      isLoading={isLoading}
    />
  );
}
