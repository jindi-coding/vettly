import Link from "next/link";
import { useState } from "react";
import {
  Building2,
  Car,
  CheckCircle2,
  CreditCard,
  FileCheck2,
  Loader2,
  LockKeyhole,
  Search,
  ShieldCheck,
  UserCircle
} from "lucide-react";
import type { ElementType, ReactNode } from "react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useGetEmployerAccessStatusQuery,
  useGetEmployerProfileQuery,
  useGetEmployerVehiclesQuery
} from "@/features/employers/api/employersApi";
import type { EmployerProfile } from "@/features/employers/types/employer.types";
import {
  getVerificationStatusMeta,
  VerificationStatusBadge
} from "@/features/verification/components/verificationUi";
import {
  isDeceasedLifeStatus,
  isIdentityVerificationAcceptableStatus,
  WorkerIdentityVerificationForm
} from "@/features/verification/components/WorkerIdentityVerificationForm";
import {
  useAcceptVerificationConsentMutation,
  useGetMyVerificationSummaryQuery,
  useVerifyNowCompanyMutation
} from "@/features/verification/api/verificationApi";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";
import type {
  VerificationCheckSummary,
  VerificationRequirement,
  VerificationStatus,
  VerificationSummary
} from "@/features/verification/types/verification.types";

function isPaidSubscriptionStatus(status?: string | null) {
  const normalized = String(status ?? "")
    .replace(/\s+/g, "")
    .toLowerCase();
  return ["active", "paid", "completed", "current", "trialing"].includes(normalized);
}

const VERIFICATION_CONSENT_TYPE = "VerificationConsent";
const VERIFICATION_TERMS_VERSION = "verification-consent-v1";

type EmployerActionStep = {
  title: string;
  description: string;
  href: string;
  actionLabel: string;
  icon: ElementType;
  isActive: boolean;
  isComplete: boolean;
};

export default function EmployerVerificationPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerVerificationContent />
    </RequireAuth>
  );
}

