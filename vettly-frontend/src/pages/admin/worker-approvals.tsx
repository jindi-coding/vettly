import { useState } from "react";
import { BadgeCheck, Briefcase, CheckCircle2, UserCheck } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { EmptyState } from "@/components/states/EmptyState";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useApproveWorkerProfileMutation,
  useGetPendingApprovalWorkersQuery
} from "@/features/admin/api/adminWorkerApi";
import type { WorkerPendingApprovalItem } from "@/features/admin/types/admin.types";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

function formatDate(value?: string | null) {
  if (!value) return "Not provided";
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return value;
  return new Intl.DateTimeFormat("en-ZA", {
    day: "2-digit",
    month: "short",
    year: "numeric"
  }).format(date);
}

function WorkerCard({
  item,
  isSelected,
  onSelect
}: {
  item: WorkerPendingApprovalItem;
  isSelected: boolean;
  onSelect: () => void;
}) {
  return (
    <button
      type="button"
      className={cn(
        "w-full rounded-md border bg-card p-4 text-left transition-colors hover:border-primary/50 hover:bg-muted/30",
        isSelected ? "border-primary bg-primary/5" : ""
      )}
      onClick={onSelect}
    >
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <p className="truncate text-sm font-semibold">{item.fullName}</p>
          <p className="mt-0.5 truncate text-xs text-muted-foreground">
            {item.occupationNames.join(" · ") || "No occupation"}
          </p>
          <p className="mt-1 text-xs text-muted-foreground">
            Submitted {formatDate(item.onboardingSubmittedAt)}
          </p>
        </div>
        <span className="inline-flex shrink-0 items-center gap-1 rounded-md border border-primary/30 bg-primary/10 px-2 py-0.5 text-xs font-medium text-primary">
          <BadgeCheck className="h-3.5 w-3.5" aria-hidden="true" />
          {item.certificationCount} cert{item.certificationCount !== 1 ? "s" : ""}
        </span>
      </div>
    </button>
  );
}

function ApprovalPanel({
  item,
  onApproved
}: {
  item: WorkerPendingApprovalItem;
  onApproved: () => void;
}) {
  const { showToast } = useToast();
  const [approveProfile, { isLoading }] = useApproveWorkerProfileMutation();
  const [errors, setErrors] = useState<string[]>([]);

  const handleApprove = async () => {
    try {
      setErrors([]);
      await approveProfile({ workerProfileId: item.workerProfileId }).unwrap();
      showToast({
        title: "Profile approved",
        description: `${item.fullName} is now verified and visible on the marketplace.`,
        variant: "success"
      });
      onApproved();
    } catch (error) {
      setErrors(getApiErrorMessages(error));
    }
  };

  return (
    <section className="space-y-5 rounded-md border bg-card p-5">
      <div className="flex items-start justify-between gap-3">
        <div>
          <div className="flex items-center gap-2">
            <UserCheck className="h-5 w-5 text-primary" aria-hidden="true" />
            <h2 className="text-lg font-semibold">{item.fullName}</h2>
          </div>
          <p className="mt-1 text-sm text-muted-foreground">
            All certifications verified — ready for final approval
          </p>
        </div>
        <span className="inline-flex items-center gap-1 rounded-md border border-primary/30 bg-primary/10 px-2 py-0.5 text-xs font-medium text-primary">
          In review
        </span>
      </div>

      <dl className="grid gap-4 sm:grid-cols-2">
        <div>
          <dt className="text-sm font-medium">Identity number</dt>
          <dd className="mt-0.5 text-sm text-muted-foreground">
            {item.identityNumber || "Not provided"}
          </dd>
        </div>
        <div>
          <dt className="text-sm font-medium">Submitted</dt>
          <dd className="mt-0.5 text-sm text-muted-foreground">
            {formatDate(item.onboardingSubmittedAt)}
          </dd>
        </div>
        <div className="sm:col-span-2">
          <dt className="mb-1.5 text-sm font-medium">Occupations</dt>
          <dd className="flex flex-wrap gap-2">
            {item.occupationNames.length > 0 ? (
              item.occupationNames.map((name) => (
                <span
                  key={name}
                  className="inline-flex items-center gap-1 rounded-md border bg-muted/40 px-2 py-0.5 text-xs"
                >
                  <Briefcase className="h-3 w-3 text-muted-foreground" aria-hidden="true" />
                  {name}
                </span>
              ))
            ) : (
              <span className="text-sm text-muted-foreground">None listed</span>
            )}
          </dd>
        </div>
        <div>
          <dt className="text-sm font-medium">Certifications verified</dt>
          <dd className="mt-0.5 text-sm text-muted-foreground">{item.certificationCount}</dd>
        </div>
      </dl>

      {errors.length > 0 ? (
        <div className="rounded-md border border-destructive/30 bg-destructive/5 p-3 text-sm text-destructive">
          {errors.map((msg) => (
            <p key={msg}>{msg}</p>
          ))}
        </div>
      ) : null}

      <div className="flex flex-wrap gap-2 border-t pt-4">
        <Button onClick={() => void handleApprove()} disabled={isLoading}>
          <CheckCircle2 className="h-4 w-4" aria-hidden="true" />
          {isLoading ? "Approving…" : "Approve & unlock profile"}
        </Button>
      </div>
    </section>
  );
}

function WorkerApprovalsContent() {
  const [page] = useState(1);
  const [selectedId, setSelectedId] = useState<number | null>(null);
  const {
    data = [],
    isLoading,
    isError,
    refetch
  } = useGetPendingApprovalWorkersQuery({ page, pageSize: 50 });

  const selectedItem = data.find((item) => item.workerProfileId === selectedId) ?? null;

  return (
    <DashboardLayout
      title="Profile approvals"
      description="Approve workers whose certifications are all verified, making their profiles visible on the marketplace."
    >
      <div className="space-y-5">
        {isLoading ? <LoadingState label="Loading approval queue" /> : null}

        {!isLoading && isError ? (
          <ErrorState description="Unable to load approval queue." onRetry={() => void refetch()} />
        ) : null}

        {!isLoading && !isError && (
          <div className="grid gap-5 lg:grid-cols-[0.9fr_1.1fr]">
            <section className="space-y-3">
              {data.length === 0 ? (
                <EmptyState
                  title="No profiles pending approval"
                  description="Workers will appear here once all their certifications are verified."
                />
              ) : (
                data.map((item) => (
                  <WorkerCard
                    key={item.workerProfileId}
                    item={item}
                    isSelected={selectedId === item.workerProfileId}
                    onSelect={() => setSelectedId(item.workerProfileId)}
                  />
                ))
              )}
            </section>

            <section>
              {!selectedItem ? (
                <div className="flex min-h-72 flex-col items-center justify-center rounded-md border border-dashed bg-card p-8 text-center">
                  <UserCheck className="h-9 w-9 text-muted-foreground" aria-hidden="true" />
                  <h2 className="mt-4 text-base font-semibold">Select a worker</h2>
                  <p className="mt-2 max-w-sm text-sm text-muted-foreground">
                    Choose a worker from the list to review their profile and approve it.
                  </p>
                </div>
              ) : (
                <ApprovalPanel item={selectedItem} onApproved={() => setSelectedId(null)} />
              )}
            </section>
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}

export default function WorkerApprovalsPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <WorkerApprovalsContent />
    </RequireAuth>
  );
}
