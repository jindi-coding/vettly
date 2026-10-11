import { useState } from "react";
import { Eye, EyeOff, FileText, Trash2 } from "lucide-react";

import { Button } from "@/components/ui/button";
import { FileViewer } from "@/components/ui/FileViewer";
import { getCertificationDownloadUrl } from "@/features/workers/api/technicalCapabilityApi";
import type { WorkerCertification } from "@/features/workers/types/technicalCapability.types";
import { requiresReplacement } from "@/features/workers/utils/reviewStatus";
import { useAppSelector } from "@/store/hooks";

const STATUS_CLASSES: Record<string, string> = {
  Verified: "border-teal-200 bg-teal-50 text-teal-700",
  Uploaded: "border-blue-200 bg-blue-50 text-blue-700",
  UnderReview: "border-blue-200 bg-blue-50 text-blue-700",
  Rejected: "border-red-200 bg-red-50 text-red-700",
  Expired: "border-amber-200 bg-amber-50 text-amber-700",
  PendingUpload: "border-muted bg-muted/50 text-muted-foreground"
};

const STATUS_LABELS: Record<string, string> = {
  PendingUpload: "Pending upload",
  Uploaded: "Uploaded",
  UnderReview: "Under review",
  Verified: "Verified",
  Rejected: "Rejected",
  Expired: "Expired"
};

interface Props {
  certification: WorkerCertification;
  onDelete?: (id: number) => void;
  isDeleting?: boolean;
  isHistory?: boolean;
}

