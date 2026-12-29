import Link from "next/link";
import {
  AlertTriangle,
  CheckCircle2,
  CircleDashed,
  Clock3,
  FileCheck2,
  Loader2,
  ShieldCheck,
  UploadCloud,
  UserCheck,
  XCircle
} from "lucide-react";
import type { ElementType, ReactNode } from "react";

import { Button } from "@/components/ui/button";
import { cn } from "@/lib/utils";
import type {
  TrustIndicator,
  VerificationAuditEvent,
  VerificationRequirement,
  VerificationStatus,
  VerificationSummary
} from "@/features/verification/types/verification.types";

export function getVerificationStatusMeta(status?: VerificationStatus) {
  const normalized = String(status ?? "NotStarted").toLowerCase();

  if (
    [
      "verified",
      "approved",
      "complete",
      "completed",
      "verifiedevidenceavailable",
      "verified evidence available"
    ].includes(normalized)
  ) {
    return {
      label: "Verified",
      tone: "success",
      icon: CheckCircle2,
      isActive: false,
      isRetryable: false
    };
  }

  if (["rejected", "failed"].includes(normalized)) {
    return {
      label: normalized === "failed" ? "Verification failed" : "Rejected",
      tone: "danger",
      icon: XCircle,
      isActive: false,
      isRetryable: false
    };
  }

  if (
    [
      "pending",
      "processing",
      "inprogress",
      "in progress",
      "submitted",
      "inreview",
      "in review",
      "underreview",
      "under review"
    ].includes(normalized)
  ) {
    return {
      label:
        normalized === "processing"
          ? "Processing"
          : normalized === "submitted"
            ? "Submitted"
            : "Verification pending",
      tone: "pending",
      icon: Clock3,
      isActive: ["processing", "inprogress", "in progress"].includes(normalized),
      isRetryable: false
    };
  }

  if (
    [
      "manualreviewrequired",
      "manual review required",
      "requiresmanualreview",
      "requires manual review",
      "consentrequired",
      "consent required"
    ].includes(normalized)
  ) {
    return {
      label: normalized.includes("consent") ? "Consent required" : "Manual review required",
      tone: "warning",
      icon: AlertTriangle,
      isActive: false,
      isRetryable: false
    };
  }

  if (["requiresresubmission", "requires resubmission"].includes(normalized)) {
    return {
      label: "Resubmission required",
      tone: "warning",
      icon: AlertTriangle,
      isActive: false,
      isRetryable: false
    };
  }

  if (["actionrequired", "action required"].includes(normalized)) {
    return {
      label: "Action required",
      tone: "warning",
      icon: AlertTriangle,
      isActive: false,
      isRetryable: false
    };
  }

  if (["providerunavailable", "provider unavailable"].includes(normalized)) {
    return {
      label: "Temporarily unavailable",
      tone: "warning",
      icon: AlertTriangle,
      isActive: false,
      isRetryable: true
    };
  }

  if (normalized === "expired") {
    return {
      label: "Expired",
      tone: "danger",
      icon: AlertTriangle,
      isActive: false,
      isRetryable: false
    };
  }

  return {
    label: "Not started",
    tone: "neutral",
    icon: CircleDashed,
    isActive: false,
    isRetryable: false
  };
}

function toneClass(tone: string) {
  if (tone === "success") return "border-emerald-200 bg-emerald-50 text-emerald-700";
  if (tone === "danger") return "border-destructive/30 bg-destructive/10 text-destructive";
  if (tone === "pending") return "border-amber-200 bg-amber-50 text-amber-800";
  if (tone === "warning") return "border-orange-200 bg-orange-50 text-orange-800";
  return "border-border bg-muted text-muted-foreground";
}

export function VerificationStatusBadge({
  status,
  label,
  isLoading
}: {
  status?: VerificationStatus;
  label?: string;
  isLoading?: boolean;
}) {
  const meta = getVerificationStatusMeta(status);

  if (isLoading && meta.isActive) {
    return (
      <span
        className={cn(
          "inline-flex items-center gap-1 rounded-md border px-2.5 py-1 text-xs font-medium",
          toneClass("neutral")
        )}
      >
        <Loader2 className="h-3.5 w-3.5 animate-spin" aria-hidden="true" />
        Checking…
      </span>
    );
  }

  const Icon = meta.icon;

  return (
    <span
      className={cn(
        "inline-flex items-center gap-1 rounded-md border px-2.5 py-1 text-xs font-medium",
        toneClass(meta.tone)
      )}
    >
      <Icon className="h-3.5 w-3.5" aria-hidden="true" />
      {label ?? meta.label}
    </span>
  );
}

