import { useRouter } from "next/router";
import { useEffect, useRef, useState } from "react";
import { AlertTriangle, CheckCircle2, Clock, ExternalLink, Loader2, RefreshCw } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useDevVerifyBillingPaymentMutation,
  useGetBillingPaymentQuery,
  useGetPublicBillingPlansQuery,
  useGetWorkerAccessHistoryQuery,
  useGetWorkerDashboardQuery,
  usePurchaseWorkerAccessMutation,
  useRenewWorkerAccessMutation,
  useVerifyBillingPaymentMutation
} from "@/features/billing/api/billingApi";
import type {
  BillingPlanDto,
  WorkerBillingDashboardDto
} from "@/features/billing/types/billing.types";
import {
  formatDate,
  formatMoney,
  getStatusClasses,
  moneyAmountsEqual,
  normalizePaymentStatus,
  paymentAmountMismatchMessage
} from "@/features/billing/utils/billing.utils";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

const PAYMENT_REF_KEY = "worker.billing.accessRef";
const POLL_TIMEOUT_MS = 120_000;

function getStringQuery(value: string | string[] | undefined) {
  return Array.isArray(value) ? value[0] : (value ?? null);
}

function getCurrentPageCallbackUrl() {
  return typeof window === "undefined"
    ? "/worker/billing"
    : `${window.location.origin}${window.location.pathname}`;
}

function ExpiryBanner({ days, needsRenewal }: { days: number; needsRenewal: boolean }) {
  if (!needsRenewal && days > 30) return null;

  const isDanger = days <= 7 || days <= 0;

  return (
    <div
      className={cn(
        "flex items-start gap-3 rounded-md border p-4",
        isDanger
          ? "border-destructive/30 bg-destructive/10 text-destructive"
          : "border-amber-300 bg-amber-50 text-amber-800"
      )}
      role="alert"
    >
      <AlertTriangle className="mt-0.5 h-4 w-4 shrink-0" aria-hidden="true" />
      <p className="text-sm font-medium">
        {days <= 0
          ? "Your verification access has expired. Purchase a new access period to stay visible to employers."
          : `Your verification access expires in ${days} day${days === 1 ? "" : "s"}. Renew soon.`}
      </p>
    </div>
  );
}

function StatusBadge({ status }: { status: string }) {
  return (
    <span
      className={cn(
        "inline-flex items-center rounded-md border px-2.5 py-1 text-xs font-medium capitalize",
        getStatusClasses(status)
      )}
    >
      {status}
    </span>
  );
}

function AccessStatusCard({
  dashboard,
  plans,
  isBusy,
  onPurchase,
  onRenew
}: {
  dashboard: WorkerBillingDashboardDto;
  plans: BillingPlanDto[];
  isBusy: boolean;
  onPurchase: (plan: BillingPlanDto) => void;
  onRenew: (plan: BillingPlanDto) => void;
}) {
  const access = dashboard.activeAccess;
  const days = dashboard.daysUntilExpiry;

  return (
    <section className="rounded-md border bg-card p-5 shadow-sm">
      <div className="flex items-center gap-2">
        <CheckCircle2 className="h-5 w-5 text-primary" aria-hidden="true" />
        <h2 className="text-base font-semibold">Verification access</h2>
      </div>

      {access ? (
        <div className="mt-4 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
          <div>
            <p className="text-xs text-muted-foreground">Plan</p>
            <p className="mt-1 font-medium">{access.planName}</p>
          </div>
          <div>
            <p className="text-xs text-muted-foreground">Status</p>
            <div className="mt-1">
              <StatusBadge status={access.status} />
            </div>
          </div>
          <div>
            <p className="text-xs text-muted-foreground">Expires</p>
            <p className="mt-1 font-medium">{formatDate(access.expiresAt)}</p>
          </div>
          <div>
            <p className="text-xs text-muted-foreground">Days remaining</p>
            <p className="mt-1 font-medium">{days > 0 ? days : "Expired"}</p>
          </div>
        </div>
      ) : (
        <p className="mt-3 text-sm text-muted-foreground">
          No active verification access. Purchase a 6-month access period below to become visible to
          employers.
        </p>
      )}

      {(dashboard.needsRenewal || !access) && plans.length > 0 && (
        <div className="mt-5 space-y-3 border-t pt-4">
          <p className="text-sm font-medium text-muted-foreground">
            {access ? "Renew your access" : "Purchase access"}
          </p>
          <div className="flex flex-wrap gap-3">
            {plans.map((plan) => (
              <Button
                disabled={isBusy}
                key={plan.id}
                onClick={() => (access ? onRenew(plan) : onPurchase(plan))}
                size="sm"
                type="button"
                variant={access ? "outline" : "default"}
              >
                {isBusy ? (
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" aria-hidden="true" />
                ) : (
                  <RefreshCw className="mr-2 h-4 w-4" aria-hidden="true" />
                )}
                {plan.name} — {formatMoney(plan.price, plan.currency)}
              </Button>
            ))}
          </div>
        </div>
      )}
    </section>
  );
}

