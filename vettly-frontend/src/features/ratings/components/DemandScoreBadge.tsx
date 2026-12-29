import { TrendingUp } from "lucide-react";
import { cn } from "@/lib/utils";

interface DemandScoreBadgeProps {
  score: number;
  className?: string;
}

function getDemandLevel(score: number): { label: string; colorClass: string } {
  if (score >= 80)
    return { label: "High Demand", colorClass: "bg-purple-50 text-purple-700 border-purple-200" };
  if (score >= 60)
    return { label: "In Demand", colorClass: "bg-blue-50 text-blue-700 border-blue-200" };
  if (score >= 40)
    return { label: "Active", colorClass: "bg-yellow-50 text-yellow-700 border-yellow-200" };
  return { label: "Building Profile", colorClass: "bg-muted text-muted-foreground border-border" };
}

export function DemandScoreBadge({ score, className }: DemandScoreBadgeProps) {
  const { label, colorClass } = getDemandLevel(score);

  return (
    <div
      className={cn(
        "inline-flex items-center gap-1.5 rounded-full border px-3 py-1 text-xs font-medium",
        colorClass,
        className
      )}
    >
      <TrendingUp className="h-3 w-3" aria-hidden="true" />
      <span>{label}</span>
      <span className="font-semibold">{score.toFixed(0)}</span>
    </div>
  );
}
