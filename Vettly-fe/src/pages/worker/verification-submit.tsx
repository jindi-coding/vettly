import Link from "next/link";
import { useRouter } from "next/router";
import { useMemo, useState } from "react";
import {
  AlertTriangle,
  ArrowRight,
  Award,
  BadgeCheck,
  Briefcase,
  CheckCircle2,
  Clock3,
  ClipboardCheck,
  CreditCard,
  Edit2,
  FileText,
  Fingerprint,
  Layers,
  MapPin,
  MinusCircle,
  Send,
  Shield,
  UploadCloud,
  User,
  XCircle
} from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  isDeceasedLifeStatus,
  isIdentityVerificationAcceptableStatus,
  WorkerIdentityVerificationForm
} from "@/features/verification/components/WorkerIdentityVerificationForm";
import { VerificationConsentCard } from "@/features/verification/components/verificationUi";
import {
  useAcceptVerificationConsentMutation,
  useGetMyVerificationSummaryQuery
} from "@/features/verification/api/verificationApi";
import {
  useGetWorkerOnboardingProgressQuery,
  useSubmitWorkerOnboardingMutation,
  useGetWorkerProfileQuery,
  useGetWorkerAddressQuery,
  useGetWorkerOccupationsQuery,
  useGetOccupationLookupsQuery,
  useGetWorkerDocumentsQuery,
  useGetCountryLookupsQuery,
  useGetWorkerRequiredInformationQuery
} from "@/features/workers/api/workersApi";
import {
  useGetWorkerCertificationsQuery,
  useGetTechCapabilityProfileQuery
} from "@/features/workers/api/technicalCapabilityApi";
import { WorkerOnboardingBackLink } from "@/features/workers/components/WorkerOnboardingBackLink";
import { useGetWorkerRequirementsQuery } from "@/features/workers/api/requirementsApi";
import {
  getGeneralCapabilityFields,
  toOccupationSlug
} from "@/features/workers/config/generalCapabilityConfig";
import type {
  WorkerOnboardingStepProgress,
  WorkerDocument,
  DocumentTypeValue
} from "@/features/workers/types/worker.types";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import {
  buildOnboardingSteps,
  formatStatus,
  isVerificationPaymentCompleted,
  normalizeOnboardingState
} from "@/features/workers/utils/onboardingProgress";
import {
  areCertificationsComplete,
  areCertificationsRequired
} from "@/features/workers/utils/certificationRequirements";
import { cn } from "@/lib/utils";

// ── constants ────────────────────────────────────────────────────────────────

const preSubmissionSteps = new Set([
  "profile",
  "address",
  "occupations",
  "documents",
  "capability",
  "certifications"
]);

const VERIFICATION_CONSENT_TYPE = "VerificationConsent";
const VERIFICATION_TERMS_VERSION = "verification-consent-v1";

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

// ── helpers ───────────────────────────────────────────────────────────────────

function getBlockingSteps(steps: WorkerOnboardingStepProgress[]) {
  return steps.filter((s) => preSubmissionSteps.has(s.step) && s.isRequired && !s.isCompleted);
}

function getDocumentTypeLabel(documentType: DocumentTypeValue) {
  return documentTypeLabels[String(documentType)] ?? String(documentType);
}

function getDocumentStatus(doc: WorkerDocument) {
  const s = String(doc.status);
  if (s === "2" || s === "Approved")
    return { label: "Approved", color: "text-teal-600 bg-teal-50", icon: CheckCircle2 };
  if (s === "3" || s === "Rejected")
    return { label: "Rejected", color: "text-red-600 bg-red-50", icon: XCircle };
  if (s === "4" || s === "Expired")
    return { label: "Expired", color: "text-amber-700 bg-amber-50", icon: AlertTriangle };
  if (s === "1" || s === "UnderReview" || s === "InReview")
    return { label: "Pending review", color: "text-blue-700 bg-blue-50", icon: Clock3 };
  return { label: "Uploaded", color: "text-muted-foreground bg-muted/40", icon: UploadCloud };
}

function formatDate(value?: string | null) {
  if (!value) return null;
  return new Intl.DateTimeFormat("en-ZA", {
    year: "numeric",
    month: "short",
    day: "numeric"
  }).format(new Date(value));
}

function getCertificationStatus(status: string) {
  if (status === "Verified")
    return { label: "Verified", color: "text-teal-600 bg-teal-50", icon: CheckCircle2 };
  if (status === "Rejected")
    return { label: "Rejected", color: "text-red-600 bg-red-50", icon: XCircle };
  if (status === "Expired")
    return { label: "Expired", color: "text-amber-700 bg-amber-50", icon: AlertTriangle };
  if (status === "UnderReview")
    return { label: "Pending review", color: "text-blue-700 bg-blue-50", icon: Clock3 };
  return { label: "Uploaded", color: "text-muted-foreground bg-muted/40", icon: UploadCloud };
}

