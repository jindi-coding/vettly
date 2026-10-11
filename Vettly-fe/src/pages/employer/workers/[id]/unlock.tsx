import type { FetchBaseQueryError } from "@reduxjs/toolkit/query";
import Link from "next/link";
import { useRouter } from "next/router";
import { useEffect, useState } from "react";
import { CreditCard, ExternalLink, LockKeyhole, RotateCcw, ShieldCheck } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useGetUnlockDetailsQuery,
  useUnlockWorkerMutation
} from "@/features/billing/api/billingApi";
import { moneyAmountsEqual, paymentAmountMismatchMessage } from "@/features/billing/utils/billing.utils";
import {
  useGetEmployerAccessStatusQuery,
  useGetEmployerProfileQuery,
  useCreateProfileUnlockPaymentMutation,
  useGetEmployerWorkerProfilePreviewQuery,
  useGetSubscriptionPaymentQuery
} from "@/features/employers/api/employersApi";
import type { SubscriptionPaymentResponse } from "@/features/employers/types/employer.types";
import { isIdentityVerificationAcceptableStatus } from "@/features/verification/components/WorkerIdentityVerificationForm";
import { useGetMyVerificationSummaryQuery } from "@/features/verification/api/verificationApi";
import { WorkerReviewsSummary } from "@/features/ratings/components/WorkerReviewsSummary";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";

function getPaymentCallbackUrl() {
  return typeof window === "undefined" ? "/payment/callback" : `${window.location.origin}/payment/callback`;
}

function getErrorStatus(error: unknown) {
  return error && typeof error === "object" && "status" in error ? (error as FetchBaseQueryError).status : undefined;
}

function formatMoney(amount?: number, currency?: string) {
  return new Intl.NumberFormat("en-ZA", {
    style: "currency",
    currency: currency || "ZAR"
  }).format(amount ?? 0);
}

function getPaymentStatus(payment?: SubscriptionPaymentResponse) {
  const status = String(payment?.status ?? "").toLowerCase();

  if (status === "3" || status === "completed" || status === "paid" || status === "success") {
    return "completed";
  }

  if (status === "4" || status === "failed" || status === "5" || status === "cancelled" || status === "canceled" || status === "expired") {
    return "failed";
  }

  if (status === "1" || status === "pending" || status === "2" || status === "processing") {
    return "pending";
  }

  return "idle";
}

function isPaidSubscriptionStatus(status?: string | null) {
  const normalized = String(status ?? "").replace(/\s+/g, "").toLowerCase();
  return ["active", "paid", "completed", "current", "trialing"].includes(normalized);
}

function createIdempotencyKey(workerProfileId: string) {
  return `profile-unlock-${workerProfileId}-${crypto.randomUUID()}`;
}

