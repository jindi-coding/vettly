import type { FetchBaseQueryError } from "@reduxjs/toolkit/query";
import Link from "next/link";
import { useRouter } from "next/router";
import { CreditCard, LockKeyhole, ShieldCheck } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useGetEmployerAccessStatusQuery,
  useGetEmployerProfileQuery,
  useGetEmployerWorkerProfilePreviewQuery
} from "@/features/employers/api/employersApi";
import { HireWorkflowStepper } from "@/features/employers/components/hire-workflow/HireWorkflowStepper";
import { isIdentityVerificationAcceptableStatus } from "@/features/verification/components/WorkerIdentityVerificationForm";
import { useGetMyVerificationSummaryQuery } from "@/features/verification/api/verificationApi";

function getErrorStatus(error: unknown) {
  return error && typeof error === "object" && "status" in error
    ? (error as FetchBaseQueryError).status
    : undefined;
}

function isPaidSubscriptionStatus(status?: string | null) {
  const normalized = String(status ?? "").replace(/\s+/g, "").toLowerCase();
  return ["active", "paid", "completed", "current", "trialing"].includes(normalized);
}

function EmployerWorkerHireContent() {
  const router = useRouter();
  const id = typeof router.query.id === "string" ? router.query.id : "";
  const profileQuery = useGetEmployerProfileQuery();
  const accessQuery = useGetEmployerAccessStatusQuery();
  const individualSummaryQuery = useGetMyVerificationSummaryQuery({ subjectType: "EmployerIndividual" });
  const isIndividualEmployer = profileQuery.data?.employerType === "Individual";
  const hasPaidSubscription = isPaidSubscriptionStatus(accessQuery.data?.subscriptionStatus);
  const individualIdentityVerified =
    isIdentityVerificationAcceptableStatus(individualSummaryQuery.data?.saIdStatus ?? individualSummaryQuery.data?.identityStatus) &&
    isIdentityVerificationAcceptableStatus(individualSummaryQuery.data?.faceMatchStatus ?? individualSummaryQuery.data?.selfieStatus);
  const blockHireRequest = isIndividualEmployer && (!hasPaidSubscription || !individualIdentityVerified);
  const isCheckingEmployerAccess = profileQuery.isLoading || accessQuery.isLoading || individualSummaryQuery.isLoading;
  const previewQuery = useGetEmployerWorkerProfilePreviewQuery(id, { skip: !id || blockHireRequest || isCheckingEmployerAccess });
  const worker = previewQuery.data;

  if (isCheckingEmployerAccess || previewQuery.isLoading || previewQuery.isFetching || !id) {
    return (
      <DashboardLayout title="Send hire request" description="Send a work request to an unlocked worker profile.">
        <LoadingState label="Loading worker profile" />
      </DashboardLayout>
    );
  }

  if (blockHireRequest) {
    const needsPayment = !hasPaidSubscription;

    return (
      <DashboardLayout title="Send hire request" description="Send a work request to an unlocked worker profile.">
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
      <DashboardLayout title="Send hire request" description="Send a work request to an unlocked worker profile.">
        <ErrorState
          title={
            status === 404
              ? "Worker not found"
              : status === 401 || status === 403
                ? "Access unavailable"
                : "Unable to load worker"
          }
          description={
            status === 404
              ? "This worker profile could not be found."
              : status === 401 || status === 403
                ? "Your employer account cannot send a hire request to this worker right now."
                : "Unable to load this worker profile."
          }
          onRetry={status !== 404 ? () => void previewQuery.refetch() : undefined}
        />
      </DashboardLayout>
    );
  }

  if (!worker.isUnlocked) {
    return (
      <DashboardLayout title="Send hire request" description="Send a work request to an unlocked worker profile.">
        <div className="rounded-md border border-amber-200 bg-amber-50 p-5 text-sm text-amber-900">
          <div className="flex items-start gap-3">
            <LockKeyhole className="mt-0.5 h-5 w-5 shrink-0" aria-hidden="true" />
            <div>
              <h1 className="font-semibold">Unlock this profile first</h1>
              <p className="mt-1">
                Use a profile view credit to reveal this worker before sending a hire request.
              </p>
              <Button asChild className="mt-4" size="sm" variant="outline">
                <Link href={`/employer/workers/${encodeURIComponent(id)}/unlock`}>
                  Unlock profile
                </Link>
              </Button>
            </div>
          </div>
        </div>
      </DashboardLayout>
    );
  }

  if (!worker.hasHireCredits) {
    return (
      <DashboardLayout title="Send hire request" description="Send a work request to an unlocked worker profile.">
        <div className="rounded-md border border-amber-200 bg-amber-50 p-5 text-sm text-amber-900">
          <div className="flex items-start gap-3">
            <CreditCard className="mt-0.5 h-5 w-5 shrink-0" aria-hidden="true" />
            <div>
              <h1 className="font-semibold">Hire credit required</h1>
              <p className="mt-1">
                A hire credit is used when you send the hire request. Buy hire credits to continue.
              </p>
              <Button asChild className="mt-4" size="sm" variant="outline">
                <Link href="/employer/billing/hire-credits">
                  Buy hire credits
                </Link>
              </Button>
            </div>
          </div>
        </div>
      </DashboardLayout>
    );
  }

  if (!worker.canSendHireRequest) {
    return (
      <DashboardLayout title="Send hire request" description="Send a work request to an unlocked worker profile.">
        <div className="rounded-md border border-amber-200 bg-amber-50 p-4 text-sm text-amber-900">
          {worker.hasPendingHireRequest
            ? "You already have a hire request in progress with this worker."
            : "This profile is not currently available for hire requests."}
        </div>
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout title="Send hire request" description="Send a work request to an unlocked worker profile.">
      <HireWorkflowStepper workerProfile={worker} />
    </DashboardLayout>
  );
}

export default function EmployerWorkerHirePage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerWorkerHireContent />
    </RequireAuth>
  );
}
