import { BadgeCheck, CheckCircle2, FileText, ShieldCheck } from "lucide-react";

import {
  getVerificationStatusMeta,
  VerificationStatusBadge
} from "@/features/verification/components/verificationUi";
import type {
  WorkerVerificationCertificationEvidence,
  WorkerVerificationCheckEvidence,
  WorkerVerificationDocumentEvidence,
  WorkerVerificationEvidence
} from "@/features/verification/types/verification.types";
import { cn } from "@/lib/utils";

function formatDate(value?: string | null) {
  if (!value) return "Not provided";
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return value;
  return new Intl.DateTimeFormat("en-ZA", {
    day: "2-digit",
    month: "short",
    year: "numeric"
  }).format(date);
}

function statusBorder(status: string) {
  const tone = getVerificationStatusMeta(status).tone;
  if (tone === "success") return "border-emerald-200";
  if (tone === "danger") return "border-red-200";
  if (tone === "warning" || tone === "pending") return "border-amber-200";
  return "border-border";
}

function EvidenceMeta({ label, value }: { label: string; value?: string | number | null }) {
  return (
    <div className="min-w-0">
      <dt className="text-[11px] font-medium uppercase tracking-wide text-muted-foreground">
        {label}
      </dt>
      <dd className="mt-1 break-all text-sm font-medium">{value || "Not provided"}</dd>
    </div>
  );
}

function CheckCard({
  check,
  showAdminFields
}: {
  check: WorkerVerificationCheckEvidence;
  showAdminFields?: boolean;
}) {
  return (
    <article className={cn("rounded-md border bg-card p-4", statusBorder(check.status))}>
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <p className="font-semibold">{check.label}</p>
          <p className="mt-1 text-xs text-muted-foreground">
            {check.providerType}
            {check.providerStatus ? ` - ${check.providerStatus}` : ""}
          </p>
        </div>
        <VerificationStatusBadge status={check.status} />
      </div>
      <dl className="mt-4 grid gap-3 sm:grid-cols-2">
        <EvidenceMeta label="Verified" value={formatDate(check.verifiedAt)} />
        <EvidenceMeta label="Expires" value={formatDate(check.expiresAt)} />
        <EvidenceMeta label="Requested" value={formatDate(check.requestedAt)} />
        <EvidenceMeta label="Latest" value={check.isLatestForCheckType ? "Yes" : "No"} />
        {showAdminFields ? (
          <EvidenceMeta label="Provider ref" value={check.providerReferenceId} />
        ) : null}
        {showAdminFields ? <EvidenceMeta label="Retries" value={check.retryCount} /> : null}
      </dl>
      {check.summaryResult ? (
        <p className="mt-3 text-sm text-muted-foreground">{check.summaryResult}</p>
      ) : null}
      {showAdminFields && check.failureReason ? (
        <p className="mt-3 rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-700">
          {check.failureReason}
        </p>
      ) : null}
    </article>
  );
}

function DocumentCard({ document }: { document: WorkerVerificationDocumentEvidence }) {
  return (
    <article className="rounded-md border bg-card p-4">
      <div className="flex items-start justify-between gap-3">
        <div>
          <p className="font-semibold">{document.label}</p>
          <p className="mt-1 text-xs text-muted-foreground">{document.maskedDocumentReference}</p>
        </div>
        <VerificationStatusBadge status={document.status} />
      </div>
      <dl className="mt-4 grid gap-3 sm:grid-cols-2">
        <EvidenceMeta label="Reviewed" value={formatDate(document.reviewedAt)} />
        <EvidenceMeta label="Expires" value={formatDate(document.expiresAt)} />
      </dl>
    </article>
  );
}

function CertificationCard({
  certification
}: {
  certification: WorkerVerificationCertificationEvidence;
}) {
  return (
    <article className="rounded-md border bg-card p-4">
      <div className="flex items-start justify-between gap-3">
        <div>
          <p className="font-semibold">{certification.certificateName}</p>
          <p className="mt-1 text-xs text-muted-foreground">
            {certification.issuingAuthority || certification.occupationSlug || "Certification"}
          </p>
        </div>
        <VerificationStatusBadge status={certification.status} />
      </div>
      <dl className="mt-4 grid gap-3 sm:grid-cols-2">
        <EvidenceMeta label="Verified" value={formatDate(certification.verifiedAt)} />
        <EvidenceMeta label="Expires" value={formatDate(certification.expiryDate)} />
      </dl>
    </article>
  );
}

