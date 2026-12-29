import { useMemo, useState } from "react";

import { useDebouncedValue } from "@/hooks/useDebouncedValue";
import type {
  WorkerFilters,
  WorkerVerificationStatus
} from "@/features/workers/types/worker.types";

export function useWorkerFilters() {
  const [search, setSearch] = useState("");
  const [status, setStatus] = useState<WorkerVerificationStatus | undefined>();
  const debouncedSearch = useDebouncedValue(search);

  const filters = useMemo<WorkerFilters>(
    () => ({
      page: 1,
      pageSize: 20,
      search: debouncedSearch || undefined,
      status
    }),
    [debouncedSearch, status]
  );

  return {
    filters,
    search,
    setSearch,
    status,
    setStatus
  };
}
