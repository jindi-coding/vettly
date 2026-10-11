import { cn } from "@/lib/utils";
import type { WorkerVerificationStatus } from "@/features/workers/types/worker.types";

const statusClassName: Record<WorkerVerificationStatus, string> = {
  verified: "bg-emerald-50 text-emerald-700 ring-emerald-600/20",
  pending: "bg-amber-50 text-amber-700 ring-amber-600/20",
  rejected: "bg-rose-50 text-rose-700 ring-rose-600/20",
  expired: "bg-slate-100 text-slate-700 ring-slate-600/20"
};

export function WorkerStatusBadge({ status }: { status: WorkerVerificationStatus }) {
  return (
    <span
      className={cn(
        "inline-flex rounded-md px-2 py-1 text-xs font-medium capitalize ring-1 ring-inset",
        statusClassName[status]
      )}
    >
      {status}
    </span>
  );
}