function EmployerVerificationContent() {
  const { showToast } = useToast();
  const profileQuery = useGetEmployerProfileQuery();
  const vehiclesQuery = useGetEmployerVehiclesQuery();
  const accessQuery = useGetEmployerAccessStatusQuery();
  const employerSubjectType =
    profileQuery.data?.employerType === "Company" ? "EmployerCompany" : "EmployerIndividual";
  const summaryQuery = useGetMyVerificationSummaryQuery({ subjectType: employerSubjectType });
  const [acceptConsent, acceptState] = useAcceptVerificationConsentMutation();
  const [verifyNowCompany, verifyNowCompanyState] = useVerifyNowCompanyMutation();
  const [lifeStatus, setLifeStatus] = useState<string | null>(null);

  const profile = profileQuery.data;
  const summary = summaryQuery.data;
  const access = accessQuery.data;
  const isCompany = profile?.employerType === "Company";
  const hasPaidSubscription = isPaidSubscriptionStatus(access?.subscriptionStatus);
  const isDeceased = isDeceasedLifeStatus(lifeStatus);
  const identityChecksComplete =
    isIdentityVerificationAcceptableStatus(summary?.saIdStatus ?? summary?.identityStatus) &&
    isIdentityVerificationAcceptableStatus(summary?.faceMatchStatus ?? summary?.selfieStatus) &&
    !isDeceased;
  const vehicles = vehiclesQuery.data ?? [];
  const progress = Math.min(100, Math.max(0, Math.round(summary?.progressPercent || 0)));
  const checks = getVisibleChecks({ isCompany, summary });
  const requirements = getVisibleRequirements({
    isCompany,
    summary,
    vehicleCount: vehicles.length
  });
  const hasConfiguredVerificationWork = checks.length > 0 || requirements.length > 0;
  const companyChecksComplete = isCompany ? areRequiredCompanyChecksComplete(summary) : false;
  const companyProfileComplete = isCompany
    ? getMissingCompanyProfileFields(profile).length === 0
    : true;
  const consentComplete = !summary?.consentRequired;
  const activeConsentStep = !consentComplete;
  const activeSetupStep =
    consentComplete && (isCompany ? !companyProfileComplete : !hasPaidSubscription);
  const verificationComplete = isCompany ? companyChecksComplete : identityChecksComplete;
  const activeVerificationStep =
    consentComplete &&
    (isCompany ? companyProfileComplete : hasPaidSubscription) &&
    !verificationComplete;
  const activeAccessStep =
    consentComplete &&
    (isCompany ? companyProfileComplete : hasPaidSubscription) &&
    verificationComplete;
  const actionFlowSteps: EmployerActionStep[] = [
    {
      title: "Consent",
      description: consentComplete
        ? "Verification consent is saved."
        : "Allow Vettly to run employer verification checks.",
      href: consentComplete ? "#verification-overview" : "#verification-consent",
      actionLabel: consentComplete ? "Review overview" : "Accept consent",
      icon: ShieldCheck,
      isActive: activeConsentStep,
      isComplete: consentComplete
    },
    {
      title: isCompany ? "Company profile" : "Subscription",
      description: isCompany
        ? companyProfileComplete
          ? "Company details are ready."
          : "Complete company details before verification checks."
        : hasPaidSubscription
          ? "Employer subscription is active."
          : "Complete billing before identity verification.",
      href: isCompany
        ? "/employer/profile"
        : hasPaidSubscription
          ? "/employer/billing"
          : "#subscription-payment",
      actionLabel: isCompany
        ? companyProfileComplete
          ? "Review profile"
          : "Update profile"
        : hasPaidSubscription
          ? "Review billing"
          : "Go to billing",
      icon: isCompany ? Building2 : CreditCard,
      isActive: activeSetupStep,
      isComplete: isCompany ? companyProfileComplete : hasPaidSubscription
    },
    {
      title: isCompany ? "Company checks" : "ID verification",
      description: verificationComplete
        ? isCompany
          ? "Required company checks are complete."
          : "ID and selfie checks are complete."
        : isCompany
          ? "Complete the configured company verification checks."
          : "Run the SA ID and selfie checks.",
      href: "#verification-checks",
      actionLabel: verificationComplete
        ? "Review checks"
        : isCompany
          ? "Start checks"
          : "Start ID check",
      icon: isCompany ? FileCheck2 : UserCircle,
      isActive: activeVerificationStep,
      isComplete: verificationComplete
    },
    {
      title: "Access",
      description: activeAccessStep
        ? "Review your available employer actions."
        : "This unlocks once required verification steps are done.",
      href: activeAccessStep ? "/employer/access" : "#employer-access",
      actionLabel: activeAccessStep ? "View access" : "Locked",
      icon: LockKeyhole,
      isActive: activeAccessStep,
      isComplete: false
    }
  ];
  const progressCounts = getProgressCounts(requirements, checks);
  const nextAction = resolveNextAction({
    consentRequired: Boolean(summary?.consentRequired),
    hasPaidSubscription,
    hasConfiguredVerificationWork,
    isCompany,
    identityComplete: identityChecksComplete,
    companyComplete: companyChecksComplete,
    nextAction: summary?.nextAction
  });
  const visibleActions = access?.allowedActions?.slice(0, 4) ?? [];
  const employerSubjectId = resolvePositiveNumber(profile?.id ?? summary?.subjectId);

  const handleAcceptConsent = async () => {
    if (!employerSubjectId) {
      showToast({
        title: "Consent failed",
        description: "Employer profile is not ready for verification consent.",
        variant: "error"
      });
      return;
    }

    try {
      await acceptConsent({
        subjectType: employerSubjectType,
        subjectId: employerSubjectId,
        verificationType: "Identity",
        consentType: VERIFICATION_CONSENT_TYPE,
        termsVersion: VERIFICATION_TERMS_VERSION
      }).unwrap();
      showToast({
        title: "Consent saved",
        description: "Employer verification can now continue.",
        variant: "success"
      });
    } catch (error) {
      showToast({
        title: "Consent failed",
        description: getApiErrorMessages(error).join(" "),
        variant: "error"
      });
    }
  };

  const handleCompanyProviderAction = async (requirement: VerificationRequirement) => {
    if (!requirement.actionEndpoint || !requirement.actionPayload) {
      return;
    }

    try {
      if (requirement.actionEndpoint === "/verifications/verifynow/company") {
        await verifyNowCompany(requirement.actionPayload).unwrap();
      } else {
        showToast({
          title: "Verification action unavailable",
          description: "This verification action is not supported by the employer page yet.",
          variant: "error"
        });
        return;
      }

      showToast({
        title: "Verification started",
        description: `${requirement.name} is now being processed.`,
        variant: "success"
      });
      await summaryQuery.refetch();
    } catch (error) {
      showToast({
        title: "Verification failed",
        description: getApiErrorMessages(error).join(" "),
        variant: "error"
      });
      await summaryQuery.refetch();
    }
  };

  if (profileQuery.isLoading || summaryQuery.isLoading || accessQuery.isLoading) {
    return (
      <DashboardLayout
        title="Employer verification"
        description="Verify individual, company, and vehicle trust signals."
      >
        <LoadingState label="Loading employer verification" />
      </DashboardLayout>
    );
  }

  if (profileQuery.isError) {
    return (
      <DashboardLayout
        title="Employer verification"
        description="Verify individual, company, and vehicle trust signals."
      >
        <div className="space-y-4">
          <ErrorState description="Create an employer profile before starting verification." />
          <Button asChild>
            <Link href="/employer/profile">Open profile</Link>
          </Button>
        </div>
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Employer verification"
      description="Verify individual, company, and vehicle trust signals."
    >
      <div className="space-y-6">
        <section
          className="scroll-mt-24 overflow-hidden rounded-md border bg-card"
          id="verification-overview"
        >
          <div className="grid xl:grid-cols-[minmax(0,1fr)_380px]">
            <div className="min-w-0 p-5">
              <div className="flex flex-wrap items-center gap-2">
                <VerificationStatusBadge status={summary?.status} />
                <CompactBadge
                  icon={CreditCard}
                  label={access?.subscriptionStatus ?? "Subscription unknown"}
                  tone={hasPaidSubscription ? "success" : "warning"}
                />
                <CompactBadge icon={UserCircle} label={profile?.employerType ?? "Individual"} />
              </div>
              <h1 className="mt-4 text-2xl font-semibold tracking-normal">
                Employer trust profile
              </h1>
              <p className="mt-2 max-w-3xl text-sm leading-6 text-muted-foreground">{nextAction}</p>
              <div className="mt-5 grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
                {!isCompany ? (
                  <SignalTile
                    icon={ShieldCheck}
                    label="Identity"
                    value={
                      identityChecksComplete
                        ? "Verified"
                        : statusText(summary?.identityStatus ?? summary?.status)
                    }
                    status={summary?.identityStatus ?? summary?.status}
                  />
                ) : null}
                <SignalTile
                  icon={Building2}
                  label="Company"
                  value={isCompany ? statusText(summary?.companyStatus) : "Not required"}
                  status={isCompany ? summary?.companyStatus : "Verified"}
                />
                <SignalTile
                  icon={Car}
                  label="Vehicles"
                  value={String(vehicles.length)}
                  caption={vehicles.length === 1 ? "Registered vehicle" : "Registered vehicles"}
                />
                <ProgressTile
                  completedCount={progressCounts.completed}
                  progress={progress}
                  totalCount={progressCounts.total}
                />
              </div>
            </div>
            <div className="grid gap-4 border-t bg-muted/10 p-5 xl:border-l xl:border-t-0">
              <ProfileContextPanel
                isCompany={isCompany}
                hasPaidSubscription={hasPaidSubscription}
                vehicleCount={vehicles.length}
              />
            </div>
          </div>
        </section>
        <EmployerActionFlow steps={actionFlowSteps} />

        {summary?.consentRequired ? (
          <div className="grid gap-6 xl:grid-cols-[minmax(0,1fr)_400px] xl:items-stretch">
            <div className="flex flex-col gap-6">
              <ConsentActionPanel
                isSaving={acceptState.isLoading}
                onAccept={() => void handleAcceptConsent()}
              />
              {!isCompany && !hasPaidSubscription ? <PaymentRequiredPanel /> : null}
            </div>

            <ChecklistPanel checks={checks} />
          </div>
        ) : !isCompany && !hasPaidSubscription ? (
          <PaymentRequiredPanel />
        ) : null}

        <section
          className="scroll-mt-24 overflow-hidden rounded-md border bg-card"
          id="verification-checks"
        >
          <div className="flex flex-col gap-3 border-b bg-muted/10 p-5 sm:flex-row sm:items-start sm:justify-between">
            <div>
              <h2 className="text-base font-semibold">
                {isCompany ? "Company verification" : "Individual identity check"}
              </h2>
              <p className="mt-1 text-sm text-muted-foreground">
                {isCompany
                  ? "Track the company verification checks configured by the backend."
                  : "Use the saved South African ID number to verify identity, alive/death status, and selfie match."}
              </p>
            </div>
            {!summary?.consentRequired &&
            (isCompany ? !companyChecksComplete : !identityChecksComplete) ? (
              <VerificationStatusBadge
                status={
                  isCompany ? (summary?.companyStatus ?? summary?.status) : summary?.identityStatus
                }
              />
            ) : null}
          </div>

          {!isCompany ? (
            <div className="p-5">
              <WorkerIdentityVerificationForm
                subjectId={employerSubjectId}
                subjectType="EmployerIndividual"
                initialIdNumber={profile?.identityNumber}
                existingStatus={summary?.identityStatus}
                existingSaIdStatus={summary?.saIdStatus}
                existingAliveDeathStatus={summary?.aliveDeathStatus}
                existingFaceMatchStatus={summary?.faceMatchStatus ?? summary?.selfieStatus}
                title="SA ID and selfie verification"
                description="Run the required identity checks before worker contact and hiring workflows."
                disabled={Boolean(summary?.consentRequired) || !hasPaidSubscription}
                disabledReason={
                  summary?.consentRequired
                    ? "Accept verification consent before starting identity checks."
                    : !hasPaidSubscription
                      ? "Complete your employer subscription payment before starting identity checks."
                      : undefined
                }
                onRefreshStatus={() => summaryQuery.refetch()}
                onLifeStatusChange={setLifeStatus}
                className={cn(activeVerificationStep && "border-primary bg-background")}
                isRefreshingStatus={summaryQuery.isFetching}
              />
              {!profile?.identityNumber ? (
                <div className="mt-3 flex flex-col gap-3 rounded-md border border-amber-200 bg-amber-50 p-3 text-sm text-amber-950 sm:flex-row sm:items-center sm:justify-between">
                  <p>
                    Add your South African ID number to your employer profile before checking
                    identity.
                  </p>
                  <Button asChild size="sm" variant="outline">
                    <Link href="/employer/profile">Update profile</Link>
                  </Button>
                </div>
              ) : null}
            </div>
          ) : (
            <CompanyVerificationPanel
              checks={checks}
              consentRequired={Boolean(summary?.consentRequired)}
              isRefreshing={summaryQuery.isFetching}
              isStartingProviderAction={verifyNowCompanyState.isLoading}
              onRefresh={() => summaryQuery.refetch()}
              onStartProviderAction={(requirement) => void handleCompanyProviderAction(requirement)}
              profile={profile}
              requirements={requirements}
            />
          )}
        </section>

        <AccessPanel actions={visibleActions} accessLevel={access?.accessLevel} />
      </div>
    </DashboardLayout>
  );
}

function ProgressTile({
  completedCount,
  progress,
  totalCount
}: {
  completedCount: number;
  progress: number;
  totalCount: number;
}) {
  return (
    <div className="rounded-md border bg-background p-4">
      <div className="flex items-start justify-between gap-3">
        <div className="flex h-8 w-8 items-center justify-center rounded-md bg-primary/10 text-primary">
          <FileCheck2 className="h-4 w-4" aria-hidden="true" />
        </div>
        <p className="text-2xl font-semibold leading-none">{progress}%</p>
      </div>
      <p className="mt-3 text-xs text-muted-foreground">Progress</p>
      <p className="mt-1 truncate text-sm font-semibold">
        {completedCount} of {totalCount} checks
      </p>
      <div className="mt-3 h-1.5 overflow-hidden rounded-full bg-muted">
        <div
          className="h-full bg-primary transition-[width] duration-300"
          style={{ width: `${progress}%` }}
        />
      </div>
    </div>
  );
}

function ConsentActionPanel({ isSaving, onAccept }: { isSaving?: boolean; onAccept: () => void }) {
  return (
    <section
      className="scroll-mt-24 rounded-md border border-primary/20 bg-primary/5 p-5"
      id="verification-consent"
    >
      <div className="grid gap-4 lg:grid-cols-[minmax(0,1fr)_auto] lg:items-center">
        <div className="min-w-0">
          <div className="flex h-10 w-10 items-center justify-center rounded-md bg-primary text-primary-foreground">
            <ShieldCheck className="h-5 w-5" aria-hidden="true" />
          </div>
          <h2 className="mt-4 text-lg font-semibold">Accept verification consent</h2>
          <p className="mt-2 max-w-2xl text-sm leading-6 text-muted-foreground">
            This allows Vettly to run your identity, alive/death, and selfie-match checks for
            employer trust and hiring access.
          </p>
        </div>
        <Button className="w-full lg:w-auto" disabled={isSaving} onClick={onAccept} type="button">
          <ShieldCheck className="h-4 w-4" aria-hidden="true" />
          {isSaving ? "Saving consent" : "Accept and continue"}
        </Button>
      </div>
    </section>
  );
}

function PaymentRequiredPanel() {
  return (
    <section
      className="scroll-mt-24 rounded-md border border-amber-200 bg-amber-50 p-5 text-amber-950"
      id="subscription-payment"
    >
      <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
        <div className="flex items-start gap-3">
          <CreditCard className="mt-0.5 h-5 w-5 shrink-0" aria-hidden="true" />
          <div>
            <h2 className="text-base font-semibold">Payment required</h2>
            <p className="mt-1 text-sm">
              Complete your employer subscription before starting identity verification.
            </p>
          </div>
        </div>
        <Button asChild size="sm" variant="outline">
          <Link href="/employer/billing">Go to billing</Link>
        </Button>
      </div>
    </section>
  );
}

function EmployerActionFlow({ steps }: { steps: EmployerActionStep[] }) {
  const completedCount = steps.filter((step) => step.isComplete).length;
  const activeStep = steps.find((step) => step.isActive);

  return (
    <section className="rounded-md border bg-card">
      <div className="flex flex-col gap-3 border-b bg-muted/10 p-5 lg:flex-row lg:items-center lg:justify-between">
        <div>
          <h2 className="text-base font-semibold">Verification roadmap</h2>
          <p className="mt-1 text-sm text-muted-foreground">
            {activeStep
              ? `Next: ${activeStep.title}. ${activeStep.description}`
              : "All required setup steps are complete."}
          </p>
        </div>
        <span className="inline-flex h-8 w-fit items-center rounded-md bg-background px-3 text-xs font-medium text-muted-foreground ring-1 ring-border">
          {completedCount}/{steps.length} setup steps complete
        </span>
      </div>
      <ol className="grid divide-y md:grid-cols-4 md:divide-x md:divide-y-0">
        {steps.map((step, index) => {
          const Icon = step.icon;

          return (
            <li
              className={cn(
                "min-w-0 p-5 transition-colors",
                step.isActive
                  ? "bg-primary/5"
                  : step.isComplete
                    ? "bg-emerald-50/50"
                    : "bg-background"
              )}
              key={step.title}
            >
              <div className="flex h-full flex-col gap-4">
                <div className="flex items-start gap-3">
                  <span
                    className={cn(
                      "flex h-9 w-9 shrink-0 items-center justify-center rounded-md border text-sm font-semibold",
                      step.isActive
                        ? "border-primary bg-primary text-primary-foreground"
                        : step.isComplete
                          ? "border-emerald-200 bg-emerald-50 text-emerald-700"
                          : "border-border bg-muted/40 text-muted-foreground"
                    )}
                  >
                    {step.isComplete ? (
                      <CheckCircle2 className="h-5 w-5" aria-hidden="true" />
                    ) : step.isActive ? (
                      <Icon className="h-5 w-5" aria-hidden="true" />
                    ) : (
                      index + 1
                    )}
                  </span>
                  <div className="min-w-0">
                    <div className="flex flex-wrap items-center gap-2">
                      <h3 className="text-sm font-semibold">{step.title}</h3>
                      <span
                        className={cn(
                          "rounded px-2 py-0.5 text-xs font-medium",
                          step.isActive
                            ? "bg-primary text-primary-foreground"
                            : step.isComplete
                              ? "bg-emerald-100 text-emerald-700"
                              : "bg-muted text-muted-foreground"
                        )}
                      >
                        {step.isActive ? "Next" : step.isComplete ? "Done" : `Step ${index + 1}`}
                      </span>
                    </div>
                    <p className="mt-1 text-sm leading-5 text-muted-foreground">
                      {step.description}
                    </p>
                  </div>
                </div>
                <Button
                  asChild
                  className={cn("mt-auto w-full", !step.isActive && "text-muted-foreground")}
                  size="sm"
                  variant={step.isActive ? "default" : "outline"}
                >
                  <Link href={step.href}>{step.actionLabel}</Link>
                </Button>
              </div>
            </li>
          );
        })}
      </ol>
    </section>
  );
}

function CompanyVerificationPanel({
  checks,
  consentRequired,
  isRefreshing,
  isStartingProviderAction,
  onRefresh,
  onStartProviderAction,
  profile,
  requirements
}: {
  checks: VerificationCheckSummary[];
  consentRequired: boolean;
  isRefreshing?: boolean;
  isStartingProviderAction?: boolean;
  onRefresh: () => void;
  onStartProviderAction: (requirement: VerificationRequirement) => void;
  profile?: EmployerProfile;
  requirements: VerificationRequirement[];
}) {
  const companyChecks = checks;
  const missingProfileFields = getMissingCompanyProfileFields(profile);
  const isCompanyProfileComplete = missingProfileFields.length === 0;

  return (
    <div className="space-y-5 p-5">
      {consentRequired ? (
        <p className="rounded-md border border-primary/20 bg-primary/5 p-4 text-sm text-muted-foreground">
          Accept verification consent before starting company checks.
        </p>
      ) : null}

      {companyChecks.length ? (
        <div className="grid gap-3 md:grid-cols-3">
          {companyChecks.map((check) => (
            <div className="rounded-md border bg-background p-4" key={check.key}>
              <div className="flex items-start justify-between gap-3">
                <div className="min-w-0">
                  <p className="text-sm font-semibold">{check.label}</p>
                  <p className="mt-1 text-xs leading-5 text-muted-foreground">
                    {check.isRequired === false ? "Optional check" : stepDescription(check.key)}
                  </p>
                </div>
                <VerificationStatusBadge status={check.status} isLoading={isRefreshing} />
              </div>
              {check.message ? (
                <p className="mt-3 rounded-md bg-muted/60 p-2 text-xs text-muted-foreground">
                  {check.message}
                </p>
              ) : null}
            </div>
          ))}
        </div>
      ) : (
        <p className="rounded-md border border-dashed p-4 text-sm text-muted-foreground">
          No enabled company provider checks are configured right now.
        </p>
      )}

      <div className="rounded-md border bg-background">
        <div className="flex flex-col gap-3 border-b p-4 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h3 className="text-sm font-semibold">Company requirements</h3>
            <p className="mt-1 text-xs text-muted-foreground">
              Current statuses are provided by the verification service.
            </p>
          </div>
          <Button
            disabled={isRefreshing}
            onClick={onRefresh}
            size="sm"
            type="button"
            variant="outline"
          >
            {isRefreshing ? "Refreshing" : "Refresh status"}
          </Button>
        </div>
        {requirements.length ? (
          <div className="divide-y">
            {requirements.map((requirement) => {
              const isProfileAction = requirement.actionHref === "/employer/profile";
              const showLinkAction =
                Boolean(requirement.actionHref) &&
                shouldShowRequirementAction(requirement) &&
                (!isProfileAction || !isCompanyProfileComplete);
              const showProviderAction =
                Boolean(requirement.actionEndpoint) &&
                Boolean(requirement.actionPayload) &&
                shouldShowRequirementAction(requirement);

              return (
                <div
                  className="grid gap-3 p-4 sm:grid-cols-[minmax(0,1fr)_auto] sm:items-center"
                  key={`${requirement.code}-${requirement.id ?? requirement.name}`}
                >
                  <div className="min-w-0">
                    <div className="flex flex-wrap items-center gap-2">
                      <p className="text-sm font-medium">{requirement.name}</p>
                      <span className="rounded-md bg-muted px-2 py-0.5 text-xs text-muted-foreground">
                        {requirement.level}
                      </span>
                    </div>
                    {requirement.description ? (
                      <p className="mt-1 text-xs leading-5 text-muted-foreground">
                        {requirement.description}
                      </p>
                    ) : null}
                    {requirement.rejectionReason ? (
                      <p className="mt-2 text-xs text-destructive">{requirement.rejectionReason}</p>
                    ) : null}
                  </div>
                  <div className="flex flex-wrap items-center gap-2 sm:justify-end">
                    <VerificationStatusBadge
                      status={requirement.status}
                      label={requirement.isCompleted ? "Completed" : undefined}
                      isLoading={isRefreshing}
                    />
                    {showLinkAction ? (
                      <Button
                        asChild
                        disabled={consentRequired}
                        size="sm"
                        variant={requirement.isMissing ? "default" : "outline"}
                      >
                        <Link href={requirement.actionHref!}>
                          {isProfileAction
                            ? "Update company profile"
                            : (requirement.actionLabel ?? "Continue")}
                        </Link>
                      </Button>
                    ) : null}
                    {showProviderAction ? (
                      <Button
                        disabled={consentRequired || isStartingProviderAction}
                        onClick={() => onStartProviderAction(requirement)}
                        size="sm"
                        type="button"
                        variant={requirement.isMissing ? "default" : "outline"}
                      >
                        {isStartingProviderAction ? (
                          <Loader2 className="h-4 w-4 animate-spin" aria-hidden="true" />
                        ) : null}
                        {isStartingProviderAction
                          ? "Starting"
                          : (requirement.actionLabel ??
                            (getVerificationStatusMeta(requirement.status).isRetryable
                              ? "Retry check"
                              : "Start check"))}
                      </Button>
                    ) : null}
                  </div>
                </div>
              );
            })}
          </div>
        ) : (
          <p className="p-4 text-sm text-muted-foreground">
            No company verification requirements are configured yet.
          </p>
        )}
      </div>

      {isCompanyProfileComplete ? (
        <p className="rounded-md border border-emerald-200 bg-emerald-50 p-3 text-sm text-emerald-700">
          Company profile information is complete. Continue with the verification statuses above.
        </p>
      ) : (
        <div className="rounded-md border border-amber-200 bg-amber-50 p-4 text-sm text-amber-950">
          <p className="font-medium">
            Company profile needs {missingProfileFields.length === 1 ? "one field" : "a few fields"}{" "}
            before verification can continue.
          </p>
          <p className="mt-1 text-amber-800">Missing: {missingProfileFields.join(", ")}.</p>
          <Button asChild className="mt-3" size="sm" variant="outline">
            <Link href="/employer/profile">Update company profile</Link>
          </Button>
        </div>
      )}
    </div>
  );
}

function ChecklistPanel({ checks }: { checks: VerificationCheckSummary[] }) {
  const completedCount = checks.filter(
    (check) => getVerificationStatusMeta(check.status).tone === "success"
  ).length;

  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex items-start justify-between gap-3">
        <div className="flex items-center gap-2">
          <FileCheck2 className="h-5 w-5 text-primary" aria-hidden="true" />
          <h2 className="text-base font-semibold">Checks queued after consent</h2>
        </div>
        <span className="rounded-md bg-muted px-2.5 py-1 text-xs font-medium text-muted-foreground">
          {completedCount}/{checks.length}
        </span>
      </div>
      <p className="mt-2 text-sm leading-6 text-muted-foreground">
        These checks stay read-only until consent is saved, then the action area below becomes the
        place to complete them.
      </p>
      <div className="mt-4 grid gap-3 sm:grid-cols-3 xl:grid-cols-1">
        {checks.length ? (
          checks.map((check, index) => (
            <div
              className="flex min-w-0 items-center gap-3 rounded-md border bg-background p-3"
              key={check.key || check.label}
            >
              <div
                className={cn(
                  "flex h-8 w-8 shrink-0 items-center justify-center rounded-md border text-sm font-medium",
                  statusBoxClass(check.status)
                )}
              >
                {index + 1}
              </div>
              <div className="min-w-0 flex-1">
                <p className="truncate text-sm font-medium">{check.label}</p>
                {check.message ? (
                  <p className="mt-1 text-xs text-muted-foreground">{check.message}</p>
                ) : null}
              </div>
              <VerificationStatusBadge status={check.status} />
            </div>
          ))
        ) : (
          <p className="rounded-md border border-dashed p-4 text-sm text-muted-foreground">
            No verification checks are configured right now.
          </p>
        )}
      </div>
    </section>
  );
}

