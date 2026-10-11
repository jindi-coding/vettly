import type { FetchBaseQueryError } from "@reduxjs/toolkit/query";
import Link from "next/link";
import { useRouter } from "next/router";
import { useState } from "react";
import {
  AlertTriangle,
  BadgeCheck,
  BriefcaseBusiness,
  CheckCircle2,
  ChevronLeft,
  Clock,
  Clock3,
  Eye,
  EyeOff,
  FileText,
  LockKeyhole,
  Mail,
  MapPin,
  Phone,
  Send,
  ShieldCheck,
  Sparkles,
  Star,
  TrendingUp,
  UploadCloud,
  Wrench,
  XCircle
} from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { FileViewer } from "@/components/ui/FileViewer";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { TrustBadge } from "@/features/verification/components/verificationUi";
import { useGetEmployerDashboardQuery } from "@/features/billing/api/billingApi";
import {
  useGetEmployerAccessStatusQuery,
  useGetEmployerProfileQuery,
  useGetEmployerWorkerProfilePreviewQuery,
  useGetEmployerWorkerCapabilityProfileQuery,
  useLazyGetEmployerWorkerCertificationFileQuery,
  useGetEmployerWorkerDocumentsQuery,
  useGetEmployerWorkerVerificationEvidenceQuery,
  useGetEmployerHireRequestsQuery
} from "@/features/employers/api/employersApi";
import type {
  EmployerWorkerProfilePreview,
  EmployerWorkerCapabilityProfile,
  EmployerWorkerCertification,
  EmployerWorkerDocumentSummary
} from "@/features/employers/types/employer.types";
import { WorkerReviewsSummary } from "@/features/ratings/components/WorkerReviewsSummary";
import { useGetWorkerReputationQuery } from "@/features/ratings/api/reputationApi";
import { VerificationEvidencePanel } from "@/features/verification/components/VerificationEvidencePanel";
import { isIdentityVerificationAcceptableStatus } from "@/features/verification/components/WorkerIdentityVerificationForm";
import { useGetMyVerificationSummaryQuery } from "@/features/verification/api/verificationApi";
import { cn } from "@/lib/utils";

// ── Helpers ──────────────────────────────────────────────────────────────────

function getErrorStatus(error: unknown) {
  return error && typeof error === "object" && "status" in error
    ? (error as FetchBaseQueryError).status
    : undefined;
}

function isPaidSubscriptionStatus(status?: string | null) {
  const normalized = String(status ?? "").replace(/\s+/g, "").toLowerCase();
  return ["active", "paid", "completed", "current", "trialing"].includes(normalized);
}

function formatDate(value?: string | null) {
  if (!value) return null;
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return value;
  return new Intl.DateTimeFormat("en-ZA", {
    year: "numeric",
    month: "short",
    day: "numeric"
  }).format(date);
}

function getInitials(name: string) {
  const words = name.trim().split(/\s+/).filter(Boolean);
  if (words.length === 0) return "VW";
  return words
    .slice(0, 2)
    .map((word) => word.charAt(0).toUpperCase())
    .join("");
}

// Map raw cert type keys to human-readable names
const certNameMap: Record<string, string> = {
  "wireman-license": "Wireman's License",
  "electrical-trade-test": "Electrical Trade Test",
  "installation-electrician": "Installation Electrician Reg.",
  "solar-certification": "Solar / PV Certification",
  "plumbing-trade-cert": "Plumbing Trade Certificate",
  "pirb-registration": "PIRB Registration",
  "plumbing-compliance-cert": "Plumbing Compliance Certificate",
  "mechanic-trade-test": "Mechanical Trade Test",
  "oem-certification": "OEM / Manufacturer Certification",
  "diesel-specialist": "Diesel Specialist Certificate",
  "hvac-certification": "HVAC Certification",
  "comptia-cert": "CompTIA / IT Certification",
  "telecoms-certification": "Telecoms / Fibre Certification",
  "cctv-security-cert": "CCTV / Security Systems Certificate",
  "domestic-identity": "Identity Document",
  "domestic-criminal-check": "Criminal Background Check",
  "domestic-reference": "Reference Letter",
  "domestic-health": "Health Certificate",
  "domestic-first-aid": "First Aid Certificate"
};

function resolveCertName(cert: EmployerWorkerCertification): string {
  return (
    certNameMap[cert.certificationTypeKey] ??
    certNameMap[cert.certificateName] ??
    cert.certificateName
      .split(/[-_]/)
      .map((w) => w.charAt(0).toUpperCase() + w.slice(1))
      .join(" ")
  );
}

const documentTypeLabels: Record<string, string> = {
  "0": "Identity Document",
  Identity: "Identity Document",
  "1": "Passport",
  Passport: "Passport",
  "2": "Driver's Licence",
  DriverLicense: "Driver's Licence",
  "3": "Police Clearance",
  PoliceClearance: "Police Clearance",
  "4": "Proof of Address",
  ProofOfAddress: "Proof of Address",
  "5": "Qualification",
  Qualification: "Qualification",
  "6": "Vehicle Registration",
  VehicleRegistration: "Vehicle Registration",
  "7": "Operating Licence",
  OperatingLicense: "Operating Licence"
};

