import Link from "next/link";
import { useMemo } from "react";
import {
  AlertTriangle,
  BadgeCheck,
  BriefcaseBusiness,
  CalendarDays,
  CheckCircle2,
  ClipboardCheck,
  Clock3,
  FileCheck2,
  LockKeyhole,
  MapPin,
  Phone,
  Star,
  UploadCloud,
  UserRound,
  Wrench,
  XCircle
} from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";
import { ErrorState } from "@/components/states/ErrorState";
import { Button } from "@/components/ui/button";
import { useGetMyWorkerReputationQuery } from "@/features/ratings/api/reputationApi";
import { useGetWorkerRequirementsQuery } from "@/features/workers/api/requirementsApi";
import { useGetWorkerCertificationsQuery } from "@/features/workers/api/technicalCapabilityApi";
import type { WorkerCertification } from "@/features/workers/types/technicalCapability.types";
import {
  useGetOccupationLookupsQuery,
  useGetWorkerAddressQuery,
  useGetWorkerDocumentsQuery,
  useGetWorkerOccupationsQuery,
  useGetWorkerOnboardingProgressQuery,
  useGetWorkerProfileQuery
} from "@/features/workers/api/workersApi";
import { WorkerOnboardingBackLink } from "@/features/workers/components/WorkerOnboardingBackLink";
import type {
  DocumentTypeValue,
  WorkerAddressRequest,
  WorkerDocument,
  WorkerOnboardingProgress,
  WorkerProfileRequest
} from "@/features/workers/types/worker.types";
import {
  buildOnboardingSteps,
  formatStatus,
  getNextIncompleteStep,
  getWorkerVerificationStatusLabel,
  isVerificationPaymentCompleted,
  isVerificationPaymentPending,
  normalizeOnboardingState
} from "@/features/workers/utils/onboardingProgress";
import { requiresReplacement } from "@/features/workers/utils/reviewStatus";
import { cn } from "@/lib/utils";

const documentTypeLabels: Record<string, string> = {
  "0": "Identity document",
  Identity: "Identity document",
  "1": "Passport",
  Passport: "Passport",
  "2": "Driver license",
  DriverLicense: "Driver license",
  "3": "Police clearance",
  PoliceClearance: "Police clearance",
  "4": "Proof of address",
  ProofOfAddress: "Proof of address",
  "5": "Qualification",
  Qualification: "Qualification",
  "6": "Vehicle registration",
  VehicleRegistration: "Vehicle registration",
  "7": "Operating license",
  OperatingLicense: "Operating license"
};

function getDocumentLabel(documentType: DocumentTypeValue) {
  return documentTypeLabels[String(documentType)] || String(documentType);
}

function getDocumentStatus(document: WorkerDocument) {
  const status = String(document.status);

  if (status === "2" || status === "Approved") {
    return { label: "Approved", tone: "approved", icon: CheckCircle2 };
  }

  if (status === "3" || status === "Rejected") {
    return { label: "Rejected", tone: "rejected", icon: XCircle };
  }

  if (status === "4" || status === "Expired") {
    return { label: "Expired", tone: "expired", icon: AlertTriangle };
  }

  if (status === "1" || status === "UnderReview" || status === "InReview") {
    return { label: "Pending Review", tone: "pending", icon: Clock3 };
  }

  return { label: "Uploaded", tone: "uploaded", icon: UploadCloud };
}

function getCertificationStatus(certification: WorkerCertification) {
  const status = String(certification.status);

  if (status === "Verified") {
    return { label: "Verified", tone: "approved", icon: CheckCircle2 };
  }

  if (status === "Rejected") {
    return { label: "Rejected", tone: "rejected", icon: XCircle };
  }

  if (status === "Expired") {
    return { label: "Expired", tone: "expired", icon: AlertTriangle };
  }

  if (status === "UnderReview") {
    return { label: "Pending Review", tone: "pending", icon: Clock3 };
  }

  return { label: "Uploaded", tone: "uploaded", icon: UploadCloud };
}

function isVerified(progress: WorkerOnboardingProgress) {
  if (!isVerificationPaymentCompleted(progress)) {
    return false;
  }

  const values = [progress.state, progress.workerStatus, progress.verificationStatus].map((value) =>
    String(value ?? "").toLowerCase()
  );
  return values.some((value) => value === "verified" || value === "3");
}

