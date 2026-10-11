import { useMemo, useState, type ReactNode } from "react";
import { createPortal } from "react-dom";
import {
  Activity,
  AlertTriangle,
  Award,
  CheckCircle2,
  Coins,
  PlayCircle,
  RefreshCcw,
  FileCheck2,
  FileText,
  History,
  ShieldCheck
} from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { FileViewer } from "@/components/ui/FileViewer";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { Textarea } from "@/components/ui/textarea";
import {
  useGetVerificationDocumentHistoryQuery,
  useGetAdminWorkerVerificationEvidenceQuery,
  useGetVerificationDocumentReviewQuery,
  useGetVerificationDocumentsQuery,
  useGetVerificationTransactionsQuery,
  useReconcileVerificationMutation,
  useRestartVerificationMutation,
  useRetryVerificationMutation,
  useReviewVerificationDocumentMutation,
  useReviewVerificationMutation
} from "@/features/admin/api/adminApi";
import {
  useGetPendingCertificationsQuery,
  useReviewCertificationMutation
} from "@/features/admin/api/adminCertificationApi";
import { useApproveWorkerProfileMutation } from "@/features/admin/api/adminWorkerApi";
import type {
  AdminReviewDecision,
  AdminCertificationQueueItem,
  AdminVerificationTransaction,
  VerificationDocumentQueueItem,
  VerificationDocumentReviewDetail
} from "@/features/admin/types/admin.types";
import type { WorkerVerificationCheckEvidence } from "@/features/verification/types/verification.types";
import { VerificationEvidencePanel } from "@/features/verification/components/VerificationEvidencePanel";
import {
  getVerificationStatusMeta,
  VerificationStatusBadge
} from "@/features/verification/components/verificationUi";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

const pageSize = 10;
const statusOptions = [
  "Pending",
  "UnderReview",
  "InReview",
  "Verified",
  "Approved",
  "Rejected",
  "Expired",
  "All"
];

type PendingAction =
  | {
      scope: "document";
      decision: "UnderReview" | "Approved" | "Verified" | "Rejected" | "Expired";
      label: string;
    }
  | {
      scope: "verification";
      decision: "UnderReview" | "Approved" | "Verified" | "Rejected" | "Expired";
      label: string;
    };

type VerificationOperation = "reconcile" | "retry" | "restart";

function FullScreenModal({ children, isOpen }: { children: ReactNode; isOpen: boolean }) {
  if (!isOpen || typeof document === "undefined") {
    return null;
  }

  return createPortal(
    <div className="animate-overlay-in fixed inset-0 z-[9999] flex items-center justify-center bg-black/45 p-4 backdrop-blur-sm">
      <div className="animate-modal-in">{children}</div>
    </div>,
    document.body
  );
}

function VerificationOperationConfirmDialog({
  operation,
  isSaving,
  restartReason,
  onCancel,
  onConfirm
}: {
  operation: VerificationOperation | null;
  isSaving: boolean;
  restartReason: string;
  onCancel: () => void;
  onConfirm: () => void;
}) {
  if (!operation) {
    return null;
  }

  const isRestart = operation === "restart";
  const isRetry = operation === "retry";
  const trimmedRestartReason = restartReason.trim();
  const confirmDisabled = isSaving || (isRestart && trimmedRestartReason.length < 3);
  const title =
    operation === "reconcile"
      ? "Reconcile verification"
      : isRetry
        ? "Retry provider check"
        : "Restart verification";
  const confirmLabel =
    operation === "reconcile" ? "Reconcile" : isRetry ? "Confirm retry" : "Confirm restart";

  return (
    <FullScreenModal isOpen>
      <div className="w-[min(92vw,32rem)] rounded-md border bg-card p-5 shadow-xl">
        <div className="flex items-start gap-3">
          {operation === "reconcile" ? (
            <RefreshCcw className="mt-0.5 h-5 w-5 text-primary" aria-hidden="true" />
          ) : isRetry ? (
            <Coins className="mt-0.5 h-5 w-5 text-amber-600" aria-hidden="true" />
          ) : (
            <AlertTriangle className="mt-0.5 h-5 w-5 text-destructive" aria-hidden="true" />
          )}
          <div>
            <h2 className="text-base font-semibold">{title}</h2>
            <p className="mt-2 text-sm text-muted-foreground">
              {operation === "reconcile"
                ? "This is a free local database status refresh. It reconciles saved verification state without starting a provider request."
                : isRetry
                  ? "This asks the backend to retry the eligible provider operation and may use VerifyNow credits."
                  : "This may create a fresh verification attempt. Confirm only when the current attempt should be abandoned or replaced."}
            </p>
          </div>
        </div>

        {isRestart ? (
          <div className="mt-4 rounded-md border bg-muted/20 p-3">
            <p className="text-xs font-medium uppercase tracking-wide text-muted-foreground">
              Admin reason
            </p>
            <p className="mt-1 whitespace-pre-wrap break-words text-sm">
              {trimmedRestartReason || "A restart reason is required."}
            </p>
          </div>
        ) : null}

        <div className="mt-5 flex justify-end gap-2">
          <Button disabled={isSaving} onClick={onCancel} type="button" variant="outline">
            Cancel
          </Button>
          <Button
            disabled={confirmDisabled}
            onClick={onConfirm}
            type="button"
            variant={isRestart ? "destructive" : "default"}
          >
            {isSaving ? "Working..." : confirmLabel}
          </Button>
        </div>
      </div>
    </FullScreenModal>
  );
}

function formatDate(value?: string | null) {
  if (!value) {
    return "Not set";
  }

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return value;
  }

  return new Intl.DateTimeFormat("en-ZA", {
    day: "2-digit",
    month: "short",
    year: "numeric"
  }).format(date);
}

function maskSensitiveIdentifier(value?: string | null) {
  if (!value) return "—";
  const normalized = value.trim();
  if (normalized.length <= 4) return "****";
  return `${"*".repeat(Math.min(8, normalized.length - 4))}${normalized.slice(-4)}`;
}

function getStatusTone(status: string) {
  const tone = getVerificationStatusMeta(status).tone;

  if (tone === "success") {
    return "border-primary/30 bg-primary/10 text-primary";
  }

  if (tone === "danger") {
    return "border-destructive/30 bg-destructive/10 text-destructive";
  }

  if (tone === "warning") {
    return "border-orange-200 bg-orange-50 text-orange-800";
  }

  if (tone === "neutral") {
    return "border-border bg-muted text-muted-foreground";
  }

  return "border-amber-300 bg-amber-50 text-amber-800";
}

function StatusBadge({ status }: { status: string }) {
  return <VerificationStatusBadge status={status} />;
}

function isPositiveReviewStatus(status: string) {
  const normalizedStatus = status.toLowerCase();

  return normalizedStatus === "approved" || normalizedStatus === "verified";
}

function QueueItem({
  item,
  isSelected,
  onSelect
}: {
  item: VerificationDocumentQueueItem;
  isSelected: boolean;
  onSelect: () => void;
}) {
  return (
    <button
      className={cn(
        "w-full rounded-md border bg-card p-3 text-left transition-colors hover:border-primary/50 hover:bg-muted/30",
        isSelected ? "border-primary bg-primary/5" : ""
      )}
      onClick={onSelect}
      type="button"
    >
      <div className="flex items-start justify-between gap-2">
        <div className="min-w-0 flex-1">
          <p className="truncate text-xs font-medium text-muted-foreground">{item.documentType}</p>
          <p className="mt-0.5 truncate text-xs text-muted-foreground">
            {item.fileName || "No file name"}
          </p>
        </div>
        <StatusBadge status={item.status} />
      </div>
      <p className="mt-2 truncate text-xs text-muted-foreground">
        Submitted {formatDate(item.submittedAt)}
      </p>
    </button>
  );
}

