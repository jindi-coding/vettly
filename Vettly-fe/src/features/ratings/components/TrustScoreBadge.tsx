import { Shield } from "lucide-react";
import { cn } from "@/lib/utils";

interface TrustScoreBadgeProps {
  score: number;
  className?: string;
}

function getTrustLevel(score: number): { label: string; colorClass: string } {
  if (score >= 80)
    return {
      label: "Higher trust profile",
      colorClass: "bg-green-50 text-green-700 border-green-200"
    };
  if (score >= 60)
    return {
      label: "Trust profile growing",
      colorClass: "bg-blue-50 text-blue-700 border-blue-200"
    };
  if (score >= 40)
    return { label: "Emerging", colorClass: "bg-yellow-50 text-yellow-700 border-yellow-200" };
  return { label: "Building Trust", colorClass: "bg-muted text-muted-foreground border-border" };
}

export function TrustScoreBadge({ score, className }: TrustScoreBadgeProps) {
  const { label, colorClass } = getTrustLevel(score);

  return (
    <div
      className={cn(
        "inline-flex items-center gap-1.5 rounded-full border px-3 py-1 text-xs font-medium",
        colorClass,
        className
      )}
    >
      <Shield className="h-3 w-3" aria-hidden="true" />
      <span>{label}</span>
      <span className="font-semibold">{score.toFixed(0)}</span>
    </div>
  );
}
