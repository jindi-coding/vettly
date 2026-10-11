import { FileText, Trash2 } from "lucide-react";

import { Button } from "@/components/ui/button";
import type { VehicleDocument } from "@/features/employers/types/vehicleDocument.types";

const STATUS_CLASSES: Record<string, string> = {
  Approved: "border-teal-200 bg-teal-50 text-teal-700",
  Submitted: "border-blue-200 bg-blue-50 text-blue-700",
  UnderReview: "border-blue-200 bg-blue-50 text-blue-700",
  Rejected: "border-red-200 bg-red-50 text-red-700",
  Expired: "border-amber-200 bg-amber-50 text-amber-700",
  Revoked: "border-muted bg-muted/50 text-muted-foreground"
};

function formatSize(bytes?: number): string {
  if (!bytes) return "";
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(0)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
}

interface Props {
  document: VehicleDocument;
  onDelete?: (documentId: number) => void;
  isDeleting?: boolean;
}

export function VehicleDocumentCard({ document, onDelete, isDeleting }: Props) {
  const statusClass = STATUS_CLASSES[document.status] ?? STATUS_CLASSES.Submitted;
  const uploaded = new Date(document.uploadedAt).toLocaleDateString("en-ZA");

  return (
    <div className="flex items-start justify-between gap-3 rounded-md border bg-card p-3">
      <div className="flex min-w-0 items-start gap-3">
        <FileText className="mt-0.5 h-4 w-4 shrink-0 text-muted-foreground" aria-hidden="true" />
        <div className="min-w-0">
          <p className="truncate text-sm font-medium">{document.fileName}</p>
          <div className="mt-1 flex flex-wrap items-center gap-2 text-xs text-muted-foreground">
            <span>{uploaded}</span>
            {document.size ? <span>{formatSize(document.size)}</span> : null}
            {document.expiresAt ? (
              <span className={document.isExpired ? "font-medium text-destructive" : ""}>
                {document.isExpired
                  ? "Expired"
                  : `Expires ${new Date(document.expiresAt).toLocaleDateString("en-ZA")}`}
              </span>
            ) : null}
          </div>
          {document.rejectionReason ? (
            <p className="mt-1 text-xs text-destructive">{document.rejectionReason}</p>
          ) : null}
        </div>
      </div>
      <div className="flex shrink-0 items-center gap-2">
        <span className={["rounded border px-2 py-0.5 text-xs font-medium", statusClass].join(" ")}>
          {document.status}
        </span>
        {onDelete ? (
          <Button
            type="button"
            variant="ghost"
            size="sm"
            className="h-7 w-7 p-0 text-muted-foreground hover:text-destructive"
            disabled={isDeleting}
            onClick={() => onDelete(document.id)}
            aria-label="Delete document"
          >
            <Trash2 className="h-3.5 w-3.5" aria-hidden="true" />
          </Button>
        ) : null}
      </div>
    </div>
  );
}