type SelectedQueueItem = { type: "document"; id: number } | { type: "certification"; id: number };

type CombinedWorkerGroup = {
  workerProfileId: number;
  workerName: string;
  documents: VerificationDocumentQueueItem[];
  certifications: AdminCertificationQueueItem[];
  docStatusCounts: Record<string, number>;
  isAccountActive: boolean;
};

function groupByWorker(
  documents: VerificationDocumentQueueItem[],
  certifications: AdminCertificationQueueItem[]
): CombinedWorkerGroup[] {
  const map = new Map<number, CombinedWorkerGroup>();

  documents.forEach((doc) => {
    const existing = map.get(doc.workerProfileId) ?? {
      workerProfileId: doc.workerProfileId,
      workerName: doc.workerName,
      documents: [],
      certifications: [],
      docStatusCounts: {},
      isAccountActive: false
    };
    existing.documents.push(doc);
    existing.docStatusCounts[doc.status] = (existing.docStatusCounts[doc.status] ?? 0) + 1;
    existing.isAccountActive = existing.isAccountActive || Boolean(doc.isAccountActive);
    map.set(doc.workerProfileId, existing);
  });

  certifications.forEach((cert) => {
    const existing = map.get(cert.workerProfileId) ?? {
      workerProfileId: cert.workerProfileId,
      workerName: cert.workerFullName,
      documents: [],
      certifications: [],
      docStatusCounts: {},
      isAccountActive: false
    };
    existing.certifications.push(cert);
    existing.isAccountActive = existing.isAccountActive || Boolean(cert.isAccountActive);
    map.set(cert.workerProfileId, existing);
  });

  return Array.from(map.values());
}

function isReadyForActivation(group: CombinedWorkerGroup) {
  const allDocumentApproved =
    group.documents.length === 0 ||
    group.documents.every((document) => isPositiveReviewStatus(document.status));
  const allCertificationApproved =
    group.certifications.length === 0 ||
    group.certifications.every((cert) => isPositiveReviewStatus(cert.status));

  return (
    !group.isAccountActive &&
    (group.documents.length > 0 || group.certifications.length > 0) &&
    allDocumentApproved &&
    allCertificationApproved
  );
}

function WorkerGroup({
  group,
  isExpanded,
  onToggleExpand,
  activeTab,
  onTabChange,
  selectedItem,
  onSelectItem,
  onActivate,
  isActivating,
  verificationActions
}: {
  group: CombinedWorkerGroup;
  isExpanded: boolean;
  onToggleExpand: (workerId: number) => void;
  activeTab: "documents" | "certifications";
  onTabChange: (workerId: number, tab: "documents" | "certifications") => void;
  selectedItem: SelectedQueueItem | null;
  onSelectItem: (item: SelectedQueueItem) => void;
  onActivate?: (workerProfileId: number) => void;
  isActivating?: boolean;
  verificationActions?: { onStartAction: (action: PendingAction) => void };
}) {
  const hasBoth = group.documents.length > 0 && group.certifications.length > 0;
  const canActivate = isReadyForActivation(group);
  const activateLabel = canActivate ? "Activate account" : "Awaiting approval";

  return (
    <div className="overflow-hidden rounded-md border bg-card">
      <button
        className="flex w-full items-start justify-between gap-3 border-b px-4 py-3 text-left transition-colors hover:bg-muted/30"
        onClick={() => onToggleExpand(group.workerProfileId)}
        type="button"
      >
        <div>
          <h3 className="truncate text-sm font-semibold">{group.workerName}</h3>
          <p className="mt-1 text-xs text-muted-foreground">
            {[
              group.documents.length > 0 &&
                `${group.documents.length} document${group.documents.length === 1 ? "" : "s"}`,
              group.certifications.length > 0 &&
                `${group.certifications.length} certificate${group.certifications.length === 1 ? "" : "s"}`
            ]
              .filter(Boolean)
              .join(" · ")}
          </p>
        </div>
        <div className="flex flex-shrink-0 flex-wrap gap-1">
          {Object.entries(group.docStatusCounts).map(([status, count]) => (
            <span
              key={status}
              className={cn("rounded px-1.5 py-0.5 text-xs", getStatusTone(status))}
            >
              {count} {status}
            </span>
          ))}
          {group.certifications.length > 0 && (
            <span className={cn("rounded px-1.5 py-0.5 text-xs", getStatusTone("Pending"))}>
              {group.certifications.length} cert{group.certifications.length === 1 ? "" : "s"}
            </span>
          )}
          {canActivate && (
            <span className="rounded-md bg-emerald-50 px-2.5 py-1 text-[11px] font-semibold text-emerald-700">
              {activateLabel}
            </span>
          )}
        </div>
      </button>

      {isExpanded && (
        <div className="p-2">
          {canActivate && (
            <div className="mb-3 flex justify-end">
              <Button
                disabled={!canActivate || isActivating}
                onClick={(event) => {
                  event.stopPropagation();
                  onActivate?.(group.workerProfileId);
                }}
                size="sm"
                type="button"
              >
                {isActivating ? "Activating…" : "Activate account"}
              </Button>
            </div>
          )}

          {hasBoth && (
            <div className="mb-2 flex gap-0.5 rounded-md border bg-muted/40 p-0.5">
              <button
                className={cn(
                  "flex flex-1 items-center justify-center gap-1.5 rounded px-3 py-1.5 text-xs font-medium transition-colors",
                  activeTab === "documents"
                    ? "bg-primary text-primary-foreground"
                    : "text-muted-foreground hover:text-foreground"
                )}
                onClick={(e) => {
                  e.stopPropagation();
                  onTabChange(group.workerProfileId, "documents");
                }}
                type="button"
              >
                <FileText className="h-3 w-3" aria-hidden="true" />
                Documents
                <span
                  className={cn(
                    "rounded-full px-1.5 py-0.5 text-[10px] font-semibold",
                    activeTab === "documents"
                      ? "bg-primary-foreground/20 text-primary-foreground"
                      : "bg-muted text-muted-foreground"
                  )}
                >
                  {group.documents.length}
                </span>
              </button>
              <button
                className={cn(
                  "flex flex-1 items-center justify-center gap-1.5 rounded px-3 py-1.5 text-xs font-medium transition-colors",
                  activeTab === "certifications"
                    ? "bg-primary text-primary-foreground"
                    : "text-muted-foreground hover:text-foreground"
                )}
                onClick={(e) => {
                  e.stopPropagation();
                  onTabChange(group.workerProfileId, "certifications");
                }}
                type="button"
              >
                <Award className="h-3 w-3" aria-hidden="true" />
                Certificates
                <span
                  className={cn(
                    "rounded-full px-1.5 py-0.5 text-[10px] font-semibold",
                    activeTab === "certifications"
                      ? "bg-primary-foreground/20 text-primary-foreground"
                      : "bg-muted text-muted-foreground"
                  )}
                >
                  {group.certifications.length}
                </span>
              </button>
            </div>
          )}

          {(activeTab === "documents" || !hasBoth) && group.documents.length > 0 && (
            <div className="space-y-1">
              {group.documents.map((doc) => (
                <QueueItem
                  isSelected={
                    selectedItem?.type === "document" && selectedItem.id === doc.profileDocumentId
                  }
                  item={doc}
                  key={doc.profileDocumentId}
                  onSelect={() => onSelectItem({ type: "document", id: doc.profileDocumentId })}
                />
              ))}
            </div>
          )}

          {(activeTab === "certifications" || !hasBoth) && group.certifications.length > 0 && (
            <div className="space-y-1">
              {group.certifications.map((cert) => (
                <CertQueueItem
                  isSelected={
                    selectedItem?.type === "certification" &&
                    selectedItem.id === cert.certificationId
                  }
                  item={cert}
                  key={cert.certificationId}
                  onSelect={() => onSelectItem({ type: "certification", id: cert.certificationId })}
                />
              ))}
            </div>
          )}

          {verificationActions && (
            <div className="mt-2 border-t pt-2">
              <p className="mb-1.5 text-[10px] font-semibold uppercase tracking-wide text-muted-foreground">
                Verification
              </p>
              <div className="flex flex-wrap gap-1.5">
                <Button
                  onClick={() =>
                    verificationActions.onStartAction({
                      scope: "verification",
                      decision: "UnderReview",
                      label: "Mark verification under review"
                    })
                  }
                  size="sm"
                  type="button"
                  variant="outline"
                >
                  Mark under review
                </Button>
                <Button
                  onClick={() =>
                    verificationActions.onStartAction({
                      scope: "verification",
                      decision: "Verified",
                      label: "Verify profile"
                    })
                  }
                  size="sm"
                  type="button"
                >
                  Verify profile
                </Button>
                <Button
                  onClick={() =>
                    verificationActions.onStartAction({
                      scope: "verification",
                      decision: "Rejected",
                      label: "Reject verification"
                    })
                  }
                  size="sm"
                  type="button"
                  variant="destructive"
                >
                  Reject verification
                </Button>
              </div>
            </div>
          )}
        </div>
      )}
    </div>
  );
}

