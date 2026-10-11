import Link from "next/link";
import { useEffect, useRef, useState } from "react";
import { ArrowLeft, CheckCircle2, Loader2, Send, XCircle } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useGetBillingPaymentQuery,
  useGetEmployerDashboardQuery,
  useGetPublicBillingPlansQuery,
  usePurchaseHireCreditsMutation,
  useVerifyBillingPaymentMutation
} from "@/features/billing/api/billingApi";
import type { BillingPlanDto } from "@/features/billing/types/billing.types";
import {
  formatMoney,
  moneyAmountsEqual,
  normalizePaymentStatus,
  paymentAmountMismatchMessage
} from "@/features/billing/utils/billing.utils";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

const PAYMENT_REF_KEY = "employer.billing.hireCreditsRef";
const POLL_TIMEOUT_MS = 120_000;

function PackageCard({
  plan,
  isSelected,
  disabled,
  onSelect
}: {
  plan: BillingPlanDto;
  isSelected: boolean;
  disabled: boolean;
  onSelect: () => void;
}) {
  return (
    <article
      className={cn(
        "cursor-pointer rounded-md border bg-card p-5 shadow-sm transition-colors",
        isSelected ? "border-primary ring-1 ring-primary" : "hover:border-primary/50",
        disabled && "pointer-events-none opacity-60"
      )}
      onClick={onSelect}
    >
      <div className="flex items-start justify-between gap-2">
        <div>
          <p className="font-semibold">{plan.name}</p>
          {plan.description ? (
            <p className="mt-1 text-sm text-muted-foreground">{plan.description}</p>
          ) : null}
        </div>
        {plan.hireCreditAmount > 0 && (
          <span className="shrink-0 rounded-full bg-primary/10 px-3 py-0.5 text-sm font-bold text-primary">
            {plan.hireCreditAmount} hire {plan.hireCreditAmount === 1 ? "credit" : "credits"}
          </span>
        )}
      </div>

      <p className="mt-4 text-2xl font-bold">{formatMoney(plan.price, plan.currency)}</p>

      {plan.durationDays > 0 && (
        <p className="mt-1 text-xs text-muted-foreground">
          Credits valid for {plan.durationDays} day{plan.durationDays === 1 ? "" : "s"}
        </p>
      )}

      <div className="mt-4 flex items-center justify-between">
        <span className="text-xs text-muted-foreground">
          {plan.hireCreditAmount > 0
            ? `${formatMoney(plan.price / plan.hireCreditAmount, plan.currency)} per hire request`
            : ""}
        </span>
        {isSelected && (
          <span className="flex items-center gap-1 text-xs font-medium text-primary">
            <CheckCircle2 className="h-4 w-4" aria-hidden="true" />
            Selected
          </span>
        )}
      </div>
    </article>
  );
}

function PaymentSuccessView({ onDone }: { onDone: () => void }) {
  return (
    <div className="mx-auto max-w-sm py-12 text-center">
      <div className="flex justify-center">
        <div className="flex h-14 w-14 items-center justify-center rounded-full bg-green-100 text-green-700">
          <CheckCircle2 className="h-7 w-7" aria-hidden="true" />
        </div>
      </div>
      <h2 className="mt-5 text-xl font-semibold">Hire credits purchased</h2>
      <p className="mt-2 text-sm text-muted-foreground">
        Your hire credits have been added and are ready to use when sending hire requests.
      </p>
      <div className="mt-6 flex flex-col gap-3 sm:flex-row sm:justify-center">
        <Button asChild variant="outline">
          <Link href="/employer/search">Search workers</Link>
        </Button>
        <Button onClick={onDone} type="button">
          Back to billing
        </Button>
      </div>
    </div>
  );
}

function PaymentFailedView({ onRetry, onCancel }: { onRetry: () => void; onCancel: () => void }) {
  return (
    <div className="mx-auto max-w-sm py-12 text-center">
      <div className="flex justify-center">
        <div className="flex h-14 w-14 items-center justify-center rounded-full bg-red-100 text-red-700">
          <XCircle className="h-7 w-7" aria-hidden="true" />
        </div>
      </div>
      <h2 className="mt-5 text-xl font-semibold">Payment failed</h2>
      <p className="mt-2 text-sm text-muted-foreground">
        Your payment could not be processed. Please try again.
      </p>
      <div className="mt-6 flex flex-col gap-3 sm:flex-row sm:justify-center">
        <Button onClick={onCancel} type="button" variant="outline">
          Cancel
        </Button>
        <Button onClick={onRetry} type="button">
          Try again
        </Button>
      </div>
    </div>
  );
}

