import Link from "next/link";
import { useMemo } from "react";
import {
  BadgeCheck,
  CheckCircle2,
  FileText,
  ShieldCheck,
  UploadCloud,
  UserCheck
} from "lucide-react";
import type { ElementType } from "react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { EmptyState } from "@/components/states/EmptyState";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  TrustBadge,
  VerificationAuditTimeline,
  VerificationRequirementList,
  VerificationStatusBadge,
  getVerificationStatusMeta
} from "@/features/verification/components/verificationUi";
import {
  useGetMyVerificationSummaryQuery,
  useGetVerificationAuditTimelineQuery
} from "@/features/verification/api/verificationApi";
import { WorkerOnboardingBackLink } from "@/features/workers/components/WorkerOnboardingBackLink";
import { useGetWorkerRequirementsQuery } from "@/features/workers/api/requirementsApi";
import { useGetWorkerProfileQuery } from "@/features/workers/api/workersApi";
import type {
  VerificationRequirement,
  VerificationStatus,
  VerificationSummary
} from "@/features/verification/types/verification.types";
import type {
  OccupationCertificationType,
  OccupationRequirement
} from "@/features/workers/types/requirements.types";
import { cn } from "@/lib/utils";

function mapWorkerRequirementsToVerification(
  requirements: ReturnType<typeof useGetWorkerRequirementsQuery>["data"]
): VerificationRequirement[] {
  if (!requirements) return [];
  const missing = new Set(requirements.missingMandatory.map((item: string) => item.toLowerCase()));
  const mapRequirement =
    (level: VerificationRequirement["level"]) => (requirement: OccupationRequirement) => {
      const isMissing =
        missing.has(requirement.requirementName.toLowerCase()) ||
        missing.has(requirement.requirementCode.toLowerCase());
      return {
        id: requirement.id,
        code: requirement.requirementCode,
        name: requirement.requirementName,
        description: requirement.description,
        level,
        status: isMissing ? "NotStarted" : "Pending",
        isMandatory: requirement.isMandatory || level === "Required",
        isCompleted: false,
        isMissing,
        actionHref: isMissing ? "/worker/documents" : undefined,
        actionLabel: "Upload"
      };
    };

  return [
    ...requirements.mandatoryRequirements.map(mapRequirement("Required")),
    ...requirements.recommendedRequirements.map(mapRequirement("Recommended")),
    ...requirements.optionalRequirements.map(mapRequirement("Optional")),
    ...[
      ...requirements.requiredCertificationTypes,
      ...requirements.recommendedCertificationTypes,
      ...(requirements.optionalCertificationTypes ?? [])
    ].map((cert: OccupationCertificationType) => ({
      id: cert.id,
      code: cert.code,
      name: cert.name,
      description: cert.description,
      level: cert.requirementLevel,
      status: cert.isUploaded ? (cert.uploadedStatus ?? "Uploaded") : "NotStarted",
      isMandatory: cert.requirementLevel === "Required",
      isCompleted: cert.isUploaded,
      isMissing:
        cert.requirementLevel === "Required" &&
        !cert.isUploaded &&
        (missing.has(cert.name.toLowerCase()) || missing.has(cert.code.toLowerCase())),
      actionHref: "/worker/certifications",
      actionLabel: "Add certificate"
    }))
  ];
}

type WorkerRoadmapStep = {
  title: string;
  description: string;
  href: string;
  actionLabel: string;
  icon: ElementType;
  isActive: boolean;
  isComplete: boolean;
};

export default function WorkerVerificationPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerVerificationContent />
    </RequireAuth>
  );
}

