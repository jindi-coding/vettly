import Link from "next/link";
import { useMemo, useState } from "react";
import { Building2, CheckCircle2, Clock3, Inbox, Star, XCircle } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useAcceptHireRequestMutation,
  useGetWorkerHireRequestsQuery,
  useRejectHireRequestMutation
} from "@/features/workers/api/workersApi";
import type { WorkerHireRequestListItem } from "@/features/workers/types/worker.types";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

const pageSize = 10;
const statusOptions = [
  "All",
  "Pending",
  "Accepted",
  "Rejected",
  "Started",
  "Completed",
  "Cancelled"
];
const requirementSkipKeys = new Set(["employerVehicleId", "EmployerVehicleId"]);

function formatDate(value?: string | null) {
  if (!value) {
    return "Not set";
  }

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return value;
  }

  return new Intl.DateTimeFormat("en-ZA", {
    day: "2-digit",
    month: "short",
    year: "numeric"
  }).format(date);
}

function formatMoney(value: number) {
  return new Intl.NumberFormat("en-ZA", {
    style: "currency",
    currency: "ZAR",
    maximumFractionDigits: 0
  }).format(value);
}

function humanizeKey(key: string) {
  return key
    .replace(/([a-z])([A-Z])/g, "$1 $2")
    .replace(/[_-]/g, " ")
    .replace(/^./, (letter) => letter.toUpperCase())
    .trim();
}

function formatRequirementValue(value: unknown): string {
  if (typeof value === "boolean") {
    return value ? "Yes" : "No";
  }

  if (Array.isArray(value)) {
    return value.length ? value.map(formatRequirementValue).join(", ") : "Not provided";
  }

  if (value && typeof value === "object") {
    return (
      Object.entries(value as Record<string, unknown>)
        .filter(
          ([, nestedValue]) =>
            nestedValue !== undefined && nestedValue !== null && nestedValue !== ""
        )
        .map(
          ([nestedKey, nestedValue]) =>
            `${humanizeKey(nestedKey)}: ${formatRequirementValue(nestedValue)}`
        )
        .join(", ") || "Not provided"
    );
  }

  if (value === undefined || value === null || value === "") {
    return "Not provided";
  }

  return String(value)
    .replace(/([a-z])([A-Z])/g, "$1 $2")
    .replace(/[_-]/g, " ");
}

function getStatusTone(status: string) {
  const normalizedStatus = status.toLowerCase();

  if (normalizedStatus === "accepted" || normalizedStatus === "started") {
    return "border-primary/30 bg-primary/10 text-primary";
  }

  if (normalizedStatus === "rejected" || normalizedStatus === "cancelled") {
    return "border-destructive/30 bg-destructive/10 text-destructive";
  }

  return "border-amber-300 bg-amber-50 text-amber-800";
}

function StatusIcon({ status }: { status: string }) {
  const normalizedStatus = status.toLowerCase();

  if (normalizedStatus === "accepted" || normalizedStatus === "started") {
    return <CheckCircle2 className="h-4 w-4" aria-hidden="true" />;
  }

  if (normalizedStatus === "rejected" || normalizedStatus === "cancelled") {
    return <XCircle className="h-4 w-4" aria-hidden="true" />;
  }

  return <Clock3 className="h-4 w-4" aria-hidden="true" />;
}

function DetailItem({ label, value }: { label: string; value: string }) {
  return (
    <div>
      <dt className="font-medium">{label}</dt>
      <dd className="mt-1 text-muted-foreground">{value}</dd>
    </div>
  );
}

function RequirementsSummary({ requirements }: { requirements?: Record<string, unknown> }) {
  const entries = Object.entries(requirements ?? {}).filter(
    ([key, value]) =>
      !requirementSkipKeys.has(key) && value !== undefined && value !== null && value !== ""
  );

  if (!entries.length) {
    return null;
  }

  return (
    <div className="mt-4 rounded-md border bg-muted/20 p-4">
      <p className="text-xs font-medium uppercase tracking-wide text-muted-foreground">
        Occupation requirements
      </p>
      <dl className="mt-3 grid gap-3 text-sm sm:grid-cols-2">
        {entries.map(([key, value]) => (
          <div key={key}>
            <dt className="font-medium">{humanizeKey(key)}</dt>
            <dd className="mt-1 text-muted-foreground">{formatRequirementValue(value)}</dd>
          </div>
        ))}
      </dl>
    </div>
  );
}