function AccessPanel({
  actions,
  accessLevel
}: {
  actions: Array<{ key: string; label: string; description?: string; href?: string }>;
  accessLevel?: string;
}) {
  return (
    <section className="scroll-mt-24 rounded-md border bg-card p-5" id="employer-access">
      <div className="flex items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          <LockKeyhole className="h-5 w-5 text-primary" aria-hidden="true" />
          <h2 className="text-base font-semibold">Employer access</h2>
        </div>
        <span className="rounded-md bg-muted px-2.5 py-1 text-xs font-medium text-muted-foreground">
          {accessLevel ?? "Unknown"}
        </span>
      </div>
      <div className="mt-4 grid gap-3 md:grid-cols-2 xl:grid-cols-4">
        {actions.length ? (
          actions.map((action) => (
            <div className="rounded-md border bg-background p-3" key={action.key}>
              <div className="flex items-start gap-2">
                <CheckCircle2
                  className="mt-0.5 h-4 w-4 shrink-0 text-emerald-600"
                  aria-hidden="true"
                />
                <div className="min-w-0">
                  <p className="text-sm font-medium">{action.label}</p>
                  {action.description ? (
                    <p className="mt-1 text-xs leading-5 text-muted-foreground">
                      {action.description}
                    </p>
                  ) : null}
                </div>
              </div>
            </div>
          ))
        ) : (
          <p className="rounded-md border border-dashed p-4 text-sm text-muted-foreground">
            No access actions are available yet.
          </p>
        )}
      </div>
    </section>
  );
}