function DocumentPreview({ detail }: { detail: VerificationDocumentReviewDetail }) {
  if (detail.documentUrl && detail.contentType) {
    return (
      <FileViewer
        url={detail.documentUrl}
        contentType={detail.contentType}
        fileName={detail.fileName}
        className="min-h-96"
      />
    );
  }

  return (
    <div className="flex min-h-40 flex-col items-center justify-center rounded-md border border-dashed p-6 text-center text-sm text-muted-foreground">
      <FileText className="h-8 w-8" aria-hidden="true" />
      <p className="mt-3">No document preview available.</p>
    </div>
  );
}

function ReviewDetail({
  detail,
  action,
  actionExpiresAt,
  actionReason,
  actionError,
  isSaving,
  onActionExpiresAtChange,
  onActionReasonChange,
  onCancelAction,
  onConfirmAction,
  onStartAction
}: {
  detail: VerificationDocumentReviewDetail;
  action: PendingAction | null;
  actionExpiresAt: string;
  actionReason: string;
  actionError: string;
  isSaving: boolean;
  onActionExpiresAtChange: (value: string) => void;
  onActionReasonChange: (value: string) => void;
  onCancelAction: () => void;
  onConfirmAction: () => void;
  onStartAction: (action: PendingAction) => void;
}) {
  return (
    <section className="space-y-5 rounded-md border bg-card p-5">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
        <div>
          <div className="flex items-center gap-2">
            <FileCheck2 className="h-5 w-5 text-primary" aria-hidden="true" />
            <h2 className="text-lg font-semibold">{detail.documentType}</h2>
          </div>
          <p className="mt-1 text-sm text-muted-foreground">{detail.workerName}</p>
        </div>
        <StatusBadge status={detail.status} />
      </div>

      <div className="rounded-md border bg-muted/20 px-4 py-3">
        <div className="flex flex-wrap items-start justify-between gap-3">
          <dl className="flex flex-wrap gap-x-6 gap-y-2">
            <div>
              <dt className="text-[10px] font-medium uppercase tracking-wide text-muted-foreground">
                ID number
              </dt>
              <dd className="mt-0.5 text-sm font-semibold">
                {maskSensitiveIdentifier(detail.identityNumber)}
              </dd>
            </div>
            <div>
              <dt className="text-[10px] font-medium uppercase tracking-wide text-muted-foreground">
                Passport
              </dt>
              <dd className="mt-0.5 text-sm font-semibold">
                {maskSensitiveIdentifier(detail.passportNumber)}
              </dd>
            </div>
            <div>
              <dt className="text-[10px] font-medium uppercase tracking-wide text-muted-foreground">
                Profile ID
              </dt>
              <dd className="mt-0.5 text-sm font-semibold">{detail.workerProfileId ?? "—"}</dd>
            </div>
          </dl>
          <div className="flex flex-wrap gap-2">
            <label
              className={cn(
                "inline-flex cursor-default select-none items-center gap-2 rounded-md border px-2.5 py-1 text-xs font-medium",
                detail.isLatestAttempt !== false
                  ? "border-primary/30 bg-primary/10 text-primary"
                  : "border-border bg-muted/30 text-muted-foreground"
              )}
            >
              <input
                type="checkbox"
                checked={detail.isLatestAttempt !== false}
                readOnly
                className="pointer-events-none h-3.5 w-3.5 accent-primary"
              />
              Latest attempt
            </label>
            <label
              className={cn(
                "inline-flex cursor-default select-none items-center gap-2 rounded-md border px-2.5 py-1 text-xs font-medium",
                detail.replacementRequired
                  ? "border-amber-300 bg-amber-50 text-amber-800"
                  : "border-border bg-muted/30 text-muted-foreground"
              )}
            >
              <input
                type="checkbox"
                checked={Boolean(detail.replacementRequired)}
                readOnly
                className="pointer-events-none h-3.5 w-3.5 accent-primary"
              />
              Replacement required
            </label>
          </div>
        </div>
      </div>

      <DocumentPreview detail={detail} />

      <div className="flex flex-wrap items-center gap-x-5 gap-y-1.5 rounded-md border bg-muted/30 px-4 py-2.5 text-sm">
        <div className="flex items-center gap-2">
          <span className="text-xs text-muted-foreground">Submitted</span>
          <span className="font-semibold">{formatDate(detail.submittedAt)}</span>
        </div>
        <div className="hidden h-3.5 w-px bg-border sm:block" />
        <div className="flex items-center gap-2">
          <span className="text-xs text-muted-foreground">Expires</span>
          <span className="font-semibold">{formatDate(detail.expiresAt)}</span>
        </div>
      </div>

      {detail.currentReviewNotes ? (
        <div className="rounded-md border bg-muted/30 p-3 text-sm text-muted-foreground">
          {detail.currentReviewNotes}
        </div>
      ) : null}

      {detail.rejectionReason ? (
        <div className="rounded-md border border-destructive/20 bg-destructive/5 p-3 text-sm text-destructive">
          Rejection reason: {detail.rejectionReason}
        </div>
      ) : null}

      {detail.expiryNote ? (
        <div className="rounded-md border border-amber-200 bg-amber-50 p-3 text-sm text-amber-800">
          Expiry note: {detail.expiryNote}
        </div>
      ) : null}

      <FullScreenModal isOpen={!!action}>
        <div
          aria-labelledby="admin-review-action-title"
          aria-modal="true"
          className="w-full max-w-2xl rounded-md border bg-card p-5 shadow-xl"
          role="dialog"
        >
          <div className="flex items-start justify-between gap-4">
            <div>
              <h2 className="text-lg font-semibold" id="admin-review-action-title">
                {action?.label}
              </h2>
              <p className="mt-1 text-sm text-muted-foreground">
                Review {detail.documentType} for {detail.workerName}.
              </p>
            </div>
            <StatusBadge status={detail.status} />
          </div>

          <label className="mt-5 block text-sm font-medium" htmlFor="admin-review-reason">
            {action?.decision === "Rejected"
              ? "Rejection reason"
              : action?.decision === "Expired"
                ? "Expiry note"
                : "Review notes"}
          </label>
          <textarea
            className="mt-2 min-h-28 w-full rounded-md border border-input bg-background px-3 py-2 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
            id="admin-review-reason"
            onChange={(event) => onActionReasonChange(event.target.value)}
            placeholder={
              action?.decision === "Rejected"
                ? "Explain why this is being rejected."
                : action?.decision === "Expired"
                  ? "Explain why this document is expired or no longer valid."
                  : "Optional approval note."
            }
            value={actionReason}
          />
          <label className="mt-4 block text-sm font-medium" htmlFor="admin-review-expiry">
            Updated expiry date
          </label>
          <input
            className="mt-2 h-10 rounded-md border border-input bg-background px-3 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
            id="admin-review-expiry"
            min={new Date().toISOString().slice(0, 10)}
            onChange={(event) => onActionExpiresAtChange(event.target.value)}
            type="date"
            value={actionExpiresAt}
          />
          {actionError ? <p className="mt-2 text-sm text-destructive">{actionError}</p> : null}
          <div className="mt-5 flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">
            <Button disabled={isSaving} onClick={onCancelAction} type="button" variant="outline">
              Cancel
            </Button>
            <Button
              disabled={isSaving}
              onClick={onConfirmAction}
              type="button"
              variant={action?.decision === "Rejected" ? "destructive" : "default"}
            >
              {isSaving ? "Saving" : action?.label}
            </Button>
          </div>
        </div>
      </FullScreenModal>

      {!action ? (
        <div className="flex flex-col gap-2 border-t pt-4">
          <p className="text-xs font-medium uppercase tracking-wide text-muted-foreground">
            Document
          </p>
          <div className="flex flex-wrap gap-2">
            <Button
              onClick={() =>
                onStartAction({
                  scope: "document",
                  decision: "UnderReview",
                  label: "Mark under review"
                })
              }
              type="button"
              variant="outline"
            >
              Mark under review
            </Button>
            <Button
              onClick={() =>
                onStartAction({
                  scope: "document",
                  decision: "Approved",
                  label: "Approve document"
                })
              }
              type="button"
            >
              <CheckCircle2 className="h-4 w-4" aria-hidden="true" />
              Approve document
            </Button>
            <Button
              onClick={() =>
                onStartAction({ scope: "document", decision: "Rejected", label: "Reject document" })
              }
              type="button"
              variant="outline"
            >
              Reject document
            </Button>
            <Button
              onClick={() =>
                onStartAction({ scope: "document", decision: "Expired", label: "Mark expired" })
              }
              type="button"
              variant="outline"
            >
              Mark expired
            </Button>
          </div>
        </div>
      ) : null}
    </section>
  );
}