function HireRequestCard({
  request,
  isAccepting,
  isRejecting,
  rejectReason,
  rejectError,
  onAccept,
  onCancelReject,
  onReject,
  onRejectReasonChange,
  onShowReject
}: {
  request: WorkerHireRequestListItem;
  isAccepting: boolean;
  isRejecting: boolean;
  rejectReason: string;
  rejectError?: string;
  onAccept: (request: WorkerHireRequestListItem) => void;
  onCancelReject: () => void;
  onReject: (request: WorkerHireRequestListItem) => void;
  onRejectReasonChange: (value: string) => void;
  onShowReject: () => void;
}) {
  const canAct = request.canAccept || request.canReject;
  const isCompleted = request.status.toLowerCase() === "completed";
  const budgetText = request.budgetRate
    ? `${formatMoney(request.budgetRate)}${request.budgetTypeName ? ` ${request.budgetTypeName}` : ""}`
    : "Not provided";
  const employerContact = [request.companyEmail, request.companyPhone].filter(Boolean).join(" / ");

  return (
    <article className="rounded-md border bg-card p-5 shadow-sm">
      <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
        <div className="min-w-0">
          <div className="flex flex-wrap items-center gap-2">
            <h2 className="text-lg font-semibold">{request.role || "Hire request"}</h2>
            <span
              className={cn(
                "inline-flex items-center gap-1 rounded-md border px-2.5 py-1 text-xs font-medium",
                getStatusTone(request.status)
              )}
            >
              <StatusIcon status={request.status} />
              {request.status}
            </span>
          </div>
          <div className="mt-2 flex items-start gap-2 text-sm text-muted-foreground">
            <Building2 className="mt-0.5 h-4 w-4 shrink-0" aria-hidden="true" />
            <span>
              {request.companyName || request.employerName || "Individual employer"}
              {request.companyName && request.companyIndustry
                ? ` · ${request.companyIndustry}`
                : ""}
              {request.companyName && request.employerName ? ` · ${request.employerName}` : ""}
            </span>
          </div>
        </div>

        <div className="flex flex-wrap gap-2">
          {isCompleted && (
            <Button asChild size="sm" variant="outline">
              <Link href={`/worker/hire-requests/${request.id}/rate`}>
                <Star className="h-4 w-4" aria-hidden="true" />
                Rate employer
              </Link>
            </Button>
          )}
        </div>

        {canAct && rejectError === undefined ? (
          <div className="flex flex-wrap gap-2">
            {request.canReject ? (
              <Button
                disabled={isAccepting || isRejecting}
                onClick={onShowReject}
                size="sm"
                type="button"
                variant="outline"
              >
                Reject
              </Button>
            ) : null}
            {request.canAccept ? (
              <Button
                disabled={isAccepting || isRejecting}
                onClick={() => onAccept(request)}
                size="sm"
                type="button"
              >
                <CheckCircle2 className="h-4 w-4" aria-hidden="true" />
                {isAccepting ? "Accepting" : "Accept"}
              </Button>
            ) : null}
          </div>
        ) : null}
      </div>

      <dl className="mt-5 grid gap-4 text-sm sm:grid-cols-2 lg:grid-cols-4">
        <DetailItem label="Role / position" value={request.role || "Not provided"} />
        <DetailItem label="Occupation" value={request.occupationName || "Not provided"} />
        <DetailItem label="Budget / rate" value={budgetText} />
        <DetailItem label="Work location" value={request.workLocation || "Not provided"} />
        <DetailItem label="Start date" value={formatDate(request.startDate)} />
        <DetailItem label="End date" value={formatDate(request.endDate)} />
        <DetailItem label="Work days" value={request.duration || "Not provided"} />
        <DetailItem label="Requested" value={formatDate(request.createdAt)} />
        <DetailItem label="Responded" value={formatDate(request.respondedAt)} />
        <DetailItem label="Contact" value={employerContact || "Shared after acceptance"} />
        <DetailItem
          label="Profile occupation ID"
          value={request.profileOccupationId ? String(request.profileOccupationId) : "Not provided"}
        />
        <DetailItem
          label="Assigned vehicle"
          value={
            request.employerVehicleId ? `Vehicle ID ${request.employerVehicleId}` : "Not assigned"
          }
        />
      </dl>

      {request.message ? (
        <div className="mt-4 rounded-md border bg-muted/30 p-4 text-sm">
          <p className="text-xs font-medium uppercase tracking-wide text-muted-foreground">
            Employer message
          </p>
          <p className="mt-2 text-muted-foreground">{request.message}</p>
        </div>
      ) : null}

      <RequirementsSummary requirements={request.requirementDetails} />

      {request.rejectionReason ? (
        <div className="mt-4 rounded-md border border-destructive/20 bg-destructive/5 p-3 text-sm text-destructive">
          Rejection reason: {request.rejectionReason}
        </div>
      ) : null}

      {rejectError !== undefined ? (
        <div className="mt-4 rounded-md border bg-muted/20 p-4">
          <label className="text-sm font-medium" htmlFor={`reject-reason-${request.id}`}>
            Reason for rejection
          </label>
          <textarea
            className="mt-2 min-h-24 w-full rounded-md border border-input bg-background px-3 py-2 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
            id={`reject-reason-${request.id}`}
            onChange={(event) => onRejectReasonChange(event.target.value)}
            placeholder="Briefly tell the employer why you are declining this request."
            value={rejectReason}
          />
          {rejectError ? <p className="mt-2 text-sm text-destructive">{rejectError}</p> : null}
          <div className="mt-3 flex flex-wrap justify-end gap-2">
            <Button disabled={isRejecting} onClick={onCancelReject} type="button" variant="outline">
              Cancel
            </Button>
            <Button
              disabled={isRejecting}
              onClick={() => onReject(request)}
              type="button"
              variant="destructive"
            >
              {isRejecting ? "Rejecting" : "Confirm rejection"}
            </Button>
          </div>
        </div>
      ) : null}
    </article>
  );
}