function ProfileContextPanel({
  isCompany,
  hasPaidSubscription,
  vehicleCount
}: {
  isCompany?: boolean;
  hasPaidSubscription: boolean;
  vehicleCount: number;
}) {
  return (
    <section className="rounded-md border bg-background p-4">
      <div className="flex items-center justify-between gap-3">
        <h2 className="text-sm font-semibold">Profile context</h2>
        <Button asChild className="h-8 px-2.5 text-xs" size="sm" variant="outline">
          <Link href="/employer/profile">
            <UserCircle className="h-3.5 w-3.5" aria-hidden="true" />
            Profile
          </Link>
        </Button>
      </div>
      <div className="mt-3 space-y-2">
        <ContextRow
          icon={UserCircle}
          label="Employer type"
          value={isCompany ? "Company" : "Individual"}
        />
        <ContextRow
          icon={CreditCard}
          label="Subscription"
          value={hasPaidSubscription ? "Active" : "Needs payment"}
        />
        <ContextRow icon={Car} label="Vehicles" value={String(vehicleCount)} />
      </div>
      <div className="mt-3">
        <Button asChild className="w-full" size="sm" variant="outline">
          <Link href="/employer/search">
            <Search className="h-4 w-4" aria-hidden="true" />
            Search workers
          </Link>
        </Button>
      </div>
    </section>
  );
}

