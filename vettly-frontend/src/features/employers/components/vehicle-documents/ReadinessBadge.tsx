import type { ReadinessBadgeVariant } from "@/features/employers/types/vehicleDocument.types";
import { getReadinessBadgeLabel } from "@/features/employers/config/vehicleDocumentConfig";

const BADGE_CLASSES: Record<ReadinessBadgeVariant, string> = {
  "fleet-ready": "border-teal-200 bg-teal-50 text-teal-700",
  "mostly-ready": "border-blue-200 bg-blue-50 text-blue-700",
  "getting-started": "border-amber-200 bg-amber-50 text-amber-700",
  "docs-pending": "border-muted bg-muted/50 text-muted-foreground"
};

interface Props {
  variant: ReadinessBadgeVariant;
  score?: number;
  className?: string;
}

export function ReadinessBadge({ variant, score, className = "" }: Props) {
  return (
    <span
      className={[
        "inline-flex items-center gap-1.5 rounded-md border px-2.5 py-1 text-xs font-medium",
        BADGE_CLASSES[variant],
        className
      ].join(" ")}
    >
      {getReadinessBadgeLabel(variant)}
      {score !== undefined ? <span className="opacity-70">({score}%)</span> : null}
    </span>
  );
}