function WorkerVerificationContent() {
  const summaryQuery = useGetMyVerificationSummaryQuery({ subjectType: "Worker" });
  const auditQuery = useGetVerificationAuditTimelineQuery();
  const requirementsQuery = useGetWorkerRequirementsQuery(undefined, {
    refetchOnMountOrArgChange: true
  });
  const profileQuery = useGetWorkerProfileQuery();

  const summary = summaryQuery.data;
  const occupationRequirements = useMemo(
    () => mapWorkerRequirementsToVerification(requirementsQuery.data),
    [requirementsQuery.data]
  );
  const requirements = summary?.requirements.length ? summary.requirements : occupationRequirements;
  const mandatoryMissing = requirementsQuery.data?.missingMandatory ?? [];
  const isTechnical = requirementsQuery.data?.occupationCategoryName?.toLowerCase() === "technical";
  const hasSouthAfricanId = profileQuery.data?.hasSouthAfricanId ?? true;
  const consentComplete = summary ? !summary.consentRequired : false;
  const applicationLocked = isWorkerApplicationSubmittedOrReviewed(summary);
  const identityComplete =
    applicationLocked || isWorkerIdentityComplete(summary, hasSouthAfricanId);
  const mandatoryRequirementsComplete =
    applicationLocked ||
    (mandatoryMissing.length === 0 &&
      requirements
        .filter((requirement) => requirement.isMandatory)
        .every((requirement) => !requirement.isMissing));
  const reviewComplete = getVerificationStatusMeta(summary?.status).tone === "success";
  const progress = Math.min(100, Math.max(0, Math.round(summary?.progressPercent || 0)));
  const missingCount = summary?.missingDocuments.length || mandatoryMissing.length;
  const requiredCount = requirements.filter((requirement) => requirement.isMandatory).length;
  const completedRequiredCount = requirements.filter(
    (requirement) => requirement.isMandatory && (requirement.isCompleted || !requirement.isMissing)
  ).length;
  const roadmapSteps: WorkerRoadmapStep[] = [
    {
      title: "Identity",
      description: applicationLocked
        ? reviewComplete
          ? "Identity checks are reviewed."
          : "Identity checks are already submitted for review."
        : identityComplete
          ? "Identity trust signals are complete."
          : hasSouthAfricanId
            ? "Complete SA ID, liveness, and face-match checks."
            : "Complete passport, liveness, and manual review checks.",
      href: "#identity-verification",
      actionLabel: identityComplete ? "Review ID checks" : "Open ID checks",
      icon: UserCheck,
      isActive: !identityComplete,
      isComplete: identityComplete
    },
    {
      title: "Documents",
      description: mandatoryRequirementsComplete
        ? applicationLocked
          ? "Required documents are already submitted."
          : "Required documents and certificates are present."
        : "Upload required documents and occupation certificates.",
      href: "#worker-requirements",
      actionLabel: mandatoryRequirementsComplete ? "Review documents" : "Upload documents",
      icon: UploadCloud,
      isActive: identityComplete && !mandatoryRequirementsComplete,
      isComplete: mandatoryRequirementsComplete
    },
    {
      title: "Review",
      description: reviewComplete
        ? "Your worker trust profile is verified."
        : "Track backend review and any remaining actions.",
      href: "#review-timeline",
      actionLabel: "View timeline",
      icon: BadgeCheck,
      isActive: identityComplete && mandatoryRequirementsComplete && !reviewComplete,
      isComplete: reviewComplete
    }
  ];

  if (summaryQuery.isLoading || requirementsQuery.isLoading) {
    return (
      <DashboardLayout
        title="Worker verification"
        description="Build your trust profile with identity, document, and certification checks."
      >
        <LoadingState label="Loading verification" />
      </DashboardLayout>
    );
  }

  if (summaryQuery.isError && !requirementsQuery.data) {
    return (
      <DashboardLayout
        title="Worker verification"
        description="Build your trust profile with identity, document, and certification checks."
      >
        <ErrorState
          description="Unable to load verification status."
          onRetry={() => void summaryQuery.refetch()}
        />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Worker verification"
      description="Build your trust profile with identity, document, and certification checks."
    >
      <div className="space-y-6">
        <WorkerOnboardingBackLink />

        {summary ? (
          <>
            <WorkerVerificationOverview
              completedRequiredCount={completedRequiredCount}
              missingCount={missingCount}
              progress={progress}
              requiredCount={requiredCount}
              summary={summary}
            />
            <WorkerVerificationRoadmap steps={roadmapSteps} />
          </>
        ) : (
          <EmptyState
            title="Verification not started"
            description="Upload required documents, then review and submit your verification."
          />
        )}

        <WorkerIdentitySection
          consentRequired={Boolean(summary?.consentRequired)}
          hasSouthAfricanId={hasSouthAfricanId}
          isApplicationLocked={applicationLocked}
          passportNumber={profileQuery.data?.passportNumber}
          summary={summary}
        />

        {isTechnical && mandatoryMissing.length ? (
          <section className="rounded-md border border-amber-200 bg-amber-50 p-5 text-amber-950">
            <h2 className="font-semibold">Mandatory technical requirements</h2>
            <p className="mt-1 text-sm">
              Technical workers must complete capability and certification requirements before
              verification submission.
            </p>
            <div className="mt-4 flex flex-wrap gap-2">
              <Button asChild size="sm" variant="outline">
                <Link href="/worker/capability">Capability profile</Link>
              </Button>
              <Button asChild size="sm" variant="outline">
                <Link href="/worker/certifications">Certifications</Link>
              </Button>
            </div>
          </section>
        ) : null}

        <div id="worker-requirements" className="scroll-mt-24">
          <VerificationRequirementList
            requirements={requirements}
            title="Occupation-based requirements"
          />
        </div>

        <section className="rounded-md border bg-card p-5">
          <h2 className="text-base font-semibold">Manual document uploads</h2>
          <p className="mt-1 text-sm text-muted-foreground">
            Upload criminal clearance and worker documents through the existing secure document
            flow. Add professional certificates in the certification workspace.
          </p>
          <div className="mt-4 flex flex-wrap gap-2">
            <Button asChild>
              <Link href="/worker/documents">Manage documents</Link>
            </Button>
            <Button asChild variant="outline">
              <Link href="/worker/certifications">Manage certifications</Link>
            </Button>
          </div>
        </section>

        <div id="review-timeline" className="scroll-mt-24">
          <VerificationAuditTimeline events={auditQuery.data ?? []} />
        </div>
      </div>
    </DashboardLayout>
  );
}

function WorkerVerificationOverview({
  completedRequiredCount,
  missingCount,
  progress,
  requiredCount,
  summary
}: {
  completedRequiredCount: number;
  missingCount: number;
  progress: number;
  requiredCount: number;
  summary: VerificationSummary;
}) {
  return (
    <section className="overflow-hidden rounded-md border bg-card">
      <div className="grid gap-0 xl:grid-cols-[minmax(0,1fr)_360px]">
        <div className="min-w-0 p-5">
          <div className="flex flex-wrap items-center gap-2">
            <VerificationStatusBadge status={summary.status} />
            <span className="rounded-md border bg-background px-2.5 py-1 text-xs font-medium text-muted-foreground">
              Worker profile
            </span>
          </div>
          <h1 className="mt-4 text-2xl font-semibold tracking-normal">Worker trust profile</h1>
          <p className="mt-2 max-w-3xl text-sm leading-6 text-muted-foreground">
            {summary.rejectionReason ??
              summary.nextAction ??
              "Complete identity, document, and certification checks to improve hiring trust."}
          </p>

          <div className="mt-5 grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
            <WorkerSignalTile icon={ShieldCheck} label="Verification" status={summary.status} />
            <WorkerSignalTile icon={FileText} label="Missing checks" value={String(missingCount)} />
            <WorkerSignalTile
              icon={UploadCloud}
              label="Required items"
              value={`${completedRequiredCount} of ${requiredCount}`}
            />
            <div className="rounded-md border bg-background p-4">
              <div className="flex items-start justify-between gap-3">
                <div className="flex h-8 w-8 items-center justify-center rounded-md bg-primary/10 text-primary">
                  <BadgeCheck className="h-4 w-4" aria-hidden="true" />
                </div>
                <p className="text-2xl font-semibold leading-none">{progress}%</p>
              </div>
              <p className="mt-3 text-xs text-muted-foreground">Trust profile</p>
              <div className="mt-3 h-1.5 overflow-hidden rounded-full bg-muted">
                <div
                  className="h-full bg-primary transition-[width] duration-300"
                  style={{ width: `${progress}%` }}
                />
              </div>
            </div>
          </div>
        </div>

        <div className="border-t bg-muted/10 p-5 xl:border-l xl:border-t-0">
          <h2 className="text-sm font-semibold">Trust indicators</h2>
          {summary.trustIndicators.length ? (
            <div className="mt-3 flex flex-wrap gap-2">
              {summary.trustIndicators.map((indicator) => (
                <TrustBadge indicator={indicator} key={indicator.key} />
              ))}
            </div>
          ) : (
            <p className="mt-3 rounded-md border border-dashed bg-background p-4 text-sm text-muted-foreground">
              Trust indicators appear here as checks are reviewed.
            </p>
          )}
          <p className="mt-3 text-xs leading-5 text-muted-foreground">
            Indicators show reviewed profile signals. They do not imply guarantees.
          </p>
        </div>
      </div>
    </section>
  );
}

function WorkerVerificationRoadmap({ steps }: { steps: WorkerRoadmapStep[] }) {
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
              : "All required verification steps are complete."}
          </p>
        </div>
        <span className="inline-flex h-8 w-fit items-center rounded-md bg-background px-3 text-xs font-medium text-muted-foreground ring-1 ring-border">
          {completedCount}/{steps.length} steps complete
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

function WorkerIdentitySection({
  consentRequired,
  hasSouthAfricanId,
  isApplicationLocked,
  passportNumber,
  summary
}: {
  consentRequired: boolean;
  hasSouthAfricanId: boolean;
  isApplicationLocked: boolean;
  passportNumber?: string | null;
  summary?: VerificationSummary;
}) {
  const checks = getWorkerIdentityChecks({ hasSouthAfricanId, passportNumber, summary });
  const reviewComplete = getVerificationStatusMeta(summary?.status).tone === "success";
  const lockedLabel = reviewComplete ? "Reviewed" : "Submitted";

  return (
    <section className="scroll-mt-24 rounded-md border bg-card p-5" id="identity-verification">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
        <div className="flex items-start gap-2">
          <UserCheck className="mt-0.5 h-5 w-5 text-primary" aria-hidden="true" />
          <div>
            <h2 className="text-base font-semibold">
              {hasSouthAfricanId ? "SA ID and selfie verification" : "Passport verification"}
            </h2>
            <p className="mt-1 text-sm text-muted-foreground">
              {hasSouthAfricanId
                ? "SA ID, alive/death, liveness, and face match are tracked as one identity workflow."
                : passportNumber
                  ? `Passport ${maskValue(passportNumber)} with liveness, face match, and review checks.`
                  : "Passport upload, OCR, liveness, face match, and manual review are tracked here."}
            </p>
          </div>
        </div>
        {isApplicationLocked ? (
          <VerificationStatusBadge status={summary?.status} label={lockedLabel} />
        ) : consentRequired ? (
          <Button asChild type="button">
            <Link href="/worker/verification-submit">
              <ShieldCheck className="h-4 w-4" aria-hidden="true" />
              Continue to submit verification
            </Link>
          </Button>
        ) : (
          <Button asChild>
            <Link href="/worker/verification-submit">
              <ShieldCheck className="h-4 w-4" aria-hidden="true" />
              Open ID checks
            </Link>
          </Button>
        )}
      </div>

      <div className="mt-4 grid gap-3 [grid-template-columns:repeat(auto-fit,minmax(min(100%,190px),1fr))]">
        {checks.map((check) => (
          <div className="rounded-md border bg-background p-3" key={check.key}>
            <div className="flex items-start justify-between gap-2">
              <div className="min-w-0">
                <p className="text-sm font-medium">{check.label}</p>
                {check.rejectionReason ? (
                  <p className="mt-1 text-xs text-destructive">{check.rejectionReason}</p>
                ) : null}
              </div>
              <VerificationStatusBadge
                status={check.status ?? (isApplicationLocked ? summary?.status : "NotStarted")}
                label={
                  isApplicationLocked &&
                  getVerificationStatusMeta(check.status ?? "NotStarted").tone === "neutral"
                    ? lockedLabel
                    : undefined
                }
              />
            </div>
          </div>
        ))}
      </div>
    </section>
  );
}

function WorkerSignalTile({
  icon: Icon,
  label,
  status,
  value
}: {
  icon: ElementType;
  label: string;
  status?: VerificationStatus;
  value?: string;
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
        {status ? (
          <span
            className={cn(
              "h-2 w-2 rounded-full",
              meta.tone === "success"
                ? "bg-emerald-500"
                : meta.tone === "danger"
                  ? "bg-destructive"
                  : meta.tone === "warning" || meta.tone === "pending"
                    ? "bg-amber-500"
                    : "bg-muted-foreground"
            )}
          />
        ) : null}
      </div>
      <p className="mt-3 text-xs text-muted-foreground">{label}</p>
      <p className="mt-1 truncate text-sm font-semibold">{value ?? meta.label}</p>
    </div>
  );
}

function getWorkerIdentityChecks({
  hasSouthAfricanId,
  passportNumber,
  summary
}: {
  hasSouthAfricanId: boolean;
  passportNumber?: string | null;
  summary?: VerificationSummary;
}) {
  if (hasSouthAfricanId) {
    return [
      {
        key: "sa-id",
        label: "SA ID verification",
        status: summary?.saIdStatus ?? summary?.identityStatus
      },
      { key: "alive-death", label: "Alive/death status", status: summary?.aliveDeathStatus },
      { key: "passive-liveness", label: "Passive liveness", status: summary?.livenessStatus },
      {
        key: "face-match",
        label: "Face match",
        status: summary?.faceMatchStatus ?? summary?.selfieStatus
      }
    ];
  }

  return [
    { key: "passport-upload", label: "Passport upload", status: summary?.documentStatus },
    {
      key: "passport-ocr",
      label: passportNumber ? `Passport ${maskValue(passportNumber)}` : "Passport OCR",
      status: summary?.passportOcrStatus
    },
    { key: "passive-liveness", label: "Passive liveness", status: summary?.livenessStatus },
    {
      key: "face-match",
      label: "Face match",
      status: summary?.faceMatchStatus ?? summary?.selfieStatus
    },
    {
      key: "manual-review",
      label: "Manual review",
      status: summary?.identityStatus ?? summary?.passportStatus,
      rejectionReason: summary?.rejectionReason
    }
  ];
}

function isWorkerIdentityComplete(
  summary: VerificationSummary | undefined,
  hasSouthAfricanId: boolean
) {
  if (!summary) return false;

  const checks = getWorkerIdentityChecks({ hasSouthAfricanId, summary });
  return checks.every(
    (check) => getVerificationStatusMeta(check.status ?? "NotStarted").tone === "success"
  );
}

function isWorkerApplicationSubmittedOrReviewed(summary: VerificationSummary | undefined) {
  if (!summary) return false;

  const meta = getVerificationStatusMeta(summary.status);
  return meta.tone === "success" || meta.tone === "pending";
}

function maskValue(value: string) {
  if (value.length <= 4) return value;
  return `${"*".repeat(Math.max(value.length - 4, 0))}${value.slice(-4)}`;
}