function SignalTile({
  icon: Icon,
  label,
  value,
  status,
  caption
}: {
  icon: ElementType;
  label: string;
  value: string;
  status?: VerificationStatus;
  caption?: string;
}) {
  const meta = getVerificationStatusMeta(status);

  return (
    <div className="rounded-md border bg-background p-4">
      <div className="flex items-center justify-between gap-3">
        <div
          className={cn(
            "flex h-8 w-8 items-center justify-center rounded-md",
            meta.tone === "success"
              ? "bg-emerald-50 text-emerald-600"
              : "bg-primary/10 text-primary"
          )}
        >
          <Icon className="h-4 w-4" aria-hidden="true" />
        </div>
        {status ? <span className={cn("h-2 w-2 rounded-full", dotClass(meta.tone))} /> : null}
      </div>
      <p className="mt-3 text-xs text-muted-foreground">{label}</p>
      <p className="mt-1 truncate text-sm font-semibold">{value}</p>
      {caption ? <p className="mt-1 text-xs text-muted-foreground">{caption}</p> : null}
    </div>
  );
}

function CompactBadge({
  icon: Icon,
  label,
  tone = "neutral"
}: {
  icon: ElementType;
  label: string;
  tone?: "neutral" | "success" | "warning";
}) {
  return (
    <span
      className={cn(
        "inline-flex items-center gap-1 rounded-md border px-2.5 py-1 text-xs font-medium",
        compactBadgeClass(tone)
      )}
    >
      <Icon className="h-3.5 w-3.5" aria-hidden="true" />
      {label}
    </span>
  );
}

