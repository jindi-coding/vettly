import { AlertCircle, CheckCircle2, Star } from "lucide-react";
import { cn } from "@/lib/utils";
import type { RatingEligibility } from "@/features/ratings/types/rating.types";

interface RatingEligibilityBannerProps {
  eligibility: RatingEligibility;
  className?: string;
}

export function RatingEligibilityBanner({ eligibility, className }: RatingEligibilityBannerProps) {
  if (eligibility.canRate) {
    return (
      <div
        className={cn(
          "flex items-center gap-2 rounded-md border border-primary/30 bg-primary/5 p-3 text-sm",
          className
        )}
      >
        <CheckCircle2 className="h-4 w-4 shrink-0 text-primary" aria-hidden="true" />
        <span>You are eligible to submit a rating for this engagement.</span>
      </div>
    );
  }

  const isAlreadyRated = Boolean(eligibility.existingRatingId);

  return (
    <div
      className={cn(
        "flex items-center gap-2 rounded-md border p-3 text-sm",
        isAlreadyRated
          ? "border-green-200 bg-green-50 text-green-800"
          : "border-muted bg-muted/40 text-muted-foreground",
        className
      )}
    >
      {isAlreadyRated ? (
        <Star className="h-4 w-4 shrink-0 fill-green-500 text-green-500" aria-hidden="true" />
      ) : (
        <AlertCircle className="h-4 w-4 shrink-0" aria-hidden="true" />
      )}
      <span>
        {isAlreadyRated
          ? "You have already submitted a rating for this engagement."
          : eligibility.reason}
      </span>
    </div>
  );
}
