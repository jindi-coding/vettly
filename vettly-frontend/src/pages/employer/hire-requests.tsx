import Link from "next/link";
import { useMemo, useState } from "react";
import {
  BriefcaseBusiness,
  CalendarDays,
  CheckCircle2,
  Clock3,
  Search,
  Star,
  XCircle
} from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useGetEmployerHireRequestsQuery,
  useStartHireRequestMutation
} from "@/features/employers/api/employersApi";
import { useCompleteHireRequestMutation } from "@/features/ratings/api/ratingsApi";
import { WorkerReviewsSummary } from "@/features/ratings/components/WorkerReviewsSummary";
import type { EmployerHireRequestListItem } from "@/features/employers/types/employer.types";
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

function formatEndDate(value?: string | null) {
  return value ? formatDate(value) : "Open-ended / permanent";
}

function formatMoney(value: number) {
  return new Intl.NumberFormat("en-ZA", {
    style: "currency",
    currency: "ZAR",
    maximumFractionDigits: 0
  }).format(value);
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

function HireRequestCard({
  request,
  isStarting,
  isCompleting,
  onStart,
  onComplete
}: {
  request: EmployerHireRequestListItem;
  isStarting: boolean;
  isCompleting: boolean;
  onStart: (request: EmployerHireRequestListItem) => void;
  onComplete: (request: EmployerHireRequestListItem) => void;
}) {
  const workerName = request.workerName || request.maskedWorkerName || "Worker";
  const statusClassName = getStatusTone(request.status);
  const isCompleted = request.status.toLowerCase() === "completed";

  return (
    <article className="rounded-md border bg-card p-5 shadow-sm">
      <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
        <div className="min-w-0">
          <div className="flex flex-wrap items-center gap-2">
            <h2 className="text-lg font-semibold">{workerName}</h2>
            <span
              className={cn(
                "inline-flex items-center gap-1 rounded-md border px-2.5 py-1 text-xs font-medium",
                statusClassName
              )}
            >
              <StatusIcon status={request.status} />
              {request.status}
            </span>
          </div>
          <p className="mt-1 text-sm text-muted-foreground">
            {request.primaryOccupation} · {request.location}
          </p>
        </div>

        <div className="flex flex-wrap gap-2">
          {request.workerProfileId ? (
            <Button asChild size="sm" variant="outline">
              <Link href={`/employer/workers/${encodeURIComponent(request.workerProfileId)}`}>
                View worker
              </Link>
            </Button>
          ) : null}
          {request.canStart ? (
            <Button disabled={isStarting} onClick={() => onStart(request)} size="sm" type="button">
              <BriefcaseBusiness className="h-4 w-4" aria-hidden="true" />
              {isStarting ? "Starting" : "Start hiring"}
            </Button>
          ) : null}
          {request.canComplete ? (
            <Button
              disabled={isCompleting}
              onClick={() => onComplete(request)}
              size="sm"
              variant="outline"
              type="button"
            >
              <CheckCircle2 className="h-4 w-4" aria-hidden="true" />
              {isCompleting ? "Completing..." : "Complete engagement"}
            </Button>
          ) : null}
          {isCompleted ? (
            <Button asChild size="sm" variant="outline">
              <Link href={`/employer/hire-requests/${request.id}/rate`}>
                <Star className="h-4 w-4" aria-hidden="true" />
                Rate worker
              </Link>
            </Button>
          ) : null}
        </div>
      </div>

      <dl className="mt-5 grid gap-4 text-sm sm:grid-cols-2 lg:grid-cols-4">
        <div>
          <dt className="font-medium">Role</dt>
          <dd className="mt-1 text-muted-foreground">{request.role || "Not provided"}</dd>
        </div>
        <div>
          <dt className="font-medium">Budget / rate</dt>
          <dd className="mt-1 text-muted-foreground">
            {request.budgetRate ? formatMoney(request.budgetRate) : "Not provided"}
          </dd>
        </div>
        <div>
          <dt className="font-medium">Work location</dt>
          <dd className="mt-1 text-muted-foreground">{request.workLocation || "Not provided"}</dd>
        </div>
        <div>
          <dt className="font-medium">Requested</dt>
          <dd className="mt-1 text-muted-foreground">{formatDate(request.createdAt)}</dd>
        </div>
        <div>
          <dt className="font-medium">Start date</dt>
          <dd className="mt-1 text-muted-foreground">{formatDate(request.startDate)}</dd>
        </div>
        <div>
          <dt className="font-medium">End date</dt>
          <dd className="mt-1 text-muted-foreground">{formatEndDate(request.endDate)}</dd>
        </div>
        <div>
          <dt className="font-medium">Duration</dt>
          <dd className="mt-1 text-muted-foreground">{request.duration || "Not provided"}</dd>
        </div>
        <div>
          <dt className="font-medium">Worker response</dt>
          <dd className="mt-1 text-muted-foreground">{formatDate(request.respondedAt)}</dd>
        </div>
      </dl>

      {request.message ? (
        <div className="mt-4 rounded-md border bg-muted/30 p-3 text-sm text-muted-foreground">
          {request.message}
        </div>
      ) : null}

      {request.workerProfileId ? (
        <WorkerReviewsSummary workerProfileId={Number(request.workerProfileId)} variant="compact" />
      ) : null}
    </article>
  );
}

function EmployerHireRequestsContent() {
  const { showToast } = useToast();
  const [page, setPage] = useState(1);
  const [status, setStatus] = useState("All");
  const [startingId, setStartingId] = useState<number | null>(null);
  const [completingId, setCompletingId] = useState<number | null>(null);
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
    useGetEmployerHireRequestsQuery(queryParams);
  const [startHireRequest] = useStartHireRequestMutation();
  const [completeHireRequest] = useCompleteHireRequestMutation();
  const requests = data?.data ?? [];
  const total = data?.total ?? 0;
  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  const handleStatusChange = (nextStatus: string) => {
    setStatus(nextStatus);
    setPage(1);
  };

  const handleStart = async (request: EmployerHireRequestListItem) => {
    try {
      setApiErrors([]);
      setStartingId(request.id);
      await startHireRequest(request.id).unwrap();
      showToast({
        title: "Hiring started",
        description: "The hire request has been moved into active hiring.",
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    } finally {
      setStartingId(null);
    }
  };

  const handleComplete = async (request: EmployerHireRequestListItem) => {
    try {
      setApiErrors([]);
      setCompletingId(request.id);
      await completeHireRequest({ hireRequestId: request.id }).unwrap();
      showToast({
        title: "Engagement completed",
        description: "You can now rate the worker for this engagement.",
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    } finally {
      setCompletingId(null);
    }
  };

  return (
    <DashboardLayout
      title="Hire requests"
      description="Track worker responses and start hiring once a request is accepted."
    >
      <div className="space-y-5">
        <section className="rounded-md border bg-card p-4">
          <div className="flex flex-col gap-3 sm:flex-row sm:items-end sm:justify-between">
            <div>
              <label className="text-sm font-medium" htmlFor="hire-request-status">
                Status
              </label>
              <select
                className="mt-2 h-11 rounded-md border border-input bg-background px-3 text-sm"
                id="hire-request-status"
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
              <Link href="/employer/search">
                <Search className="h-4 w-4" aria-hidden="true" />
                Search workers
              </Link>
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
            description="Unable to load employer hire requests."
            onRetry={() => void refetch()}
          />
        ) : null}

        {!isLoading && !isFetching && !isError && !requests.length ? (
          <div className="rounded-md border border-dashed bg-card p-10 text-center">
            <CalendarDays className="mx-auto h-9 w-9 text-muted-foreground" aria-hidden="true" />
            <h2 className="mt-4 text-base font-semibold">No hire requests yet</h2>
            <p className="mx-auto mt-2 max-w-md text-sm text-muted-foreground">
              Search verified workers, open a profile, and send a hire request. Responses will
              appear here.
            </p>
            <Button asChild className="mt-5">
              <Link href="/employer/search">Find workers</Link>
            </Button>
          </div>
        ) : null}

        {!isLoading && !isFetching && !isError && requests.length ? (
          <>
            <div className="space-y-4">
              {requests.map((request) => (
                <HireRequestCard
                  isStarting={startingId === request.id}
                  isCompleting={completingId === request.id}
                  key={request.id}
                  onStart={handleStart}
                  onComplete={handleComplete}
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

export default function EmployerHireRequestsPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerHireRequestsContent />
    </RequireAuth>
  );
}