function formatExperienceLevel(level: string) {
  const levels: Record<string, string> = {
    junior: "Junior",
    intermediate: "Intermediate",
    senior: "Senior",
    masterArtisan: "Master Artisan"
  };
  return levels[level] ?? level;
}

function formatSlug(slug: string) {
  return slug.charAt(0).toUpperCase() + slug.slice(1);
}

// ── sub-components ─────────────────────────────────────────────────────────────

function SectionCard({
  icon: Icon,
  title,
  id,
  editHref,
  isComplete,
  notRequired,
  children
}: {
  icon: React.ElementType;
  title: string;
  id?: string;
  editHref: string;
  isComplete: boolean;
  notRequired?: boolean;
  children: React.ReactNode;
}) {
  return (
    <div className="scroll-mt-24 rounded-lg border bg-card shadow-sm" id={id}>
      <div className="flex items-center justify-between border-b px-5 py-4">
        <div className="flex items-center gap-2">
          <Icon className="h-4 w-4 text-primary" aria-hidden="true" />
          <h3 className="font-semibold">{title}</h3>
        </div>
        <div className="flex items-center gap-3">
          {notRequired ? (
            <span className="flex items-center gap-1 text-xs font-medium text-muted-foreground">
              <MinusCircle className="h-3.5 w-3.5" aria-hidden="true" />
              Not required
            </span>
          ) : isComplete ? (
            <span className="flex items-center gap-1 text-xs font-medium text-teal-600">
              <CheckCircle2 className="h-3.5 w-3.5" aria-hidden="true" />
              Complete
            </span>
          ) : (
            <span className="flex items-center gap-1 text-xs font-medium text-amber-700">
              <AlertTriangle className="h-3.5 w-3.5" aria-hidden="true" />
              Incomplete
            </span>
          )}
          <Button
            asChild
            size="sm"
            variant="ghost"
            className="h-7 gap-1 px-2 text-xs text-muted-foreground"
          >
            <Link href={editHref}>
              <Edit2 className="h-3 w-3" aria-hidden="true" />
              Edit
            </Link>
          </Button>
        </div>
      </div>
      <div className="px-5 py-4">{children}</div>
    </div>
  );
}

function DataRow({ label, value }: { label: string; value: React.ReactNode }) {
  return (
    <div className="flex flex-col gap-0.5 sm:flex-row sm:gap-4">
      <dt className="w-40 shrink-0 text-sm text-muted-foreground">{label}</dt>
      <dd className="text-sm font-medium">
        {value ?? <span className="italic text-muted-foreground/60">Not provided</span>}
      </dd>
    </div>
  );
}

function ActionFlow({
  steps
}: {
  steps: {
    title: string;
    description: string;
    href: string;
    actionLabel: string;
    icon: React.ElementType;
    isActive: boolean;
    isComplete: boolean;
  }[];
}) {
  return (
    <section className="rounded-lg border bg-card p-5 shadow-sm">
      <div>
        <h2 className="text-base font-semibold">Complete these steps in order</h2>
        <p className="text-sm text-muted-foreground">
          The highlighted step is the action to do next.
        </p>
      </div>
      <ol className="mt-4 grid gap-3 md:grid-cols-4">
        {steps.map((step, index) => {
          const Icon = step.icon;

          return (
            <li
              key={step.title}
              className={cn(
                "flex min-h-40 flex-col justify-between rounded-md border p-4 transition-colors",
                step.isActive
                  ? "border-primary bg-primary/5 ring-2 ring-primary/20"
                  : step.isComplete
                    ? "border-emerald-200 bg-emerald-50/50"
                    : "bg-background"
              )}
            >
              <div>
                <div className="flex items-start justify-between gap-3">
                  <div
                    className={cn(
                      "flex h-9 w-9 items-center justify-center rounded-md",
                      step.isActive
                        ? "bg-primary text-primary-foreground"
                        : step.isComplete
                          ? "bg-emerald-100 text-emerald-700"
                          : "bg-muted text-muted-foreground"
                    )}
                  >
                    {step.isComplete ? (
                      <CheckCircle2 className="h-5 w-5" aria-hidden="true" />
                    ) : (
                      <Icon className="h-5 w-5" aria-hidden="true" />
                    )}
                  </div>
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
                <h3 className="mt-3 text-sm font-semibold">{step.title}</h3>
                <p className="mt-1 text-sm text-muted-foreground">{step.description}</p>
              </div>
              <Button
                asChild
                className={cn("mt-4 w-full", !step.isActive && "text-muted-foreground")}
                size="sm"
                variant={step.isActive ? "default" : "outline"}
              >
                <Link href={step.href}>{step.actionLabel}</Link>
              </Button>
            </li>
          );
        })}
      </ol>
    </section>
  );
}

// ── page ──────────────────────────────────────────────────────────────────────

export default function WorkerVerificationSubmitPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerVerificationSubmitContent />
    </RequireAuth>
  );
}

function WorkerVerificationSubmitContent() {
  const router = useRouter();
  const { showToast } = useToast();

  const { data, isLoading, isFetching, isError, refetch } = useGetWorkerOnboardingProgressQuery();
  const { data: profile } = useGetWorkerProfileQuery();
  const { data: address } = useGetWorkerAddressQuery();
  const { data: occupationSelection } = useGetWorkerOccupationsQuery();
  const { data: occupationLookups = [] } = useGetOccupationLookupsQuery();
  const { data: documents = [] } = useGetWorkerDocumentsQuery();
  const { data: countries = [] } = useGetCountryLookupsQuery();
  const { data: requiredInformation } = useGetWorkerRequiredInformationQuery();
  const { data: certifications = [] } = useGetWorkerCertificationsQuery();
  const { data: capabilityProfile } = useGetTechCapabilityProfileQuery();
  const { data: requirements } = useGetWorkerRequirementsQuery();
  const verificationSummaryQuery = useGetMyVerificationSummaryQuery({ subjectType: "Worker" });

  const [submitWorkerOnboarding, { isLoading: isSubmitting }] = useSubmitWorkerOnboardingMutation();
  const [acceptConsent, acceptConsentState] = useAcceptVerificationConsentMutation();
  const [isConfirmed, setIsConfirmed] = useState(false);
  const [termsAccepted, setTermsAccepted] = useState(false);
  const [identityStatus, setIdentityStatus] = useState<string | null>(null);
  const [faceMatchStatus, setFaceMatchStatus] = useState<string | null>(null);
  const [lifeStatus, setLifeStatus] = useState<string | null>(null);
  const [apiErrors, setApiErrors] = useState<string[]>([]);

  const selectedOccupations = useMemo(() => {
    const ids = new Set(occupationSelection?.occupationIds ?? []);
    return occupationLookups.filter((o) => ids.has(o.id));
  }, [occupationSelection, occupationLookups]);
  const occupationNameBySlug = useMemo(
    () =>
      new Map(
        selectedOccupations.map((occupation) => [
          toOccupationSlug(occupation.name),
          occupation.name
        ])
      ),
    [selectedOccupations]
  );

  const nationalityName = useMemo(() => {
    if (!profile?.nationalityId) return null;
    return countries.find((c) => c.id === profile.nationalityId)?.name ?? null;
  }, [profile, countries]);

  const capabilityProfileEntries = useMemo(
    () => Object.entries(capabilityProfile?.profiles ?? {}),
    [capabilityProfile]
  );

  const certsRequired = useMemo(() => areCertificationsRequired(requirements), [requirements]);

  const certificationsComplete = areCertificationsComplete({
    requirements
  });

  const capabilityRequired = useMemo(() => {
    if (!requirements) return false;
    return (
      requirements.missingMandatory.some((item) =>
        item.toLowerCase().includes("capability profile")
      ) ||
      requirements.mandatoryRequirements.some((req) => req.requirementType === "CapabilityProfile")
    );
  }, [requirements]);

  const capabilityComplete = capabilityProfileEntries.length > 0;

  const steps = useMemo(
    () =>
      data
        ? buildOnboardingSteps(data, {
            capabilityComplete,
            capabilityRequired,
            certificationsComplete,
            certificationsRequired: certsRequired
          })
        : [],
    [capabilityComplete, capabilityRequired, certificationsComplete, certsRequired, data]
  );
  const blockingSteps = useMemo(() => getBlockingSteps(steps), [steps]);
  const stepMap = useMemo(() => Object.fromEntries(steps.map((s) => [s.step, s])), [steps]);
  const paymentComplete = data ? isVerificationPaymentCompleted(data) : false;
  const currentIdentityStatus =
    identityStatus ??
    verificationSummaryQuery.data?.saIdStatus ??
    verificationSummaryQuery.data?.identityStatus ??
    null;
  const currentFaceMatchStatus =
    faceMatchStatus ??
    verificationSummaryQuery.data?.faceMatchStatus ??
    verificationSummaryQuery.data?.selfieStatus ??
    null;
  const identityReady = isIdentityVerificationAcceptableStatus(currentIdentityStatus);
  const faceMatchReady = isIdentityVerificationAcceptableStatus(currentFaceMatchStatus);
  const isDeceased = isDeceasedLifeStatus(lifeStatus);
  const consentComplete = verificationSummaryQuery.data
    ? !verificationSummaryQuery.data.consentRequired
    : false;
  const canSubmit =
    consentComplete &&
    blockingSteps.length === 0 &&
    paymentComplete &&
    identityReady &&
    faceMatchReady &&
    !isDeceased;
  const readinessLabel = canSubmit
    ? "Ready to submit"
    : isDeceased
      ? "Verification blocked"
      : !consentComplete
        ? "Consent required"
        : blockingSteps.length > 0
          ? "Requirements missing"
          : !paymentComplete
            ? "Payment required"
            : !identityReady
              ? "ID verification required"
              : !faceMatchReady
                ? "Selfie match required"
                : "Requirements missing";
  const contentComplete = blockingSteps.length === 0;
  const activeContentStep = !contentComplete;
  const activePaymentStep = contentComplete && !paymentComplete;
  const activeIdentityStep =
    contentComplete && paymentComplete && consentComplete && (!identityReady || !faceMatchReady);
  const activeSubmitStep =
    contentComplete && paymentComplete && consentComplete && identityReady && faceMatchReady;
  const firstBlockingStep = blockingSteps[0];
  const actionFlowSteps = [
    {
      title: "Content",
      description: contentComplete
        ? "Profile, documents, capability, and certificates are ready."
        : "Finish the missing profile sections before payment and ID verification.",
      href: contentComplete
        ? "#content-review"
        : (firstBlockingStep?.actionHref ?? "#content-review"),
      actionLabel: contentComplete
        ? "Review content"
        : (firstBlockingStep?.actionLabel ?? "Finish content"),
      icon: ClipboardCheck,
      isActive: activeContentStep,
      isComplete: contentComplete
    },
    {
      title: "Payment",
      description: paymentComplete
        ? "Verification payment is confirmed."
        : "Pay the verification fee before starting the ID check.",
      href: "/worker/payment",
      actionLabel: paymentComplete ? "Review payment" : "Complete payment",
      icon: CreditCard,
      isActive: activePaymentStep,
      isComplete: paymentComplete
    },
    {
      title: "ID verification",
      description:
        identityReady && faceMatchReady
          ? "ID and selfie match are complete."
          : !consentComplete
            ? "Accept verification consent before starting the ID check."
            : "Confirm your ID number and selfie match after payment.",
      href: "#identity-verification",
      actionLabel: identityReady && faceMatchReady ? "Review ID check" : "Start ID check",
      icon: Fingerprint,
      isActive: activeIdentityStep,
      isComplete: identityReady && faceMatchReady
    },
    {
      title: "Submit",
      description: canSubmit
        ? "Accept the terms, confirm your details, and send for review."
        : "This unlocks once content, payment, and ID verification are done.",
      href: "#confirm-submission",
      actionLabel: canSubmit ? "Submit profile" : "Locked",
      icon: Send,
      isActive: activeSubmitStep,
      isComplete: false
    }
  ];
  const state = normalizeOnboardingState(data?.state ?? "draft");
  const handleAcceptConsent = async () => {
    const subjectId = Number(verificationSummaryQuery.data?.subjectId ?? 0);

    if (!Number.isFinite(subjectId) || subjectId <= 0) {
      showToast({
        title: "Consent unavailable",
        description: "Your worker profile is not ready for verification consent.",
        variant: "error"
      });
      return;
    }

    try {
      await acceptConsent({
        subjectType: "Worker",
        subjectId,
        verificationType: "Identity",
        consentType: VERIFICATION_CONSENT_TYPE,
        termsVersion: VERIFICATION_TERMS_VERSION
      }).unwrap();
      await verificationSummaryQuery.refetch();
      showToast({
        title: "Consent saved",
        description: "You can now complete identity verification and submit your profile.",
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
  const handleSubmit = async () => {
    if (!canSubmit || !isConfirmed || !termsAccepted) return;
    try {
      setApiErrors([]);
      await submitWorkerOnboarding().unwrap();
      await refetch().unwrap();
      showToast({
        title: "Verification submitted",
        description: "Your onboarding information has been sent for verification.",
        variant: "success"
      });
      await router.push("/worker/verification-status");
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  if (isLoading || isFetching) {
    return (
      <DashboardLayout
        title="Submit verification"
        description="Review your information before submitting."
      >
        <LoadingState label="Loading verification summary" />
      </DashboardLayout>
    );
  }

  if (isError || !data) {
    return (
      <DashboardLayout
        title="Submit verification"
        description="Review your information before submitting."
      >
        <ErrorState
          description="Unable to load onboarding progress."
          onRetry={() => void refetch()}
        />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Submit verification"
      description="Review your captured information before submitting for verification."
    >
      <div className="mx-auto max-w-3xl space-y-5">
        <WorkerOnboardingBackLink />

        {apiErrors.length ? (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
            {apiErrors.map((msg) => (
              <p key={msg}>{msg}</p>
            ))}
          </div>
        ) : null}

        {/* ── Completion banner ─────────────────────────────────── */}
        <div className="flex items-center justify-between rounded-lg border bg-card px-5 py-4 shadow-sm">
          <div className="flex items-center gap-2">
            <ClipboardCheck className="h-5 w-5 text-primary" aria-hidden="true" />
            <div>
              <p className="font-semibold">Onboarding summary</p>
              <p className="text-sm text-muted-foreground">
                {data.completionPercentage}% complete · {formatStatus(state)}
              </p>
            </div>
          </div>
          <span
            className={cn(
              "rounded-md px-3 py-1 text-sm font-medium",
              canSubmit ? "bg-primary/10 text-primary" : "bg-amber-50 text-amber-700"
            )}
          >
            {readinessLabel}
          </span>
        </div>
        <ActionFlow steps={actionFlowSteps} />
        {!paymentComplete ? (
          <div className="rounded-lg border border-amber-200 bg-amber-50 p-5 text-amber-950">
            <div className="flex items-center gap-2">
              <AlertTriangle className="h-4 w-4 shrink-0" aria-hidden="true" />
              <h3 className="font-semibold">Payment required before submission</h3>
            </div>
            <p className="mt-2 text-sm">
              Complete your verification payment before confirming your identity and submitting your
              profile for review.
            </p>
            <Button asChild className="mt-4" size="sm" variant="outline">
              <Link href="/worker/payment">Complete payment</Link>
            </Button>
          </div>
        ) : null}
        {!consentComplete ? (
          <div className="scroll-mt-24" id="verification-consent">
            <VerificationConsentCard
              accepted={false}
              isSaving={acceptConsentState.isLoading}
              onAccept={() => void handleAcceptConsent()}
            />
          </div>
        ) : null}
        {/* ── Profile Info ──────────────────────────────────────── */}
        <SectionCard
          icon={User}
          title="Profile Info"
          id="content-review"
          editHref="/worker/profile"
          isComplete={stepMap["profile"]?.isCompleted ?? false}
        >
          <dl className="space-y-3">
            <DataRow
              label="Full name"
              value={profile ? `${profile.firstName} ${profile.lastName}`.trim() || null : null}
            />
            <DataRow label="Nationality" value={nationalityName} />
            <DataRow label="ID number" value={profile?.identityNumber || null} />
            <DataRow label="Passport number" value={profile?.passportNumber || null} />
            <DataRow
              label="Years experience"
              value={
                profile?.yearsExperience != null
                  ? `${profile.yearsExperience} year${profile.yearsExperience === 1 ? "" : "s"}`
                  : null
              }
            />
            <DataRow
              label="Availability"
              value={
                profile?.isAvailable != null ? (
                  <span
                    className={cn(
                      "inline-flex items-center gap-1 text-sm font-medium",
                      profile.isAvailable ? "text-teal-600" : "text-muted-foreground"
                    )}
                  >
                    <span
                      className={cn(
                        "h-1.5 w-1.5 rounded-full",
                        profile.isAvailable ? "bg-teal-500" : "bg-muted-foreground/40"
                      )}
                    />
                    {profile.isAvailable ? "Available for work" : "Not available"}
                  </span>
                ) : null
              }
            />
          </dl>
        </SectionCard>

        <WorkerIdentityVerificationForm
          id="identity-verification"
          profileId={data.profileId}
          initialIdNumber={requiredInformation?.identityNumber || profile?.identityNumber}
          existingStatus={verificationSummaryQuery.data?.identityStatus}
          existingSaIdStatus={verificationSummaryQuery.data?.saIdStatus}
          existingAliveDeathStatus={verificationSummaryQuery.data?.aliveDeathStatus}
          existingFaceMatchStatus={
            verificationSummaryQuery.data?.faceMatchStatus ??
            verificationSummaryQuery.data?.selfieStatus
          }
          disabled={!paymentComplete || !consentComplete}
          disabledReason={
            !paymentComplete
              ? "Complete payment before confirming your identity."
              : "Accept verification consent before confirming your identity."
          }
          className={cn("scroll-mt-24", activeIdentityStep && "border-primary bg-background")}
          onStatusChange={setIdentityStatus}
          onFaceMatchStatusChange={setFaceMatchStatus}
          onLifeStatusChange={setLifeStatus}
          onRefreshStatus={() => verificationSummaryQuery.refetch()}
          isRefreshingStatus={verificationSummaryQuery.isFetching}
        />

        {/* ── Address ───────────────────────────────────────────── */}
        <SectionCard
          icon={MapPin}
          title="Address"
          editHref="/worker/address"
          isComplete={stepMap["address"]?.isCompleted ?? false}
        >
          {address?.location ? (
            <dl className="space-y-3">
              <DataRow label="Full address" value={address.location} />
              <DataRow label="City" value={address.city || null} />
              <DataRow label="Province" value={address.province || null} />
            </dl>
          ) : (
            <p className="text-sm italic text-muted-foreground">No address captured yet.</p>
          )}
        </SectionCard>

        {/* ── Occupations ───────────────────────────────────────── */}
        <SectionCard
          icon={Briefcase}
          title="Occupations"
          editHref="/worker/occupations"
          isComplete={stepMap["occupations"]?.isCompleted ?? false}
        >
          {selectedOccupations.length > 0 ? (
            <ul className="space-y-2">
              {selectedOccupations.map((occ) => (
                <li key={occ.id} className="flex items-center gap-2">
                  <BadgeCheck className="h-4 w-4 shrink-0 text-primary" aria-hidden="true" />
                  <span className="text-sm font-medium">{occ.name}</span>
                  {occ.categoryName ? (
                    <span className="text-xs text-muted-foreground">· {occ.categoryName}</span>
                  ) : null}
                </li>
              ))}
            </ul>
          ) : (
            <p className="text-sm italic text-muted-foreground">No occupations selected yet.</p>
          )}
        </SectionCard>

        {/* ── Documents ─────────────────────────────────────────── */}
        <SectionCard
          icon={FileText}
          title="Documents"
          editHref="/worker/documents"
          isComplete={stepMap["documents"]?.isCompleted ?? false}
        >
          {documents.length > 0 ? (
            <ul className="divide-y">
              {documents.map((doc) => {
                const {
                  label: statusLabel,
                  color: statusColor,
                  icon: StatusIcon
                } = getDocumentStatus(doc);
                return (
                  <li
                    key={doc.id}
                    className="flex items-start justify-between gap-4 py-3 first:pt-0 last:pb-0"
                  >
                    <div className="min-w-0 flex-1">
                      <p className="truncate text-sm font-medium">
                        {getDocumentTypeLabel(doc.documentType)}
                      </p>
                      <p className="truncate text-xs text-muted-foreground">{doc.fileName}</p>
                      {doc.expiresAt ? (
                        <p className="mt-0.5 text-xs text-muted-foreground">
                          Expires {formatDate(doc.expiresAt)}
                        </p>
                      ) : null}
                    </div>
                    <span
                      className={cn(
                        "inline-flex shrink-0 items-center gap-1 rounded px-2 py-0.5 text-xs font-medium",
                        statusColor
                      )}
                    >
                      <StatusIcon className="h-3 w-3" aria-hidden="true" />
                      {statusLabel}
                    </span>
                  </li>
                );
              })}
            </ul>
          ) : (
            <p className="text-sm italic text-muted-foreground">No documents uploaded yet.</p>
          )}
        </SectionCard>

        {/* ── Certifications ────────────────────────────────────── */}
        <SectionCard
          icon={Award}
          title="Certifications"
          editHref="/worker/certifications"
          isComplete={certificationsComplete}
          notRequired={!certsRequired && certifications.length === 0}
        >
          {certifications.length > 0 ? (
            <ul className="divide-y">
              {certifications.map((cert) => {
                const {
                  label: statusLabel,
                  color: statusColor,
                  icon: StatusIcon
                } = getCertificationStatus(cert.status);
                return (
                  <li
                    key={cert.id}
                    className="flex items-start justify-between gap-4 py-3 first:pt-0 last:pb-0"
                  >
                    <div className="min-w-0 flex-1">
                      <p className="truncate text-sm font-medium">{cert.certificateName}</p>
                      <p className="truncate text-xs text-muted-foreground">{cert.fileName}</p>
                      {cert.expiryDate ? (
                        <p className="mt-0.5 text-xs text-muted-foreground">
                          Expires {formatDate(cert.expiryDate)}
                        </p>
                      ) : null}
                    </div>
                    <span
                      className={cn(
                        "inline-flex shrink-0 items-center gap-1 rounded px-2 py-0.5 text-xs font-medium",
                        statusColor
                      )}
                    >
                      <StatusIcon className="h-3 w-3" aria-hidden="true" />
                      {statusLabel}
                    </span>
                  </li>
                );
              })}
            </ul>
          ) : (
            <p className="text-sm italic text-muted-foreground">No certifications uploaded yet.</p>
          )}
        </SectionCard>

        {/* ── Capabilities ──────────────────────────────────────── */}
        <SectionCard
          icon={Layers}
          title="Capabilities"
          editHref="/worker/capability"
          isComplete={capabilityProfileEntries.length > 0}
        >
          {capabilityProfileEntries.length > 0 ? (
            <div className="space-y-5">
              {capabilityProfileEntries.map(([slug, profile]) => {
                const rawProfile = profile as unknown as Record<string, unknown>;
                const specificData = (rawProfile.occupationSpecificData ??
                  rawProfile.OccupationSpecificData) as Record<string, unknown> | undefined;
                const occupationName = occupationNameBySlug.get(slug) ?? formatSlug(slug);
                const configFields = getGeneralCapabilityFields(occupationName);

                // Non-technical: show checked items from occupationSpecificData
                if (specificData !== undefined) {
                  const selectedItems = configFields.filter((field) => {
                    const val = specificData[field.key];
                    if (field.type === "checkbox") return val === true;
                    if (field.type === "number")
                      return val !== undefined && val !== null && Number(val) !== 0;
                    if (field.type === "select")
                      return val !== undefined && val !== null && val !== "";
                    if (field.type === "multiselect")
                      return Array.isArray(val) && (val as unknown[]).length > 0;
                    return false;
                  });

                  return (
                    <div key={slug} className="space-y-2">
                      <p className="text-sm font-semibold">{occupationName}</p>
                      {selectedItems.length > 0 ? (
                        <ul className="space-y-1 pl-2">
                          {selectedItems.map((field) => {
                            const val = specificData[field.key];
                            const suffix =
                              field.type !== "checkbox"
                                ? `: ${Array.isArray(val) ? (val as unknown[]).join(", ") : String(val)}`
                                : null;
                            return (
                              <li key={field.key} className="flex items-center gap-2 text-sm">
                                <CheckCircle2
                                  className="h-3.5 w-3.5 shrink-0 text-teal-500"
                                  aria-hidden="true"
                                />
                                <span>
                                  {field.label}
                                  {suffix}
                                </span>
                              </li>
                            );
                          })}
                        </ul>
                      ) : (
                        <p className="pl-2 text-sm italic text-muted-foreground">
                          No items selected yet.
                        </p>
                      )}
                    </div>
                  );
                }

                // Technical: show experience, work types, emergency callout, tools
                return (
                  <div key={slug} className="space-y-2">
                    <p className="text-sm font-semibold">{occupationName}</p>
                    <dl className="space-y-1.5 pl-2">
                      <DataRow
                        label="Experience"
                        value={`${profile.yearsExperience} year${profile.yearsExperience === 1 ? "" : "s"} · ${formatExperienceLevel(profile.experienceLevel)}`}
                      />
                      {profile.workTypes?.length > 0 ? (
                        <DataRow label="Work types" value={profile.workTypes.join(", ")} />
                      ) : null}
                      <DataRow
                        label="Emergency callout"
                        value={profile.emergencyCallout ? "Yes" : "No"}
                      />
                      <DataRow label="Own tools" value={profile.ownTools ? "Yes" : "No"} />
                    </dl>
                  </div>
                );
              })}
            </div>
          ) : (
            <p className="text-sm italic text-muted-foreground">
              No capability profile captured yet.
            </p>
          )}
        </SectionCard>

        {/* ── Missing requirements ──────────────────────────────── */}
        {blockingSteps.length > 0 ? (
          <div className="rounded-lg border border-amber-200 bg-amber-50 p-5 text-amber-950">
            <div className="flex items-center gap-2">
              <AlertTriangle className="h-4 w-4 shrink-0" aria-hidden="true" />
              <h3 className="font-semibold">Missing requirements</h3>
            </div>
            <div className="mt-3 space-y-2">
              {blockingSteps.map((step) => (
                <div
                  key={step.step}
                  className="flex flex-col gap-2 rounded-md bg-white/60 p-3 sm:flex-row sm:items-center sm:justify-between"
                >
                  <div>
                    <p className="font-medium">{step.label}</p>
                    <p className="text-sm">{step.missingReason}</p>
                  </div>
                  {step.actionHref ? (
                    <Button asChild size="sm" variant="outline">
                      <Link href={step.actionHref}>
                        Fix
                        <ArrowRight className="h-4 w-4" aria-hidden="true" />
                      </Link>
                    </Button>
                  ) : null}
                </div>
              ))}
            </div>
          </div>
        ) : null}

        {/* Server-provided missing requirement details (helpful for debugging) */}
        {requirements?.missingMandatory && requirements.missingMandatory.length > 0 ? (
          <div className="rounded-md border border-slate-200 bg-slate-50 p-4 text-sm text-slate-900">
            <p className="font-medium">Requirement details from server</p>
            <p className="mt-1 text-xs text-muted-foreground">
              These are the backend descriptions used to determine missing items.
            </p>
            <ul className="mt-2 list-inside list-disc space-y-1">
              {requirements.missingMandatory.map((m) => (
                <li key={m} className="break-words">
                  {m}
                </li>
              ))}
            </ul>
          </div>
        ) : null}

        {/* ── Terms and conditions ──────────────────────────────── */}
        <div className="rounded-lg border bg-card shadow-sm">
          <div className="flex items-center gap-2 border-b px-5 py-4">
            <FileText className="h-4 w-4 text-primary" aria-hidden="true" />
            <h3 className="font-semibold">Terms &amp; Conditions</h3>
          </div>
          <div className="px-5 py-4">
            <div className="h-56 space-y-4 overflow-y-auto rounded-md border bg-muted/20 p-4 text-sm leading-relaxed text-muted-foreground">
              <p className="font-semibold text-foreground">
                Vettly Worker Verification Terms &amp; Conditions
              </p>
              <p>
                <strong>1. Accuracy of Information.</strong> You confirm that all personal
                information, documents, certifications, and work history submitted through the
                Vettly platform are truthful, accurate, and up to date. Any deliberate
                misrepresentation may result in immediate suspension of your account.
              </p>
              <p>
                <strong>2. Document Authenticity.</strong> All documents uploaded (identity
                documents, qualifications, certifications, proof of address, etc.) must be genuine
                and unaltered originals or certified copies. Submission of fraudulent documents is a
                criminal offence and will be reported to the relevant authorities.
              </p>
              <p>
                <strong>3. Verification Process.</strong> By submitting your profile, you consent to
                Vettly and its authorised verification partners conducting background checks,
                identity verification, and validation of your stated qualifications and work
                history. This may include contacting previous employers, issuing bodies, or
                government agencies.
              </p>
              <p>
                <strong>4. Data Processing.</strong> Your personal information will be processed in
                accordance with the Protection of Personal Information Act (POPIA) and Vettly&apos;s
                Privacy Policy. Your data will only be used for verification, profile display to
                potential employers, and platform operation purposes.
              </p>
              <p>
                <strong>5. Employer Visibility.</strong> Once verified, your profile — including
                your name, occupations, skills, and verification status — will be visible to
                registered employers on the Vettly platform. Sensitive documents (e.g. ID numbers,
                passport numbers) will not be shared with employers.
              </p>
              <p>
                <strong>6. Profile Updates.</strong> You are responsible for keeping your profile
                information current. If any detail changes (address, certifications, availability),
                you must update your profile promptly. Failure to maintain accurate information may
                affect your verification status.
              </p>
              <p>
                <strong>7. Platform Rules.</strong> You agree to comply with Vettly&apos;s platform
                rules and code of conduct at all times. Vettly reserves the right to suspend or
                remove profiles that violate these terms or engage in fraudulent activity.
              </p>
              <p>
                <strong>8. No Employment Guarantee.</strong> Submission and verification of your
                profile does not guarantee employment. Vettly is a marketplace that connects workers
                with employers; final hiring decisions rest solely with employers.
              </p>
              <p className="border-t pt-2 text-xs">
                By checking the box below you acknowledge that you have read, understood, and agree
                to these Terms &amp; Conditions and Vettly&apos;s Privacy Policy.
              </p>
            </div>
            <label className="mt-4 flex cursor-pointer items-start gap-3 rounded-md border p-3 text-sm transition-colors hover:bg-muted/30">
              <input
                checked={termsAccepted}
                className="mt-0.5 h-4 w-4"
                disabled={isSubmitting}
                onChange={(e) => setTermsAccepted(e.target.checked)}
                type="checkbox"
              />
              <span>
                I have read and agree to Vettly&apos;s Terms &amp; Conditions and Privacy Policy.
              </span>
            </label>
          </div>
        </div>

        {/* ── Confirm submission ────────────────────────────────── */}
        <div
          className="scroll-mt-24 rounded-lg border bg-card p-5 shadow-sm"
          id="confirm-submission"
        >
          <div className="flex items-center gap-2">
            <Shield className="h-4 w-4 text-primary" aria-hidden="true" />
            <h3 className="font-semibold">Confirm submission</h3>
          </div>
          <p className="mt-2 text-sm text-muted-foreground">
            Once submitted, your profile and documents will move into verification review. You can
            still monitor status from your dashboard.
          </p>
          {isDeceased ? (
            <p className="mt-3 rounded-md border border-destructive/30 bg-destructive/5 p-3 text-sm text-destructive">
              This ID number is recorded as deceased with Home Affairs. This profile cannot be
              submitted for verification.
            </p>
          ) : !identityReady ? (
            <p className="mt-3 rounded-md border border-amber-200 bg-amber-50 p-3 text-sm text-amber-900">
              Verify your ID number before submitting your verification.
            </p>
          ) : null}
          <label className="mt-4 flex cursor-pointer items-start gap-3 rounded-md border p-3 text-sm transition-colors hover:bg-muted/30">
            <input
              checked={isConfirmed}
              className="mt-0.5 h-4 w-4"
              disabled={
                blockingSteps.length > 0 ||
                !paymentComplete ||
                !identityReady ||
                !faceMatchReady ||
                isDeceased ||
                isSubmitting
              }
              onChange={(e) => setIsConfirmed(e.target.checked)}
              type="checkbox"
            />
            <span>
              I confirm that all information above is accurate and ready for verification.
            </span>
          </label>
          <div className="mt-5 flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">
            <Button asChild variant="outline">
              <Link href="/worker/onboarding">Back to onboarding</Link>
            </Button>
            <Button
              disabled={!canSubmit || !isConfirmed || !termsAccepted || isSubmitting}
              onClick={() => void handleSubmit()}
              type="button"
            >
              <Send className="h-4 w-4" aria-hidden="true" />
              {isSubmitting ? "Submitting…" : "Submit for verification"}
            </Button>
          </div>
        </div>
      </div>
    </DashboardLayout>
  );
}