function ReviewHistory({ profileDocumentId }: { profileDocumentId: number }) {
  const { data, isLoading, isFetching, isError, refetch } = useGetVerificationDocumentHistoryQuery(
    profileDocumentId,
    { skip: !profileDocumentId }
  );

  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex items-center gap-2">
        <History className="h-5 w-5 text-primary" aria-hidden="true" />
        <h2 className="text-base font-semibold">Review history</h2>
      </div>

      {isLoading || isFetching ? <LoadingState label="Loading history" /> : null}

      {!isLoading && !isFetching && isError ? (
        <div className="mt-4">
          <ErrorState description="Unable to load review history." onRetry={() => void refetch()} />
        </div>
      ) : null}

      {!isLoading && !isFetching && !isError && !data?.length ? (
        <p className="mt-4 rounded-md border border-dashed p-4 text-sm text-muted-foreground">
          No review history has been recorded yet.
        </p>
      ) : null}

      {!isLoading && !isFetching && !isError && data?.length ? (
        <div className="mt-4 space-y-3">
          {data.map((item) => (
            <div className="rounded-md border p-3 text-sm" key={item.id}>
              <div className="flex flex-wrap items-center justify-between gap-2">
                <p className="font-medium">{item.reviewerName}</p>
                <StatusBadge status={item.status} />
              </div>
              <p className="mt-1 text-muted-foreground">{formatDate(item.reviewedAt)}</p>
              {item.reason ? <p className="mt-2 text-destructive">{item.reason}</p> : null}
              {item.notes ? <p className="mt-2 text-muted-foreground">{item.notes}</p> : null}
            </div>
          ))}
        </div>
      ) : null}
    </section>
  );
}

function TransactionMeta({
  label,
  value
}: {
  label: string;
  value?: string | number | boolean | null;
}) {
  return (
    <div className="min-w-0">
      <dt className="text-[10px] font-medium uppercase tracking-wide text-muted-foreground">
        {label}
      </dt>
      <dd className="mt-1 break-words text-sm font-medium">
        {value === null || value === undefined || value === "" ? "Not provided" : String(value)}
      </dd>
    </div>
  );
}

function VerificationTransactionsPanel({
  data,
  isLoading,
  isFetching,
  isError,
  onRefresh
}: {
  data: AdminVerificationTransaction[];
  isLoading: boolean;
  isFetching: boolean;
  isError: boolean;
  onRefresh: () => void;
}) {
  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
        <div>
          <div className="flex items-center gap-2">
            <Activity className="h-5 w-5 text-primary" aria-hidden="true" />
            <h2 className="text-base font-semibold">Provider transactions</h2>
          </div>
          <p className="mt-1 text-sm text-muted-foreground">
            Sanitized provider and audit metadata, newest first.
          </p>
        </div>
        <Button disabled={isFetching} onClick={onRefresh} size="sm" type="button" variant="outline">
          <RefreshCcw className="h-4 w-4" aria-hidden="true" />
          Refresh
        </Button>
      </div>

      {isLoading || isFetching ? <LoadingState label="Loading transactions" /> : null}

      {!isLoading && !isFetching && isError ? (
        <div className="mt-4">
          <ErrorState description="Unable to load verification transactions." onRetry={onRefresh} />
        </div>
      ) : null}

      {!isLoading && !isFetching && !isError && data.length === 0 ? (
        <p className="mt-4 rounded-md border border-dashed p-4 text-sm text-muted-foreground">
          No provider transactions have been recorded for this verification yet.
        </p>
      ) : null}

      {!isLoading && !isFetching && !isError && data.length > 0 ? (
        <div className="mt-4 space-y-3">
          {data.map((transaction) => (
            <article className="rounded-md border bg-muted/10 p-4" key={transaction.id}>
              <div className="flex flex-col gap-2 sm:flex-row sm:items-start sm:justify-between">
                <div>
                  <p className="font-semibold">
                    {transaction.operationType ?? "Verification operation"}
                  </p>
                  <p className="mt-1 text-xs text-muted-foreground">
                    {formatDate(transaction.createdAt)}
                  </p>
                </div>
                <span
                  className={cn(
                    "inline-flex w-fit items-center rounded-md border px-2.5 py-1 text-xs font-medium",
                    transaction.success === true
                      ? "border-emerald-200 bg-emerald-50 text-emerald-700"
                      : transaction.success === false
                        ? "border-red-200 bg-red-50 text-red-700"
                        : "border-border bg-muted text-muted-foreground"
                  )}
                >
                  {transaction.success === true
                    ? "Success"
                    : transaction.success === false
                      ? "Failed"
                      : "Recorded"}
                </span>
              </div>
              <dl className="mt-4 grid gap-3 sm:grid-cols-2">
                <TransactionMeta label="Provider" value={transaction.providerType} />
                <TransactionMeta label="Report type" value={transaction.reportType} />
                <TransactionMeta label="HTTP status" value={transaction.httpStatus} />
                <TransactionMeta label="Provider request" value={transaction.providerRequestId} />
                <TransactionMeta
                  label="Provider transaction"
                  value={transaction.providerTransactionId}
                />
                <TransactionMeta label="Remaining credits" value={transaction.remainingCredits} />
                <TransactionMeta label="Actor user" value={transaction.actorUserId} />
              </dl>
              {transaction.summary ? (
                <p className="mt-3 text-sm text-muted-foreground">{transaction.summary}</p>
              ) : null}
              {transaction.failureReason ? (
                <p className="mt-3 rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-700">
                  {transaction.failureReason}
                </p>
              ) : null}
            </article>
          ))}
        </div>
      ) : null}
    </section>
  );
}

