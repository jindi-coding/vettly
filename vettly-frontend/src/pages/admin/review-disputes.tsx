import { useState } from "react";
import { Flag, CheckCircle2, Clock3, XCircle } from "lucide-react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";
import { ErrorState } from "@/components/states/ErrorState";
import { Button } from "@/components/ui/button";
import { Label } from "@/components/ui/label";
import { FormField } from "@/components/forms/FormField";
import { TextareaField } from "@/components/forms/TextareaField";
import {
  useGetAllDisputesQuery,
  useResolveDisputeMutation
} from "@/features/ratings/api/disputesApi";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import type { ReviewDispute } from "@/features/ratings/types/dispute.types";
import { cn } from "@/lib/utils";

const resolveSchema = z.object({
  decision: z.string().min(1, "Decision is required").max(200),
  adminNotes: z.string().max(2000).optional(),
  removeReview: z.boolean()
});

type ResolveFormValues = z.infer<typeof resolveSchema>;

function getStatusTone(status: ReviewDispute["status"]) {
  if (status === "Resolved") return "border-green-200 bg-green-50 text-green-700";
  if (status === "Rejected") return "border-red-200 bg-red-50 text-red-700";
  if (status === "UnderReview") return "border-blue-200 bg-blue-50 text-blue-700";
  if (status === "Removed") return "border-muted bg-muted text-muted-foreground";
  return "border-amber-200 bg-amber-50 text-amber-700";
}

function StatusIcon({ status }: { status: ReviewDispute["status"] }) {
  if (status === "Resolved") return <CheckCircle2 className="h-4 w-4" aria-hidden="true" />;
  if (status === "Rejected") return <XCircle className="h-4 w-4" aria-hidden="true" />;
  return <Clock3 className="h-4 w-4" aria-hidden="true" />;
}

function formatDate(dateStr: string) {
  try {
    return new Intl.DateTimeFormat("en-ZA", {
      day: "numeric",
      month: "short",
      year: "numeric"
    }).format(new Date(dateStr));
  } catch {
    return dateStr;
  }
}

interface ResolveFormProps {
  disputeId: number;
  onResolved: () => void;
  onCancel: () => void;
}

