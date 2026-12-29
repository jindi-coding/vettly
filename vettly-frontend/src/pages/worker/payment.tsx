import Link from "next/link";
import { useMemo, useState } from "react";
import { CheckCircle2, Circle, Clock, CreditCard, Loader2, RotateCcw } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { EmptyState } from "@/components/states/EmptyState";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useCreateVerificationPaymentMutation,
  useDevVerifyPaymentMutation,
  useGetWorkerVerificationPricingQuery,
  useGetWorkerOnboardingProgressQuery,
  useVerifyPaymentMutation
} from "@/features/workers/api/workersApi";
import { WorkerOnboardingBackLink } from "@/features/workers/components/WorkerOnboardingBackLink";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";

const PAYMENT_REF_KEY = "worker.verification.paymentReference";

function getPaymentCallbackUrl() {
  return typeof window === "undefined"
    ? "/payment/callback"
    : `${window.location.origin}/payment/callback`;
}

const formatMoney = (amount: number, currency = "ZAR") =>
  new Intl.NumberFormat("en-ZA", { style: "currency", currency }).format(amount);

const toPaymentCheckType = (checkType: string) =>
  /^\d+$/.test(checkType) ? Number(checkType) : checkType;

function normalizePaymentStatusCode(status: string | number | null | undefined): number | null {
  if (status === null || status === undefined || status === "") return null;
  const s = String(status).toLowerCase().trim();
  if (s === "1" || s === "pending") return 1;
  if (s === "2" || s === "processing") return 2;
  if (s === "3" || s === "completed") return 3;
  if (s === "4" || s === "failed") return 4;
  if (s === "5" || s === "cancelled" || s === "canceled") return 5;
  if (s === "6" || s === "refunded") return 6;
  if (s === "7" || s === "retrypending" || s === "retry pending") return 7;
  return null;
}

export default function WorkerPaymentPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerPaymentContent />
    </RequireAuth>
  );
}