export function getLifeStatusMeta(status?: string | null) {
  const normalized = String(status ?? "").toLowerCase();

  if (normalized === "alive") {
    return { label: "Alive", tone: "success", icon: CheckCircle2 };
  }

  if (normalized === "deceased") {
    return { label: "Deceased", tone: "danger", icon: XCircle };
  }

  if (normalized === "unknown") {
    return { label: "Unknown", tone: "warning", icon: AlertTriangle };
  }

  return { label: "Not checked", tone: "neutral", icon: CircleDashed };
}

export function LifeStatusBadge({ status }: { status?: string | null }) {
  const meta = getLifeStatusMeta(status);
  const Icon = meta.icon;

  return (
    <span
      className={cn(
        "inline-flex items-center gap-1 rounded-md border px-2.5 py-1 text-xs font-medium",
        toneClass(meta.tone)
      )}
    >
      <Icon className="h-3.5 w-3.5" aria-hidden="true" />
      {meta.label}
    </span>
  );
}

export function TrustBadge({ indicator }: { indicator: TrustIndicator }) {
  const verified = getVerificationStatusMeta(indicator.status).tone === "success";

  return (
    <span
      className={cn(
        "inline-flex items-center gap-1 rounded-md border px-2.5 py-1 text-xs font-medium",
        verified
          ? "border-primary/30 bg-primary/10 text-primary"
          : "border-border bg-muted text-muted-foreground"
      )}
      title={indicator.description}
    >
      <ShieldCheck className="h-3.5 w-3.5" aria-hidden="true" />
      {indicator.label}
    </span>
  );
}

export function VerificationProgressCard({ summary }: { summary: VerificationSummary }) {
  const progress = Math.min(100, Math.max(0, Math.round(summary.progressPercent || 0)));

  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
        <div>
          <h2 className="text-base font-semibold">Trust profile progress</h2>
          <p className="mt-1 text-sm text-muted-foreground">
            {summary.nextAction || "Keep verification details current."}
          </p>
        </div>
        <VerificationStatusBadge status={summary.status} />
      </div>
      <div className="mt-5">
        <div className="flex justify-between text-xs text-muted-foreground">
          <span>Progress</span>
          <span>{progress}%</span>
        </div>
        <div className="mt-2 h-2 overflow-hidden rounded-full bg-muted">
          <div
            className="h-full bg-primary transition-[width] duration-300"
            style={{ width: `${progress}%` }}
          />
        </div>
      </div>
    </section>
  );
}

export function VerificationRequirementList({
  requirements,
  title = "Verification requirements"
}: {
  requirements: VerificationRequirement[];
  title?: string;
}) {
  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex items-center gap-2">
        <FileCheck2 className="h-5 w-5 text-primary" aria-hidden="true" />
        <h2 className="text-base font-semibold">{title}</h2>
      </div>
      {requirements.length ? (
        <div className="mt-4 divide-y">
          {requirements.map((requirement) => (
            <div
              className="grid gap-3 py-3 sm:grid-cols-[1fr_auto]"
              key={`${requirement.code}-${requirement.id ?? requirement.name}`}
            >
              <div className="min-w-0">
                <div className="flex flex-wrap items-center gap-2">
                  <p className="font-medium">{requirement.name}</p>
                  <span className="rounded bg-muted px-2 py-0.5 text-xs text-muted-foreground">
                    {requirement.level}
                  </span>
                </div>
                {requirement.description ? (
                  <p className="mt-1 text-sm text-muted-foreground">{requirement.description}</p>
                ) : null}
                {requirement.rejectionReason ? (
                  <p className="mt-2 rounded-md bg-destructive/10 p-2 text-sm text-destructive">
                    Rejection reason: {requirement.rejectionReason}
                  </p>
                ) : null}
              </div>
              <div className="flex flex-wrap items-center gap-2 sm:justify-end">
                <VerificationStatusBadge
                  status={requirement.status}
                  label={requirement.isCompleted ? "Completed" : undefined}
                />
                {requirement.actionHref ? (
                  <Button asChild size="sm" variant={requirement.isMissing ? "default" : "outline"}>
                    <Link href={requirement.actionHref}>
                      {requirement.actionLabel ?? "Continue"}
                    </Link>
                  </Button>
                ) : null}
              </div>
            </div>
          ))}
        </div>
      ) : (
        <p className="mt-4 rounded-md border border-dashed p-6 text-center text-sm text-muted-foreground">
          No verification requirements are configured yet.
        </p>
      )}
    </section>
  );
}