function PaymentGatewayLoading({ paymentReference }: { paymentReference?: string | null }) {
  return (
    <div className="mx-auto max-w-sm py-12 text-center" role="status" aria-live="polite">
      <div className="flex justify-center">
        <div className="flex h-14 w-14 items-center justify-center rounded-full bg-primary/10 text-primary">
          <Loader2 className="h-7 w-7 animate-spin" aria-hidden="true" />
        </div>
      </div>
      <h2 className="mt-5 text-xl font-semibold">Opening secure payment gateway</h2>
      <p className="mt-2 text-sm text-muted-foreground">
        Please wait while we send you to Paystack. Do not refresh this page.
      </p>
      {paymentReference ? (
        <p className="mt-3 font-mono text-xs text-muted-foreground">{paymentReference}</p>
      ) : null}
    </div>
  );
}

function PaymentPolling({
  paymentReference,
  onSuccess,
  onFailed,
  onTimeout
}: {
  paymentReference: string;
  onSuccess: () => void;
  onFailed: () => void;
  onTimeout: () => void;
}) {
  const paymentQuery = useGetBillingPaymentQuery(paymentReference, {
    pollingInterval: 5_000
  });
  const [verifyPayment] = useVerifyBillingPaymentMutation();
  const timeoutRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const verifyStartedRef = useRef(false);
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
    if (status === "completed") {
      if (timeoutRef.current) clearTimeout(timeoutRef.current);
      onSuccess();
    }
    if (status === "failed") {
      if (timeoutRef.current) clearTimeout(timeoutRef.current);
      onFailed();
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [status]);

  return (
    <div className="py-10 text-center">
      <div className="flex justify-center">
        <div className="h-10 w-10 animate-spin rounded-full border-4 border-primary/20 border-t-primary" />
      </div>
      <p className="mt-4 font-medium">Verifying payment</p>
      <p className="mt-1 text-sm text-muted-foreground">
        Please wait while we confirm your payment with the provider.
      </p>
      <p className="mt-3 font-mono text-xs text-muted-foreground">{paymentReference}</p>
    </div>
  );
}

type PageState = "select" | "redirecting" | "polling" | "success" | "failed";