function resolveDocumentLabel(documentType: string): string {
  return documentTypeLabels[String(documentType)] ?? `Document type ${documentType}`;
}

function resolveDocumentStatus(status: string) {
  const normalizedStatus = String(status).replace(/\s+/g, "").toLowerCase();
  if (["2", "approved", "verified"].includes(normalizedStatus)) {
    return {
      label: "Verified",
      summary: "Vettly has checked this document and marked it verified.",
      icon: CheckCircle2,
      color: "text-green-700",
      bg: "bg-green-50",
      border: "border-green-200"
    };
  }
  if (["3", "rejected", "declined"].includes(normalizedStatus)) {
    return {
      label: "Rejected",
      summary: "This document did not pass verification.",
      icon: XCircle,
      color: "text-red-700",
      bg: "bg-red-50",
      border: "border-red-200"
    };
  }
  if (["4", "expired"].includes(normalizedStatus)) {
    return {
      label: "Expired",
      summary: "This document was verified before, but the recorded expiry date has passed.",
      icon: AlertTriangle,
      color: "text-red-700",
      bg: "bg-red-50",
      border: "border-red-200"
    };
  }
  if (["1", "underreview", "inreview", "pendingreview"].includes(normalizedStatus)) {
    return {
      label: "Under review",
      summary: "Vettly has received this document and is still reviewing it.",
      icon: Clock3,
      color: "text-amber-700",
      bg: "bg-amber-50",
      border: "border-amber-200"
    };
  }
  return {
    label: "Verification pending",
    summary: "The worker has submitted this document, but it has not been verified yet.",
    icon: UploadCloud,
    color: "text-blue-700",
    bg: "bg-blue-50",
    border: "border-blue-200"
  };
}

const experienceLevelLabels: Record<string, string> = {
  junior: "Junior",
  intermediate: "Intermediate",
  senior: "Senior",
  masterArtisan: "Master Artisan"
};

// ── Sub-components ────────────────────────────────────────────────────────────

function SectionHeader({
  icon: Icon,
  title,
  description
}: {
  icon: typeof Star;
  title: string;
  description?: string;
}) {
  return (
    <div className="flex items-start gap-3">
      <span className="flex h-9 w-9 shrink-0 items-center justify-center rounded-md bg-primary/10">
        <Icon className="h-4 w-4 text-primary" aria-hidden="true" />
      </span>
      <div className="min-w-0">
        <h2 className="font-semibold">{title}</h2>
        {description ? <p className="mt-0.5 text-sm text-muted-foreground">{description}</p> : null}
      </div>
    </div>
  );
}

function SignalRow({
  icon: Icon,
  label,
  value
}: {
  icon: typeof Star;
  label: string;
  value: React.ReactNode;
}) {
  return (
    <div className="flex items-center justify-between gap-4 border-b py-3 last:border-b-0">
      <div className="flex min-w-0 items-center gap-3">
        <Icon className="h-4 w-4 shrink-0 text-primary" aria-hidden="true" />
        <span className="truncate text-sm font-medium">{label}</span>
      </div>
      <span className="shrink-0 text-right text-sm font-semibold">{value}</span>
    </div>
  );
}

function HeroStat({
  label,
  value
}: {
  label: string;
  value: string | number;
}) {
  return (
    <div className="min-w-0">
      <p className="text-xs font-medium uppercase tracking-wide text-primary/80">{label}</p>
      <p className="mt-1 truncate text-sm font-semibold">{value}</p>
    </div>
  );
}

function StatusChip({
  label,
  color,
  bg,
  icon: Icon
}: {
  label: string;
  color: string;
  bg: string;
  icon: typeof CheckCircle2;
}) {
  return (
    <span
      className={cn(
        "inline-flex items-center gap-1 rounded-full px-2.5 py-0.5 text-xs font-medium",
        bg,
        color
      )}
    >
      <Icon className="h-3 w-3" aria-hidden="true" />
      {label}
    </span>
  );
}

function CertStatusChip({
  status,
  isExpired,
  isExpiringSoon
}: {
  status: string;
  isExpired: boolean;
  isExpiringSoon: boolean;
}) {
  if (isExpired || status === "Expired")
    return <StatusChip label="Expired" color="text-red-700" bg="bg-red-50" icon={AlertTriangle} />;
  if (status === "Verified")
    return (
      <StatusChip label="Verified" color="text-green-700" bg="bg-green-50" icon={CheckCircle2} />
    );
  if (isExpiringSoon)
    return (
      <StatusChip
        label="Expiring soon"
        color="text-amber-700"
        bg="bg-amber-50"
        icon={AlertTriangle}
      />
    );
  if (status === "UnderReview")
    return <StatusChip label="Under review" color="text-blue-700" bg="bg-blue-50" icon={Clock3} />;
  if (status === "Rejected")
    return <StatusChip label="Rejected" color="text-red-700" bg="bg-red-50" icon={XCircle} />;
  return (
    <StatusChip label="Uploaded" color="text-muted-foreground" bg="bg-muted" icon={UploadCloud} />
  );
}