function ResolveForm({ disputeId, onResolved, onCancel }: ResolveFormProps) {
  const { showToast } = useToast();
  const [resolveDispute, { isLoading }] = useResolveDisputeMutation();
  const [apiErrors, setApiErrors] = useState<string[]>([]);

  const {
    register,
    handleSubmit,
    formState: { errors }
  } = useForm<ResolveFormValues>({
    resolver: zodResolver(resolveSchema),
    defaultValues: { removeReview: false }
  });

  const onSubmit = handleSubmit(async (values) => {
    setApiErrors([]);
    try {
      await resolveDispute({
        disputeId,
        decision: values.decision,
        adminNotes: values.adminNotes || undefined,
        removeReview: values.removeReview
      }).unwrap();
      showToast({ title: "Dispute resolved", variant: "success" });
      onResolved();
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  });

  return (
    <form onSubmit={onSubmit} className="mt-4 space-y-4 rounded-md border bg-muted/20 p-4">
      <h3 className="text-sm font-medium">Resolve Dispute</h3>

      {apiErrors.length > 0 && (
        <ul className="space-y-1 rounded-md border border-destructive/30 bg-destructive/5 p-3 text-sm text-destructive">
          {apiErrors.map((err) => (
            <li key={err}>{err}</li>
          ))}
        </ul>
      )}

      <FormField
        id={`decision-${disputeId}`}
        label="Decision"
        placeholder="Uphold, Dismiss, Partial — summarise your decision"
        {...register("decision")}
        error={errors.decision}
      />

      <TextareaField
        id={`adminNotes-${disputeId}`}
        label="Admin Notes (optional)"
        placeholder="Internal notes for this resolution..."
        rows={3}
        {...register("adminNotes")}
        error={errors.adminNotes}
      />

      <div className="flex items-center gap-2">
        <input
          type="checkbox"
          id={`removeReview-${disputeId}`}
          className="h-4 w-4 rounded border-input"
          {...register("removeReview")}
        />
        <Label
          htmlFor={`removeReview-${disputeId}`}
          className="cursor-pointer text-sm font-normal text-destructive"
        >
          Remove the review (hides it from the platform)
        </Label>
      </div>

      <div className="flex gap-2">
        <Button type="button" variant="outline" size="sm" onClick={onCancel}>
          Cancel
        </Button>
        <Button type="submit" size="sm" disabled={isLoading}>
          {isLoading ? "Resolving..." : "Confirm Resolution"}
        </Button>
      </div>
    </form>
  );
}

interface DisputeCardProps {
  dispute: ReviewDispute;
}

function DisputeCard({ dispute }: DisputeCardProps) {
  const [resolving, setResolving] = useState(false);
  const canResolve = dispute.status === "Open" || dispute.status === "UnderReview";

  return (
    <article className="space-y-3 rounded-lg border bg-card p-5 shadow-sm">
      <div className="flex items-start justify-between gap-4">
        <div>
          <div className="flex items-center gap-2">
            <p className="text-sm font-medium">Dispute #{dispute.id}</p>
            <span
              className={cn(
                "inline-flex items-center gap-1 rounded-md border px-2 py-0.5 text-xs font-medium",
                getStatusTone(dispute.status)
              )}
            >
              <StatusIcon status={dispute.status} />
              {dispute.status}
            </span>
          </div>
          <p className="mt-0.5 text-xs text-muted-foreground">
            Rating #{dispute.ratingId} · Opened {formatDate(dispute.createdDate)}
          </p>
        </div>
        {canResolve && !resolving && (
          <Button size="sm" variant="outline" onClick={() => setResolving(true)}>
            Resolve
          </Button>
        )}
      </div>

      <div className="space-y-1 text-sm">
        <p>
          <span className="font-medium">Reason:</span> {dispute.reason}
        </p>
        <p className="text-muted-foreground">{dispute.description}</p>
      </div>

      {dispute.adminDecision && (
        <div className="space-y-1 rounded-md border bg-muted/30 p-3 text-sm">
          <p>
            <span className="font-medium">Decision:</span> {dispute.adminDecision}
          </p>
          {dispute.adminNotes && <p className="text-muted-foreground">{dispute.adminNotes}</p>}
          {dispute.resolvedDate && (
            <p className="text-xs text-muted-foreground">
              Resolved {formatDate(dispute.resolvedDate)}
            </p>
          )}
        </div>
      )}

      {resolving && (
        <ResolveForm
          disputeId={dispute.id}
          onResolved={() => setResolving(false)}
          onCancel={() => setResolving(false)}
        />
      )}
    </article>
  );
}

function AdminReviewDisputesContent() {
  const { data: disputes, isLoading, isError, refetch } = useGetAllDisputesQuery();

  if (isLoading) {
    return (
      <DashboardLayout title="Review Disputes">
        <LoadingState label="Loading disputes" />
      </DashboardLayout>
    );
  }

  const open = disputes?.filter((d) => d.status === "Open" || d.status === "UnderReview") ?? [];
  const resolved =
    disputes?.filter(
      (d) => d.status === "Resolved" || d.status === "Rejected" || d.status === "Removed"
    ) ?? [];

  return (
    <DashboardLayout
      title="Review Disputes"
      description="Moderate disputed ratings and reviews submitted by workers and employers."
    >
      <div className="space-y-8">
        {isError && (
          <ErrorState description="Unable to load disputes." onRetry={() => void refetch()} />
        )}

        <section className="space-y-4">
          <div className="flex items-center gap-2">
            <Flag className="h-5 w-5 text-amber-500" aria-hidden="true" />
            <h2 className="text-lg font-semibold">Open Disputes ({open.length})</h2>
          </div>

          {!isError && open.length === 0 ? (
            <div className="rounded-lg border border-dashed bg-card p-8 text-center">
              <p className="text-sm text-muted-foreground">No open disputes. All clear.</p>
            </div>
          ) : (
            <div className="space-y-4">
              {open.map((dispute) => (
                <DisputeCard key={dispute.id} dispute={dispute} />
              ))}
            </div>
          )}
        </section>

        {resolved.length > 0 && (
          <section className="space-y-4">
            <h2 className="text-lg font-semibold text-muted-foreground">
              Resolved ({resolved.length})
            </h2>
            <div className="space-y-4">
              {resolved.map((dispute) => (
                <DisputeCard key={dispute.id} dispute={dispute} />
              ))}
            </div>
          </section>
        )}
      </div>
    </DashboardLayout>
  );
}

export default function AdminReviewDisputesPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <AdminReviewDisputesContent />
    </RequireAuth>
  );
}
