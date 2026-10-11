import { useMemo, useState } from "react";
import {
  AlertTriangle,
  CheckCircle2,
  Clock3,
  CreditCard,
  History,
  RefreshCw,
  XCircle
} from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useGetPaymentRetriesQuery,
  useRetryAdminPaymentMutation
} from "@/features/admin/api/adminApi";
import type { AdminPaymentRetryItem } from "@/features/admin/types/admin.types";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

const pageSize = 10;
const statusOptions = ["Pending", "Failed", "All", "Completed", "Cancelled"];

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
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit"
  }).format(date);
}

function formatMoney(value: number, currency: string) {
  return new Intl.NumberFormat("en-ZA", {
    style: "currency",
    currency,
    maximumFractionDigits: 2
  }).format(value);
}

function getStatusTone(status: string) {
  const normalizedStatus = status.toLowerCase();

  if (
    normalizedStatus === "completed" ||
    normalizedStatus === "paid" ||
    normalizedStatus === "success"
  ) {
    return "border-primary/30 bg-primary/10 text-primary";
  }

  if (normalizedStatus === "failed" || normalizedStatus === "cancelled") {
    return "border-destructive/30 bg-destructive/10 text-destructive";
  }

  return "border-amber-300 bg-amber-50 text-amber-800";
}

function StatusIcon({ status }: { status: string }) {
  const normalizedStatus = status.toLowerCase();

  if (
    normalizedStatus === "completed" ||
    normalizedStatus === "paid" ||
    normalizedStatus === "success"
  ) {
    return <CheckCircle2 className="h-4 w-4" aria-hidden="true" />;
  }

  if (normalizedStatus === "failed" || normalizedStatus === "cancelled") {
    return <XCircle className="h-4 w-4" aria-hidden="true" />;
  }

  return <Clock3 className="h-4 w-4" aria-hidden="true" />;
}

function StatusBadge({ status }: { status: string }) {
  return (
    <span
      className={cn(
        "inline-flex items-center gap-1 rounded-md border px-2.5 py-1 text-xs font-medium",
        getStatusTone(status)
      )}
    >
      <StatusIcon status={status} />
      {status}
    </span>
  );
}

function PaymentHistory({ payment }: { payment: AdminPaymentRetryItem }) {
  if (!payment.retryHistory.length) {
    return (
      <p className="mt-4 rounded-md border border-dashed p-3 text-sm text-muted-foreground">
        No retry history has been recorded for this payment.
      </p>
    );
  }

  return (
    <div className="mt-4 space-y-2">
      {payment.retryHistory.map((historyItem) => (
        <div
          className="rounded-md border bg-muted/20 p-3 text-sm"
          key={historyItem.id || `${historyItem.paymentReference}-${historyItem.attemptedAt}`}
        >
          <div className="flex flex-wrap items-center justify-between gap-2">
            <p className="font-medium">{formatDate(historyItem.attemptedAt)}</p>
            <StatusBadge status={historyItem.status} />
          </div>
          {historyItem.providerReference ? (
            <p className="mt-1 text-muted-foreground">
              Provider ref: {historyItem.providerReference}
            </p>
          ) : null}
          {historyItem.message ? (
            <p className="mt-2 text-muted-foreground">{historyItem.message}</p>
          ) : null}
        </div>
      ))}
    </div>
  );
}

function PaymentRetryCard({
  payment,
  isRetrying,
  isExpanded,
  onRetry,
  onToggleHistory
}: {
  payment: AdminPaymentRetryItem;
  isRetrying: boolean;
  isExpanded: boolean;
  onRetry: (payment: AdminPaymentRetryItem) => void;
  onToggleHistory: () => void;
}) {
  return (
    <article className="rounded-md border bg-card p-5 shadow-sm">
      <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
        <div className="min-w-0">
          <div className="flex flex-wrap items-center gap-2">
            <h2 className="text-lg font-semibold">
              {payment.paymentReference || `Payment ${payment.paymentId}`}
            </h2>
            <StatusBadge status={payment.status} />
          </div>
          <p className="mt-1 text-sm text-muted-foreground">
            {payment.paymentType} · {payment.provider || "Provider not set"}
          </p>
        </div>

        <div className="flex flex-wrap gap-2">
          <Button onClick={onToggleHistory} size="sm" type="button" variant="outline">
            <History className="h-4 w-4" aria-hidden="true" />
            {isExpanded ? "Hide history" : "Retry history"}
          </Button>
          <Button
            disabled={!payment.canRetry || isRetrying || !payment.paymentReference}
            onClick={() => onRetry(payment)}
            size="sm"
            type="button"
          >
            <RefreshCw
              className={cn("h-4 w-4", isRetrying ? "animate-spin" : "")}
              aria-hidden="true"
            />
            {isRetrying ? "Retrying" : "Retry / reconcile"}
          </Button>
        </div>
      </div>

      <dl className="mt-5 grid gap-4 text-sm sm:grid-cols-2 lg:grid-cols-4">
        <div>
          <dt className="font-medium">Amount</dt>
          <dd className="mt-1 text-muted-foreground">
            {formatMoney(payment.amount, payment.currency)}
          </dd>
        </div>
        <div>
          <dt className="font-medium">Provider reference</dt>
          <dd className="mt-1 break-all text-muted-foreground">
            {payment.providerReference || "Not provided"}
          </dd>
        </div>
        <div>
          <dt className="font-medium">Retry count</dt>
          <dd className="mt-1 text-muted-foreground">{payment.retryCount}</dd>
        </div>
        <div>
          <dt className="font-medium">Next retry</dt>
          <dd className="mt-1 text-muted-foreground">{formatDate(payment.nextRetryAt)}</dd>
        </div>
        <div>
          <dt className="font-medium">Last attempt</dt>
          <dd className="mt-1 text-muted-foreground">{formatDate(payment.lastAttemptAt)}</dd>
        </div>
        <div>
          <dt className="font-medium">Created</dt>
          <dd className="mt-1 text-muted-foreground">{formatDate(payment.createdAt)}</dd>
        </div>
        <div>
          <dt className="font-medium">Owner</dt>
          <dd className="mt-1 text-muted-foreground">{payment.ownerName || "Not provided"}</dd>
        </div>
        <div>
          <dt className="font-medium">Owner type</dt>
          <dd className="mt-1 text-muted-foreground">{payment.ownerType || "Not provided"}</dd>
        </div>
      </dl>

      {!payment.canRetry ? (
        <div className="mt-4 flex items-start gap-2 rounded-md border bg-muted/30 p-3 text-sm text-muted-foreground">
          <AlertTriangle className="mt-0.5 h-4 w-4 shrink-0" aria-hidden="true" />
          <span>This payment is not currently eligible for an admin retry.</span>
        </div>
      ) : null}

      {isExpanded ? <PaymentHistory payment={payment} /> : null}
    </article>
  );
}