function formatDate(value?: string | null) {
  if (!value) {
    return "Not set";
  }

  return new Intl.DateTimeFormat("en-ZA", {
    year: "numeric",
    month: "short",
    day: "numeric"
  }).format(new Date(value));
}

function getEstimatedReviewMessage(progress: WorkerOnboardingProgress, rejectedCount: number) {
  if (isVerificationPaymentPending(progress)) {
    return "Complete the verification payment to submit your profile for review.";
  }

  if (isVerified(progress)) {
    return "Your verification is complete. Marketplace access is available.";
  }

  if (rejectedCount > 0) {
    return "Review is paused until rejected documents are re-uploaded.";
  }

  if (progress.submittedAt) {
    return "Most reviews are completed after the verification team checks your submitted documents.";
  }

  return "Submit your onboarding information to start verification review.";
}

function getWorkerDisplayName(profile?: WorkerProfileRequest) {
  const name = [profile?.firstName, profile?.lastName].filter(Boolean).join(" ").trim();
  return name || "Worker profile";
}

function getInitials(profile?: WorkerProfileRequest) {
  const initials = [profile?.firstName, profile?.lastName]
    .map((part) => part?.trim().charAt(0))
    .filter(Boolean)
    .join("")
    .slice(0, 2);

  return initials || "W";
}

function formatIdentityMethod(profile?: WorkerProfileRequest) {
  if (profile?.identityNumber) {
    return "SA ID captured";
  }

  if (profile?.passportNumber) {
    return "Passport captured";
  }

  return "Identity pending";
}

function formatLocation(address?: WorkerAddressRequest) {
  const parts = [address?.city, address?.province].filter(Boolean);
  return parts.length ? parts.join(", ") : address?.location || "Location pending";
}

function getOccupationNames(occupationIds: number[], lookups: Array<{ id: number; name: string }>) {
  const lookupMap = new Map(lookups.map((occupation) => [occupation.id, occupation.name]));
  const names = occupationIds.map((id) => lookupMap.get(id)).filter(Boolean) as string[];
  return names.length ? names : ["Occupation selection pending"];
}

function formatScore(value?: number) {
  return `${Math.round(value ?? 0)}%`;
}

function formatTrustScore(value?: number) {
  return value && value > 0 ? formatScore(value) : "Not hired yet";
}

function getDocumentCounts(documents: WorkerDocument[]) {
  return documents
    .filter((document) => document.isLatestAttempt !== false)
    .reduce(
      (counts, document) => {
        const status = getDocumentStatus(document).tone;
        counts.total += 1;
        if (status === "approved") counts.approved += 1;
        if (status === "pending" || status === "uploaded") counts.inReview += 1;
        if (status === "rejected" || status === "expired") counts.needsWork += 1;
        return counts;
      },
      { approved: 0, inReview: 0, needsWork: 0, total: 0 }
    );
}

function ProfileFact({
  icon: Icon,
  label,
  value
}: {
  icon: typeof UserRound;
  label: string;
  value: string;
}) {
  return (
    <div className="flex min-w-0 items-start gap-3 rounded-md bg-muted/30 p-3">
      <Icon className="mt-0.5 h-4 w-4 shrink-0 text-primary" aria-hidden="true" />
      <div className="min-w-0">
        <p className="text-xs font-medium uppercase text-muted-foreground">{label}</p>
        <p className="mt-1 truncate text-sm font-medium">{value}</p>
      </div>
    </div>
  );
}

function ReadinessRow({
  icon: Icon,
  label,
  value,
  tone = "neutral"
}: {
  icon: typeof CheckCircle2;
  label: string;
  value: string;
  tone?: "good" | "warn" | "neutral";
}) {
  return (
    <div className="flex items-center justify-between gap-3 rounded-md bg-muted/30 px-3 py-2">
      <span className="inline-flex min-w-0 items-center gap-2 text-sm font-medium">
        <Icon
          className={cn(
            "h-4 w-4 shrink-0",
            tone === "good" && "text-emerald-600",
            tone === "warn" && "text-amber-600",
            tone === "neutral" && "text-muted-foreground"
          )}
          aria-hidden="true"
        />
        <span className="truncate">{label}</span>
      </span>
      <span className="shrink-0 text-sm text-muted-foreground">{value}</span>
    </div>
  );
}