function WorkTypePill({ label }: { label: string }) {
  const display = label
    .replace(/([A-Z])/g, " $1")
    .replace(/[-_]/g, " ")
    .trim();
  return (
    <span className="rounded-md border border-primary/15 bg-primary/5 px-2.5 py-1 text-xs font-medium text-primary/80">
      {display.charAt(0).toUpperCase() + display.slice(1)}
    </span>
  );
}

function formatLabel(value: string) {
  return value
    .replace(/([A-Z])/g, " $1")
    .replace(/[-_]/g, " ")
    .trim()
    .replace(/\b\w/g, (char) => char.toUpperCase());
}

// Expandable file row — lazy-fetches on first open
function ExpandableFileRow({
  title,
  subtitle,
  statusChip,
  meta,
  certId,
  workerProfileId,
  fileName
}: {
  title: string;
  subtitle?: string;
  statusChip: React.ReactNode;
  meta: React.ReactNode;
  certId: number;
  workerProfileId: number;
  fileName?: string;
}) {
  const [isPreviewOpen, setIsPreviewOpen] = useState(false);
  const [fetchFile, { data, isFetching, isError }] =
    useLazyGetEmployerWorkerCertificationFileQuery();

  const handleTogglePreview = () => {
    setIsPreviewOpen((value) => {
      const next = !value;
      if (next && !data && fileName) {
        void fetchFile({ workerProfileId, certificationId: certId });
      }
      return next;
    });
  };

  return (
    <div className="rounded-lg border bg-card p-4 shadow-sm">
      <div className="flex items-start gap-3">
        <div className="shrink-0 rounded-md bg-primary/10 p-2">
          <FileText className="h-4 w-4 text-primary" aria-hidden="true" />
        </div>
        <div className="min-w-0 flex-1">
          <div className="flex flex-wrap items-center gap-2">
            <p className="text-sm font-semibold">{title}</p>
            {statusChip}
          </div>
          {subtitle && <p className="mt-0.5 text-xs text-muted-foreground">{subtitle}</p>}
        </div>
        {fileName && (
          <Button
            type="button"
            variant="ghost"
            size="sm"
            className="h-7 w-7 shrink-0 p-0 text-muted-foreground hover:text-foreground"
            onClick={handleTogglePreview}
            aria-expanded={isPreviewOpen}
            aria-label={isPreviewOpen ? "Hide document preview" : "View document"}
            title={isPreviewOpen ? "Hide preview" : "View document"}
          >
            {isPreviewOpen ? (
              <EyeOff className="h-3.5 w-3.5" aria-hidden="true" />
            ) : (
              <Eye className="h-3.5 w-3.5" aria-hidden="true" />
            )}
          </Button>
        )}
      </div>

      {fileName && (
        <div className="mt-4 rounded-md bg-muted/40 p-3">
          <p className="truncate text-sm font-semibold">{fileName}</p>
          <div className="mt-1 flex flex-wrap gap-x-3 gap-y-1 text-xs text-muted-foreground">
            {meta}
          </div>
        </div>
      )}

      {isPreviewOpen && fileName && (
        <div className="mt-3 overflow-hidden rounded-md border bg-muted/30">
          {isFetching && (
            <div className="flex items-center gap-2 p-4 text-sm text-muted-foreground">
              <Clock className="h-4 w-4 animate-spin" />
              Loading document…
            </div>
          )}
          {!isFetching && isError && (
            <div className="flex items-center gap-2 p-4 text-sm text-destructive">
              <XCircle className="h-4 w-4" />
              Unable to load document.
            </div>
          )}
          {!isFetching && data && (
            <FileViewer
              base64={data.fileBase64}
              contentType={data.contentType}
              fileName={data.fileName}
            />
          )}
        </div>
      )}
    </div>
  );
}

function DocumentSummaryRow({ doc }: { doc: EmployerWorkerDocumentSummary }) {
  const label = resolveDocumentLabel(doc.documentType);
  const {
    label: statusLabel,
    summary,
    color,
    bg,
    border,
    icon: Icon
  } = resolveDocumentStatus(
    doc.verificationStatus
  );

  return (
    <div className={cn("rounded-lg border bg-card p-4 shadow-sm", border)}>
      <div className="flex items-start gap-3">
        <div className="shrink-0 rounded-md bg-primary/10 p-2">
          <FileText className="h-4 w-4 text-primary" aria-hidden="true" />
        </div>
        <div className="min-w-0 flex-1">
          <div className="flex flex-wrap items-center gap-2">
            <p className="text-sm font-semibold">{label}</p>
            <StatusChip label={statusLabel} color={color} bg={bg} icon={Icon} />
          </div>
          <p className="mt-1 text-xs text-muted-foreground">{summary}</p>
        </div>
      </div>

      <div className="mt-4 rounded-md bg-muted/40 p-3">
        <dl className="grid gap-3 text-sm sm:grid-cols-2">
          <div>
            <dt className="text-xs font-medium uppercase tracking-wide text-muted-foreground">
              Vettly verified
            </dt>
            <dd className="mt-1 font-semibold">
              {formatDate(doc.verifiedAt) ?? "Not yet verified"}
            </dd>
          </div>
          <div>
            <dt className="text-xs font-medium uppercase tracking-wide text-muted-foreground">
              Expiry date
            </dt>
            <dd className="mt-1 font-semibold">{formatDate(doc.expiresAt) ?? "No expiry date"}</dd>
          </div>
          <div className="sm:col-span-2">
            <dt className="text-xs font-medium uppercase tracking-wide text-muted-foreground">
              Masked reference
            </dt>
            <dd className="mt-1 break-words font-semibold">
              {doc.maskedDocumentReference || "Not supplied"}
            </dd>
          </div>
        </dl>
        {!doc.isLatestAttempt && (
          <p className="mt-3 text-xs text-muted-foreground">
            Earlier submission. The worker may have a newer attempt for this document type.
          </p>
        )}
      </div>
    </div>
  );
}