export function VerificationConsentCard({
  accepted,
  isSaving,
  onAccept
}: {
  accepted?: boolean;
  isSaving?: boolean;
  onAccept: () => void;
}) {
  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
        <div>
          <h2 className="text-base font-semibold">Verification consent</h2>
          <p className="mt-1 text-sm text-muted-foreground">
            Vettly uses your consent to start identity and document verification checks. Sensitive
            reports are not shown to normal users.
          </p>
        </div>
        <VerificationStatusBadge
          status={accepted ? "Verified" : "ConsentRequired"}
          label={accepted ? "Consent saved" : "Consent required"}
        />
      </div>
      {!accepted ? (
        <Button className="mt-4" disabled={isSaving} onClick={onAccept} type="button">
          <ShieldCheck className="h-4 w-4" aria-hidden="true" />
          {isSaving ? "Saving" : "Accept and continue"}
        </Button>
      ) : null}
    </section>
  );
}

export function VerificationDocumentUploadCard({
  children,
  title,
  description
}: {
  children: ReactNode;
  title: string;
  description?: string;
}) {
  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex items-start gap-2">
        <UploadCloud className="mt-0.5 h-5 w-5 text-primary" aria-hidden="true" />
        <div>
          <h2 className="text-base font-semibold">{title}</h2>
          {description ? <p className="mt-1 text-sm text-muted-foreground">{description}</p> : null}
        </div>
      </div>
      <div className="mt-4">{children}</div>
    </section>
  );
}

export function VerificationAuditTimeline({ events }: { events: VerificationAuditEvent[] }) {
  return (
    <section className="rounded-md border bg-card p-5">
      <h2 className="text-base font-semibold">Review timeline</h2>
      {events.length ? (
        <div className="mt-4 space-y-3">
          {events.map((event) => (
            <div
              className="grid gap-3 rounded-md border bg-muted/20 p-3 sm:grid-cols-[1fr_auto]"
              key={event.id}
            >
              <div>
                <p className="font-medium">{event.label}</p>
                {event.description ? (
                  <p className="mt-1 text-sm text-muted-foreground">{event.description}</p>
                ) : null}
                {event.actorName ? (
                  <p className="mt-1 text-xs text-muted-foreground">{event.actorName}</p>
                ) : null}
              </div>
              <div className="sm:text-right">
                <VerificationStatusBadge status={event.status} />
                <p className="mt-1 text-xs text-muted-foreground">{formatDate(event.createdAt)}</p>
              </div>
            </div>
          ))}
        </div>
      ) : (
        <p className="mt-4 rounded-md border border-dashed p-6 text-center text-sm text-muted-foreground">
          No review activity yet.
        </p>
      )}
    </section>
  );
}

export function VerificationResultSummaryCard({ summary }: { summary: VerificationSummary }) {
  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
        <div>
          <h2 className="text-base font-semibold">Verification result</h2>
          <p className="mt-1 text-sm text-muted-foreground">
            {summary.rejectionReason ??
              summary.nextAction ??
              "Verification status is based on the latest backend review result."}
          </p>
        </div>
        <VerificationStatusBadge status={summary.status} />
      </div>
      {summary.trustIndicators.length ? (
        <div className="mt-4 flex flex-wrap gap-2">
          {summary.trustIndicators.map((indicator) => (
            <TrustBadge indicator={indicator} key={indicator.key} />
          ))}
        </div>
      ) : null}
    </section>
  );
}

export function VerificationMetricCard({
  icon: Icon,
  label,
  value
}: {
  icon: ElementType;
  label: string;
  value: string | number;
}) {
  return (
    <div className="rounded-md border bg-card p-5">
      <Icon className="h-5 w-5 text-primary" aria-hidden="true" />
      <p className="mt-3 text-sm text-muted-foreground">{label}</p>
      <p className="mt-1 text-2xl font-semibold">{value}</p>
    </div>
  );
}

export function VerificationSignalTile({
  icon: Icon = ShieldCheck,
  label,
  status,
  value,
  caption
}: {
  icon?: ElementType;
  label: string;
  status?: VerificationStatus;
  value?: string;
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
      </div>
      <p className="mt-3 text-xs text-muted-foreground">{label}</p>
      <p className="mt-1 truncate text-sm font-semibold">{value ?? meta.label}</p>
      {caption ? <p className="mt-1 text-xs text-muted-foreground">{caption}</p> : null}
    </div>
  );
}