export default function WorkerVerificationStatusPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerVerificationStatusContent />
    </RequireAuth>
  );
}

function WorkerVerificationStatusContent() {
  const progressQuery = useGetWorkerOnboardingProgressQuery();
  const documentsQuery = useGetWorkerDocumentsQuery();
  const profileQuery = useGetWorkerProfileQuery();
  const addressQuery = useGetWorkerAddressQuery();
  const occupationsQuery = useGetWorkerOccupationsQuery();
  const occupationLookupsQuery = useGetOccupationLookupsQuery();
  const requirementsQuery = useGetWorkerRequirementsQuery();
  const certificationsQuery = useGetWorkerCertificationsQuery();
  const reputationQuery = useGetMyWorkerReputationQuery();
  const progress = progressQuery.data;
  const documents = useMemo(() => documentsQuery.data ?? [], [documentsQuery.data]);
  const profile = profileQuery.data;
  const address = addressQuery.data;
  const requirements = requirementsQuery.data;
  const certifications = certificationsQuery.data ?? [];
  const steps = progress ? buildOnboardingSteps(progress) : [];
  const nextStep = getNextIncompleteStep(steps);
  const replacementRequiredDocuments = documents.filter(requiresReplacement);
  const replacementRequiredCertifications = certifications.filter(requiresReplacement);
  const verified = progress ? isVerified(progress) : false;
  const paymentPending = progress ? isVerificationPaymentPending(progress) : false;
  const documentCounts = useMemo(() => getDocumentCounts(documents), [documents]);
  const completedStepCount = steps.filter((step) => step.isCompleted).length;
  const hasTrustScore = (reputationQuery.data?.trustScore ?? 0) > 0;
  const selectedOccupationNames = useMemo(
    () =>
      getOccupationNames(
        occupationsQuery.data?.occupationIds ?? requirements?.occupationIds ?? [],
        occupationLookupsQuery.data ?? []
      ),
    [occupationLookupsQuery.data, occupationsQuery.data?.occupationIds, requirements?.occupationIds]
  );
  const currentStatus = progress
    ? verified
      ? "Verified"
      : paymentPending
        ? getWorkerVerificationStatusLabel(progress)
        : formatStatus(
            progress.verificationStatus ??
              progress.workerStatus ??
              normalizeOnboardingState(progress.state)
          )
    : "Not started";
  const submittedLabel = progress
    ? paymentPending
      ? "Not submitted yet"
      : progress.submittedAt
        ? `Submitted ${formatDate(progress.submittedAt)}`
        : "Not submitted yet"
    : "Not submitted yet";

  return (
    <DashboardLayout
      title="Verification status"
      description="Track document review, next actions, and marketplace readiness."
    >
      {progressQuery.isLoading || documentsQuery.isLoading ? (
        <LoadingState label="Loading verification status" />
      ) : null}

      {progressQuery.isError ? (
        <ErrorState
          description="Unable to load verification status."
          onRetry={() => void progressQuery.refetch()}
        />
      ) : null}

      {!progressQuery.isError && documentsQuery.isError ? (
        <ErrorState
          description="Unable to load document review status."
          onRetry={() => void documentsQuery.refetch()}
        />
      ) : null}

      {progress && !documentsQuery.isError ? (
        <div className="space-y-6">
          <WorkerOnboardingBackLink />

          <section className="grid gap-4 lg:grid-cols-[1fr_20rem]">
            <div className="vettly-surface rounded-md border bg-card p-5">
              <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
                <div>
                  <h2 className="text-lg font-semibold">Current verification status</h2>
                  <p className="mt-2 text-sm text-muted-foreground">{submittedLabel}</p>
                </div>
                <span
                  className={cn(
                    "w-fit rounded-md px-3 py-1 text-sm font-medium",
                    verified ? "bg-emerald-50 text-emerald-700" : "bg-amber-50 text-amber-700"
                  )}
                >
                  {currentStatus}
                </span>
              </div>
              <p className="mt-5 rounded-md border bg-muted/30 p-4 text-sm text-muted-foreground">
                {getEstimatedReviewMessage(
                  progress,
                  replacementRequiredDocuments.length + replacementRequiredCertifications.length
                )}
              </p>
            </div>

            <div className="vettly-surface rounded-md border bg-card p-5">
              <div className="flex items-center gap-2">
                <LockKeyhole
                  className={cn("h-5 w-5", verified ? "text-primary" : "text-muted-foreground")}
                  aria-hidden="true"
                />
                <h2 className="font-semibold">Marketplace access</h2>
              </div>
              <p className="mt-2 text-sm text-muted-foreground">
                {verified
                  ? "Your verified profile can be discoverable in the marketplace."
                  : "Marketplace access is blocked until your verification is approved."}
              </p>
              <Button
                asChild
                className="mt-4 w-full"
                disabled={!verified}
                variant={verified ? "default" : "outline"}
              >
                <Link href={verified ? "/workers" : "/worker/verification-status"}>
                  {verified ? "Open marketplace" : "Locked until verified"}
                </Link>
              </Button>
            </div>
          </section>

          {nextStep && !verified ? (
            <section className="rounded-md border border-amber-200 bg-amber-50 p-5 text-amber-950">
              <h2 className="font-semibold">Next action</h2>
              <p className="mt-1 text-sm">{nextStep.missingReason}</p>
              {nextStep.actionHref && nextStep.actionHref !== "/worker/verification-status" ? (
                <Button asChild className="mt-4" size="sm" variant="outline">
                  <Link href={nextStep.actionHref}>{nextStep.actionLabel ?? "Continue"}</Link>
                </Button>
              ) : null}
            </section>
          ) : null}

          {!verified &&
          (replacementRequiredDocuments.length > 0 ||
            replacementRequiredCertifications.length > 0) ? (
            <section className="rounded-md border border-red-200 bg-red-50 p-5 text-red-950">
              <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
                <div>
                  <h2 className="font-semibold">Re-upload required</h2>
                  <p className="mt-1 text-sm">
                    Replace rejected or expired items so the verification team can continue
                    reviewing your profile.
                  </p>
                </div>
                <div className="flex flex-wrap gap-2">
                  {replacementRequiredDocuments.length > 0 ? (
                    <Button asChild size="sm" variant="outline">
                      <Link href="/worker/documents">Documents</Link>
                    </Button>
                  ) : null}
                  {replacementRequiredCertifications.length > 0 ? (
                    <Button asChild size="sm" variant="outline">
                      <Link href="/worker/certifications">Certifications</Link>
                    </Button>
                  ) : null}
                </div>
              </div>
              <div className="mt-4 grid gap-2 md:grid-cols-2">
                {replacementRequiredDocuments.map((document) => (
                  <div
                    className="rounded-md border border-red-200 bg-background/70 p-3 text-sm"
                    key={`document-${document.id}`}
                  >
                    <p className="font-medium">{getDocumentLabel(document.documentType)}</p>
                    <p className="mt-1 text-xs text-muted-foreground">
                      {document.rejectionReason || document.expiryNote || "Replacement required."}
                    </p>
                  </div>
                ))}
                {replacementRequiredCertifications.map((certification) => (
                  <div
                    className="rounded-md border border-red-200 bg-background/70 p-3 text-sm"
                    key={`certification-${certification.id}`}
                  >
                    <p className="font-medium">{certification.certificateName}</p>
                    <p className="mt-1 text-xs text-muted-foreground">
                      {certification.rejectionReason ||
                        certification.expiryNote ||
                        "Replacement required."}
                    </p>
                  </div>
                ))}
              </div>
            </section>
          ) : null}

          <section className="grid gap-4 xl:grid-cols-[1.25fr_0.75fr]">
            <div className="rounded-md border bg-card p-5">
              <div className="flex flex-col gap-5 lg:flex-row lg:items-start">
                <div className="flex min-w-0 flex-1 items-start gap-4">
                  <div className="flex h-14 w-14 shrink-0 items-center justify-center rounded-md bg-primary/10 text-lg font-semibold text-primary">
                    {getInitials(profile)}
                  </div>
                  <div className="min-w-0">
                    <p className="text-sm text-muted-foreground">Worker snapshot</p>
                    <h2 className="mt-1 truncate text-xl font-semibold">
                      {getWorkerDisplayName(profile)}
                    </h2>
                    <div className="mt-3 flex flex-wrap gap-2">
                      {selectedOccupationNames.slice(0, 3).map((occupation) => (
                        <span
                          className="rounded-md bg-slate-100 px-2.5 py-1 text-xs font-medium text-slate-700"
                          key={occupation}
                        >
                          {occupation}
                        </span>
                      ))}
                    </div>
                  </div>
                </div>
                <div
                  className={cn(
                    "w-fit rounded-md px-3 py-1 text-sm font-medium",
                    profile?.isAvailable
                      ? "bg-emerald-50 text-emerald-700"
                      : "bg-slate-100 text-slate-700"
                  )}
                >
                  {profile?.isAvailable ? "Available for work" : "Availability not open"}
                </div>
              </div>

              <div className="mt-5 grid gap-3 md:grid-cols-2 xl:grid-cols-4">
                <ProfileFact
                  icon={BriefcaseBusiness}
                  label="Experience"
                  value={`${profile?.yearsExperience ?? 0} years`}
                />
                <ProfileFact icon={MapPin} label="Location" value={formatLocation(address)} />
                <ProfileFact
                  icon={Phone}
                  label="Contact"
                  value={profile?.phoneNumber || "Phone pending"}
                />
                <ProfileFact
                  icon={UserRound}
                  label="Identity"
                  value={formatIdentityMethod(profile)}
                />
              </div>
            </div>

            <div className="rounded-md border bg-card p-5">
              <div className="flex items-center justify-between gap-3">
                <div>
                  <h2 className="font-semibold">Trust profile</h2>
                  <p className="mt-1 text-sm text-muted-foreground">
                    Signals employers will care about after approval.
                  </p>
                </div>
                <Star className="h-5 w-5 text-amber-500" aria-hidden="true" />
              </div>
              <div className="mt-4 grid grid-cols-3 gap-3">
                <div className="rounded-md bg-muted/30 p-3">
                  <p className="text-xs text-muted-foreground">Trust</p>
                  <p
                    className={cn(
                      "mt-1 font-semibold",
                      hasTrustScore ? "text-lg" : "text-sm italic text-muted-foreground"
                    )}
                  >
                    {formatTrustScore(reputationQuery.data?.trustScore)}
                  </p>
                </div>
                <div className="rounded-md bg-muted/30 p-3">
                  <p className="text-xs text-muted-foreground">Rating</p>
                  <p className="mt-1 text-lg font-semibold">
                    {(reputationQuery.data?.averageRating ?? 0).toFixed(1)}
                  </p>
                </div>
                <div className="rounded-md bg-muted/30 p-3">
                  <p className="text-xs text-muted-foreground">Reviews</p>
                  <p className="mt-1 text-lg font-semibold">
                    {reputationQuery.data?.totalRatings ?? 0}
                  </p>
                </div>
              </div>
              <p className="mt-4 text-sm text-muted-foreground">
                Reliability {formatScore(reputationQuery.data?.reliabilityScore)} · communication{" "}
                {formatScore(reputationQuery.data?.communicationScore)} · professionalism{" "}
                {formatScore(reputationQuery.data?.professionalismScore)}
              </p>
            </div>
          </section>

          <section className="grid gap-4 lg:grid-cols-3">
            <div className="rounded-md border bg-card p-5">
              <div className="flex items-center gap-2">
                <ClipboardCheck className="h-5 w-5 text-primary" aria-hidden="true" />
                <h2 className="font-semibold">Onboarding readiness</h2>
              </div>
              <div className="mt-4 space-y-2">
                <ReadinessRow
                  icon={CheckCircle2}
                  label="Completed steps"
                  tone={completedStepCount === steps.length ? "good" : "warn"}
                  value={`${completedStepCount}/${steps.length || 0}`}
                />
                <ReadinessRow
                  icon={BadgeCheck}
                  label="Profile completeness"
                  tone={(progress?.completionPercentage ?? 0) >= 100 ? "good" : "warn"}
                  value={`${progress?.completionPercentage ?? 0}%`}
                />
                <ReadinessRow
                  icon={CalendarDays}
                  label="Submitted"
                  tone={progress.submittedAt ? "good" : "warn"}
                  value={progress.submittedAt ? formatDate(progress.submittedAt) : "Pending"}
                />
              </div>
            </div>

            <div className="rounded-md border bg-card p-5">
              <div className="flex items-center gap-2">
                <FileCheck2 className="h-5 w-5 text-primary" aria-hidden="true" />
                <h2 className="font-semibold">Document health</h2>
              </div>
              <div className="mt-4 space-y-2">
                <ReadinessRow
                  icon={CheckCircle2}
                  label="Approved"
                  tone="good"
                  value={String(documentCounts.approved)}
                />
                <ReadinessRow
                  icon={Clock3}
                  label="In review"
                  tone="neutral"
                  value={String(documentCounts.inReview)}
                />
                <ReadinessRow
                  icon={AlertTriangle}
                  label="Needs attention"
                  tone={documentCounts.needsWork ? "warn" : "good"}
                  value={String(documentCounts.needsWork)}
                />
              </div>
            </div>

            <div className="rounded-md border bg-card p-5">
              <div className="flex items-center gap-2">
                <Wrench className="h-5 w-5 text-primary" aria-hidden="true" />
                <h2 className="font-semibold">Capability checks</h2>
              </div>
              <div className="mt-4 space-y-2">
                <ReadinessRow
                  icon={BriefcaseBusiness}
                  label="Selected occupations"
                  tone={
                    selectedOccupationNames[0] === "Occupation selection pending" ? "warn" : "good"
                  }
                  value={String(
                    selectedOccupationNames[0] === "Occupation selection pending"
                      ? 0
                      : selectedOccupationNames.length
                  )}
                />
                <ReadinessRow
                  icon={FileCheck2}
                  label="Certificates uploaded"
                  tone={certifications.length ? "good" : "neutral"}
                  value={String(certifications.length)}
                />
                <ReadinessRow
                  icon={AlertTriangle}
                  label="Missing mandatory"
                  tone={requirements?.missingMandatory.length ? "warn" : "good"}
                  value={String(requirements?.missingMandatory.length ?? 0)}
                />
              </div>
            </div>
          </section>

          <section className="rounded-md border bg-card p-5">
            <div>
              <div>
                <h2 className="font-semibold">Document and certificate review status</h2>
                <p className="mt-1 text-sm text-muted-foreground">
                  Review state, expiry dates, and rejection reasons for uploaded documents and
                  certificates.
                </p>
              </div>
            </div>

            {documents.length || certifications.length ? (
              <div className="mt-4 divide-y">
                {documents
                  .slice()
                  .sort(
                    (left, right) =>
                      new Date(right.submittedAt).getTime() - new Date(left.submittedAt).getTime()
                  )
                  .map((document) => {
                    const status = getDocumentStatus(document);
                    const StatusIcon = status.icon;
                    const isRejected = requiresReplacement(document);
                    const isHistory = document.isLatestAttempt === false;

                    return (
                      <div className="grid gap-3 py-4 lg:grid-cols-[1fr_auto]" key={document.id}>
                        <div className="min-w-0">
                          <p className="font-medium">{getDocumentLabel(document.documentType)}</p>
                          <p className="mt-1 truncate text-sm text-muted-foreground">
                            {document.fileName} · submitted {formatDate(document.submittedAt)} ·
                            expires {formatDate(document.expiresAt)}
                          </p>
                          {document.rejectionReason ? (
                            <p className="mt-2 rounded-md bg-red-50 p-2 text-sm text-red-700">
                              Rejection reason: {document.rejectionReason}
                            </p>
                          ) : null}
                          {document.expiryNote ? (
                            <p className="mt-2 rounded-md bg-amber-50 p-2 text-sm text-amber-800">
                              Expiry note: {document.expiryNote}
                            </p>
                          ) : null}
                        </div>
                        <div className="flex flex-wrap items-center gap-2 lg:justify-end">
                          {isHistory ? (
                            <span className="inline-flex items-center rounded-md bg-muted px-2 py-1 text-xs font-medium text-muted-foreground">
                              History
                            </span>
                          ) : null}
                          <span
                            className={cn(
                              "inline-flex items-center gap-1 rounded-md px-2 py-1 text-xs font-medium",
                              status.tone === "approved" && "bg-emerald-50 text-emerald-700",
                              status.tone === "pending" && "bg-amber-50 text-amber-700",
                              status.tone === "uploaded" && "bg-cyan-50 text-cyan-700",
                              (status.tone === "rejected" || status.tone === "expired") &&
                                "bg-red-50 text-red-700"
                            )}
                          >
                            <StatusIcon className="h-3.5 w-3.5" aria-hidden="true" />
                            {status.label}
                          </span>
                          {isRejected ? (
                            <Button asChild size="sm">
                              <Link
                                href={`/worker/documents?documentType=${encodeURIComponent(String(document.documentType))}`}
                              >
                                Re-upload
                              </Link>
                            </Button>
                          ) : null}
                        </div>
                      </div>
                    );
                  })}
                {certifications
                  .slice()
                  .sort(
                    (left, right) =>
                      new Date(right.uploadedAt).getTime() - new Date(left.uploadedAt).getTime()
                  )
                  .map((certification) => {
                    const status = getCertificationStatus(certification);
                    const StatusIcon = status.icon;
                    const isRejected = requiresReplacement(certification);
                    const isHistory = certification.isLatestAttempt === false;

                    return (
                      <div
                        className="grid gap-3 py-4 lg:grid-cols-[1fr_auto]"
                        key={`certification-${certification.id}`}
                      >
                        <div className="min-w-0">
                          <p className="font-medium">{certification.certificateName}</p>
                          <p className="mt-1 truncate text-sm text-muted-foreground">
                            {certification.fileName} - uploaded{" "}
                            {formatDate(certification.uploadedAt)} - expires{" "}
                            {formatDate(certification.expiryDate)}
                          </p>
                          {certification.issuingAuthority ? (
                            <p className="mt-1 text-sm text-muted-foreground">
                              {certification.issuingAuthority}
                            </p>
                          ) : null}
                          {certification.rejectionReason ? (
                            <p className="mt-2 rounded-md bg-red-50 p-2 text-sm text-red-700">
                              Rejection reason: {certification.rejectionReason}
                            </p>
                          ) : null}
                          {certification.expiryNote ? (
                            <p className="mt-2 rounded-md bg-amber-50 p-2 text-sm text-amber-800">
                              Expiry note: {certification.expiryNote}
                            </p>
                          ) : null}
                        </div>
                        <div className="flex flex-wrap items-center gap-2 lg:justify-end">
                          {isHistory ? (
                            <span className="inline-flex items-center rounded-md bg-muted px-2 py-1 text-xs font-medium text-muted-foreground">
                              History
                            </span>
                          ) : null}
                          <span
                            className={cn(
                              "inline-flex items-center gap-1 rounded-md px-2 py-1 text-xs font-medium",
                              status.tone === "approved" && "bg-emerald-50 text-emerald-700",
                              status.tone === "pending" && "bg-amber-50 text-amber-700",
                              status.tone === "uploaded" && "bg-cyan-50 text-cyan-700",
                              (status.tone === "rejected" || status.tone === "expired") &&
                                "bg-red-50 text-red-700"
                            )}
                          >
                            <StatusIcon className="h-3.5 w-3.5" aria-hidden="true" />
                            {status.label}
                          </span>
                          {isRejected ? (
                            <Button asChild size="sm">
                              <Link href="/worker/certifications">Replace certificate</Link>
                            </Button>
                          ) : null}
                        </div>
                      </div>
                    );
                  })}
              </div>
            ) : (
              <p className="mt-4 rounded-md border bg-muted/30 p-4 text-sm text-muted-foreground">
                No documents or certificates have been uploaded yet.
              </p>
            )}
          </section>

          <div className="flex justify-end">
            <Button asChild variant="outline">
              <Link href="/worker/onboarding">Back to onboarding</Link>
            </Button>
          </div>
        </div>
      ) : null}
    </DashboardLayout>
  );
}