function EmployerWorkerUnlockContent() {
  const router = useRouter();
  const { showToast } = useToast();
  const id = typeof router.query.id === "string" ? router.query.id : "";
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [paymentReference, setPaymentReference] = useState<string | null>(null);
  const profileQuery = useGetEmployerProfileQuery();
  const accessQuery = useGetEmployerAccessStatusQuery();
  const individualSummaryQuery = useGetMyVerificationSummaryQuery({ subjectType: "EmployerIndividual" });
  const isIndividualEmployer = profileQuery.data?.employerType === "Individual";
  const hasPaidSubscription = isPaidSubscriptionStatus(accessQuery.data?.subscriptionStatus);
  const individualIdentityVerified =
    isIdentityVerificationAcceptableStatus(individualSummaryQuery.data?.saIdStatus ?? individualSummaryQuery.data?.identityStatus) &&
    isIdentityVerificationAcceptableStatus(individualSummaryQuery.data?.faceMatchStatus ?? individualSummaryQuery.data?.selfieStatus);
  const blockWorkerUnlock = isIndividualEmployer && (!hasPaidSubscription || !individualIdentityVerified);
  const isCheckingEmployerAccess = profileQuery.isLoading || accessQuery.isLoading || individualSummaryQuery.isLoading;
  const previewQuery = useGetEmployerWorkerProfilePreviewQuery(id, { skip: !id || blockWorkerUnlock || isCheckingEmployerAccess });
  const unlockDetailsQuery = useGetUnlockDetailsQuery(id, { skip: !id || blockWorkerUnlock || isCheckingEmployerAccess });
  const [unlockWorker, unlockState] = useUnlockWorkerMutation();
  const [createUnlockPayment, createState] = useCreateProfileUnlockPaymentMutation();
  const unlockDetails = unlockDetailsQuery.data;
  const availableCredits = unlockDetails?.remainingViewCredits ?? 0;
  const canUseCredit = unlockDetails?.hasViewCredits ?? false;
  const worker = previewQuery.data;
  const storageKey = id ? `employer.profile-unlock.${id}.paymentReference` : "";
  const effectivePaymentReference =
    canUseCredit
      ? null
      : paymentReference ??
        (storageKey && typeof window !== "undefined"
          ? window.sessionStorage.getItem(storageKey)
          : null);
  const paymentQuery = useGetSubscriptionPaymentQuery(effectivePaymentReference ?? "", {
    skip: !effectivePaymentReference,
    pollingInterval: effectivePaymentReference ? 5000 : 0
  });
  const payment = paymentQuery.data;
  const paymentStatus = getPaymentStatus(payment);
  const isPending = paymentStatus === "pending";
  const isCompleted = paymentStatus === "completed";
  const isFailed = paymentStatus === "failed";
  const hasProfileOccupation = Boolean(unlockDetails?.profileOccupationId);
  const isUnlockAllowed = unlockDetails?.canUnlock && !unlockDetails?.isAlreadyUnlocked;

  useEffect(() => {
    if (!storageKey || !canUseCredit) {
      return;
    }

    window.sessionStorage.removeItem(storageKey);
  }, [canUseCredit, storageKey]);

  useEffect(() => {
    if (!isCompleted || !id || !storageKey) {
      return;
    }

    window.sessionStorage.removeItem(storageKey);
    showToast({
      title: "Profile unlocked",
      description: "The backend has confirmed access. Contact details will be shown on the worker profile.",
      variant: "success"
    });
    void router.replace(`/employer/workers/${encodeURIComponent(id)}`);
  }, [id, isCompleted, router, showToast, storageKey]);

  const openProvider = (paymentUrl?: string) => {
    if (paymentUrl) {
      window.open(paymentUrl, "_blank", "noopener,noreferrer");
    }
  };

  const unlockWithCredit = async () => {
    if (!id || !worker) {
      return;
    }

    const workerProfileId = Number(id);
    if (!Number.isFinite(workerProfileId) || workerProfileId <= 0) {
      setApiErrors(["This worker profile could not be identified."]);
      return;
    }

    const profileOccupationId = unlockDetails?.profileOccupationId;
    if (!profileOccupationId) {
      setApiErrors(["This worker profile is missing the occupation reference required to use a profile view credit."]);
      return;
    }

    try {
      setApiErrors([]);
      await unlockWorker({
        workerProfileId,
        profileOccupationId
      }).unwrap();
      showToast({
        title: "Profile unlocked",
        description: "1 profile view credit was used. Contact details are now available.",
        variant: "success"
      });
      await Promise.all([previewQuery.refetch(), unlockDetailsQuery.refetch()]);
      void router.replace(`/employer/workers/${encodeURIComponent(id)}`);
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  const startPayment = async (retry = false) => {
    if (!id || !worker) {
      return;
    }

    if (isPending && !retry) {
      setApiErrors(["A profile unlock payment is already pending. Complete it or retry after it fails."]);
      return;
    }

    try {
      setApiErrors([]);
      const createdPayment = await createUnlockPayment({
        workerProfileId: id,
        provider: "",
        idempotencyKey: createIdempotencyKey(id),
        callbackUrl: getPaymentCallbackUrl()
      }).unwrap();

      const expectedAmount = worker.unlockPrice ?? 0;
      const expectedCurrency = worker.unlockCurrency ?? "ZAR";

      if (!moneyAmountsEqual(createdPayment.amount, expectedAmount)) {
        setApiErrors([
          paymentAmountMismatchMessage(expectedAmount, expectedCurrency, createdPayment.amount, createdPayment.currency)
        ]);
        return;
      }

      setPaymentReference(createdPayment.paymentReference);
      window.sessionStorage.setItem(storageKey, createdPayment.paymentReference);
      openProvider(createdPayment.paymentUrl);
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  const clearPaymentAttempt = () => {
    if (storageKey) {
      window.sessionStorage.removeItem(storageKey);
    }

    setPaymentReference(null);
  };

  if (isCheckingEmployerAccess || previewQuery.isLoading || previewQuery.isFetching || unlockDetailsQuery.isLoading || unlockDetailsQuery.isFetching || !id) {
    return (
      <DashboardLayout title="Unlock worker profile" description="Confirm access before unlocking private worker details.">
        <LoadingState label="Loading unlock options" />
      </DashboardLayout>
    );
  }

  if (blockWorkerUnlock) {
    const needsPayment = !hasPaidSubscription;

    return (
      <DashboardLayout title="Unlock worker profile" description="Confirm access before unlocking private worker details.">
        <div className="rounded-md border bg-card p-6">
          <div className="flex items-start gap-3">
            <ShieldCheck className="mt-0.5 h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
            <div>
              <h1 className="text-base font-semibold">
                {needsPayment ? "Complete payment to view workers" : "Verify your identity to view workers"}
              </h1>
              <p className="mt-2 text-sm text-muted-foreground">
                {needsPayment
                  ? "Individual employers need an active subscription before worker profiles are available."
                  : "Individual employers must complete ID and selfie verification before viewing worker profiles."}
              </p>
              <Button asChild className="mt-4" size="sm">
                <Link href={needsPayment ? "/employer/billing" : "/employer/verification"}>
                  {needsPayment ? "Go to billing" : "Verify identity"}
                </Link>
              </Button>
            </div>
          </div>
        </div>
      </DashboardLayout>
    );
  }

  if (previewQuery.isError || !worker) {
    const status = getErrorStatus(previewQuery.error);

    return (
      <DashboardLayout title="Unlock worker profile" description="Confirm access before unlocking private worker details.">
        <ErrorState
          title={status === 404 ? "Worker not found" : status === 401 || status === 403 ? "Access unavailable" : "Unable to load worker"}
          description={
            status === 404
              ? "This worker profile could not be found."
              : status === 401 || status === 403
                ? "Your employer account cannot unlock this worker profile right now."
                : "Unable to load the worker preview."
          }
          onRetry={status !== 404 ? () => void previewQuery.refetch() : undefined}
        />
      </DashboardLayout>
    );
  }

  if (unlockDetailsQuery.isError) {
    return (
      <DashboardLayout title="Unlock worker profile" description="Confirm access before unlocking private worker details.">
        <ErrorState description="Unable to load your profile view credits." onRetry={() => void unlockDetailsQuery.refetch()} />
      </DashboardLayout>
    );
  }

  if (worker.isUnlocked) {
    return (
      <DashboardLayout title="Unlock worker profile" description="This worker profile is already unlocked.">
        <div className="rounded-md border bg-card p-6">
          <ShieldCheck className="h-8 w-8 text-primary" aria-hidden="true" />
          <h1 className="mt-4 text-xl font-semibold">Profile already unlocked</h1>
          <p className="mt-2 text-sm text-muted-foreground">Contact details are available on the worker profile.</p>
          <Button asChild className="mt-5">
            <Link href={`/employer/workers/${encodeURIComponent(id)}`}>View worker profile</Link>
          </Button>
        </div>
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout title="Unlock worker profile" description="Confirm access before unlocking private worker details.">
      <div className="mx-auto max-w-3xl space-y-6">
        {apiErrors.length ? (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
            {apiErrors.map((message) => (
              <p key={message}>{message}</p>
            ))}
          </div>
        ) : null}

        <section className="rounded-md border bg-card p-6">
          <div className="flex items-start gap-3">
            <LockKeyhole className="mt-1 h-6 w-6 text-primary" aria-hidden="true" />
            <div>
              <h1 className="text-xl font-semibold">Unlock {worker.maskedName}</h1>
              <p className="mt-1 text-sm text-muted-foreground">
                {canUseCredit
                  ? "Private contact details stay masked until you use a profile view credit."
                  : "Private contact details stay masked until the payment is completed and the backend confirms access."}
              </p>
            </div>
          </div>

          <div className="mt-5 grid gap-3 rounded-md border bg-muted/30 p-4 text-sm sm:grid-cols-2">
            <p><span className="font-medium">Occupation:</span> {worker.primaryOccupation}</p>
            <p><span className="font-medium">Location:</span> {worker.location || "Hidden"}</p>
            <p><span className="font-medium">Experience:</span> {worker.yearsExperience} yrs</p>
            <p><span className="font-medium">Demand score:</span> {worker.demandScore}</p>
            <p><span className="font-medium">Email:</span> {worker.maskedEmail || "Hidden until unlock"}</p>
            <p><span className="font-medium">Phone:</span> {worker.maskedPhone || "Hidden until unlock"}</p>
          </div>

          <WorkerReviewsSummary
            workerProfileId={Number(id)}
            variant="compact"
          />

          <div className="mt-5 rounded-md border p-4">
            {canUseCredit ? (
              <>
                <p className="text-sm text-muted-foreground">Uses 1 profile view credit</p>
                <p className="mt-1 text-2xl font-semibold">
                  {availableCredits} profile view credit{availableCredits === 1 ? "" : "s"} remaining
                </p>
                <p className="mt-2 text-sm text-muted-foreground">
                  Contact details will be revealed immediately after the profile view credit is consumed.
                </p>
              </>
            ) : (
              <>
                <p className="text-sm text-muted-foreground">Unlock price</p>
                <p className="mt-1 text-2xl font-semibold">{formatMoney(worker.unlockPrice, worker.unlockCurrency)}</p>
                {worker.unlockReason ? <p className="mt-2 text-sm text-muted-foreground">{worker.unlockReason}</p> : null}
              </>
            )}
          </div>

          <div className="mt-5 flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">
            <Button asChild variant="outline">
              <Link href={`/employer/workers/${encodeURIComponent(id)}`}>Cancel</Link>
            </Button>
            {canUseCredit ? (
              <Button
                disabled={!isUnlockAllowed || !hasProfileOccupation || unlockState.isLoading}
                onClick={() => void unlockWithCredit()}
                type="button"
              >
                <LockKeyhole className="h-4 w-4" aria-hidden="true" />
                {unlockState.isLoading ? "Unlocking" : "Use 1 profile view credit"}
              </Button>
            ) : (
              <Button disabled={!isUnlockAllowed || createState.isLoading || isPending || Boolean(effectivePaymentReference)} onClick={() => void startPayment()} type="button">
                <CreditCard className="h-4 w-4" aria-hidden="true" />
                {createState.isLoading ? "Creating" : "Start unlock payment"}
              </Button>
            )}
          </div>
        </section>

        {effectivePaymentReference ? (
          <section className="rounded-md border bg-card p-5">
            <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
              <div>
                <h2 className="font-semibold">Payment status</h2>
                <p className="mt-1 text-sm text-muted-foreground">Reference: {effectivePaymentReference}</p>
              </div>
              <span className="w-fit rounded-md bg-muted px-3 py-1 text-sm capitalize">{paymentStatus}</span>
            </div>

            {paymentQuery.isFetching ? <p className="mt-4 text-sm text-muted-foreground">Checking unlock payment status...</p> : null}

            {payment ? (
              <div className="mt-4 rounded-md border bg-muted/30 p-4 text-sm">
                <p>Amount: {formatMoney(payment.amount, payment.currency)}</p>
                <p className="mt-1">Provider: {payment.provider || "Not set"}</p>
                <p className="mt-1">Retry count: {payment.retryCount}</p>
              </div>
            ) : null}

            <div className="mt-5 flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">
              <Button disabled={isPending} onClick={clearPaymentAttempt} type="button" variant="outline">
                New attempt
              </Button>
              {payment?.paymentUrl ? (
                <Button onClick={() => openProvider(payment.paymentUrl)} type="button" variant="outline">
                  <ExternalLink className="h-4 w-4" aria-hidden="true" />
                  Open provider
                </Button>
              ) : null}
              {isFailed ? (
                <Button disabled={createState.isLoading} onClick={() => void startPayment(true)} type="button">
                  <RotateCcw className="h-4 w-4" aria-hidden="true" />
                  Retry payment
                </Button>
              ) : null}
            </div>
          </section>
        ) : null}
      </div>
    </DashboardLayout>
  );
}

export default function EmployerWorkerUnlockPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerWorkerUnlockContent />
    </RequireAuth>
  );
}