function HireCreditsContent() {
  const { showToast } = useToast();
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [selectedPlanId, setSelectedPlanId] = useState<number | null>(null);
  const [paymentReference, setPaymentReference] = useState<string | null>(() =>
    typeof window === "undefined" ? null : window.sessionStorage.getItem(PAYMENT_REF_KEY)
  );
  const [pageState, setPageState] = useState<PageState>(() =>
    typeof window !== "undefined" && window.sessionStorage.getItem(PAYMENT_REF_KEY)
      ? "polling"
      : "select"
  );

  const dashboardQuery = useGetEmployerDashboardQuery();
  const publicPlansQuery = useGetPublicBillingPlansQuery(undefined, {
    refetchOnMountOrArgChange: 30
  });
  const [purchase, purchaseState] = usePurchaseHireCreditsMutation();

  const hirePackages = (publicPlansQuery.data?.hireCreditPackages ?? []).slice();
  const selectedPlan = hirePackages.find((p) => p.id === selectedPlanId) ?? null;
  const isBusy = purchaseState.isLoading;

  const handleBuy = async () => {
    if (!selectedPlanId) {
      setApiErrors(["Please select a hire credit package."]);
      return;
    }

    try {
      setApiErrors([]);
      const result = await purchase({
        planId: selectedPlanId,
        provider: "Paystack",
        idempotencyKey: crypto.randomUUID(),
        callbackUrl: window.location.href
      }).unwrap();

      if (selectedPlan && !moneyAmountsEqual(result.amount, selectedPlan.price)) {
        setApiErrors([
          paymentAmountMismatchMessage(
            selectedPlan.price,
            selectedPlan.currency,
            result.amount,
            result.currency
          )
        ]);
        return;
      }

      if (!result.paymentUrl) {
        setApiErrors(["Paystack did not return a checkout link. Please try again."]);
        return;
      }

      window.sessionStorage.setItem(PAYMENT_REF_KEY, result.paymentReference);
      setPaymentReference(result.paymentReference);
      setPageState("redirecting");
      window.location.assign(result.paymentUrl);
      window.setTimeout(() => {
        setPageState("select");
        setApiErrors(["Paystack did not open. Please try again."]);
      }, 5_000);
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  const clearPayment = () => {
    window.sessionStorage.removeItem(PAYMENT_REF_KEY);
    setPaymentReference(null);
    setPageState("select");
  };

  const handleSuccess = () => {
    clearPayment();
    setPageState("success");
    void dashboardQuery.refetch();
  };

  const handleFailed = () => {
    clearPayment();
    setPageState("failed");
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
    <DashboardLayout
      title="Buy hire credits"
      description="Purchase hire credit packages to send hire requests to workers."
    >
      <div className="mb-4">
        <Button asChild size="sm" variant="ghost">
          <Link href="/employer/billing">
            <ArrowLeft className="mr-2 h-4 w-4" aria-hidden="true" />
            Back to billing
          </Link>
        </Button>
      </div>

      {pageState === "success" && <PaymentSuccessView onDone={() => setPageState("select")} />}

      {pageState === "failed" && (
        <PaymentFailedView
          onCancel={() => setPageState("select")}
          onRetry={() => void handleBuy()}
        />
      )}

      {pageState === "redirecting" && <PaymentGatewayLoading paymentReference={paymentReference} />}

      {pageState === "polling" && paymentReference && (
        <PaymentPolling
          onFailed={handleFailed}
          onSuccess={handleSuccess}
          onTimeout={handleTimeout}
          paymentReference={paymentReference}
        />
      )}

      {pageState === "select" && (
        <>
          {dashboardQuery.isLoading || publicPlansQuery.isLoading ? (
            <LoadingState label="Loading packages" />
          ) : null}
          {dashboardQuery.isError ? (
            <ErrorState
              description="Unable to load packages."
              onRetry={() => void dashboardQuery.refetch()}
            />
          ) : null}
          {publicPlansQuery.isError ? (
            <ErrorState
              description="Unable to load billing plans."
              onRetry={() => void publicPlansQuery.refetch()}
            />
          ) : null}

          {!dashboardQuery.isLoading &&
            !publicPlansQuery.isLoading &&
            !dashboardQuery.isError &&
            !publicPlansQuery.isError && (
              <div className="space-y-6">
                {apiErrors.length > 0 && (
                  <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
                    {apiErrors.map((msg) => (
                      <p key={msg}>{msg}</p>
                    ))}
                  </div>
                )}

                {dashboardQuery.data && (
                  <div className="rounded-md border bg-card p-4">
                    <div className="flex items-center gap-2">
                      <Send className="h-4 w-4 text-primary" aria-hidden="true" />
                      <span className="text-sm">
                        You currently have{" "}
                        <strong>{dashboardQuery.data.remainingHireCredits}</strong> hire{" "}
                        {dashboardQuery.data.remainingHireCredits === 1 ? "credit" : "credits"}{" "}
                        remaining.
                      </span>
                    </div>
                  </div>
                )}

                {hirePackages.length > 0 ? (
                  <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
                    {hirePackages
                      .sort(
                        (a, b) =>
                          a.displayOrder - b.displayOrder || a.hireCreditAmount - b.hireCreditAmount
                      )
                      .map((plan) => (
                        <PackageCard
                          disabled={isBusy}
                          isSelected={selectedPlanId === plan.id}
                          key={plan.id}
                          onSelect={() => setSelectedPlanId(plan.id)}
                          plan={plan}
                        />
                      ))}
                  </div>
                ) : (
                  <div className="rounded-md border border-dashed bg-card p-8 text-center">
                    <p className="font-medium">No hire credit packages available</p>
                    <p className="mt-1 text-sm text-muted-foreground">
                      Packages will appear here once they are configured.
                    </p>
                  </div>
                )}

                {hirePackages.length > 0 && (
                  <div className="rounded-md border bg-card p-5 shadow-sm">
                    <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
                      <div>
                        <p className="font-medium">
                          {selectedPlan
                            ? `${selectedPlan.name} - ${formatMoney(selectedPlan.price, selectedPlan.currency)}`
                            : "Select a package above"}
                        </p>
                        {selectedPlan?.hireCreditAmount ? (
                          <p className="mt-0.5 text-sm text-muted-foreground">
                            {selectedPlan.hireCreditAmount} hire{" "}
                            {selectedPlan.hireCreditAmount === 1 ? "credit" : "credits"}
                            {selectedPlan.durationDays > 0
                              ? ` - valid ${selectedPlan.durationDays} days`
                              : ""}
                          </p>
                        ) : null}
                      </div>
                      <Button
                        disabled={!selectedPlanId || isBusy}
                        onClick={() => void handleBuy()}
                        type="button"
                      >
                        {isBusy ? (
                          <>
                            <Loader2 className="mr-2 h-4 w-4 animate-spin" aria-hidden="true" />
                            Creating payment...
                          </>
                        ) : (
                          "Buy now"
                        )}
                      </Button>
                    </div>
                  </div>
                )}
              </div>
            )}
        </>
      )}
    </DashboardLayout>
  );
}

export default function HireCreditsPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <HireCreditsContent />
    </RequireAuth>
  );
}