function AdminVerificationOperationsPanel({
  checks,
  isBusy,
  onReconcile,
  onRetry,
  onRestart,
  restartReason,
  restartReasonError,
  onRestartReasonChange
}: {
  checks: WorkerVerificationCheckEvidence[];
  isBusy: boolean;
  onReconcile: () => void;
  onRetry: () => void;
  onRestart: () => void;
  restartReason: string;
  restartReasonError: string;
  onRestartReasonChange: (value: string) => void;
}) {
  const canReconcile = checks.some((check) => check.canReconcile || check.reconcileEligible);
  const canRetry = checks.some((check) => check.canRetry || check.retryEligible);
  const canRestart = checks.some((check) => check.canRestart || check.restartEligible);

  return (
    <section className="rounded-md border bg-card p-5">
      <div className="flex items-start gap-2">
        <RefreshCcw className="mt-0.5 h-5 w-5 text-primary" aria-hidden="true" />
        <div>
          <h2 className="text-base font-semibold">Verification operations</h2>
          <p className="mt-1 text-sm text-muted-foreground">
            Reconcile updates local state only. Retry can call the provider and may be billable.
          </p>
        </div>
      </div>
      <div className="mt-4 flex flex-wrap gap-2">
        {canReconcile ? (
          <Button disabled={isBusy} onClick={onReconcile} type="button" variant="outline">
            <RefreshCcw className="h-4 w-4" aria-hidden="true" />
            Reconcile local state
          </Button>
        ) : null}
        {canRetry ? (
          <Button disabled={isBusy} onClick={onRetry} type="button" variant="outline">
            <Coins className="h-4 w-4" aria-hidden="true" />
            Retry provider check
          </Button>
        ) : null}
      </div>
      {canRestart ? (
        <div className="mt-4 rounded-md border bg-muted/20 p-3">
          <label className="text-sm font-medium" htmlFor="verification-restart-reason">
            Restart reason
          </label>
          <Textarea
            className="mt-2 min-h-24"
            id="verification-restart-reason"
            onChange={(event) => onRestartReasonChange(event.target.value)}
            placeholder="Explain why this verification needs a fresh attempt."
            value={restartReason}
          />
          {restartReasonError ? (
            <p className="mt-2 text-sm text-destructive">{restartReasonError}</p>
          ) : null}
          <Button
            className="mt-3"
            disabled={isBusy || restartReason.trim().length < 3}
            onClick={onRestart}
            type="button"
            variant="outline"
          >
            <PlayCircle className="h-4 w-4" aria-hidden="true" />
            Restart verification
          </Button>
        </div>
      ) : null}
      {!canReconcile && !canRetry && !canRestart ? (
        <p className="mt-4 rounded-md border border-dashed p-4 text-sm text-muted-foreground">
          No admin operations are currently eligible for this verification.
        </p>
      ) : null}
    </section>
  );
}

function CertQueueItem({
  item,
  isSelected,
  onSelect
}: {
  item: AdminCertificationQueueItem;
  isSelected: boolean;
  onSelect: () => void;
}) {
  return (
    <button
      className={cn(
        "w-full rounded-md border bg-card p-3 text-left transition-colors hover:border-primary/50 hover:bg-muted/30",
        isSelected ? "border-primary bg-primary/5" : ""
      )}
      onClick={onSelect}
      type="button"
    >
      <div className="flex items-start justify-between gap-2">
        <div className="min-w-0 flex-1">
          <p className="truncate text-xs font-medium text-muted-foreground">
            {item.certificationName}
          </p>
          <p className="mt-0.5 truncate text-xs text-muted-foreground">
            {item.certificationTypeName ?? item.certificationTypeKey}
          </p>
        </div>
        <StatusBadge status={item.status} />
      </div>
      <p className="mt-2 truncate text-xs text-muted-foreground">
        Uploaded {formatDate(item.uploadedAt)}
      </p>
    </button>
  );
}

function CertificationReviewPanel({
  cert,
  action,
  actionReason,
  actionError,
  isSaving,
  onActionReasonChange,
  onCancelAction,
  onConfirmAction,
  onStartAction
}: {
  cert: AdminCertificationQueueItem;
  action: { decision: AdminReviewDecision; label: string } | null;
  actionReason: string;
  actionError: string;
  isSaving: boolean;
  onActionReasonChange: (value: string) => void;
  onCancelAction: () => void;
  onConfirmAction: () => void;
  onStartAction: (action: { decision: AdminReviewDecision; label: string }) => void;
}) {
  return (
    <section className="space-y-5 rounded-md border bg-card p-5">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
        <div>
          <div className="flex items-center gap-2">
            <Award className="h-5 w-5 text-primary" aria-hidden="true" />
            <h2 className="text-lg font-semibold">{cert.certificationName}</h2>
          </div>
          <p className="mt-1 text-sm text-muted-foreground">{cert.workerFullName}</p>
        </div>
        <StatusBadge status={cert.status} />
      </div>

      <div className="flex flex-wrap gap-2">
        <label
          className={cn(
            "inline-flex cursor-default select-none items-center gap-2 rounded-md border px-2.5 py-1 text-xs font-medium",
            cert.isLatestAttempt !== false
              ? "border-primary/30 bg-primary/10 text-primary"
              : "border-border bg-muted/30 text-muted-foreground"
          )}
        >
          <input
            type="checkbox"
            checked={cert.isLatestAttempt !== false}
            readOnly
            className="pointer-events-none h-3.5 w-3.5 accent-primary"
          />
          Latest attempt
        </label>
        <label
          className={cn(
            "inline-flex cursor-default select-none items-center gap-2 rounded-md border px-2.5 py-1 text-xs font-medium",
            cert.replacementRequired
              ? "border-amber-300 bg-amber-50 text-amber-800"
              : "border-border bg-muted/30 text-muted-foreground"
          )}
        >
          <input
            type="checkbox"
            checked={Boolean(cert.replacementRequired)}
            readOnly
            className="pointer-events-none h-3.5 w-3.5 accent-primary"
          />
          Replacement required
        </label>
      </div>

      {cert.fileUrl && cert.contentType ? (
        <FileViewer
          url={cert.fileUrl}
          contentType={cert.contentType}
          fileName={cert.fileName}
          className="min-h-96"
        />
      ) : (
        <div className="flex min-h-32 flex-col items-center justify-center rounded-md border border-dashed p-6 text-center text-sm text-muted-foreground">
          <FileText className="h-8 w-8" aria-hidden="true" />
          <p className="mt-3">No file preview available.</p>
        </div>
      )}

      <div className="flex flex-wrap items-center gap-x-5 gap-y-1.5 rounded-md border bg-muted/30 px-4 py-2.5 text-sm">
        <div className="flex items-center gap-2">
          <span className="text-xs text-muted-foreground">Issued</span>
          <span className="font-semibold">{formatDate(cert.issueDate)}</span>
        </div>
        <div className="hidden h-3.5 w-px bg-border sm:block" />
        <div className="flex items-center gap-2">
          <span className="text-xs text-muted-foreground">Expires</span>
          <span className="font-semibold">{formatDate(cert.expiryDate)}</span>
        </div>
        <div className="hidden h-3.5 w-px bg-border sm:block" />
        <div className="flex items-center gap-2">
          <span className="text-xs text-muted-foreground">Uploaded</span>
          <span className="font-semibold">{formatDate(cert.uploadedAt)}</span>
        </div>
      </div>

      <FullScreenModal isOpen={!!action}>
        <div
          aria-labelledby="cert-review-action-title"
          aria-modal="true"
          className="w-full max-w-2xl rounded-md border bg-card p-5 shadow-xl"
          role="dialog"
        >
          <div className="flex items-start justify-between gap-4">
            <div>
              <h2 className="text-lg font-semibold" id="cert-review-action-title">
                {action?.label}
              </h2>
              <p className="mt-1 text-sm text-muted-foreground">
                Review {cert.certificationName} for {cert.workerFullName}.
              </p>
            </div>
            <StatusBadge status={cert.status} />
          </div>

          <label className="mt-5 block text-sm font-medium" htmlFor="cert-review-reason">
            {action?.decision === "Rejected"
              ? "Rejection reason"
              : action?.decision === "Expired"
                ? "Expiry note"
                : "Review notes"}
          </label>
          <textarea
            className="mt-2 min-h-28 w-full rounded-md border border-input bg-background px-3 py-2 text-sm outline-none focus-visible:ring-2 focus-visible:ring-ring"
            id="cert-review-reason"
            onChange={(event) => onActionReasonChange(event.target.value)}
            placeholder={
              action?.decision === "Rejected"
                ? "Explain why this is being rejected."
                : action?.decision === "Expired"
                  ? "Explain why this certification is expired or no longer valid."
                  : "Optional approval note."
            }
            value={actionReason}
          />
          {actionError ? <p className="mt-2 text-sm text-destructive">{actionError}</p> : null}
          <div className="mt-5 flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">
            <Button disabled={isSaving} onClick={onCancelAction} type="button" variant="outline">
              Cancel
            </Button>
            <Button
              disabled={isSaving}
              onClick={onConfirmAction}
              type="button"
              variant={action?.decision === "Rejected" ? "destructive" : "default"}
            >
              {isSaving ? "Saving" : action?.label}
            </Button>
          </div>
        </div>
      </FullScreenModal>

      {!action ? (
        <div className="flex flex-col gap-2 border-t pt-4">
          <p className="text-xs font-medium uppercase tracking-wide text-muted-foreground">
            Certificate
          </p>
          <div className="flex flex-wrap gap-2">
            <Button
              onClick={() => onStartAction({ decision: "UnderReview", label: "Mark under review" })}
              type="button"
              variant="outline"
            >
              Mark under review
            </Button>
            <Button
              onClick={() => onStartAction({ decision: "Approved", label: "Approve certificate" })}
              type="button"
            >
              <CheckCircle2 className="h-4 w-4" aria-hidden="true" />
              Approve certificate
            </Button>
            <Button
              onClick={() => onStartAction({ decision: "Rejected", label: "Reject certificate" })}
              type="button"
              variant="destructive"
            >
              Reject certificate
            </Button>
            <Button
              onClick={() => onStartAction({ decision: "Expired", label: "Mark expired" })}
              type="button"
              variant="outline"
            >
              Mark expired
            </Button>
          </div>
        </div>
      ) : null}
    </section>
  );
}