function ContextRow({
  icon: Icon,
  label,
  value
}: {
  icon: ElementType;
  label: string;
  value: ReactNode;
}) {
  return (
    <div className="flex items-center justify-between gap-3 rounded-md border bg-muted/10 px-3 py-2">
      <div className="flex min-w-0 items-center gap-2">
        <Icon className="h-4 w-4 shrink-0 text-muted-foreground" aria-hidden="true" />
        <span className="truncate text-sm text-muted-foreground">{label}</span>
      </div>
      <span className="shrink-0 text-sm font-medium">{value}</span>
    </div>
  );
}

function buildLegacyIdentityFallbackChecks(
  summary?: VerificationSummary
): VerificationCheckSummary[] {
  return [
    { key: "sa-id", label: "SA ID", status: summary?.saIdStatus ?? "NotStarted" },
    {
      key: "alive-death",
      label: "Alive/death status",
      status: summary?.aliveDeathStatus ?? "NotStarted"
    },
    {
      key: "face-match",
      label: "Selfie face match",
      status: summary?.faceMatchStatus ?? summary?.selfieStatus ?? "NotStarted"
    }
  ];
}

function buildLegacyIndividualFallbackRequirements(
  summary: VerificationSummary | undefined,
  vehicleCount: number
): VerificationRequirement[] {
  return [
    {
      code: "Identity",
      name: "Identity verification",
      description: "Identity and selfie verification for an individual employer.",
      level: "Required",
      status: summary?.identityStatus ?? "NotStarted",
      isMandatory: true,
      isCompleted: false,
      isMissing: true
    },
    ...(vehicleCount
      ? [
          {
            code: "VehicleDocuments",
            name: "Vehicle verification documents",
            description:
              "Registration, license disk, and vehicle photos for vehicles used in hiring workflows.",
            level: "Recommended",
            status: summary?.vehicleStatus ?? "NotStarted",
            isMandatory: false,
            isCompleted: false,
            isMissing: true,
            actionHref: "/employer/vehicles",
            actionLabel: "Manage vehicles"
          }
        ]
      : [])
  ];
}

