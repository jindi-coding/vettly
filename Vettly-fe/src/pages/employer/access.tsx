import Link from "next/link";
import {
  AlertTriangle,
  ArrowRight,
  Car,
  CheckCircle2,
  ClipboardList,
  Clock3,
  CreditCard,
  CircleDashed,
  LockKeyhole,
  Search,
  ShieldCheck,
  User,
  Zap
} from "lucide-react";
import type { LucideIcon } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { EmptyState } from "@/components/states/EmptyState";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { cn } from "@/lib/utils";
import {
  useGetEmployerAccessStatusQuery,
  useGetEmployerHireRequestsQuery,
  useGetEmployerProfileQuery,
  useGetEmployerVehiclesQuery
} from "@/features/employers/api/employersApi";
import type {
  EmployerAccessAction,
  EmployerProfile
} from "@/features/employers/types/employer.types";
import { useGetMyVerificationSummaryQuery } from "@/features/verification/api/verificationApi";
import { getVerificationStatusMeta } from "@/features/verification/components/verificationUi";
import type { VerificationSummary } from "@/features/verification/types/verification.types";

function isNotFoundError(error: unknown) {
  return Boolean(
    error &&
    typeof error === "object" &&
    "status" in error &&
    (error as { status: unknown }).status === 404
  );
}

function getDisplayName(profile: EmployerProfile): string {
  if (profile.employerType === "Individual") {
    return [profile.firstName, profile.lastName].filter(Boolean).join(" ") || "Your profile";
  }
  return profile.companyName || "Your profile";
}

function isPaidSubscriptionStatus(status?: string | null) {
  const normalized = String(status ?? "")
    .replace(/\s+/g, "")
    .toLowerCase();
  return ["active", "paid", "completed", "current", "trialing"].includes(normalized);
}

// ---------------------------------------------------------------------------
// Verification banner
// ---------------------------------------------------------------------------

type VerificationStep = {
  key: string;
  label: string;
  description: string;
  isDone: boolean;
  isPending: boolean;
};

function buildVerificationSteps(
  summary: VerificationSummary | undefined,
  hasPaidSubscription: boolean
): VerificationStep[] {
  const consentDone = !summary?.consentRequired;
  const saIdTone = getVerificationStatusMeta(summary?.saIdStatus).tone;
  const saIdDone = saIdTone === "success";
  const saIdPending = saIdTone === "pending";
  const aliveTone = getVerificationStatusMeta(summary?.aliveDeathStatus).tone;
  const aliveDone = aliveTone === "success";
  const alivePending = aliveTone === "pending";
  const faceTone = getVerificationStatusMeta(
    summary?.faceMatchStatus ?? summary?.selfieStatus
  ).tone;
  const faceDone = faceTone === "success";
  const facePending = faceTone === "pending";

  return [
    {
      key: "consent",
      label: "Verification consent",
      description: consentDone ? "Consent accepted" : "Accept to proceed",
      isDone: consentDone,
      isPending: false
    },
    {
      key: "payment",
      label: "Subscription",
      description: hasPaidSubscription ? "Plan active" : "Activate a plan",
      isDone: hasPaidSubscription,
      isPending: false
    },
    {
      key: "sa-id",
      label: "SA ID check",
      description: saIdDone ? "ID verified" : saIdPending ? "Under review" : "Run ID check",
      isDone: saIdDone,
      isPending: saIdPending
    },
    {
      key: "selfie",
      label: "Selfie match",
      description: faceDone ? "Face matched" : facePending ? "Under review" : "Upload selfie",
      isDone: faceDone,
      isPending: facePending
    },
    {
      key: "alive",
      label: "Status check",
      description: aliveDone
        ? "Status confirmed"
        : alivePending
          ? "Under review"
          : "Run alive check",
      isDone: aliveDone,
      isPending: alivePending
    }
  ];
}