function AdminVerificationContent() {
  const { showToast } = useToast();
  const [page, setPage] = useState(1);
  const [status, setStatus] = useState("Pending");
  const [selectedItem, setSelectedItem] = useState<SelectedQueueItem | null>(null);
  const [expandedWorkers, setExpandedWorkers] = useState<Set<number>>(new Set());
  const [workerTabs, setWorkerTabs] = useState<Record<number, "documents" | "certifications">>({});

  const [detailTab, setDetailTab] = useState<
    "evidence" | "documents" | "review" | "providerHistory" | "history"
  >("review");

  // Document action state
  const [pendingAction, setPendingAction] = useState<PendingAction | null>(null);
  const [actionReason, setActionReason] = useState("");
  const [actionExpiresAt, setActionExpiresAt] = useState("");
  const [actionError, setActionError] = useState("");
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [restartReason, setRestartReason] = useState("");
  const [restartReasonError, setRestartReasonError] = useState("");
  const [pendingVerificationOperation, setPendingVerificationOperation] =
    useState<VerificationOperation | null>(null);

  // Certification action state
  const [certAction, setCertAction] = useState<{
    decision: AdminReviewDecision;
    label: string;
  } | null>(null);
  const [certActionReason, setCertActionReason] = useState("");
  const [certActionError, setCertActionError] = useState("");
  const [certApiErrors, setCertApiErrors] = useState<string[]>([]);
  const queryParams = useMemo(
    () => ({
      page,
      pageSize,
      status: status === "All" ? undefined : status === "Verified" ? "Approved" : status
    }),
    [page, status]
  );
  const selectedDocId = selectedItem?.type === "document" ? selectedItem.id : 0;
  const selectedCertId = selectedItem?.type === "certification" ? selectedItem.id : null;

  const documentsQuery = useGetVerificationDocumentsQuery(queryParams);
  const detailQuery = useGetVerificationDocumentReviewQuery(selectedDocId, {
    skip: selectedItem?.type !== "document"
  });
  const [reviewDocument, reviewDocumentState] = useReviewVerificationDocumentMutation();
  const [reviewVerification, reviewVerificationState] = useReviewVerificationMutation();
  const [reconcileVerification, reconcileVerificationState] = useReconcileVerificationMutation();
  const [retryVerification, retryVerificationState] = useRetryVerificationMutation();
  const [restartVerification, restartVerificationState] = useRestartVerificationMutation();
  const [approveWorkerProfile] = useApproveWorkerProfileMutation();
  const [activatingProfileId, setActivatingProfileId] = useState<number | null>(null);
  const items = useMemo(() => documentsQuery.data?.data ?? [], [documentsQuery.data?.data]);
  const total = documentsQuery.data?.total ?? 0;
  const totalPages = Math.max(1, Math.ceil(total / pageSize));
  const detail = detailQuery.data;
  const isSaving = reviewDocumentState.isLoading || reviewVerificationState.isLoading;

  const certificationsQuery = useGetPendingCertificationsQuery({
    status: status === "All" ? undefined : status
  });
  const [reviewCertification, reviewCertificationState] = useReviewCertificationMutation();
  const certItems = useMemo(() => certificationsQuery.data ?? [], [certificationsQuery.data]);
  const selectedCert = certItems.find((c) => c.certificationId === selectedCertId) ?? null;
  const selectedDocumentQueueItem =
    selectedItem?.type === "document"
      ? items.find((item) => item.profileDocumentId === selectedItem.id)
      : null;
  const selectedWorkerProfileId =
    detail?.workerProfileId ??
    selectedDocumentQueueItem?.workerProfileId ??
    selectedCert?.workerProfileId ??
    0;
  const selectedVerificationId =
    detail?.verificationId ?? selectedDocumentQueueItem?.verificationId ?? 0;
  const evidenceQuery = useGetAdminWorkerVerificationEvidenceQuery(selectedWorkerProfileId, {
    skip: !selectedWorkerProfileId
  });
  const transactionsQuery = useGetVerificationTransactionsQuery(selectedVerificationId, {
    skip: !selectedVerificationId
  });
  const isCertSaving = reviewCertificationState.isLoading;
  const isVerificationOperationSaving =
    reconcileVerificationState.isLoading ||
    retryVerificationState.isLoading ||
    restartVerificationState.isLoading;

  const groupedItems = useMemo(() => groupByWorker(items, certItems), [items, certItems]);

  const handleActivateWorkerProfile = async (workerProfileId: number) => {
    setActivatingProfileId(workerProfileId);
    try {
      setApiErrors([]);
      await approveWorkerProfile({ workerProfileId }).unwrap();
      showToast({
        title: "Account activated",
        description: "The worker profile is now visible on the marketplace.",
        variant: "success"
      });
      setSelectedItem(null);
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    } finally {
      setActivatingProfileId(null);
    }
  };

  const confirmCertAction = async () => {
    if (!selectedCert || !certAction) return;
    const trimmedReason = certActionReason.trim();
    if (certAction.decision === "Rejected" && trimmedReason.length < 3) {
      setCertActionError("Add a reason before rejecting.");
      return;
    }
    if (certAction.decision === "Expired" && trimmedReason.length < 3) {
      setCertActionError("Add an expiry note before marking this expired.");
      return;
    }
    try {
      setCertApiErrors([]);
      setCertActionError("");
      await reviewCertification({
        certificationId: selectedCert.certificationId,
        decision: certAction.decision,
        notes: trimmedReason || undefined,
        rejectionReason: certAction.decision === "Rejected" ? trimmedReason : undefined
      }).unwrap();
      showToast({
        title: "Review saved",
        description: `${certAction.label} completed.`,
        variant: "success"
      });
      setCertAction(null);
      setCertActionReason("");
      setSelectedItem(null);
    } catch (error) {
      setCertApiErrors(getApiErrorMessages(error));
    }
  };

  const handleToggleExpandWorker = (workerId: number) => {
    setExpandedWorkers((prev) => {
      const next = new Set(prev);
      if (next.has(workerId)) {
        next.delete(workerId);
      } else {
        next.add(workerId);
      }
      return next;
    });
  };

  const handleWorkerTabChange = (workerId: number, tab: "documents" | "certifications") => {
    setWorkerTabs((prev) => ({ ...prev, [workerId]: tab }));
  };

  const handleStatusChange = (nextStatus: string) => {
    setStatus(nextStatus);
    setPage(1);
    setSelectedItem(null);
    setPendingAction(null);
    setRestartReason("");
    setRestartReasonError("");
    setPendingVerificationOperation(null);
  };

  const startAction = (action: PendingAction) => {
    setPendingAction(action);
    setActionReason("");
    setActionExpiresAt("");
    setActionError("");
  };

  const confirmAction = async () => {
    if (!detail || !pendingAction) {
      return;
    }

    const trimmedReason = actionReason.trim();

    if (pendingAction.decision === "Rejected" && trimmedReason.length < 3) {
      setActionError("Add a reason before rejecting.");
      return;
    }

    if (pendingAction.decision === "Expired" && trimmedReason.length < 3) {
      setActionError("Add an expiry note before marking this expired.");
      return;
    }

    try {
      setApiErrors([]);
      setActionError("");

      if (pendingAction.scope === "document") {
        await reviewDocument({
          profileDocumentId: detail.profileDocumentId,
          decision: pendingAction.decision,
          reason: pendingAction.decision === "Rejected" ? trimmedReason : undefined,
          notes: pendingAction.decision !== "Rejected" ? trimmedReason || undefined : undefined,
          expiresAt: actionExpiresAt || undefined
        }).unwrap();
      } else {
        await reviewVerification({
          verificationId: detail.verificationId,
          decision: pendingAction.decision,
          reason: pendingAction.decision === "Rejected" ? trimmedReason : undefined,
          notes: pendingAction.decision !== "Rejected" ? trimmedReason || undefined : undefined,
          expiresAt: actionExpiresAt || undefined
        }).unwrap();
      }

      showToast({
        title: "Review saved",
        description: `${pendingAction.label} completed.`,
        variant: "success"
      });
      setPendingAction(null);
      setActionReason("");
      setActionExpiresAt("");
      setSelectedItem(null);
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  const runVerificationOperation = async (operation: "reconcile" | "retry" | "restart") => {
    if (!selectedVerificationId) {
      setApiErrors(["Select a verification before running an admin operation."]);
      return;
    }

    const trimmedRestartReason = restartReason.trim();
    if (operation === "restart" && trimmedRestartReason.length < 3) {
      setRestartReasonError("Add an admin reason before restarting this verification.");
      return;
    }

    try {
      setApiErrors([]);
      setRestartReasonError("");
      if (operation === "reconcile") {
        await reconcileVerification({ verificationId: selectedVerificationId }).unwrap();
      } else if (operation === "retry") {
        await retryVerification({ verificationId: selectedVerificationId }).unwrap();
      } else {
        await restartVerification({
          verificationId: selectedVerificationId,
          reason: trimmedRestartReason
        }).unwrap();
        setRestartReason("");
      }

      showToast({
        title:
          operation === "reconcile"
            ? "Verification reconciled"
            : operation === "retry"
              ? "Retry requested"
              : "Verification restarted",
        description:
          operation === "reconcile"
            ? "Local verification state was refreshed without starting a paid provider action."
            : operation === "retry"
              ? "The backend accepted the retry request. This may use provider credits."
              : "A fresh verification attempt was requested.",
        variant: "success"
      });
      setPendingVerificationOperation(null);
      void evidenceQuery.refetch();
      void documentsQuery.refetch();
      void transactionsQuery.refetch();
      void detailQuery.refetch();
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  const isLoading =
    documentsQuery.isLoading ||
    documentsQuery.isFetching ||
    certificationsQuery.isLoading ||
    certificationsQuery.isFetching;

  const hasError = documentsQuery.isError || certificationsQuery.isError;
  const isEmpty = !isLoading && !hasError && groupedItems.length === 0;

  return (
    <DashboardLayout
      title="Verification queue"
      description="Review worker documents and verification submissions."
    >
      <div className="space-y-5">
        {apiErrors.length > 0 || certApiErrors.length > 0 ? (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
            {[...apiErrors, ...certApiErrors].map((message) => (
              <p key={message}>{message}</p>
            ))}
          </div>
        ) : null}

        <div className="grid gap-5 lg:grid-cols-[4fr_8fr]">
          <div className="space-y-3">
            <section className="rounded-md border bg-card p-4">
              <label className="text-sm font-medium" htmlFor="verification-status">
                Document status
              </label>
              <select
                className="mt-2 h-11 w-full rounded-md border border-input bg-background px-3 text-sm"
                id="verification-status"
                onChange={(event) => handleStatusChange(event.target.value)}
                value={status}
              >
                {statusOptions.map((option) => (
                  <option key={option} value={option}>
                    {option}
                  </option>
                ))}
              </select>
            </section>

            <section className="space-y-3">
              {isLoading ? <LoadingState label="Loading verification queue" /> : null}

              {!isLoading && hasError ? (
                <ErrorState
                  description="Unable to load verification queue."
                  onRetry={() => {
                    if (documentsQuery.isError) void documentsQuery.refetch();
                    if (certificationsQuery.isError) void certificationsQuery.refetch();
                  }}
                />
              ) : null}

              {isEmpty ? (
                <div className="rounded-md border border-dashed bg-card p-10 text-center">
                  <FileCheck2
                    className="mx-auto h-9 w-9 text-muted-foreground"
                    aria-hidden="true"
                  />
                  <h2 className="mt-4 text-base font-semibold">No verification items</h2>
                  <p className="mt-2 text-sm text-muted-foreground">
                    There are no documents or certificates matching this filter.
                  </p>
                </div>
              ) : null}

              {!isLoading && !hasError && groupedItems.length > 0 ? (
                <>
                  {groupedItems.map((group) => (
                    <WorkerGroup
                      activeTab={
                        workerTabs[group.workerProfileId] ??
                        (group.documents.length > 0 ? "documents" : "certifications")
                      }
                      group={group}
                      isExpanded={expandedWorkers.has(group.workerProfileId)}
                      key={group.workerProfileId}
                      onSelectItem={(item) => {
                        setSelectedItem(item);
                        setDetailTab("review");
                        setPendingAction(null);
                        setCertAction(null);
                        setRestartReason("");
                        setRestartReasonError("");
                        setPendingVerificationOperation(null);
                        setApiErrors([]);
                        setCertApiErrors([]);
                      }}
                      onTabChange={handleWorkerTabChange}
                      onToggleExpand={handleToggleExpandWorker}
                      selectedItem={selectedItem}
                      onActivate={handleActivateWorkerProfile}
                      isActivating={activatingProfileId === group.workerProfileId}
                      verificationActions={
                        selectedItem?.type === "document" &&
                        selectedDocumentQueueItem &&
                        group.workerProfileId === selectedDocumentQueueItem.workerProfileId
                          ? { onStartAction: startAction }
                          : undefined
                      }
                    />
                  ))}

                  <div className="flex flex-col gap-3 rounded-md border bg-card p-4 sm:flex-row sm:items-center sm:justify-between">
                    <p className="text-sm text-muted-foreground">
                      Page {page} of {totalPages} · {total} document{total === 1 ? "" : "s"} ·{" "}
                      {certItems.length} certificate{certItems.length === 1 ? "" : "s"}
                    </p>
                    <div className="flex gap-2">
                      <Button
                        disabled={page <= 1}
                        onClick={() => setPage((p) => Math.max(1, p - 1))}
                        type="button"
                        variant="outline"
                      >
                        Previous
                      </Button>
                      <Button
                        disabled={page >= totalPages}
                        onClick={() => setPage((p) => Math.min(totalPages, p + 1))}
                        type="button"
                        variant="outline"
                      >
                        Next
                      </Button>
                    </div>
                  </div>
                </>
              ) : null}
            </section>
          </div>

          <section className="sticky top-4 flex max-h-[calc(100vh-7rem)] flex-col overflow-hidden rounded-md border bg-card">
            {!selectedItem ? (
              <div className="flex flex-1 flex-col items-center justify-center p-8 text-center">
                <FileText className="h-9 w-9 text-muted-foreground" aria-hidden="true" />
                <h2 className="mt-4 text-base font-semibold">Select an item</h2>
                <p className="mt-2 max-w-md text-sm text-muted-foreground">
                  Open a document or certificate to review it, approve or reject it, and inspect the
                  review history.
                </p>
              </div>
            ) : null}

            {selectedItem ? (
              <>
                <div className="flex-shrink-0 border-b bg-muted/40 p-1">
                  <div className="flex gap-0.5">
                    {[
                      { id: "evidence" as const, label: "Evidence", icon: ShieldCheck },
                      { id: "documents" as const, label: "Documents", icon: FileText },
                      { id: "review" as const, label: "Review", icon: FileCheck2 },
                      { id: "providerHistory" as const, label: "Prov. History", icon: Activity },
                      ...(selectedItem.type === "document"
                        ? [{ id: "history" as const, label: "Audit", icon: History }]
                        : [])
                    ].map(({ id, label, icon: Icon }) => (
                      <button
                        key={id}
                        className={cn(
                          "flex flex-1 items-center justify-center gap-1 rounded px-2 py-2 text-xs font-medium transition-colors",
                          detailTab === id
                            ? "bg-primary text-primary-foreground"
                            : "text-muted-foreground hover:bg-muted hover:text-foreground"
                        )}
                        onClick={() => setDetailTab(id)}
                        type="button"
                      >
                        <Icon className="h-3 w-3 flex-shrink-0" aria-hidden="true" />
                        <span className="truncate">{label}</span>
                      </button>
                    ))}
                  </div>
                </div>

                <div className="flex-1 overflow-y-auto p-4">
                  <div className="space-y-4">
                    {detailTab === "evidence" || detailTab === "documents" ? (
                      <>
                        {evidenceQuery.isLoading ? (
                          <LoadingState label="Loading worker verification evidence" />
                        ) : null}
                        {!evidenceQuery.isLoading && evidenceQuery.isError ? (
                          <ErrorState
                            description="Unable to load worker verification evidence."
                            onRetry={() => void evidenceQuery.refetch()}
                          />
                        ) : null}
                        {evidenceQuery.data ? (
                          <>
                            {detailTab === "evidence" && selectedVerificationId ? (
                              <AdminVerificationOperationsPanel
                                checks={evidenceQuery.data.checks}
                                isBusy={isVerificationOperationSaving}
                                onReconcile={() => setPendingVerificationOperation("reconcile")}
                                onRetry={() => setPendingVerificationOperation("retry")}
                                onRestart={() => {
                                  if (restartReason.trim().length < 3) {
                                    setRestartReasonError(
                                      "Add an admin reason before restarting this verification."
                                    );
                                    return;
                                  }
                                  setPendingVerificationOperation("restart");
                                }}
                                onRestartReasonChange={(value) => {
                                  setRestartReason(value);
                                  setRestartReasonError("");
                                }}
                                restartReason={restartReason}
                                restartReasonError={restartReasonError}
                              />
                            ) : null}
                            <VerificationEvidencePanel
                              evidence={evidenceQuery.data}
                              showAdminFields
                              sections={
                                detailTab === "evidence"
                                  ? ["checks", "certifications"]
                                  : ["documents"]
                              }
                            />
                          </>
                        ) : null}
                      </>
                    ) : null}

                    {detailTab === "providerHistory" && selectedVerificationId ? (
                      <VerificationTransactionsPanel
                        data={transactionsQuery.data ?? []}
                        isError={transactionsQuery.isError}
                        isFetching={transactionsQuery.isFetching}
                        isLoading={transactionsQuery.isLoading}
                        onRefresh={() => void transactionsQuery.refetch()}
                      />
                    ) : null}

                    {detailTab === "providerHistory" && !selectedVerificationId ? (
                      <p className="rounded-md border border-dashed p-4 text-sm text-muted-foreground">
                        Select a document-backed verification to view provider transactions.
                      </p>
                    ) : null}

                    {detailTab === "review" && selectedItem.type === "document" ? (
                      <>
                        {detailQuery.isLoading || detailQuery.isFetching ? (
                          <LoadingState label="Loading review detail" />
                        ) : null}
                        {!detailQuery.isLoading &&
                        !detailQuery.isFetching &&
                        detailQuery.isError ? (
                          <ErrorState
                            description="Unable to load document review detail."
                            onRetry={() => void detailQuery.refetch()}
                          />
                        ) : null}
                        {detail ? (
                          <ReviewDetail
                            action={pendingAction}
                            actionError={actionError}
                            actionExpiresAt={actionExpiresAt}
                            actionReason={actionReason}
                            detail={detail}
                            isSaving={isSaving}
                            onActionExpiresAtChange={setActionExpiresAt}
                            onActionReasonChange={(value) => {
                              setActionReason(value);
                              setActionError("");
                            }}
                            onCancelAction={() => {
                              setPendingAction(null);
                              setActionReason("");
                              setActionExpiresAt("");
                              setActionError("");
                            }}
                            onConfirmAction={() => void confirmAction()}
                            onStartAction={startAction}
                          />
                        ) : null}
                      </>
                    ) : null}

                    {detailTab === "review" &&
                    selectedItem.type === "certification" &&
                    selectedCert ? (
                      <CertificationReviewPanel
                        cert={selectedCert}
                        action={certAction}
                        actionReason={certActionReason}
                        actionError={certActionError}
                        isSaving={isCertSaving}
                        onActionReasonChange={(value) => {
                          setCertActionReason(value);
                          setCertActionError("");
                        }}
                        onCancelAction={() => {
                          setCertAction(null);
                          setCertActionReason("");
                          setCertActionError("");
                        }}
                        onConfirmAction={() => void confirmCertAction()}
                        onStartAction={(action) => {
                          setCertAction(action);
                          setCertActionReason("");
                          setCertActionError("");
                        }}
                      />
                    ) : null}

                    {detailTab === "history" && selectedItem.type === "document" ? (
                      <ReviewHistory profileDocumentId={selectedItem.id} />
                    ) : null}
                  </div>
                </div>
              </>
            ) : null}
          </section>
        </div>

        <VerificationOperationConfirmDialog
          isSaving={isVerificationOperationSaving}
          onCancel={() => setPendingVerificationOperation(null)}
          onConfirm={() => {
            if (pendingVerificationOperation) {
              void runVerificationOperation(pendingVerificationOperation);
            }
          }}
          operation={pendingVerificationOperation}
          restartReason={restartReason}
        />
      </div>
    </DashboardLayout>
  );
}

export default function AdminVerificationPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <AdminVerificationContent />
    </RequireAuth>
  );
}