function WorkerHireRequestsContent() {
  const { showToast } = useToast();
  const [page, setPage] = useState(1);
  const [status, setStatus] = useState("All");
  const [actingId, setActingId] = useState<number | null>(null);
  const [rejectingId, setRejectingId] = useState<number | null>(null);
  const [rejectReason, setRejectReason] = useState("");
  const [rejectError, setRejectError] = useState("");
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const queryParams = useMemo(
    () => ({
      page,
      pageSize,
      status: status === "All" ? undefined : status
    }),
    [page, status]
  );
  const { data, isLoading, isFetching, isError, refetch } =
    useGetWorkerHireRequestsQuery(queryParams);
  const [acceptHireRequest] = useAcceptHireRequestMutation();
  const [rejectHireRequest] = useRejectHireRequestMutation();
  const requests = data?.data ?? [];
  const total = data?.total ?? 0;
  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  const handleStatusChange = (nextStatus: string) => {
    setStatus(nextStatus);
    setPage(1);
  };

  const handleAccept = async (request: WorkerHireRequestListItem) => {
    try {
      setApiErrors([]);
      setActingId(request.id);
      await acceptHireRequest(request.id).unwrap();
      showToast({
        title: "Request accepted",
        description: "The employer can now start the hiring process.",
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    } finally {
      setActingId(null);
    }
  };

  const handleReject = async (request: WorkerHireRequestListItem) => {
    const trimmedReason = rejectReason.trim();

    if (trimmedReason.length < 3) {
      setRejectError("Add a short reason before rejecting.");
      return;
    }

    try {
      setApiErrors([]);
      setRejectError("");
      setActingId(request.id);
      await rejectHireRequest({ hireRequestId: request.id, reason: trimmedReason }).unwrap();
      setRejectingId(null);
      setRejectReason("");
      showToast({
        title: "Request rejected",
        description: "The employer has been updated.",
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    } finally {
      setActingId(null);
    }
  };

  const showRejectForm = (requestId: number) => {
    setRejectError("");
    setRejectReason("");
    setRejectingId(requestId);
  };

  return (
    <DashboardLayout
      title="Hire requests"
      description="Review incoming employer requests and respond when the opportunity fits."
    >
      <div className="space-y-5">
        <section className="rounded-md border bg-card p-4">
          <div className="flex flex-col gap-3 sm:flex-row sm:items-end sm:justify-between">
            <div>
              <label className="text-sm font-medium" htmlFor="worker-hire-request-status">
                Status
              </label>
              <select
                className="mt-2 h-11 rounded-md border border-input bg-background px-3 text-sm"
                id="worker-hire-request-status"
                onChange={(event) => handleStatusChange(event.target.value)}
                value={status}
              >
                {statusOptions.map((option) => (
                  <option key={option} value={option}>
                    {option}
                  </option>
                ))}
              </select>
            </div>
            <Button asChild variant="outline">
              <Link href="/worker/onboarding">Worker dashboard</Link>
            </Button>
          </div>
        </section>

        {apiErrors.length ? (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
            {apiErrors.map((message) => (
              <p key={message}>{message}</p>
            ))}
          </div>
        ) : null}

        {isLoading || isFetching ? <LoadingState label="Loading hire requests" /> : null}

        {!isLoading && !isFetching && isError ? (
          <ErrorState
            description="Unable to load incoming hire requests."
            onRetry={() => void refetch()}
          />
        ) : null}

        {!isLoading && !isFetching && !isError && !requests.length ? (
          <div className="rounded-md border border-dashed bg-card p-10 text-center">
            <Inbox className="mx-auto h-9 w-9 text-muted-foreground" aria-hidden="true" />
            <h2 className="mt-4 text-base font-semibold">No hire requests yet</h2>
            <p className="mx-auto mt-2 max-w-md text-sm text-muted-foreground">
              Employer requests will appear here once your verified profile is discoverable.
            </p>
            <Button asChild className="mt-5" variant="outline">
              <Link href="/worker/verification-status">View verification status</Link>
            </Button>
          </div>
        ) : null}

        {!isLoading && !isFetching && !isError && requests.length ? (
          <>
            <div className="space-y-4">
              {requests.map((request) => (
                <HireRequestCard
                  isAccepting={actingId === request.id && rejectingId !== request.id}
                  isRejecting={actingId === request.id && rejectingId === request.id}
                  key={request.id}
                  onAccept={handleAccept}
                  onCancelReject={() => {
                    setRejectingId(null);
                    setRejectReason("");
                    setRejectError("");
                  }}
                  onReject={handleReject}
                  onRejectReasonChange={(value) => {
                    setRejectReason(value);
                    setRejectError("");
                  }}
                  onShowReject={() => showRejectForm(request.id)}
                  rejectError={rejectingId === request.id ? rejectError : undefined}
                  rejectReason={rejectingId === request.id ? rejectReason : ""}
                  request={request}
                />
              ))}
            </div>

            <div className="flex flex-col gap-3 rounded-md border bg-card p-4 sm:flex-row sm:items-center sm:justify-between">
              <p className="text-sm text-muted-foreground">
                Page {page} of {totalPages} · {total} request{total === 1 ? "" : "s"}
              </p>
              <div className="flex gap-2">
                <Button
                  disabled={page <= 1}
                  onClick={() => setPage((currentPage) => Math.max(1, currentPage - 1))}
                  type="button"
                  variant="outline"
                >
                  Previous
                </Button>
                <Button
                  disabled={page >= totalPages}
                  onClick={() => setPage((currentPage) => Math.min(totalPages, currentPage + 1))}
                  type="button"
                  variant="outline"
                >
                  Next
                </Button>
              </div>
            </div>
          </>
        ) : null}
      </div>
    </DashboardLayout>
  );
}

export default function WorkerHireRequestsPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerHireRequestsContent />
    </RequireAuth>
  );
}
