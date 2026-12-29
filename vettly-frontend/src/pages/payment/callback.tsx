import Link from "next/link";
import { useRouter } from "next/router";
import { useEffect, useMemo, useRef } from "react";
import { CheckCircle2, Clock, Loader2, RotateCcw, XCircle } from "lucide-react";

import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { Button } from "@/components/ui/button";
import {
  useGetBillingPaymentQuery,
  useVerifyBillingPaymentMutation
} from "@/features/billing/api/billingApi";
import { normalizePaymentStatus } from "@/features/billing/utils/billing.utils";

function getStringQuery(value: string | string[] | undefined) {
  return Array.isArray(value) ? value[0] : (value ?? null);
}

function getReturnHref(paymentType?: string) {
  const normalizedType = String(paymentType ?? "").toLowerCase();

  if (normalizedType.includes("worker") || normalizedType.includes("activation")) {
    return "/worker/verification-submit";
  }

  if (
    normalizedType.includes("employer") ||
    normalizedType.includes("subscription") ||
    normalizedType.includes("unlock")
  ) {
    return "/employer/billing";
  }

  return "/worker/onboarding";
}

export default function PaymentCallbackPage() {
  const router = useRouter();
  const reference = useMemo(
    () => getStringQuery(router.query.reference) ?? getStringQuery(router.query.trxref),
    [router.query.reference, router.query.trxref]
  );
  const verifyStartedRef = useRef(false);
  const paymentQuery = useGetBillingPaymentQuery(reference ?? "", {
    pollingInterval: 4_000,
    skip: !reference
  });
  const [verifyPayment, verifyState] = useVerifyBillingPaymentMutation();
  const status = normalizePaymentStatus(paymentQuery.data?.status ?? "");
  const isCompleted = status === "completed";
  const isFailed = status === "failed";
  const returnHref = getReturnHref(paymentQuery.data?.paymentType);

  useEffect(() => {
    if (!reference || verifyStartedRef.current) {
      return;
    }

    verifyStartedRef.current = true;
    void verifyPayment(reference);
  }, [reference, verifyPayment]);

  const handleRetryVerification = () => {
    if (!reference || verifyState.isLoading) {
      return;
    }

    void verifyPayment(reference);
    void paymentQuery.refetch();
  };

  return (
    <DashboardLayout
      title={isCompleted ? "Payment complete" : isFailed ? "Payment failed" : "Payment processing"}
    >
      <div className="mx-auto max-w-md py-12 text-center">
        <div className="flex justify-center">
          <div className="flex h-16 w-16 items-center justify-center rounded-full bg-primary/10 text-primary">
            {isCompleted ? (
              <CheckCircle2 className="h-8 w-8" aria-hidden="true" />
            ) : isFailed ? (
              <XCircle className="h-8 w-8" aria-hidden="true" />
            ) : verifyState.isLoading || paymentQuery.isFetching ? (
              <Loader2 className="h-8 w-8 animate-spin" aria-hidden="true" />
            ) : (
              <Clock className="h-8 w-8" aria-hidden="true" />
            )}
          </div>
        </div>

        <h1 className="mt-6 text-2xl font-semibold">
          {isCompleted
            ? "Payment complete"
            : isFailed
              ? "Payment could not be completed"
              : "Confirming your payment"}
        </h1>
        <p className="mt-3 text-sm text-muted-foreground">
          {isCompleted
            ? "Your payment has been confirmed and your account has been updated."
            : isFailed
              ? "The payment provider did not confirm this payment. You can try again from your billing page."
              : "We are checking the payment provider and listening for the webhook. This usually takes a few seconds."}
        </p>

        {reference ? (
          <p className="mt-4 rounded-md bg-muted px-4 py-2 font-mono text-xs text-muted-foreground">
            Reference: {reference}
          </p>
        ) : (
          <p className="mt-4 rounded-md border border-destructive/30 bg-destructive/5 px-4 py-2 text-sm text-destructive">
            No payment reference was returned by the provider.
          </p>
        )}

        {verifyState.isError || paymentQuery.isError ? (
          <p className="mt-4 rounded-md border border-amber-300 bg-amber-50 px-4 py-2 text-sm text-amber-800">
            We could not verify this payment yet. If the payment succeeded, the webhook may still
            update it shortly.
          </p>
        ) : null}

        <div className="mt-8 flex flex-col gap-3 sm:flex-row sm:justify-center">
          {!isCompleted && reference ? (
            <Button
              disabled={verifyState.isLoading}
              onClick={handleRetryVerification}
              type="button"
              variant="outline"
            >
              {verifyState.isLoading ? (
                <Loader2 className="h-4 w-4 animate-spin" aria-hidden="true" />
              ) : (
                <RotateCcw className="h-4 w-4" aria-hidden="true" />
              )}
              Check again
            </Button>
          ) : null}
          <Button asChild>
            <Link href={returnHref}>{isCompleted ? "Continue" : "Go to billing"}</Link>
          </Button>
        </div>

        <p className="mt-8 text-xs text-muted-foreground">
          <Link className="underline underline-offset-2 hover:text-foreground" href="/legal/terms">
            Terms &amp; Conditions
          </Link>{" "}
          ·{" "}
          <Link
            className="underline underline-offset-2 hover:text-foreground"
            href="/legal/refund-policy"
          >
            Refund Policy
          </Link>
        </p>
      </div>
    </DashboardLayout>
  );
}