function WorkerPaymentContent() {
  const progressQuery = useGetWorkerOnboardingProgressQuery();
  const {
    data: pricing,
    isLoading: pricingLoading,
    isError: pricingError,
    refetch: refetchPricing
  } = useGetWorkerVerificationPricingQuery();
  const [createVerificationPayment, createState] = useCreateVerificationPaymentMutation();
  const [verifyPayment, verifyState] = useVerifyPaymentMutation();
  const [devVerifyPayment, devVerifyState] = useDevVerifyPaymentMutation();
  const { showToast } = useToast();
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [selectedOptionalCheckTypes, setSelectedOptionalCheckTypes] = useState<string[]>([]);
  const [paymentReference, setPaymentReference] = useState<string | null>(() =>
    typeof window === "undefined" ? null : window.sessionStorage.getItem(PAYMENT_REF_KEY)
  );
  const [isOpeningGateway, setIsOpeningGateway] = useState(false);

  const progress = progressQuery.data;
  const paymentStatusCode = normalizePaymentStatusCode(progress?.paymentStatus);
  // Pricing can change under a stale selection, so the active set is derived
  // rather than pruned in an effect — a selection for a check the catalogue no
  // longer offers simply stops counting.
  const activeOptionalCheckTypes = useMemo(() => {
    if (!pricing) return [] as string[];

    const availableOptionalChecks = new Set(
      pricing.checks.filter((check) => !check.isRequired).map((check) => check.checkType)
    );
    return selectedOptionalCheckTypes.filter((checkType) => availableOptionalChecks.has(checkType));
  }, [pricing, selectedOptionalCheckTypes]);

  const payableTotal = useMemo(() => {
    if (!pricing) return 0;

    const selectedOptionalChecks = new Set(activeOptionalCheckTypes);
    return (
      pricing.baseVerificationFee +
      pricing.checks
        .filter((check) => check.isRequired || selectedOptionalChecks.has(check.checkType))
        .reduce((total, check) => total + check.price, 0)
    );
  }, [pricing, activeOptionalCheckTypes]);

  const toggleOptionalCheck = (checkType: string) => {
    setSelectedOptionalCheckTypes((current) =>
      current.includes(checkType)
        ? current.filter((item) => item !== checkType)
        : [...current, checkType]
    );
  };

  const clearSavedPaymentReference = () => {
    window.sessionStorage.removeItem(PAYMENT_REF_KEY);
    setPaymentReference(null);
  };

  const handlePay = async () => {
    try {
      setApiErrors([]);
      const result = await createVerificationPayment({
        provider: "Paystack",
        idempotencyKey: crypto.randomUUID(),
        callbackUrl: getPaymentCallbackUrl(),
        optionalCheckTypes: activeOptionalCheckTypes.map(toPaymentCheckType)
      }).unwrap();

      if (pricing && Math.round(result.amount * 100) !== Math.round(payableTotal * 100)) {
        setIsOpeningGateway(false);
        setApiErrors([
          `Payment amount mismatch. Vettly shows ${formatMoney(payableTotal, pricing.currency)}, but Paystack was prepared for ${formatMoney(result.amount, result.currency)}. Please contact support before paying.`
        ]);
        showToast({
          title: "Payment amount mismatch",
          description: "The checkout amount does not match the displayed verification fee.",
          variant: "error"
        });
        return;
      }

      if (!result.paymentUrl) {
        setIsOpeningGateway(false);
        setApiErrors(["Paystack did not return a checkout link. Please try again."]);
        return;
      }

      setPaymentReference(result.paymentReference);
      setIsOpeningGateway(true);
      window.sessionStorage.setItem(PAYMENT_REF_KEY, result.paymentReference);
      window.location.assign(result.paymentUrl);
      window.setTimeout(() => {
        setIsOpeningGateway(false);
        setApiErrors(["Paystack did not open. Please try again."]);
      }, 5_000);
    } catch (error) {
      setIsOpeningGateway(false);
      const messages = getApiErrorMessages(error);
      setApiErrors(messages);
      showToast({
        title: "Payment failed",
        description: messages[0] ?? "Unable to initiate payment.",
        variant: "error"
      });
    }
  };

  const handleCheckPaymentStatus = async () => {
    if (!paymentReference) {
      void progressQuery.refetch();
      return;
    }

    try {
      setApiErrors([]);
      const payment = await verifyPayment(paymentReference).unwrap();
      const verifiedStatusCode = normalizePaymentStatusCode(payment.status);

      if (
        verifiedStatusCode === 3 ||
        verifiedStatusCode === 4 ||
        verifiedStatusCode === 5 ||
        verifiedStatusCode === 6
      ) {
        clearSavedPaymentReference();
      }

      void progressQuery.refetch();
    } catch (error) {
      const messages = getApiErrorMessages(error);
      setApiErrors(messages);
      showToast({
        title: "Payment check failed",
        description: messages[0] ?? "Unable to check payment status.",
        variant: "error"
      });
    }
  };

  const handleStartNewPayment = async () => {
    clearSavedPaymentReference();
    await handlePay();
  };

  const handleDevVerify = async () => {
    if (!paymentReference) return;
    try {
      await devVerifyPayment(paymentReference).unwrap();
      clearSavedPaymentReference();
      void progressQuery.refetch();
    } catch (error) {
      showToast({
        title: "Dev verify failed",
        description: getApiErrorMessages(error)[0] ?? "Unable to verify payment.",
        variant: "error"
      });
    }
  };

  if (pricingLoading || progressQuery.isLoading) {
    return (
      <DashboardLayout title="Verification payment">
        <LoadingState label="Loading verification details" />
      </DashboardLayout>
    );
  }

  if (pricingError || progressQuery.isError) {
    return (
      <DashboardLayout title="Verification payment">
        <ErrorState
          description="Unable to load verification details."
          onRetry={() => {
            if (pricingError) void refetchPricing();
            if (progressQuery.isError) void progressQuery.refetch();
          }}
        />
      </DashboardLayout>
    );
  }

  // Pending or Processing
  if (paymentStatusCode === 1 || paymentStatusCode === 2) {
    return (
      <DashboardLayout title="Verification payment" description="Your payment is being confirmed.">
        <div className="mx-auto max-w-2xl space-y-6">
          <WorkerOnboardingBackLink />
          {apiErrors.length ? (
            <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
              {apiErrors.map((message) => (
                <p key={message}>{message}</p>
              ))}
            </div>
          ) : null}
          <section className="rounded-lg border bg-card p-8 text-center shadow-sm">
            <div className="flex justify-center">
              <div className="flex h-14 w-14 items-center justify-center rounded-full bg-amber-100 text-amber-600">
                <Clock className="h-7 w-7" aria-hidden="true" />
              </div>
            </div>
            <h2 className="mt-4 text-lg font-semibold">Payment pending</h2>
            <p className="mt-2 text-sm text-muted-foreground">
              Your payment is being confirmed. This may take a moment.
            </p>
            {paymentReference ? (
              <p className="mt-3 font-mono text-xs text-muted-foreground">
                Reference: {paymentReference}
              </p>
            ) : null}
            <div className="mt-6 flex flex-col items-center gap-3">
              <Button
                disabled={progressQuery.isFetching || verifyState.isLoading}
                onClick={() => void handleCheckPaymentStatus()}
                type="button"
                variant="outline"
              >
                {progressQuery.isFetching || verifyState.isLoading ? (
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" aria-hidden="true" />
                ) : (
                  <RotateCcw className="mr-2 h-4 w-4" aria-hidden="true" />
                )}
                Check payment status
              </Button>
              <Button
                disabled={createState.isLoading || isOpeningGateway}
                onClick={() => void handleStartNewPayment()}
                type="button"
              >
                {createState.isLoading || isOpeningGateway ? (
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" aria-hidden="true" />
                ) : null}
                Make payment again
              </Button>
              {process.env.NODE_ENV === "development" && paymentReference ? (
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
            </div>
          </section>
        </div>
      </DashboardLayout>
    );
  }

  // Completed
  if (paymentStatusCode === 3) {
    return (
      <DashboardLayout title="Verification payment" description="Payment confirmed.">
        <div className="mx-auto max-w-2xl space-y-6">
          <WorkerOnboardingBackLink />
          <section className="rounded-lg border bg-card p-8 text-center shadow-sm">
            <div className="flex justify-center">
              <div className="flex h-14 w-14 items-center justify-center rounded-full bg-emerald-100 text-emerald-600">
                <CheckCircle2 className="h-7 w-7" aria-hidden="true" />
              </div>
            </div>
            <h2 className="mt-4 text-lg font-semibold">Payment confirmed</h2>
            <p className="mt-2 text-sm text-muted-foreground">
              Continue to confirm your identity, then submit your profile for verification review.
            </p>
            <Button asChild className="mt-6">
              <Link href="/worker/verification-submit">Continue to identity check</Link>
            </Button>
          </section>
        </div>
      </DashboardLayout>
    );
  }

  // Refunded
  if (paymentStatusCode === 6) {
    return (
      <DashboardLayout title="Verification payment">
        <div className="mx-auto max-w-2xl space-y-6">
          <WorkerOnboardingBackLink />
          <section className="rounded-lg border bg-card p-8 text-center shadow-sm">
            <h2 className="text-lg font-semibold">Payment refunded</h2>
            <p className="mt-2 text-sm text-muted-foreground">
              This payment was refunded. Contact support if you need to re-verify.
            </p>
          </section>
        </div>
      </DashboardLayout>
    );
  }

  // Default: show payment form.
  // Covers: no status, not required, failed (4), cancelled (5) — all allow a fresh attempt.
  return (
    <DashboardLayout
      title="Verification payment"
      description="Pay your verification fee to activate your worker profile."
    >
      <div className="mx-auto max-w-2xl space-y-6">
        <WorkerOnboardingBackLink />

        {apiErrors.length ? (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
            {apiErrors.map((message) => (
              <p key={message}>{message}</p>
            ))}
          </div>
        ) : null}

        {isOpeningGateway ? (
          <section
            className="rounded-lg border bg-card p-8 text-center shadow-sm"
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
        ) : null}

        {!isOpeningGateway && !pricing ? (
          <EmptyState
            title="No pricing configured"
            description="No verification fee is configured for your occupation yet. Please check back later."
          />
        ) : null}

        {!isOpeningGateway && pricing ? (
          <section className="rounded-lg border bg-card p-6 shadow-sm">
            <div className="flex items-start gap-3">
              <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-md bg-primary/10 text-primary">
                <CreditCard className="h-5 w-5" aria-hidden="true" />
              </div>
              <div>
                <h2 className="text-lg font-semibold">{pricing.occupationName}</h2>
                <p className="mt-1 text-sm text-muted-foreground">
                  Pay securely using Paystack. Your verification will begin once payment is
                  confirmed.
                </p>
              </div>
            </div>

            <div className="mt-6">
              <div className="divide-y rounded-md border md:hidden">
                {pricing.checks.map((check) => {
                  const isIncluded =
                    check.isRequired || activeOptionalCheckTypes.includes(check.checkType);

                  return (
                    <button
                      className="block w-full p-4 text-left transition-colors hover:bg-muted/30 disabled:hover:bg-transparent"
                      disabled={check.isRequired}
                      key={check.checkType}
                      onClick={() => toggleOptionalCheck(check.checkType)}
                      type="button"
                    >
                      <div className="flex items-start justify-between gap-3">
                        <div className="flex min-w-0 items-start gap-2">
                          {isIncluded ? (
                            <CheckCircle2
                              className="mt-0.5 h-4 w-4 shrink-0 text-emerald-500"
                              aria-hidden="true"
                            />
                          ) : (
                            <Circle
                              className="mt-0.5 h-4 w-4 shrink-0 text-muted-foreground"
                              aria-hidden="true"
                            />
                          )}
                          <div>
                            <p className="font-medium">{check.label}</p>
                            <span
                              className={
                                check.isRequired
                                  ? "mt-2 inline-flex rounded-full bg-emerald-100 px-2 py-0.5 text-xs font-medium text-emerald-700"
                                  : "mt-2 inline-flex rounded-full bg-muted px-2 py-0.5 text-xs font-medium text-muted-foreground"
                              }
                            >
                              {check.isRequired ? "Required" : "Optional"}
                            </span>
                          </div>
                        </div>
                        <p className="shrink-0 font-medium tabular-nums">
                          {formatMoney(check.price, pricing.currency)}
                        </p>
                      </div>
                    </button>
                  );
                })}
              </div>
              <table className="hidden w-full text-sm md:table">
                <tbody>
                  {pricing.checks.map((check) => {
                    const isIncluded =
                      check.isRequired || activeOptionalCheckTypes.includes(check.checkType);

                    return (
                      <tr key={check.checkType} className="border-b last:border-b-0">
                        <td className="py-3 pr-4">
                          <button
                            className="flex items-center gap-2 text-left disabled:cursor-default"
                            disabled={check.isRequired}
                            onClick={() => toggleOptionalCheck(check.checkType)}
                            type="button"
                          >
                            {isIncluded ? (
                              <CheckCircle2
                                className="h-4 w-4 shrink-0 text-emerald-500"
                                aria-hidden="true"
                              />
                            ) : (
                              <Circle
                                className="h-4 w-4 shrink-0 text-muted-foreground"
                                aria-hidden="true"
                              />
                            )}
                            <span>{check.label}</span>
                            <span
                              className={
                                check.isRequired
                                  ? "rounded-full bg-emerald-100 px-2 py-0.5 text-xs font-medium text-emerald-700"
                                  : "rounded-full bg-muted px-2 py-0.5 text-xs font-medium text-muted-foreground"
                              }
                            >
                              {check.isRequired ? "Required" : "Optional"}
                            </span>
                          </button>
                        </td>
                        <td className="py-3 text-right tabular-nums">
                          {formatMoney(check.price, pricing.currency)}
                        </td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>

              <div className="mt-2 border-t pt-3">
                <div className="flex justify-between py-1 text-sm text-muted-foreground">
                  <span>Base fee</span>
                  <span className="tabular-nums">
                    {formatMoney(pricing.baseVerificationFee, pricing.currency)}
                  </span>
                </div>
                <div className="flex justify-between border-t pt-2 font-semibold">
                  <span>Total</span>
                  <span className="tabular-nums">
                    {formatMoney(payableTotal, pricing.currency)}
                  </span>
                </div>
              </div>
            </div>

            <div className="mt-6 flex flex-col items-end gap-2">
              <Button
                disabled={createState.isLoading || isOpeningGateway}
                onClick={() => void handlePay()}
                size="lg"
                type="button"
              >
                {createState.isLoading ? (
                  <>
                    <Loader2 className="mr-2 h-4 w-4 animate-spin" aria-hidden="true" />
                    Creating payment...
                  </>
                ) : (
                  `Pay ${formatMoney(payableTotal, pricing.currency)}`
                )}
              </Button>
              <p className="text-xs text-muted-foreground">
                By paying you agree to our{" "}
                <Link
                  className="underline underline-offset-2 hover:text-foreground"
                  href="/legal/terms"
                >
                  Terms &amp; Conditions
                </Link>{" "}
                and{" "}
                <Link
                  className="underline underline-offset-2 hover:text-foreground"
                  href="/legal/refund-policy"
                >
                  Refund Policy
                </Link>
                .
              </p>
            </div>
          </section>
        ) : null}
      </div>
    </DashboardLayout>
  );
}
