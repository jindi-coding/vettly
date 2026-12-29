import { Star } from "lucide-react";

import { useGetWorkerRatingsQuery } from "@/features/ratings/api/ratingsApi";
import { useGetWorkerReputationQuery } from "@/features/ratings/api/reputationApi";
import type { RatingItem } from "@/features/ratings/types/rating.types";
import { cn } from "@/lib/utils";

type Variant = "compact" | "full";

interface Props {
  workerProfileId: number;
  variant?: Variant;
  className?: string;
}

function formatDate(value?: string) {
  if (!value) return "Date not available";
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return value;

  return new Intl.DateTimeFormat("en-ZA", {
    day: "2-digit",
    month: "short",
    year: "numeric"
  }).format(date);
}

function formatRating(value: number) {
  return Number.isFinite(value) ? value.toFixed(1) : "0.0";
}

function getReviewerLabel(rating: RatingItem) {
  const companyName = rating.reviewerCompanyName?.trim();
  const reviewerName = rating.reviewerName?.trim();

  if (companyName && reviewerName) return `${reviewerName}, ${companyName}`;
  if (companyName) return companyName;
  if (reviewerName) return reviewerName;
  return "Verified employer";
}

function RatingStars({ value, size = "sm" }: { value: number; size?: "xs" | "sm" }) {
  const rounded = Math.round(value);
  const starClass = size === "xs" ? "h-3 w-3" : "h-3.5 w-3.5";

  return (
    <span className="inline-flex items-center gap-0.5" aria-label={`${value.toFixed(1)} out of 5`}>
      {Array.from({ length: 5 }).map((_, index) => (
        <Star
          key={index}
          className={cn(
            starClass,
            index < rounded ? "fill-amber-400 text-amber-400" : "text-muted-foreground/30"
          )}
          aria-hidden="true"
        />
      ))}
    </span>
  );
}

function ReviewRow({ rating, compact }: { rating: RatingItem; compact: boolean }) {
  const comment = rating.review?.isPublic !== false ? rating.review?.comment?.trim() : "";

  return (
    <div className={cn("rounded-md border bg-muted/20", compact ? "p-3" : "p-4")}>
      <div className="flex flex-wrap items-center justify-between gap-2">
        <div className="flex items-center gap-2">
          <RatingStars value={rating.overallScore} size="xs" />
          <span className="text-xs font-semibold">{rating.overallScore.toFixed(1)}</span>
        </div>
        <span className="text-xs text-muted-foreground">{formatDate(rating.submittedDate)}</span>
      </div>
      <p className="mt-2 text-xs font-medium text-muted-foreground">{getReviewerLabel(rating)}</p>
      {comment ? (
        <p
          className={cn(
            "mt-2 text-sm text-muted-foreground",
            compact && "max-h-10 overflow-hidden"
          )}
        >
          {comment}
        </p>
      ) : (
        <p className="mt-2 text-sm text-muted-foreground">No public comment provided.</p>
      )}
    </div>
  );
}

export function WorkerReviewsSummary({ workerProfileId, variant = "full", className }: Props) {
  const compact = variant === "compact";
  const { data: reputation } = useGetWorkerReputationQuery(workerProfileId, {
    skip: !workerProfileId
  });
  const {
    data: ratings = [],
    isLoading,
    isError
  } = useGetWorkerRatingsQuery(workerProfileId, {
    skip: !workerProfileId
  });

  const workerRatings = ratings
    .filter((rating) => rating.direction === "EmployerToWorker")
    .sort((a, b) => new Date(b.submittedDate).getTime() - new Date(a.submittedDate).getTime());
  const visibleRatings = compact ? workerRatings.slice(0, 1) : workerRatings;
  const totalRatings = reputation?.totalRatings ?? workerRatings.length;
  const calculatedAverage = workerRatings.length
    ? workerRatings.reduce((total, rating) => total + rating.overallScore, 0) / workerRatings.length
    : 0;
  const averageRating = totalRatings > 0 ? (reputation?.averageRating ?? calculatedAverage) : 0;

  return (
    <section
      className={cn(
        compact ? "mt-4 rounded-md border bg-muted/20 p-3" : "rounded-xl border bg-card p-5",
        className
      )}
    >
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h2 className={cn("font-semibold", compact ? "text-sm" : "text-base")}>Reviews</h2>
          <p className="text-xs text-muted-foreground">
            {totalRatings > 0
              ? `${totalRatings} rating${totalRatings === 1 ? "" : "s"} from employers`
              : "No employer reviews yet"}
          </p>
        </div>
        <div className="flex items-center gap-2">
          {averageRating > 0 ? (
            <>
              <RatingStars value={averageRating} />
              <span className={cn("font-bold", compact ? "text-sm" : "text-lg")}>
                {formatRating(averageRating)}
              </span>
            </>
          ) : (
            <span className="rounded-full bg-primary/10 px-2.5 py-0.5 text-xs font-semibold text-primary">
              New
            </span>
          )}
        </div>
      </div>

      {isLoading ? (
        <div className="mt-3 h-16 animate-pulse rounded-md bg-muted" />
      ) : isError ? (
        <p className="mt-3 rounded-md border border-destructive/30 bg-destructive/5 p-3 text-sm text-destructive">
          Unable to load reviews.
        </p>
      ) : visibleRatings.length > 0 ? (
        <div className={cn("mt-3 grid gap-3", !compact && "lg:grid-cols-2")}>
          {visibleRatings.map((rating) => (
            <ReviewRow key={rating.ratingId} rating={rating} compact={compact} />
          ))}
        </div>
      ) : (
        <div className="mt-3 rounded-md border border-dashed bg-muted/20 p-4 text-sm text-muted-foreground">
          This worker does not have any reviews yet.
        </div>
      )}
    </section>
  );
}