type EvidenceSection = "checks" | "documents" | "certifications" | "providerHistory";

export function VerificationEvidencePanel({
  evidence,
  showAdminFields = false,
  compact = false,
  sections = ["checks", "documents", "certifications", "providerHistory"]
}: {
  evidence: WorkerVerificationEvidence;
  showAdminFields?: boolean;
  compact?: boolean;
  sections?: EvidenceSection[];
}) {
  const latestChecks = evidence.checks.filter((check) => check.isLatestForCheckType);
  const historyChecks = evidence.checks.filter((check) => !check.isLatestForCheckType);
  const documents = evidence.documents.filter((document) => document.isLatestAttempt);
  const certifications = evidence.certifications.filter(
    (certification) => certification.isLatestAttempt
  );

  const show = (s: EvidenceSection) => sections.includes(s);

  return (
    <section className="space-y-4">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
        <div className="min-w-0">
          <div className="flex items-center gap-2">
            <ShieldCheck className="h-5 w-5 text-primary" aria-hidden="true" />
            <h2 className="text-base font-semibold">Verification evidence</h2>
          </div>
          <p className="mt-1 text-sm text-muted-foreground">
            {evidence.workerName} - {evidence.primaryOccupation || evidence.overallStatus}
          </p>
        </div>
        <VerificationStatusBadge status={evidence.overallStatus} />
      </div>

      <div className="grid gap-3 sm:grid-cols-3">
        <div className="rounded-md border bg-muted/20 p-3">
          <BadgeCheck className="h-4 w-4 text-primary" aria-hidden="true" />
          <p className="mt-2 text-xs text-muted-foreground">Provider checks</p>
          <p className="text-lg font-semibold">{latestChecks.length}</p>
        </div>
        <div className="rounded-md border bg-muted/20 p-3">
          <FileText className="h-4 w-4 text-primary" aria-hidden="true" />
          <p className="mt-2 text-xs text-muted-foreground">Documents</p>
          <p className="text-lg font-semibold">{documents.length}</p>
        </div>
        <div className="rounded-md border bg-muted/20 p-3">
          <CheckCircle2 className="h-4 w-4 text-primary" aria-hidden="true" />
          <p className="mt-2 text-xs text-muted-foreground">Certifications</p>
          <p className="text-lg font-semibold">{certifications.length}</p>
        </div>
      </div>

      {show("checks") && latestChecks.length > 0 ? (
        <div className={cn("grid gap-3", compact ? "" : "lg:grid-cols-2")}>
          {latestChecks.map((check) => (
            <CheckCard check={check} key={check.id} showAdminFields={showAdminFields} />
          ))}
        </div>
      ) : null}

      {show("checks") && latestChecks.length === 0 ? (
        <p className="rounded-md border border-dashed p-4 text-center text-sm text-muted-foreground">
          No provider checks recorded.
        </p>
      ) : null}

      {show("documents") && certifications.length > 0 ? (
        <div>
          <h3 className="mb-2 text-sm font-semibold">Certifications</h3>
          <div className={cn("grid gap-3", compact ? "" : "lg:grid-cols-2")}>
            {certifications.map((certification) => (
              <CertificationCard
                certification={certification}
                key={certification.certificationId}
              />
            ))}
          </div>
        </div>
      ) : null}

      {show("documents") && documents.length > 0 ? (
        <div>
          <h3 className="mb-2 text-sm font-semibold">Reviewed documents</h3>
          <div className={cn("grid gap-3", compact ? "" : "lg:grid-cols-2")}>
            {documents.map((document) => (
              <DocumentCard document={document} key={document.documentId} />
            ))}
          </div>
        </div>
      ) : null}

      {show("documents") && documents.length === 0 ? (
        <p className="rounded-md border border-dashed p-4 text-center text-sm text-muted-foreground">
          No reviewed documents yet.
        </p>
      ) : null}

      {show("providerHistory") && showAdminFields && historyChecks.length > 0 ? (
        <div>
          <h3 className="mb-2 text-sm font-semibold">Provider attempt history</h3>
          <div className="grid gap-3">
            {historyChecks.map((check) => (
              <CheckCard check={check} key={check.id} showAdminFields />
            ))}
          </div>
        </div>
      ) : null}

      {show("providerHistory") && showAdminFields && historyChecks.length === 0 ? (
        <p className="rounded-md border border-dashed p-4 text-center text-sm text-muted-foreground">
          No provider attempt history.
        </p>
      ) : null}
    </section>
  );
}