// ── Tab components ────────────────────────────────────────────────────────────

type Tab = "documents" | "certifications";

function TabBar({
  active,
  onChange,
  counts
}: {
  active: Tab;
  onChange: (t: Tab) => void;
  counts: { documents: number; certifications: number };
}) {
  const tabs: { id: Tab; label: string }[] = [
    { id: "documents", label: `Documents${counts.documents ? ` (${counts.documents})` : ""}` },
    {
      id: "certifications",
      label: `Certifications${counts.certifications ? ` (${counts.certifications})` : ""}`
    }
  ];

  return (
    <div className="flex gap-1 rounded-lg border bg-muted/40 p-1">
      {tabs.map((tab) => (
        <button
          key={tab.id}
          type="button"
          onClick={() => onChange(tab.id)}
          className={cn(
            "flex-1 rounded-md px-3 py-2 text-sm font-medium transition-colors",
            active === tab.id
              ? "bg-background text-foreground shadow-sm"
              : "text-muted-foreground hover:text-foreground"
          )}
        >
          {tab.label}
        </button>
      ))}
    </div>
  );
}

function DocumentSummariesLockedState() {
  return (
    <div className="flex min-h-48 flex-col items-center justify-center rounded-lg border border-amber-200 bg-amber-50 p-8 text-center">
      <LockKeyhole className="h-8 w-8 text-amber-600" aria-hidden="true" />
      <h3 className="mt-4 text-sm font-semibold text-amber-950">Document summaries locked</h3>
      <p className="mt-1 max-w-md text-sm text-amber-900">
        Worker document summaries are only available after an active unlock, hire request, or
        engagement context.
      </p>
    </div>
  );
}

function DocumentsTab({
  documents,
  errorStatus
}: {
  documents: EmployerWorkerDocumentSummary[];
  errorStatus?: FetchBaseQueryError["status"];
}) {
  if (errorStatus === 403) {
    return <DocumentSummariesLockedState />;
  }

  if (errorStatus) {
    return (
      <ErrorState
        description="Unable to load worker document summaries."
        className="min-h-48 rounded-lg"
      />
    );
  }

  if (documents.length === 0) {
    return (
      <div className="rounded-lg border bg-muted/30 py-10 text-center text-sm text-muted-foreground">
        No verification documents on file.
      </div>
    );
  }

  return (
    <div className="grid gap-4 lg:grid-cols-2">
      {documents.map((doc) => (
        <DocumentSummaryRow key={doc.documentId} doc={doc} />
      ))}
    </div>
  );
}

function CertificationsTab({
  certifications,
  workerProfileId
}: {
  certifications: EmployerWorkerCertification[];
  workerProfileId: number;
}) {
  if (certifications.length === 0) {
    return (
      <div className="rounded-lg border bg-muted/30 py-10 text-center text-sm text-muted-foreground">
        No certification documents uploaded.
      </div>
    );
  }

  return (
    <div className="grid gap-4 lg:grid-cols-2">
      {certifications.map((cert) => {
        const name = resolveCertName(cert);
        return (
          <ExpandableFileRow
            key={cert.id}
            certId={cert.id}
            workerProfileId={workerProfileId}
            title={name}
            subtitle={cert.occupationSlug.charAt(0).toUpperCase() + cert.occupationSlug.slice(1)}
            fileName={cert.fileName}
            statusChip={
              <CertStatusChip
                status={cert.status}
                isExpired={cert.isExpired}
                isExpiringSoon={cert.isExpiringSoon}
              />
            }
            meta={
              <>
                {cert.issuingAuthority && <span>Issued by {cert.issuingAuthority}</span>}
                {cert.certificateNumber && <span>No. {cert.certificateNumber}</span>}
                {cert.issueDate && <span>Issued {cert.issueDate}</span>}
                {cert.expiryDate && (
                  <span
                    className={cn(
                      cert.isExpired && "text-red-600",
                      cert.isExpiringSoon && !cert.isExpired && "text-amber-600"
                    )}
                  >
                    Expires {cert.expiryDate}
                  </span>
                )}
                {cert.verifiedAt && <span>Verified {formatDate(cert.verifiedAt)}</span>}
              </>
            }
          />
        );
      })}
    </div>
  );
}

// ── Profile sections ──────────────────────────────────────────────────────────