export function SouthAfricanIdentityVerificationPanel({
  summary,
  title = "South African identity verification"
}: {
  summary?: VerificationSummary;
  title?: string;
}) {
  return (
    <VerificationFlowPanel
      title={title}
      description="SA ID verification, alive/death status, passive liveness, and face match are tracked as separate trust signals."
      checks={[
        {
          key: "sa-id",
          label: "SAID Verification",
          status: summary?.saIdStatus ?? summary?.identityStatus
        },
        { key: "alive-death", label: "Alive/Death Status", status: summary?.aliveDeathStatus },
        { key: "passive-liveness", label: "Passive Liveness", status: summary?.livenessStatus },
        {
          key: "face-match",
          label: "Face Match",
          status: summary?.faceMatchStatus ?? summary?.selfieStatus
        }
      ]}
    />
  );
}

export function PassportVerificationPanel({
  passportNumber,
  summary,
  title = "Passport verification"
}: {
  passportNumber?: string | null;
  summary?: VerificationSummary;
  title?: string;
}) {
  return (
    <VerificationFlowPanel
      title={title}
      description={
        passportNumber
          ? `Passport ${maskValue(passportNumber)}`
          : "Passport upload, OCR, liveness, face match, and manual review are tracked by the backend."
      }
      checks={[
        { key: "passport-upload", label: "Passport Upload", status: summary?.documentStatus },
        { key: "passport-ocr", label: "Passport OCR", status: summary?.passportOcrStatus },
        { key: "passive-liveness", label: "Passive Liveness", status: summary?.livenessStatus },
        {
          key: "face-match",
          label: "Face Match Standard",
          status: summary?.faceMatchStatus ?? summary?.selfieStatus
        },
        {
          key: "manual-review",
          label: "Manual Review",
          status: summary?.identityStatus ?? summary?.passportStatus,
          rejectionReason: summary?.rejectionReason
        }
      ]}
    />
  );
}

export function CompanyDocumentUploadPanel({ summary }: { summary?: VerificationSummary }) {
  const items = [
    {
      label: "Company registration / CIPC document",
      level: "Required",
      status: summary?.companyDocumentStatus ?? summary?.documentStatus
    },
    {
      label: "Proof of address",
      level: "Required",
      status: findRequirementStatus(summary, "proof")
    },
    { label: "Tax clearance", level: "Recommended", status: findRequirementStatus(summary, "tax") }
  ];

  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex items-center gap-2">
        <UploadCloud className="h-5 w-5 text-primary" aria-hidden="true" />
        <h2 className="text-base font-semibold">Company document uploads</h2>
      </div>
      <div className="mt-4 grid gap-3 md:grid-cols-2">
        {items.map((item) => (
          <div className="rounded-md border bg-background p-3" key={item.label}>
            <div className="flex items-start justify-between gap-3">
              <div>
                <p className="text-sm font-medium">{item.label}</p>
                <p className="mt-1 text-xs text-muted-foreground">
                  {item.level === "Required"
                    ? "Required for company verification"
                    : "Recommended; does not block progress"}
                </p>
              </div>
              <VerificationStatusBadge status={item.status} />
            </div>
            <span
              className={cn(
                "mt-3 inline-flex rounded-md px-2 py-0.5 text-xs font-medium",
                item.level === "Required"
                  ? "bg-primary/10 text-primary"
                  : "bg-muted text-muted-foreground"
              )}
            >
              {item.level}
            </span>
          </div>
        ))}
      </div>
    </section>
  );
}

function VerificationFlowPanel({
  title,
  description,
  checks
}: {
  title: string;
  description: string;
  checks: Array<{
    key: string;
    label: string;
    status?: VerificationStatus | null;
    rejectionReason?: string | null;
  }>;
}) {
  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex items-start gap-2">
        <UserCheck className="mt-0.5 h-5 w-5 text-primary" aria-hidden="true" />
        <div>
          <h2 className="text-base font-semibold">{title}</h2>
          <p className="mt-1 text-sm text-muted-foreground">{description}</p>
        </div>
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
              <VerificationStatusBadge status={check.status ?? "NotStarted"} />
            </div>
          </div>
        ))}
      </div>
    </section>
  );
}

function findRequirementStatus(summary: VerificationSummary | undefined, needle: string) {
  const normalizedNeedle = needle.toLowerCase();
  return summary?.requirements.find((requirement) =>
    `${requirement.code} ${requirement.name}`.toLowerCase().includes(normalizedNeedle)
  )?.status;
}

function maskValue(value: string) {
  if (value.length <= 4) return value;
  return `${"*".repeat(Math.max(value.length - 4, 0))}${value.slice(-4)}`;
}

function formatDate(value?: string | null) {
  if (!value) return "Not set";
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return value;
  return new Intl.DateTimeFormat("en-ZA", {
    day: "2-digit",
    month: "short",
    year: "numeric"
  }).format(date);
}
