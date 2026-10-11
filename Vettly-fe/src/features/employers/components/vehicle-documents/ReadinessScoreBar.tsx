import { getReadinessBadgeVariant } from "@/features/employers/config/vehicleDocumentConfig";

const FILL_CLASSES = {
  "fleet-ready": "bg-teal-500",
  "mostly-ready": "bg-blue-500",
  "getting-started": "bg-amber-400",
  "docs-pending": "bg-muted-foreground/30"
};

interface Props {
  score: number;
  showLabel?: boolean;
  className?: string;
}

export function ReadinessScoreBar({ score, showLabel = false, className = "" }: Props) {
  const variant = getReadinessBadgeVariant(score);
  const fillClass = FILL_CLASSES[variant];
  const pct = Math.min(100, Math.max(0, score));

  return (
    <div className={className}>
      {showLabel ? (
        <div className="mb-1 flex items-center justify-between text-xs text-muted-foreground">
          <span>Document readiness</span>
          <span className="font-medium">{pct}%</span>
        </div>
      ) : null}
      <div className="h-1.5 w-full overflow-hidden rounded-full bg-muted">
        <div
          className={["h-full rounded-full transition-all", fillClass].join(" ")}
          style={{ width: `${pct}%` }}
          role="progressbar"
          aria-valuenow={pct}
          aria-valuemin={0}
          aria-valuemax={100}
          aria-label={`Document readiness: ${pct}%`}
        />
      </div>
    </div>
  );
}