function AdminPaymentsContent() {
  const { showToast } = useToast();
  const [page, setPage] = useState(1);
  const [status, setStatus] = useState("Pending");
  const [retryingReference, setRetryingReference] = useState<string | null>(null);
  const [expandedReference, setExpandedReference] = useState<string | null>(null);
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const queryParams = useMemo(
    () => ({
      page,
      pageSize,
      status: status === "All" ? undefined : status
    }),
    [page, status]
  );
  const { data, isLoading, isFetching, isError, refetch } = useGetPaymentRetriesQuery(queryParams);
  const [retryPayment] = useRetryAdminPaymentMutation();
  const payments = data?.data ?? [];
  const total = data?.total ?? 0;
  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  const handleStatusChange = (nextStatus: string) => {
    setStatus(nextStatus);
    setPage(1);
    setExpandedReference(null);
  };

  const handleRetry = async (payment: AdminPaymentRetryItem) => {
    try {
      setApiErrors([]);
      setRetryingReference(payment.paymentReference);
      await retryPayment(payment.paymentReference).unwrap();
      showToast({
        title: "Payment retry started",
        description: "The payment retry or reconciliation action has been requested.",
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    } finally {
      setRetryingReference(null);
    }
  };

  return (
    <DashboardLayout
      title="Payment operations"
      description="Monitor failed and pending payment retries across Vettly."
    >
      <div className="space-y-5">
        <section className="rounded-md border bg-card p-4">
          <div className="flex flex-col gap-3 sm:flex-row sm:items-end sm:justify-between">
            <div>
              <label className="text-sm font-medium" htmlFor="payment-retry-status">
                Status
              </label>
              <select
                className="mt-2 h-11 rounded-md border border-input bg-background px-3 text-sm"
                id="payment-retry-status"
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
            <Button onClick={() => void refetch()} type="button" variant="outline">
              <RefreshCw className="h-4 w-4" aria-hidden="true" />
              Refresh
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

        {isLoading || isFetching ? <LoadingState label="Loading payment retries" /> : null}

        {!isLoading && !isFetching && isError ? (
          <ErrorState
            description="Unable to load payment retry operations."
            onRetry={() => void refetch()}
          />
        ) : null}

        {!isLoading && !isFetching && !isError && !payments.length ? (
          <div className="rounded-md border border-dashed bg-card p-10 text-center">
            <CreditCard className="mx-auto h-9 w-9 text-muted-foreground" aria-hidden="true" />
            <h2 className="mt-4 text-base font-semibold">No payment retries</h2>
            <p className="mx-auto mt-2 max-w-md text-sm text-muted-foreground">
              There are no failed or pending payment operations matching this status.
            </p>
          </div>
        ) : null}

        {!isLoading && !isFetching && !isError && payments.length ? (
          <>
            <div className="space-y-4">
              {payments.map((payment) => (
                <PaymentRetryCard
                  isExpanded={expandedReference === payment.paymentReference}
                  isRetrying={retryingReference === payment.paymentReference}
                  key={payment.paymentReference || payment.paymentId}
                  onRetry={handleRetry}
                  onToggleHistory={() =>
                    setExpandedReference((currentReference) =>
                      currentReference === payment.paymentReference
                        ? null
                        : payment.paymentReference
                    )
                  }
                  payment={payment}
                />
              ))}
            </div>

            <div className="flex flex-col gap-3 rounded-md border bg-card p-4 sm:flex-row sm:items-center sm:justify-between">
              <p className="text-sm text-muted-foreground">
                Page {page} of {totalPages} · {total} payment{total === 1 ? "" : "s"}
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

export default function AdminPaymentsPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <AdminPaymentsContent />
    </RequireAuth>
  );
}