function getVisibleChecks({
  isCompany,
  summary
}: {
  isCompany?: boolean;
  summary?: VerificationSummary;
}) {
  if (summary) return summary.checks;
  return isCompany ? [] : buildLegacyIdentityFallbackChecks(summary);
}

function getVisibleRequirements({
  isCompany,
  summary,
  vehicleCount
}: {
  isCompany?: boolean;
  summary?: VerificationSummary;
  vehicleCount: number;
}) {
  if (summary) return summary.requirements;
  return isCompany ? [] : buildLegacyIndividualFallbackRequirements(summary, vehicleCount);
}

function getCompanyChecks(summary?: VerificationSummary) {
  return summary ? summary.checks : [];
}

function areRequiredCompanyChecksComplete(summary?: VerificationSummary) {
  const checks = getCompanyChecks(summary).filter((check) => check.isRequired !== false);
  if (!summary) return false;
  if (!checks.length) return true;
  return checks.every((check) => getVerificationStatusMeta(check.status).tone === "success");
}

function getProgressCounts(
  requirements: VerificationRequirement[],
  checks: VerificationCheckSummary[]
) {
  if (requirements.length) {
    const blockingRequirements = requirements.filter((requirement) => requirement.isMandatory);

    return {
      completed: blockingRequirements.filter(
        (requirement) =>
          requirement.isCompleted ||
          getVerificationStatusMeta(requirement.status).tone === "success"
      ).length,
      total: blockingRequirements.length
    };
  }

  const blockingChecks = checks.filter((check) => check.isRequired !== false);

  return {
    completed: blockingChecks.filter(
      (check) => getVerificationStatusMeta(check.status).tone === "success"
    ).length,
    total: blockingChecks.length
  };
}

