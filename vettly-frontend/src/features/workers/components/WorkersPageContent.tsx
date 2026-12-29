import { Search } from "lucide-react";

import { ErrorState } from "@/components/states/ErrorState";
import { Input } from "@/components/ui/input";
import { useSearchEmployerWorkersQuery } from "@/features/employers/api/employersApi";
import type { EmployerWorkerSearchResult } from "@/features/employers/types/employer.types";
import { WorkersTable } from "@/features/workers/components/WorkersTable";
import { useWorkerFilters } from "@/features/workers/hooks/useWorkerFilters";
import type { Worker, WorkerVerificationStatus } from "@/features/workers/types/worker.types";

function normalizeStatus(status: string): WorkerVerificationStatus {
  const normalizedStatus = status.toLowerCase();

  if (normalizedStatus.includes("verified") || normalizedStatus.includes("approved")) {
    return "verified";
  }

  if (normalizedStatus.includes("rejected")) {
    return "rejected";
  }

  if (normalizedStatus.includes("expired")) {
    return "expired";
  }

  return "pending";
}

function mapSearchResultToWorker(worker: EmployerWorkerSearchResult): Worker {
  return {
    id: worker.id,
    fullName: worker.displayName || worker.maskedName,
    email: worker.isUnlocked ? "Unlocked profile" : "Contact hidden",
    primarySkill: worker.primaryOccupation || worker.occupations[0] || "Worker",
    rating: worker.trustScore,
    verificationStatus: normalizeStatus(worker.verificationStatus),
    documentsCount: 0,
    updatedAt: new Date().toISOString()
  };
}

export function WorkersPageContent() {
  const { filters, search, setSearch } = useWorkerFilters();
  const { data, isFetching, isError, refetch } = useSearchEmployerWorkersQuery({
    page: filters.page ?? 1,
    pageSize: filters.pageSize ?? 20,
    search: filters.search,
    verificationStatus: filters.status
  });
  const workers = data?.data.map(mapSearchResultToWorker) ?? [];

  if (isError) {
    return <ErrorState onRetry={refetch} />;
  }

  return (
    <div className="space-y-5">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div className="relative w-full sm:max-w-sm">
          <Search
            className="pointer-events-none absolute left-3 top-3 h-4 w-4 text-muted-foreground"
            aria-hidden="true"
          />
          <Input
            className="pl-9"
            onChange={(event) => setSearch(event.target.value)}
            placeholder="Search workers"
            value={search}
          />
        </div>
      </div>
      <WorkersTable isLoading={isFetching} workers={workers} />
    </div>
  );
}