function PricingBreakdown({ plan }: { plan?: BillingPlanDto }) {
  if (!plan) return null;

  return (
    <section className="rounded-md border bg-card p-5 shadow-sm">
      <div className="flex items-center gap-2">
        <Clock className="h-5 w-5 text-primary" aria-hidden="true" />
        <h2 className="text-base font-semibold">Access pricing</h2>
      </div>
      <div className="mt-4 flex flex-col gap-3 sm:flex-row sm:items-center sm:gap-6">
        <div>
          <p className="text-xs text-muted-foreground">One-off payment</p>
          <p className="mt-1 text-2xl font-bold">{formatMoney(plan.price, plan.currency)}</p>
        </div>
        <div>
          <p className="text-xs text-muted-foreground">Access period</p>
          <p className="mt-1 font-medium">{plan.durationDays} days</p>
        </div>
      </div>
      {plan.description ? (
        <p className="mt-3 text-sm text-muted-foreground">{plan.description}</p>
      ) : null}
      <p className="mt-3 text-xs text-muted-foreground">
        Renewal is manual — you will not be charged automatically.
      </p>
    </section>
  );
}

function RecentPaymentsSection({ dashboard }: { dashboard: WorkerBillingDashboardDto }) {
  const payments = dashboard.recentPayments;

  if (!payments.length) return null;

  return (
    <section className="rounded-md border bg-card p-5 shadow-sm">
      <h2 className="text-base font-semibold">Recent payments</h2>
      <div className="mt-4 divide-y rounded-md border md:hidden">
        {payments.map((payment) => (
          <article className="p-4" key={payment.paymentReference}>
            <div className="flex items-start justify-between gap-3">
              <div className="min-w-0">
                <p className="truncate font-mono text-xs text-muted-foreground">
                  {payment.paymentReference}
                </p>
                <p className="mt-1 font-medium">{formatMoney(payment.amount, payment.currency)}</p>
              </div>
              <StatusBadge status={payment.status} />
            </div>
            <p className="mt-3 text-sm text-muted-foreground">{formatDate(payment.paidAt)}</p>
          </article>
        ))}
      </div>
      <div className="mt-4 hidden overflow-x-auto md:block">
        <table className="w-full text-sm">
          <thead>
            <tr className="border-b text-left text-xs text-muted-foreground">
              <th className="pb-2 font-medium">Reference</th>
              <th className="pb-2 font-medium">Amount</th>
              <th className="pb-2 font-medium">Status</th>
              <th className="pb-2 font-medium">Date</th>
            </tr>
          </thead>
          <tbody className="divide-y">
            {payments.map((payment) => (
              <tr key={payment.paymentReference}>
                <td className="py-3 font-mono text-xs text-muted-foreground">
                  {payment.paymentReference}
                </td>
                <td className="py-3 font-medium">
                  {formatMoney(payment.amount, payment.currency)}
                </td>
                <td className="py-3">
                  <StatusBadge status={payment.status} />
                </td>
                <td className="py-3 text-muted-foreground">{formatDate(payment.paidAt)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </section>
  );
}

function AccessHistorySection() {
  const historyQuery = useGetWorkerAccessHistoryQuery();

  if (historyQuery.isLoading || !historyQuery.data?.length) return null;

  return (
    <section className="rounded-md border bg-card p-5 shadow-sm">
      <h2 className="text-base font-semibold">Access history</h2>
      <div className="mt-4 space-y-3">
        {historyQuery.data.map((access) => (
          <div
            key={access.id}
            className="flex flex-col gap-2 rounded-md border bg-muted/30 p-3 sm:flex-row sm:items-center sm:justify-between"
          >
            <div>
              <p className="font-medium">{access.planName}</p>
              <p className="mt-0.5 text-xs text-muted-foreground">
                {formatDate(access.startDate)} — {formatDate(access.expiresAt)}
              </p>
            </div>
            <StatusBadge status={access.status} />
          </div>
        ))}
      </div>
    </section>
  );
}

function PaymentGatewayLoading({ paymentReference }: { paymentReference?: string | null }) {
  return (
    <section
      className="rounded-md border bg-card p-8 text-center shadow-sm"
      role="status"
      aria-live="polite"
    >
      <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-primary/10 text-primary">
        <Loader2 className="h-6 w-6 animate-spin" aria-hidden="true" />
      </div>
      <h2 className="mt-4 text-base font-semibold">Opening secure payment gateway</h2>
      <p className="mt-2 text-sm text-muted-foreground">
        Please wait while we send you to Paystack. Do not refresh this page.
      </p>
      {paymentReference ? (
        <p className="mt-3 font-mono text-xs text-muted-foreground">{paymentReference}</p>
      ) : null}
    </section>
  );
}

function PaymentPolling({
  paymentReference,
  onSuccess,
  onFailed,
  onTimeout,
  onCancel
}: {
  paymentReference: string;
  onSuccess: () => void;
  onFailed: () => void;
  onTimeout: () => void;
  onCancel: () => void;
}) {
  const { showToast } = useToast();
  const paymentQuery = useGetBillingPaymentQuery(paymentReference, {
    pollingInterval: 5_000
  });
  const [verifyPayment] = useVerifyBillingPaymentMutation();
  const [devVerify, devVerifyState] = useDevVerifyBillingPaymentMutation();
  const timeoutRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const verifyStartedRef = useRef(false);
  const terminalStatusHandledRef = useRef(false);
  const status = normalizePaymentStatus(paymentQuery.data?.status ?? "");

  useEffect(() => {
    if (verifyStartedRef.current) {
      return;
    }

    verifyStartedRef.current = true;
    void verifyPayment(paymentReference);
  }, [paymentReference, verifyPayment]);

  useEffect(() => {
    timeoutRef.current = setTimeout(onTimeout, POLL_TIMEOUT_MS);
    return () => {
      if (timeoutRef.current) clearTimeout(timeoutRef.current);
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  useEffect(() => {
    if (terminalStatusHandledRef.current) {
      return;
    }

    if (status === "completed") {
      terminalStatusHandledRef.current = true;
      if (timeoutRef.current) clearTimeout(timeoutRef.current);
      onSuccess();
    }
    if (status === "failed") {
      terminalStatusHandledRef.current = true;
      if (timeoutRef.current) clearTimeout(timeoutRef.current);
      onFailed();
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [status]);

  const handleDevVerify = async () => {
    try {
      await devVerify(paymentReference).unwrap();
      if (timeoutRef.current) clearTimeout(timeoutRef.current);
      showToast({
        title: "Payment marked as paid",
        description: "Dashboard will refresh shortly.",
        variant: "success"
      });
      onSuccess();
    } catch (error) {
      showToast({
        title: "Dev verify failed",
        description: getApiErrorMessages(error)[0] ?? "Unable to verify payment.",
        variant: "error"
      });
    }
  };

  return (
    <div className="rounded-md border bg-muted/30 p-4">
      <div className="flex items-start justify-between gap-3">
        <div>
          <p className="text-sm font-medium">Processing payment</p>
          <p className="mt-0.5 font-mono text-xs text-muted-foreground">{paymentReference}</p>
        </div>
        <span className="rounded-md bg-background px-2.5 py-1 text-xs font-medium capitalize">
          {status === "idle" ? "verifying" : status}
        </span>
      </div>

      {paymentQuery.data?.paymentUrl ? (
        <div className="mt-3 flex justify-end">
          <Button
            onClick={() => {
              window.location.href = paymentQuery.data!.paymentUrl;
            }}
            size="sm"
            type="button"
            variant="outline"
          >
            <ExternalLink className="mr-2 h-4 w-4" aria-hidden="true" />
            Re-open payment page
          </Button>
        </div>
      ) : null}

      <div className="mt-3 flex flex-wrap justify-end gap-2">
        {process.env.NODE_ENV === "development" ? (
          <Button
            disabled={devVerifyState.isLoading}
            onClick={() => void handleDevVerify()}
            size="sm"
            type="button"
            variant="outline"
          >
            {devVerifyState.isLoading ? (
              <Loader2 className="mr-2 h-4 w-4 animate-spin" aria-hidden="true" />
            ) : null}
            [Dev] Mark as paid
          </Button>
        ) : null}
        <Button
          disabled={status === "pending"}
          onClick={onCancel}
          size="sm"
          type="button"
          variant="ghost"
        >
          Cancel tracking
        </Button>
      </div>
    </div>
  );
}

function WorkerBillingContent() {
  const router = useRouter();
  const { showToast } = useToast();
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [paymentReference, setPaymentReference] = useState<string | null>(() =>
    typeof window === "undefined" ? null : window.sessionStorage.getItem(PAYMENT_REF_KEY)
  );
  const [isOpeningGateway, setIsOpeningGateway] = useState(false);
  const [isPolling, setIsPolling] = useState(() =>
    typeof window === "undefined" ? false : Boolean(window.sessionStorage.getItem(PAYMENT_REF_KEY))
  );

  const dashboardQuery = useGetWorkerDashboardQuery();
  const publicPlansQuery = useGetPublicBillingPlansQuery(undefined, {
    refetchOnMountOrArgChange: 30
  });
  const [purchaseAccess, purchaseState] = usePurchaseWorkerAccessMutation();
  const [renewAccess, renewState] = useRenewWorkerAccessMutation();

  const isBusy = purchaseState.isLoading || renewState.isLoading;
  const dashboard = dashboardQuery.data;
  const workerPlans = (publicPlansQuery.data?.workerPlans ?? [])
    .slice()
    .sort((a, b) => a.displayOrder - b.displayOrder || a.price - b.price);
  const workerVerificationPlan = workerPlans[0];
  const returnedReference =
    getStringQuery(router.query.reference) ?? getStringQuery(router.query.trxref);

  useEffect(() => {
    if (!router.isReady) {
      return;
    }
    if (!returnedReference || paymentReference) {
      return;
    }

    window.sessionStorage.setItem(PAYMENT_REF_KEY, returnedReference);
    window.setTimeout(() => {
      setPaymentReference(returnedReference);
      setIsPolling(true);
    }, 0);
    void router.replace(router.pathname, undefined, { shallow: true });
  }, [paymentReference, returnedReference, router]);

  const startPayment = (paymentUrl: string, reference: string) => {
    setIsOpeningGateway(true);
    window.sessionStorage.setItem(PAYMENT_REF_KEY, reference);
    setPaymentReference(reference);
    setIsPolling(true);
    window.location.assign(paymentUrl);
    window.setTimeout(() => {
      setIsOpeningGateway(false);
      setApiErrors(["Paystack did not open. Please try again."]);
    }, 5_000);
  };

  const clearPayment = () => {
    window.sessionStorage.removeItem(PAYMENT_REF_KEY);
    setPaymentReference(null);
    setIsOpeningGateway(false);
    setIsPolling(false);
  };

  const handlePurchase = async (plan: BillingPlanDto) => {
    try {
      setApiErrors([]);
      const result = await purchaseAccess({
        billingPlanId: plan.id,
        provider: "Paystack",
        idempotencyKey: crypto.randomUUID(),
        callbackUrl: getCurrentPageCallbackUrl()
      }).unwrap();

      if (!moneyAmountsEqual(result.amount, plan.price)) {
        setApiErrors([
          paymentAmountMismatchMessage(plan.price, plan.currency, result.amount, result.currency)
        ]);
        return;
      }

      startPayment(result.paymentUrl, result.paymentReference);
    } catch (error) {
      setIsOpeningGateway(false);
      setApiErrors(getApiErrorMessages(error));
    }
  };

  const handleRenew = async (plan: BillingPlanDto) => {
    if (!dashboard?.activeAccess?.id) {
      setApiErrors(["No worker access record was found to renew."]);
      return;
    }

    try {
      setApiErrors([]);
      const result = await renewAccess({
        workerAccessId: dashboard.activeAccess.id,
        provider: "Paystack",
        idempotencyKey: crypto.randomUUID(),
        callbackUrl: getCurrentPageCallbackUrl()
      }).unwrap();

      if (!moneyAmountsEqual(result.amount, plan.price)) {
        setApiErrors([
          paymentAmountMismatchMessage(plan.price, plan.currency, result.amount, result.currency)
        ]);
        return;
      }

      startPayment(result.paymentUrl, result.paymentReference);
    } catch (error) {
      setIsOpeningGateway(false);
      setApiErrors(getApiErrorMessages(error));
    }
  };

  const handleSuccess = () => {
    clearPayment();
    showToast({
      title: "Access purchased",
      description: "Your verification access is now active.",
      variant: "success"
    });
    void dashboardQuery.refetch();
  };

  const handleFailed = () => {
    clearPayment();
    showToast({ title: "Payment failed", description: "Please try again.", variant: "error" });
  };

  const handleTimeout = () => {
    clearPayment();
    showToast({
      title: "Payment verification timed out",
      description: "Check your payment history to confirm the status.",
      variant: "error"
    });
  };

  return (
    <DashboardLayout title="Billing" description="Manage your verification access.">
      {(dashboardQuery.isLoading || publicPlansQuery.isLoading) && !isPolling ? (
        <LoadingState label="Loading billing information" />
      ) : null}
      {dashboardQuery.isError ? (
        <ErrorState
          description="Unable to load billing information."
          onRetry={() => void dashboardQuery.refetch()}
        />
      ) : null}
      {publicPlansQuery.isError ? (
        <ErrorState
          description="Unable to load billing plans."
          onRetry={() => void publicPlansQuery.refetch()}
        />
      ) : null}

      {isPolling && paymentReference ? (
        isOpeningGateway ? (
          <PaymentGatewayLoading paymentReference={paymentReference} />
        ) : (
          <PaymentPolling
            onCancel={clearPayment}
            onFailed={handleFailed}
            onSuccess={handleSuccess}
            onTimeout={handleTimeout}
            paymentReference={paymentReference}
          />
        )
      ) : null}

      {!isPolling && dashboard && !publicPlansQuery.isLoading && !publicPlansQuery.isError ? (
        <div className="space-y-6">
          {dashboard.activeAccess || dashboard.needsRenewal ? (
            <ExpiryBanner days={dashboard.daysUntilExpiry} needsRenewal={dashboard.needsRenewal} />
          ) : null}

          {apiErrors.length > 0 && (
            <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
              {apiErrors.map((msg) => (
                <p key={msg}>{msg}</p>
              ))}
            </div>
          )}

          <AccessStatusCard
            dashboard={dashboard}
            isBusy={isBusy}
            onPurchase={(plan) => void handlePurchase(plan)}
            onRenew={(plan) => void handleRenew(plan)}
            plans={workerPlans}
          />

          {!dashboard.activeAccess && <PricingBreakdown plan={workerVerificationPlan} />}

          <RecentPaymentsSection dashboard={dashboard} />

          <AccessHistorySection />
        </div>
      ) : null}
    </DashboardLayout>
  );
}

export default function WorkerBillingPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerBillingContent />
    </RequireAuth>
  );
}