function getMissingCompanyProfileFields(profile?: EmployerProfile) {
  if (!profile || profile.employerType !== "Company") {
    return [];
  }

  const missing: string[] = [];
  const requireText = (value: unknown, label: string) => {
    if (!String(value ?? "").trim()) {
      missing.push(label);
    }
  };

  requireText(profile.companyName, "company name");
  requireText(profile.registrationNumber, "company registration number");
  requireText(profile.contactPersonName, "contact person name");
  requireText(profile.companyPhone, "company phone number");
  requireText(profile.companyEmail, "company email");
  requireText(profile.companyAddress, "company address");

  return missing;
}

function shouldShowRequirementAction(requirement: VerificationRequirement) {
  const meta = getVerificationStatusMeta(requirement.status);
  const hasExplicitAction = Boolean(
    requirement.actionHref ||
    requirement.actionEndpoint ||
    requirement.actionMethod ||
    requirement.actionLabel
  );

  if (requirement.isCompleted || meta.tone === "success" || meta.isActive) {
    return false;
  }

  if (hasExplicitAction) {
    return true;
  }

  return requirement.isMissing;
}

function resolveNextAction({
  companyComplete,
  consentRequired,
  hasPaidSubscription,
  hasConfiguredVerificationWork,
  identityComplete,
  isCompany,
  nextAction
}: {
  companyComplete: boolean;
  consentRequired: boolean;
  hasPaidSubscription: boolean;
  hasConfiguredVerificationWork: boolean;
  identityComplete: boolean;
  isCompany?: boolean;
  nextAction?: string | null;
}) {
  if (nextAction) return nextAction;
  if (isCompany && !hasConfiguredVerificationWork)
    return "No employer company verification checks are configured right now.";
  if (consentRequired)
    return isCompany
      ? "Start by accepting consent. After that, complete the configured company verification checks."
      : "Start by accepting consent. After that, run the identity checks needed for trusted hiring access.";
  if (isCompany && !companyComplete)
    return "Consent is saved. Complete the configured company verification checks.";
  if (!hasPaidSubscription)
    return "Your consent is saved. Complete billing before running the employer identity check.";
  if (!identityComplete)
    return "Consent is saved. Continue with the SA ID and selfie checks to complete employer verification.";
  return nextAction || "Employer verification is current. You can keep hiring workflows moving.";
}

function statusText(status?: VerificationStatus | null) {
  return getVerificationStatusMeta(status ?? undefined).label;
}

function resolvePositiveNumber(value: unknown) {
  const numberValue = Number(value);
  return Number.isFinite(numberValue) && numberValue > 0 ? numberValue : undefined;
}

function statusBoxClass(status?: VerificationStatus) {
  const tone = getVerificationStatusMeta(status).tone;
  if (tone === "success") return "border-emerald-200 bg-emerald-50 text-emerald-700";
  if (tone === "warning" || tone === "pending")
    return "border-amber-200 bg-amber-50 text-amber-800";
  if (tone === "danger") return "border-destructive/30 bg-destructive/10 text-destructive";
  return "border-border bg-background text-muted-foreground";
}

function stepDescription(key?: string) {
  if (key === "sa-id") return "Confirm the saved ID number";
  if (key === "alive-death") return "Check government status";
  if (key === "face-match") return "Match selfie to ID";
  if (key === "company-cipc") return "Match registration details";
  if (key === "company-document") return "Review required documents";
  return "Complete this verification check";
}

function dotClass(tone: string) {
  if (tone === "success") return "bg-emerald-500";
  if (tone === "warning" || tone === "pending") return "bg-amber-500";
  if (tone === "danger") return "bg-destructive";
  return "bg-muted-foreground";
}

function compactBadgeClass(tone: "neutral" | "success" | "warning") {
  if (tone === "success") return "border-emerald-200 bg-emerald-50 text-emerald-700";
  if (tone === "warning") return "border-amber-200 bg-amber-50 text-amber-800";
  return "border-border bg-muted text-muted-foreground";
}