function DetailTile({
  icon: Icon,
  label,
  value,
  helper
}: {
  icon: typeof Mail;
  label: string;
  value: string;
  helper?: string;
}) {
  return (
    <div className="flex min-h-24 items-start gap-3 rounded-md border bg-muted/20 p-4">
      <span className="flex h-8 w-8 shrink-0 items-center justify-center rounded-md bg-primary/10">
        <Icon className="h-4 w-4 text-primary" aria-hidden="true" />
      </span>
      <div className="min-w-0">
        <p className="text-[11px] font-medium uppercase tracking-wide text-muted-foreground">
          {label}
        </p>
        <p className="mt-1 break-words text-sm font-semibold">{value}</p>
        {helper ? <p className="mt-1 text-xs text-muted-foreground">{helper}</p> : null}
      </div>
    </div>
  );
}

function CapabilitySummaryInline({
  capabilityProfile,
  fallbackYearsExperience
}: {
  capabilityProfile?: EmployerWorkerCapabilityProfile;
  fallbackYearsExperience: number;
}) {
  const entries = capabilityProfile ? Object.entries(capabilityProfile.profiles) : [];
  if (entries.length === 0) return null;

  return (
    <div className="mt-5 border-t pt-5">
      <div className="grid gap-5 md:grid-cols-2">
        {entries.map(([slug, profile]) => {
          const yearsExperience = profile.yearsExperience || fallbackYearsExperience;
          const specificEntries = profile.occupationSpecificData
            ? Object.entries(profile.occupationSpecificData).filter(
                ([, v]) => v !== null && v !== undefined && v !== false && v !== ""
              )
            : [];

          return (
            <div key={slug} className="space-y-3 rounded-lg border bg-background/70 p-4">
              <div className="flex items-start gap-3">
                <div className="shrink-0 rounded-md bg-primary/10 p-2">
                  <Wrench className="h-4 w-4 text-primary" aria-hidden="true" />
                </div>
                <div className="min-w-0 flex-1">
                  <p className="font-semibold">{formatLabel(slug)}</p>
                  <p className="text-xs text-muted-foreground">
                    {experienceLevelLabels[profile.experienceLevel] ?? profile.experienceLevel}
                  </p>
                </div>
                {yearsExperience > 0 && (
                  <span className="shrink-0 text-sm font-bold text-primary">
                    {yearsExperience} yrs
                  </span>
                )}
              </div>

              {specificEntries.length > 0 && (
                <div>
                  <p className="mb-2 text-xs font-medium text-muted-foreground">Specialisations</p>
                  <div className="flex flex-wrap gap-1.5">
                    {specificEntries.flatMap(([key, value]) => {
                      if (Array.isArray(value)) {
                        return (value as unknown[]).map((v) => (
                          <WorkTypePill key={`${key}-${String(v)}`} label={String(v)} />
                        ));
                      }
                      if (typeof value === "boolean" && value)
                        return [<WorkTypePill key={key} label={key} />];
                      if (typeof value === "string")
                        return [<WorkTypePill key={key} label={`${key}: ${value}`} />];
                      return [];
                    })}
                  </div>
                </div>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}

function LockedProfileDetails({
  worker,
  profileViewCreditsRemaining
}: {
  worker: EmployerWorkerProfilePreview;
  profileViewCreditsRemaining: number;
}) {
  const hasProfileViewCredits = profileViewCreditsRemaining > 0;

  return (
    <section className="rounded-lg border bg-card p-6 shadow-sm">
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div className="flex items-start gap-3">
          <div className="shrink-0 rounded-md bg-amber-50 p-2">
            <LockKeyhole className="h-4 w-4 text-amber-600" aria-hidden="true" />
          </div>
          <div>
            <h2 className="text-base font-semibold">Profile details locked</h2>
            <p className="mt-1 text-sm text-muted-foreground">
              {hasProfileViewCredits
                ? "Use 1 profile view credit to reveal capabilities, documents, certifications, and private contact details."
                : "Unlock this profile to view capabilities, documents, certifications, and private contact details."}
            </p>
          </div>
        </div>
        {worker.canUnlock && (
          <Button asChild type="button" variant="outline" className="shrink-0">
            <Link href={`/employer/workers/${encodeURIComponent(worker.id)}/unlock`}>
              <LockKeyhole className="h-4 w-4" />
              {hasProfileViewCredits ? "Use 1 profile view credit" : `Unlock profile - R${worker.unlockPrice}`}
            </Link>
          </Button>
        )}
      </div>
    </section>
  );
}

function WorkerPreview({
  worker,
  workerProfileId,
  profileViewCreditsRemaining
}: {
  worker: EmployerWorkerProfilePreview;
  workerProfileId: number;
  profileViewCreditsRemaining: number;
}) {
  const name = worker.isUnlocked ? worker.displayName || worker.maskedName : worker.maskedName;
  const hasProfileViewCredits = profileViewCreditsRemaining > 0;

  const { data: hireRequestsData } = useGetEmployerHireRequestsQuery(
    { page: 1, pageSize: 100 },
    { skip: !worker.isUnlocked }
  );
  const CONTACT_VISIBLE_STATUSES = ["accepted", "started", "completed"];
  const hasAcceptedHireRequest =
    hireRequestsData?.data.some(
      (req) =>
        req.workerProfileId === worker.id &&
        CONTACT_VISIBLE_STATUSES.includes(req.status.toLowerCase())
    ) ?? false;

  const phone = worker.isUnlocked && hasAcceptedHireRequest ? worker.phone : undefined;
  const phoneDisplay = !worker.isUnlocked
    ? worker.maskedPhone || "Hidden until unlock"
    : hasAcceptedHireRequest
      ? phone || "Phone not provided"
      : "Available after hire is accepted";
  const emailDisplay = !worker.isUnlocked
    ? worker.maskedEmail || "Hidden until unlock"
    : hasAcceptedHireRequest
      ? worker.email || "Email not provided"
      : "Available after hire is accepted";

  const [activeTab, setActiveTab] = useState<Tab>("documents");

  const { data: capabilityProfile, isLoading: capLoading } =
    useGetEmployerWorkerCapabilityProfileQuery(workerProfileId, {
      skip: !workerProfileId || !worker.isUnlocked
    });
  const {
    data: documents = [],
    error: documentsError,
    isLoading: docsLoading
  } = useGetEmployerWorkerDocumentsQuery(workerProfileId, {
    skip: !workerProfileId || !worker.isUnlocked
  });
  const {
    data: verificationEvidence,
    error: verificationEvidenceError,
    isLoading: evidenceLoading,
    refetch: refetchVerificationEvidence
  } = useGetEmployerWorkerVerificationEvidenceQuery(workerProfileId, {
    skip: !workerProfileId || !worker.isUnlocked
  });
  const { data: reputation } = useGetWorkerReputationQuery(workerProfileId, {
    skip: !workerProfileId
  });

  const certCount = capabilityProfile?.certifications.length ?? 0;
  const docCount = documents.length;
  const documentsErrorStatus = getErrorStatus(documentsError);
  const verifiedCertCount =
    capabilityProfile?.certifications.filter((cert) => cert.status === "Verified").length ?? 0;
  const rating = reputation?.averageRating ?? 0;
  const loading = capLoading || docsLoading || evidenceLoading;
  const verificationEvidenceErrorStatus = getErrorStatus(verificationEvidenceError);

  return (
    <div className="space-y-6">
      {/* ── Header card ── */}
      <section className="overflow-hidden rounded-lg border bg-card shadow-sm">
        <div className="border-b bg-[radial-gradient(circle_at_top_left,rgba(20,184,166,0.16),transparent_34%),linear-gradient(135deg,rgba(255,255,255,1),rgba(248,250,252,1))] p-5 sm:p-6">
          <div className="flex flex-col gap-5 xl:flex-row xl:items-start xl:justify-between">
            <div className="flex min-w-0 flex-col gap-4 sm:flex-row sm:items-start">
              <div className="flex h-16 w-16 shrink-0 items-center justify-center rounded-lg bg-primary text-xl font-semibold text-primary-foreground shadow-sm">
                {getInitials(name)}
              </div>
              <div className="min-w-0">
                <div className="flex flex-wrap items-center gap-2">
                  <span className="inline-flex items-center gap-1 rounded-full border border-primary/20 bg-primary/10 px-3 py-1 text-xs font-semibold text-primary">
                    <ShieldCheck className="h-3.5 w-3.5" aria-hidden="true" />
                    {worker.verificationStatus}
                  </span>
                  <span className="inline-flex items-center gap-1 rounded-full border bg-background/80 px-3 py-1 text-xs font-medium text-muted-foreground">
                    <Sparkles className="h-3.5 w-3.5 text-primary" aria-hidden="true" />
                    {worker.availabilityLabel}
                  </span>
                </div>
                <h1 className="mt-3 text-2xl font-semibold tracking-normal sm:text-3xl">{name}</h1>
                <p className="mt-2 max-w-3xl text-sm leading-6 text-muted-foreground">
                  {worker.summary || worker.primaryOccupation}
                </p>
                <div className="mt-4 grid gap-4 sm:grid-cols-3">
                  <HeroStat label="Primary role" value={worker.primaryOccupation || "Not set"} />
                  <HeroStat label="Location" value={worker.location || "Location hidden"} />
                  <HeroStat label="Access" value={worker.isUnlocked ? "Unlocked" : "Preview only"} />
                </div>
              </div>
            </div>
            <div className="flex flex-col gap-2 sm:flex-row xl:flex-col xl:items-stretch">
              {worker.isUnlocked && worker.canSendHireRequest && (
                <Button asChild type="button">
                  <Link href={`/employer/workers/${encodeURIComponent(worker.id)}/hire`}>
                    <Send className="h-4 w-4" />
                    Send hire request
                  </Link>
                </Button>
              )}
              {worker.isUnlocked && worker.hasPendingHireRequest && (
                <span className="inline-flex items-center justify-center gap-1.5 rounded-md border bg-muted/40 px-3 py-2 text-sm font-medium text-muted-foreground">
                  <CheckCircle2 className="h-4 w-4" />
                  Hire request already sent
                </span>
              )}
              {worker.isUnlocked && !worker.canSendHireRequest && !worker.hasPendingHireRequest && !worker.hasHireCredits && (
                <Button asChild type="button" variant="outline">
                  <Link href="/employer/billing/hire-credits">
                    Buy hire credits
                  </Link>
                </Button>
              )}
              {!worker.isUnlocked && worker.canUnlock && (
                <Button asChild type="button" variant="outline">
                  <Link href={`/employer/workers/${encodeURIComponent(worker.id)}/unlock`}>
                    <LockKeyhole className="h-4 w-4" />
                    {hasProfileViewCredits
                      ? "Use 1 profile view credit"
                      : `Unlock profile - R${worker.unlockPrice}`}
                  </Link>
                </Button>
              )}
              <Button asChild type="button" variant="ghost">
                <Link href="/employer/search">
                  <ChevronLeft className="h-4 w-4" />
                  Back to search
                </Link>
              </Button>
            </div>
          </div>
        </div>

        <div className="grid gap-0 divide-y lg:grid-cols-[1fr_22rem] lg:divide-x lg:divide-y-0">
          <div className="p-5 sm:p-6">
            <SectionHeader
              icon={ShieldCheck}
              title="Verification evidence"
              description="Approved checks and capability evidence available to this employer account."
            />
            <div className="mt-4 flex flex-wrap gap-2">
              {worker.verificationStatus.toLowerCase().includes("verified") ? (
                <>
                  <TrustBadge indicator={{ key: "identity", label: "Identity verified", status: "Verified" }} />
                  <TrustBadge indicator={{ key: "documents", label: "Documents verified", status: "Verified" }} />
                  {(capabilityProfile?.certifications ?? []).some((cert) => cert.status === "Verified") ? (
                    <TrustBadge indicator={{ key: "certifications", label: "Certification verified", status: "Verified" }} />
                  ) : null}
                </>
              ) : (
                <TrustBadge indicator={{ key: "pending", label: "Verification pending", status: worker.verificationStatus }} />
              )}
            </div>

            {worker.isUnlocked && (
              <CapabilitySummaryInline
                capabilityProfile={capabilityProfile}
                fallbackYearsExperience={worker.yearsExperience}
              />
            )}
          </div>

          <aside className="bg-muted/20 p-5 sm:p-6">
            <SectionHeader
              icon={BadgeCheck}
              title="Hiring snapshot"
              description="Consolidated score and readiness indicators."
            />
            <div className="mt-3">
              <SignalRow icon={BriefcaseBusiness} label="Experience" value={`${worker.yearsExperience} yrs`} />
              <SignalRow icon={TrendingUp} label="Demand score" value={worker.demandScore} />
              <SignalRow icon={Star} label="Rating" value={rating > 0 ? `${rating.toFixed(1)} / 5` : "New"} />
              <SignalRow icon={FileText} label="Documents" value={worker.isUnlocked ? docCount : "Locked"} />
              <SignalRow icon={Wrench} label="Verified certs" value={worker.isUnlocked ? verifiedCertCount : "Locked"} />
            </div>
          </aside>
        </div>

        {!worker.isUnlocked && worker.unlockReason && (
          <div className="m-5 flex items-start gap-2 rounded-lg border border-amber-200 bg-amber-50 p-3 text-sm text-amber-900 sm:m-6">
            <LockKeyhole className="mt-0.5 h-4 w-4 shrink-0 text-amber-500" aria-hidden="true" />
            {hasProfileViewCredits
              ? `Use 1 profile view credit to reveal private contact details. You have ${profileViewCreditsRemaining} profile view credit${profileViewCreditsRemaining === 1 ? "" : "s"} remaining.`
              : worker.unlockReason}
          </div>
        )}
      </section>

      {worker.isUnlocked && verificationEvidence ? (
        <VerificationEvidencePanel evidence={verificationEvidence} sections={["checks"]} />
      ) : null}

      {worker.isUnlocked && verificationEvidenceErrorStatus ? (
        <ErrorState
          description="Unable to load verification evidence for this worker."
          onRetry={() => void refetchVerificationEvidence()}
        />
      ) : null}

      {/* ── Metrics ── */}
      {/* ── Profile access + Contact ── */}
      <section className="rounded-lg border bg-card p-5 shadow-sm">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
          <div>
            <h2 className="text-sm font-semibold uppercase tracking-wide text-muted-foreground">
              Access and contact
            </h2>
            {!worker.isUnlocked && (
              <p className="mt-1 text-xs text-muted-foreground">
                Unlock the profile to reveal private contact information.
              </p>
            )}
          </div>
        </div>
        <div className="mt-4 grid gap-3 md:grid-cols-2 xl:grid-cols-4">
          <DetailTile
            icon={LockKeyhole}
            label="Access"
            value={
              worker.isUnlocked
                ? hasAcceptedHireRequest
                  ? "Contact details are available."
                  : "Contact details revealed after hire is accepted."
                : hasProfileViewCredits
                  ? `Use 1 profile view credit. ${profileViewCreditsRemaining} remaining.`
                  : `Unlock for ${worker.unlockCurrency} ${worker.unlockPrice}.`
            }
          />

          <DetailTile icon={Mail} label="Email" value={emailDisplay} />
          <DetailTile icon={Phone} label="Phone" value={phoneDisplay} />
          <DetailTile
            icon={MapPin}
            label="Location"
            value={worker.location || "Hidden until unlock"}
          />
        </div>
      </section>

      {/* ── Tabbed section: Capabilities | Documents | Certifications ── */}
      <WorkerReviewsSummary workerProfileId={workerProfileId} className="rounded-lg shadow-sm" />

      {worker.isUnlocked ? (
        <section className="space-y-4">
        {loading ? (
          <div className="flex items-center gap-2 rounded-lg border bg-muted/30 py-10 text-center text-sm text-muted-foreground">
            <div className="mx-auto flex items-center gap-2">
              <Clock className="h-4 w-4 animate-spin" />
              Loading profile data…
            </div>
          </div>
        ) : (
          <>
            <TabBar
              active={activeTab}
              onChange={setActiveTab}
              counts={{ documents: docCount, certifications: certCount }}
            />

            {activeTab === "documents" && (
              <DocumentsTab documents={documents} errorStatus={documentsErrorStatus} />
            )}

            {activeTab === "certifications" && capabilityProfile && (
              <CertificationsTab
                certifications={capabilityProfile.certifications}
                workerProfileId={workerProfileId}
              />
            )}
            {activeTab === "certifications" && !capabilityProfile && (
              <div className="rounded-lg border bg-muted/30 py-10 text-center text-sm text-muted-foreground">
                No certification data available.
              </div>
            )}
          </>
        )}
        </section>
      ) : (
        <LockedProfileDetails worker={worker} profileViewCreditsRemaining={profileViewCreditsRemaining} />
      )}
    </div>
  );
}

// ── Page ─────────────────────────────────────────────────────────────────────

function EmployerWorkerProfileContent() {
  const router = useRouter();
  const id = typeof router.query.id === "string" ? router.query.id : "";
  const workerProfileId = id ? Number(id) : 0;
  const profileQuery = useGetEmployerProfileQuery();
  const accessQuery = useGetEmployerAccessStatusQuery();
  const individualSummaryQuery = useGetMyVerificationSummaryQuery({ subjectType: "EmployerIndividual" });
  const isIndividualEmployer = profileQuery.data?.employerType === "Individual";
  const hasPaidSubscription = isPaidSubscriptionStatus(accessQuery.data?.subscriptionStatus);
  const individualIdentityVerified =
    isIdentityVerificationAcceptableStatus(individualSummaryQuery.data?.saIdStatus ?? individualSummaryQuery.data?.identityStatus) &&
    isIdentityVerificationAcceptableStatus(individualSummaryQuery.data?.faceMatchStatus ?? individualSummaryQuery.data?.selfieStatus);
  const blockWorkerProfile = isIndividualEmployer && (!hasPaidSubscription || !individualIdentityVerified);

  const { data, error, isLoading, isFetching, isError, refetch } =
    useGetEmployerWorkerProfilePreviewQuery(id, {
      skip: !id || blockWorkerProfile || profileQuery.isLoading || accessQuery.isLoading || individualSummaryQuery.isLoading
    });
  const dashboardQuery = useGetEmployerDashboardQuery();
  const status = getErrorStatus(error);
  const profileViewCreditsRemaining = dashboardQuery.data?.totalUnlocksRemaining ?? 0;

  if (
    isLoading ||
    profileQuery.isLoading ||
    accessQuery.isLoading ||
    individualSummaryQuery.isLoading ||
    dashboardQuery.isLoading ||
    !id ||
    (!data && isFetching) ||
    (!dashboardQuery.data && dashboardQuery.isFetching)
  ) {
    return (
      <DashboardLayout
        title="Worker profile"
        description="Preview a verified worker summary before unlock."
      >
        <LoadingState label="Loading worker profile" />
      </DashboardLayout>
    );
  }

  if (blockWorkerProfile) {
    const needsPayment = !hasPaidSubscription;

    return (
      <DashboardLayout
        title="Worker profile"
        description="Preview a verified worker summary before unlock."
      >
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

  if (isError) {
    const notFound = status === 404;
    const unauthorized = status === 401 || status === 403;
    return (
      <DashboardLayout
        title="Worker profile"
        description="Preview a verified worker summary before unlock."
      >
        <ErrorState
          title={
            notFound
              ? "Worker not found"
              : unauthorized
                ? "Access unavailable"
                : "Unable to load worker"
          }
          description={
            notFound
              ? "This worker profile could not be found."
              : unauthorized
                ? "Your employer account does not currently have access to this worker profile."
                : "Unable to load this worker profile preview."
          }
          onRetry={!notFound ? () => void refetch() : undefined}
        />
      </DashboardLayout>
    );
  }

  if (dashboardQuery.isError) {
    return (
      <DashboardLayout
        title="Worker profile"
        description="Preview a verified worker summary before unlock."
      >
        <ErrorState
          description="Unable to load your profile view credits."
          onRetry={() => void dashboardQuery.refetch()}
        />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Worker profile"
      description="Preview a verified worker summary before unlock."
    >
      {data ? (
        <WorkerPreview
          profileViewCreditsRemaining={profileViewCreditsRemaining}
          worker={data}
          workerProfileId={workerProfileId}
        />
      ) : null}
    </DashboardLayout>
  );
}

export default function EmployerWorkerProfilePage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerWorkerProfileContent />
    </RequireAuth>
  );
}
