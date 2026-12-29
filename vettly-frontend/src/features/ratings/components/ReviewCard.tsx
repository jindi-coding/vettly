import { MessageSquare } from "lucide-react";
import { RatingStars } from "./RatingStars";
import type { RatingItem } from "@/features/ratings/types/rating.types";

interface ReviewCardProps {
  rating: RatingItem;
  showDirection?: boolean;
}

function formatDate(dateStr: string) {
  try {
    return new Intl.DateTimeFormat("en-ZA", {
      day: "numeric",
      month: "short",
      year: "numeric"
    }).format(new Date(dateStr));
  } catch {
    return dateStr;
  }
}

export function ReviewCard({ rating, showDirection = false }: ReviewCardProps) {
  const directionLabel =
    rating.direction === "EmployerToWorker" ? "Employer review" : "Worker review";

  return (
    <div className="space-y-3 rounded-lg border bg-card p-6 shadow-sm">
      <div className="flex items-start justify-between gap-4">
        <div className="space-y-1">
          {showDirection && (
            <p className="text-xs font-medium uppercase tracking-wide text-muted-foreground">
              {directionLabel}
            </p>
          )}
          <RatingStars value={rating.overallScore} size="md" />
          <p className="text-xs text-muted-foreground">{formatDate(rating.submittedDate)}</p>
        </div>
        <span
          className={`rounded-full border px-2 py-0.5 text-xs ${
            rating.status === "Submitted"
              ? "border-green-200 bg-green-50 text-green-700"
              : rating.status === "Removed" || rating.status === "Moderated"
                ? "border-red-200 bg-red-50 text-red-700"
                : "border-border bg-muted text-muted-foreground"
          }`}
        >
          {rating.status}
        </span>
      </div>

      {rating.review && rating.review.moderationStatus !== "Removed" && (
        <div className="space-y-1">
          {rating.review.title && <p className="text-sm font-medium">{rating.review.title}</p>}
          <div className="flex items-start gap-2 text-sm text-muted-foreground">
            <MessageSquare className="mt-0.5 h-4 w-4 shrink-0" aria-hidden="true" />
            <p>{rating.review.comment}</p>
          </div>
        </div>
      )}

      {rating.criteriaScores.length > 0 && (
        <div className="space-y-1.5 border-t pt-2">
          {rating.criteriaScores.map((cs) => (
            <div key={cs.criteriaCode} className="flex items-center justify-between text-xs">
              <span className="text-muted-foreground">
                {cs.criteriaCode.replace(/([A-Z])/g, " $1").trim()}
              </span>
              <RatingStars value={cs.score} size="sm" />
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