export function CertificationCard({ certification, onDelete, isDeleting, isHistory }: Props) {
  const accessToken = useAppSelector((s) => s.auth.accessToken);
  const [isPreviewOpen, setIsPreviewOpen] = useState(false);
  const [downloadUrl, setDownloadUrl] = useState<string | null>(null);
  const [isLoadingDownloadUrl, setIsLoadingDownloadUrl] = useState(false);
  const [downloadUrlError, setDownloadUrlError] = useState(false);
  const statusClass = STATUS_CLASSES[certification.status] ?? STATUS_CLASSES.Uploaded;
  const statusLabel = STATUS_LABELS[certification.status] ?? certification.status;
  const uploaded = new Date(certification.uploadedAt).toLocaleDateString("en-ZA");
  const expiry = certification.expiryDate
    ? new Date(certification.expiryDate).toLocaleDateString("en-ZA")
    : null;
  // Certifications uploaded via the SAS flow never have FileBase64 populated (the bytes never pass through
  // the API) — fall back to fetching a short-lived download URL for those instead.
  const hasInlinePreview = Boolean(certification.fileBase64 && certification.contentType);
  const canFetchRemotePreview = Boolean(certification.contentType) && certification.id > 0;
  const canPreview = hasInlinePreview || canFetchRemotePreview;
  const replacementRequired = requiresReplacement(certification);

  const handleTogglePreview = () => {
    const next = !isPreviewOpen;
    setIsPreviewOpen(next);
    if (next && !hasInlinePreview && !downloadUrl && !isLoadingDownloadUrl) {
      setDownloadUrlError(false);
      setIsLoadingDownloadUrl(true);
      getCertificationDownloadUrl(certification.id, accessToken)
        .then((url) => setDownloadUrl(url))
        .catch(() => setDownloadUrlError(true))
        .finally(() => setIsLoadingDownloadUrl(false));
    }
  };

  return (
    <div className="space-y-3">
      <div
        className={[
          "flex items-start justify-between gap-3 rounded-md border bg-card p-3",
          certification.isExpired || replacementRequired
            ? "border-destructive/40 bg-destructive/5"
            : "",
          isHistory ? "opacity-80" : ""
        ].join(" ")}
      >
        <div className="flex min-w-0 items-start gap-3">
          <FileText className="mt-0.5 h-4 w-4 shrink-0 text-muted-foreground" aria-hidden="true" />
          <div className="min-w-0">
            <p className="truncate text-sm font-medium">
              {certification.fileName || certification.certificateName}
            </p>
            {certification.certificateNumber ? (
              <p className="text-xs text-muted-foreground">No. {certification.certificateNumber}</p>
            ) : null}
            {certification.issuingAuthority ? (
              <p className="text-xs text-muted-foreground">{certification.issuingAuthority}</p>
            ) : null}
            <div className="mt-1 flex flex-wrap items-center gap-2 text-xs text-muted-foreground">
              <span>Uploaded {uploaded}</span>
              {expiry ? (
                <span className={certification.isExpired ? "font-medium text-destructive" : ""}>
                  {certification.isExpired ? `Expired ${expiry}` : `Expires ${expiry}`}
                </span>
              ) : null}
              {certification.isExpiringSoon && !certification.isExpired ? (
                <span className="font-medium text-amber-600">Expiring soon</span>
              ) : null}
            </div>
            {certification.verificationNotes ? (
              <p className="mt-1 text-xs text-muted-foreground">
                {certification.verificationNotes}
              </p>
            ) : null}
            {certification.rejectionReason ? (
              <p className="mt-2 rounded-md bg-red-50 p-2 text-xs text-red-700">
                Rejection reason: {certification.rejectionReason}
              </p>
            ) : null}
            {certification.expiryNote ? (
              <p className="mt-2 rounded-md bg-amber-50 p-2 text-xs text-amber-800">
                Expiry note: {certification.expiryNote}
              </p>
            ) : null}
            {replacementRequired && !isHistory ? (
              <div className="mt-3 rounded-md border border-red-200 bg-red-50 p-3 text-xs text-red-800">
                <p className="font-medium">Re-upload required</p>
                <p className="mt-1">Upload a replacement certificate so review can continue.</p>
              </div>
            ) : null}
          </div>
        </div>

        <div className="flex shrink-0 items-center gap-2">
          {isHistory ? (
            <span className="rounded border border-muted bg-muted/50 px-2 py-0.5 text-xs font-medium text-muted-foreground">
              History
            </span>
          ) : null}
          <span
            className={["rounded border px-2 py-0.5 text-xs font-medium", statusClass].join(" ")}
          >
            {statusLabel}
          </span>
          {canPreview ? (
            <Button
              type="button"
              variant="ghost"
              size="sm"
              className="h-7 w-7 p-0 text-muted-foreground hover:text-foreground"
              onClick={handleTogglePreview}
              aria-expanded={isPreviewOpen}
              aria-label={isPreviewOpen ? "Hide certification preview" : "View certification"}
              title={isPreviewOpen ? "Hide preview" : "View document"}
            >
              {isPreviewOpen ? (
                <EyeOff className="h-3.5 w-3.5" aria-hidden="true" />
              ) : (
                <Eye className="h-3.5 w-3.5" aria-hidden="true" />
              )}
            </Button>
          ) : null}
          {onDelete && !isHistory ? (
            <Button
              type="button"
              variant="ghost"
              size="sm"
              className="h-7 w-7 p-0 text-muted-foreground hover:text-destructive"
              disabled={isDeleting}
              onClick={() => onDelete(certification.id)}
              aria-label="Delete certification"
            >
              <Trash2 className="h-3.5 w-3.5" aria-hidden="true" />
            </Button>
          ) : null}
        </div>
      </div>

      {isPreviewOpen && hasInlinePreview ? (
        <FileViewer
          base64={certification.fileBase64 ?? ""}
          contentType={certification.contentType ?? "application/octet-stream"}
          fileName={certification.fileName}
        />
      ) : null}
      {isPreviewOpen && !hasInlinePreview && canFetchRemotePreview ? (
        isLoadingDownloadUrl ? (
          <div className="rounded-md border p-4 text-center text-xs text-muted-foreground">
            Loading preview…
          </div>
        ) : downloadUrlError ? (
          <div className="rounded-md border border-destructive/40 bg-destructive/5 p-4 text-center text-xs text-destructive">
            Unable to load preview. Please try again.
          </div>
        ) : downloadUrl ? (
          <FileViewer
            url={downloadUrl}
            contentType={certification.contentType ?? "application/octet-stream"}
            fileName={certification.fileName}
          />
        ) : null
      ) : null}
    </div>
  );
}