function VerificationBanner({
  summary,
  hasPaidSubscription
}: {
  summary: VerificationSummary | undefined;
  hasPaidSubscription: boolean;
}) {
  const overallTone = getVerificationStatusMeta(summary?.status).tone;
  const isFullyVerified = overallTone === "success";
  const progress = Math.min(100, Math.max(0, Math.round(summary?.progressPercent ?? 0)));
  const steps = buildVerificationSteps(summary, hasPaidSubscription);
  const completedSteps = steps.filter((s) => s.isDone).length;

  if (isFullyVerified) {
    return (
      <div className="flex items-center gap-4 rounded-xl border border-emerald-200 bg-gradient-to-r from-emerald-50 to-teal-50 px-5 py-4">
        <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-emerald-500 text-white shadow-sm">
          <ShieldCheck className="h-5 w-5" aria-hidden="true" />
        </div>
        <div className="flex-1">
          <p className="text-sm font-semibold text-emerald-900">Verification complete</p>
          <p className="text-xs text-emerald-700">
            Your employer account is fully verified. All hiring features are available.
          </p>
        </div>
        <span className="hidden shrink-0 rounded-full bg-emerald-100 px-3 py-1 text-xs font-semibold text-emerald-700 sm:inline-flex">
          100% complete
        </span>
      </div>
    );
  }

  return (
    <div className="overflow-hidden rounded-xl border border-primary/20 bg-gradient-to-br from-card via-primary/5 to-teal-50/50 shadow-sm">
      {/* Header row */}
      <div className="flex flex-col gap-4 p-5 sm:flex-row sm:items-center sm:justify-between">
        <div className="flex items-start gap-3">
          <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-primary text-primary-foreground shadow-sm">
            <AlertTriangle className="h-5 w-5" aria-hidden="true" />
          </div>
          <div>
            <p className="text-sm font-semibold text-foreground">Verification pending</p>
            <p className="mt-0.5 text-xs leading-5 text-muted-foreground">
              Complete your account verification to unlock full hiring capabilities on Vettly.
            </p>
          </div>
        </div>
        <Button asChild size="sm" className="shrink-0">
          <Link href="/employer/verification">
            Complete verification
            <ArrowRight className="h-4 w-4" aria-hidden="true" />
          </Link>
        </Button>
      </div>

      {/* Progress bar */}
      <div className="border-t border-primary/15 bg-background/50 px-5 py-3">
        <div className="mb-2 flex items-center justify-between gap-2">
          <span className="text-xs font-medium text-muted-foreground">
            {completedSteps} of {steps.length} steps complete
          </span>
          <span className="text-xs font-semibold text-primary">{progress}%</span>
        </div>
        <div className="h-2 overflow-hidden rounded-full bg-primary/15">
          <div
            className="h-full rounded-full bg-primary transition-[width] duration-500"
            style={{ width: `${progress}%` }}
          />
        </div>
      </div>

      {/* Steps */}
      <div className="grid divide-y divide-primary/10 border-t border-primary/15 sm:grid-cols-5 sm:divide-x sm:divide-y-0">
        {steps.map((step) => (
          <div key={step.key} className="flex items-center gap-2.5 bg-background/30 px-4 py-3">
            {step.isDone ? (
              <CheckCircle2 className="h-4 w-4 shrink-0 text-emerald-600" aria-hidden="true" />
            ) : step.isPending ? (
              <Clock3 className="h-4 w-4 shrink-0 text-primary" aria-hidden="true" />
            ) : (
              <CircleDashed className="h-4 w-4 shrink-0 text-primary/50" aria-hidden="true" />
            )}
            <div className="min-w-0">
              <p
                className={cn(
                  "truncate text-xs font-semibold",
                  step.isDone ? "text-emerald-700" : "text-foreground"
                )}
              >
                {step.label}
              </p>
              <p className="truncate text-xs text-muted-foreground">{step.description}</p>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

// ---------------------------------------------------------------------------
// Quick action tile
// ---------------------------------------------------------------------------

function ActionTile({
  icon: Icon,
  title,
  description,
  href,
  badge
}: {
  icon: LucideIcon;
  title: string;
  description: string;
  href: string;
  badge?: number;
}) {
  return (
    <Link
      href={href}
      className="group relative flex flex-col rounded-xl border bg-card p-5 shadow-sm transition-all duration-200 hover:-translate-y-0.5 hover:border-primary/30 hover:shadow-md"
    >
      <div className="flex items-start justify-between">
        <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-primary/10 text-primary transition-colors duration-200 group-hover:bg-primary group-hover:text-primary-foreground">
          <Icon className="h-5 w-5" aria-hidden="true" />
        </div>
        {badge ? (
          <span className="inline-flex h-5 min-w-[1.25rem] items-center justify-center rounded-full bg-primary px-1.5 text-xs font-semibold text-primary-foreground">
            {badge}
          </span>
        ) : null}
      </div>
      <p className="mt-4 text-sm font-semibold">{title}</p>
      <p className="mt-1 flex-1 text-xs leading-5 text-muted-foreground">{description}</p>
      <div className="mt-3 flex items-center gap-1 text-xs font-medium text-primary opacity-0 transition-opacity duration-200 group-hover:opacity-100">
        Open <ArrowRight className="h-3.5 w-3.5" aria-hidden="true" />
      </div>
    </Link>
  );
}

// ---------------------------------------------------------------------------
// Access action card
// ---------------------------------------------------------------------------

function AccessActionCard({
  action,
  variant
}: {
  action: EmployerAccessAction;
  variant: "allowed" | "blocked";
}) {
  const isAllowed = variant === "allowed";
  const rowClass = cn(
    "group flex items-start gap-3 rounded-lg border px-3 py-2.5 transition-colors",
    isAllowed
      ? "border-emerald-100 bg-emerald-50/40 hover:border-emerald-200 hover:bg-emerald-50"
      : "border-amber-100 bg-amber-50/40"
  );
  const content = (
    <>
      <div
        className={cn(
          "mt-0.5 flex h-6 w-6 shrink-0 items-center justify-center rounded-md",
          isAllowed ? "bg-emerald-100 text-emerald-700" : "bg-amber-100 text-amber-700"
        )}
      >
        {isAllowed ? (
          <CheckCircle2 className="h-3.5 w-3.5" aria-hidden="true" />
        ) : (
          <LockKeyhole className="h-3.5 w-3.5" aria-hidden="true" />
        )}
      </div>
      <div className="min-w-0 flex-1">
        <div className="flex items-start justify-between gap-3">
          <div className="min-w-0">
            <p className="truncate text-sm font-semibold">{action.label}</p>
            {action.description ? (
              <p className="mt-0.5 line-clamp-2 text-xs leading-5 text-muted-foreground">
                {action.description}
              </p>
            ) : null}
            {action.reason ? (
              <p className="mt-1 text-xs font-medium text-amber-700">{action.reason}</p>
            ) : null}
          </div>
          {isAllowed && action.href ? (
            <ArrowRight
              className="mt-0.5 h-4 w-4 shrink-0 text-muted-foreground transition-colors group-hover:text-primary"
              aria-hidden="true"
            />
          ) : null}
        </div>
        {!isAllowed ? (
          <Link
            className="mt-2 inline-flex items-center gap-1 text-xs font-medium text-amber-800 hover:text-amber-900"
            href="/employer/verification"
          >
            Complete verification
            <ArrowRight className="h-3.5 w-3.5" aria-hidden="true" />
          </Link>
        ) : null}
      </div>
    </>
  );

  if (isAllowed && action.href) {
    return (
      <Link href={action.href} className={rowClass}>
        {content}
      </Link>
    );
  }

  return <div className={rowClass}>{content}</div>;
}

// ---------------------------------------------------------------------------
// Main content
// ---------------------------------------------------------------------------

function EmployerDashboardContent() {
  const {
    data: profile,
    error: profileError,
    isLoading: isLoadingProfile,
    isFetching: isFetchingProfile,
    isError: isProfileError,
    refetch: refetchProfile
  } = useGetEmployerProfileQuery();

  const {
    data: accessStatus,
    isLoading: isLoadingAccess,
    isError: isAccessError,
    refetch: refetchAccess
  } = useGetEmployerAccessStatusQuery();
  const hasPaidSubscription = isPaidSubscriptionStatus(accessStatus?.subscriptionStatus);

  const { data: vehicles } = useGetEmployerVehiclesQuery(undefined, {
    skip: isLoadingAccess || !hasPaidSubscription
  });

  const { data: pendingHireRequests } = useGetEmployerHireRequestsQuery({
    page: 1,
    pageSize: 1,
    status: "Pending"
  });

  const employerSubjectType =
    profile?.employerType === "Company" ? "EmployerCompany" : "EmployerIndividual";
  const { data: verificationSummary, isLoading: isLoadingVerification } =
    useGetMyVerificationSummaryQuery(
      { subjectType: employerSubjectType },
      { skip: isLoadingProfile || !profile }
    );

  const isNoProfile = isNotFoundError(profileError);
  const vehicleCount = vehicles?.length ?? 0;
  const pendingCount = pendingHireRequests?.total ?? 0;

  if (isLoadingProfile || isFetchingProfile) {
    return (
      <DashboardLayout title="Dashboard" description="Your hiring overview and access status.">
        <LoadingState label="Loading dashboard" />
      </DashboardLayout>
    );
  }

  if (isNoProfile) {
    return (
      <DashboardLayout
        title="Dashboard"
        description="Create your employer profile to start hiring."
      >
        <EmptyState
          title="Set up your employer profile"
          description="Create your employer profile to access worker search, hire requests, and Vettly hiring tools."
          action={
            <Button asChild size="sm">
              <Link href="/employer/profile">Create profile</Link>
            </Button>
          }
        />
      </DashboardLayout>
    );
  }

  if (isProfileError || !profile) {
    return (
      <DashboardLayout title="Dashboard" description="Your hiring overview and access status.">
        <ErrorState
          description="Unable to load employer dashboard."
          onRetry={() => void refetchProfile()}
        />
      </DashboardLayout>
    );
  }

  const displayName = getDisplayName(profile);
  const isCompany = profile.employerType === "Company";
  const subscriptionLabel = accessStatus?.subscriptionStatus ?? "—";
  const accessLevel = accessStatus?.accessLevel ?? "—";
  const isVerified = getVerificationStatusMeta(verificationSummary?.status).tone === "success";

  return (
    <DashboardLayout title="Dashboard" description="Your hiring overview and access status.">
      <div className="space-y-6">
        {/* ── Hero header ── */}
        <section className="relative overflow-hidden rounded-xl border bg-gradient-to-br from-card via-card to-primary/5 p-6 shadow-sm">
          <div className="bg-grid-slate-100/50 dark:bg-grid-slate-700/25 absolute inset-0 [mask-image:radial-gradient(ellipse_at_top_left,white,transparent_70%)]" />
          <div className="relative flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
            <div>
              <div className="flex items-center gap-2.5">
                <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-primary text-primary-foreground shadow-sm">
                  <ShieldCheck className="h-5 w-5" aria-hidden="true" />
                </div>
                <div>
                  <h2 className="text-xl font-bold tracking-tight">{displayName}</h2>
                  <p className="text-xs text-muted-foreground">
                    {isCompany ? "Company account" : "Individual employer"}
                  </p>
                </div>
              </div>
              <div className="mt-4 flex flex-wrap items-center gap-2">
                <span className="inline-flex items-center gap-1 rounded-full border bg-background px-2.5 py-1 text-xs font-medium">
                  {isCompany ? "Company" : "Individual"}
                </span>
                {accessStatus ? (
                  <>
                    <span
                      className={cn(
                        "inline-flex items-center gap-1 rounded-full border px-2.5 py-1 text-xs font-medium",
                        hasPaidSubscription
                          ? "border-emerald-200 bg-emerald-50 text-emerald-700"
                          : "border-amber-200 bg-amber-50 text-amber-700"
                      )}
                    >
                      <CreditCard className="h-3 w-3" aria-hidden="true" />
                      {subscriptionLabel}
                    </span>
                    <span className="inline-flex items-center gap-1 rounded-full border bg-background px-2.5 py-1 text-xs font-medium">
                      <Zap className="h-3 w-3 text-primary" aria-hidden="true" />
                      {accessLevel}
                    </span>
                  </>
                ) : null}
                {isVerified ? (
                  <span className="inline-flex items-center gap-1 rounded-full border border-emerald-200 bg-emerald-50 px-2.5 py-1 text-xs font-medium text-emerald-700">
                    <CheckCircle2 className="h-3 w-3" aria-hidden="true" />
                    Verified
                  </span>
                ) : null}
              </div>
            </div>
            <div className="flex items-center gap-2">
              <Button asChild size="sm" variant="outline">
                <Link href="/employer/profile">Edit profile</Link>
              </Button>
              {!isVerified && hasPaidSubscription ? (
                <Button asChild size="sm">
                  <Link href="/employer/verification">
                    Verify account
                    <ArrowRight className="h-4 w-4" aria-hidden="true" />
                  </Link>
                </Button>
              ) : null}
            </div>
          </div>

          {/* Next step prompt */}
          {accessStatus?.nextStep ? (
            <div className="relative mt-5 flex flex-col gap-3 rounded-lg border bg-background/80 p-4 sm:flex-row sm:items-center sm:justify-between">
              <div className="flex items-center gap-2.5">
                <div className="flex h-7 w-7 shrink-0 items-center justify-center rounded-md bg-primary/10 text-primary">
                  <ArrowRight className="h-4 w-4" aria-hidden="true" />
                </div>
                <div>
                  <p className="text-xs font-semibold uppercase tracking-wider text-muted-foreground">
                    Next step
                  </p>
                  <p className="text-sm font-semibold">{accessStatus.nextStep.label}</p>
                  {accessStatus.nextStep.description ? (
                    <p className="mt-0.5 text-xs text-muted-foreground">
                      {accessStatus.nextStep.description}
                    </p>
                  ) : null}
                </div>
              </div>
              {accessStatus.nextStep.href ? (
                <Button asChild size="sm" variant="outline">
                  <Link href={accessStatus.nextStep.href}>Continue</Link>
                </Button>
              ) : null}
            </div>
          ) : null}
        </section>

        {/* ── Verification status banner ── */}
        {hasPaidSubscription || isVerified ? (
          !isLoadingVerification ? (
            <VerificationBanner
              summary={verificationSummary}
              hasPaidSubscription={hasPaidSubscription}
            />
          ) : (
            <div className="flex items-center gap-3 rounded-xl border bg-card px-5 py-4">
              <CircleDashed
                className="h-5 w-5 animate-spin text-muted-foreground"
                aria-hidden="true"
              />
              <p className="text-sm text-muted-foreground">Checking verification status…</p>
            </div>
          )
        ) : null}

        {/* ── Quick actions ── */}
        <section>
          <h3 className="mb-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
            Quick actions
          </h3>
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-5">
            <ActionTile
              icon={Search}
              title="Browse workers"
              description="Search and discover verified workers by occupation."
              href="/employer/search"
            />
            <ActionTile
              icon={ClipboardList}
              title="Hire requests"
              description="Track active requests and manage your hiring pipeline."
              href="/employer/hire-requests"
              badge={pendingCount || undefined}
            />
            {hasPaidSubscription ? (
              <ActionTile
                icon={Car}
                title="My vehicles"
                description="Register and manage your fleet for job assignments."
                href="/employer/vehicles"
                badge={vehicleCount || undefined}
              />
            ) : null}
            <ActionTile
              icon={User}
              title="My profile"
              description="Update your employer details and contact information."
              href="/employer/profile"
            />
            <ActionTile
              icon={CreditCard}
              title="Billing"
              description="Manage your subscription plan and payment history."
              href="/employer/billing"
            />
          </div>
        </section>

        {/* ── Access status ── */}
        {!isLoadingAccess && accessStatus ? (
          <section>
            <h3 className="mb-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground">
              Account access
            </h3>
            <div className="grid gap-4 md:grid-cols-2">
              {/* Allowed */}
              <div className="rounded-xl border bg-card p-5 shadow-sm">
                <div className="mb-4 flex items-center gap-2">
                  <div className="flex h-7 w-7 items-center justify-center rounded-lg bg-emerald-50 text-emerald-600">
                    <CheckCircle2 className="h-4 w-4" aria-hidden="true" />
                  </div>
                  <h4 className="text-sm font-semibold">Available features</h4>
                  <span className="ml-auto rounded-full bg-emerald-50 px-2 py-0.5 text-xs font-medium text-emerald-700">
                    {accessStatus.allowedActions.length}
                  </span>
                </div>
                <div className="space-y-2">
                  {accessStatus.allowedActions.length ? (
                    accessStatus.allowedActions.map((action) => (
                      <AccessActionCard
                        action={action}
                        key={`allowed-${action.key}`}
                        variant="allowed"
                      />
                    ))
                  ) : (
                    <p className="rounded-lg border border-dashed p-4 text-center text-sm text-muted-foreground">
                      No features available yet. Complete verification to unlock access.
                    </p>
                  )}
                </div>
              </div>

              {/* Blocked */}
              <div className="rounded-xl border bg-card p-5 shadow-sm">
                <div className="mb-4 flex items-center gap-2">
                  <div className="flex h-7 w-7 items-center justify-center rounded-lg bg-amber-50 text-amber-600">
                    <LockKeyhole className="h-4 w-4" aria-hidden="true" />
                  </div>
                  <h4 className="text-sm font-semibold">Restricted features</h4>
                  <span className="ml-auto rounded-full bg-amber-50 px-2 py-0.5 text-xs font-medium text-amber-700">
                    {accessStatus.blockedActions.length}
                  </span>
                </div>
                <div className="space-y-2">
                  {accessStatus.blockedActions.length ? (
                    accessStatus.blockedActions.map((action) => (
                      <AccessActionCard
                        action={action}
                        key={`blocked-${action.key}`}
                        variant="blocked"
                      />
                    ))
                  ) : (
                    <p className="rounded-lg border border-dashed p-4 text-center text-sm text-muted-foreground">
                      No restrictions — all features are available.
                    </p>
                  )}
                </div>
              </div>
            </div>
          </section>
        ) : null}

        {isLoadingAccess ? (
          <div className="rounded-xl border bg-card p-5">
            <LoadingState label="Loading access status" />
          </div>
        ) : null}

        {isAccessError ? (
          <div className="rounded-xl border bg-card p-5">
            <ErrorState
              description="Unable to load access status."
              onRetry={() => void refetchAccess()}
            />
          </div>
        ) : null}
      </div>
    </DashboardLayout>
  );
}

export default function EmployerAccessPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerDashboardContent />
    </RequireAuth>
  );
}
