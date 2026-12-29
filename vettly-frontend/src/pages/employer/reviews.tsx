import { useState } from "react";
import { Star } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";
import { ErrorState } from "@/components/states/ErrorState";
import { useGetMyEmployerReputationQuery } from "@/features/ratings/api/reputationApi";
import { useGetMyEmployerRatingsQuery } from "@/features/ratings/api/ratingsApi";
import { ReputationSummaryCard } from "@/features/ratings/components/ReputationSummaryCard";
import { ReviewCard } from "@/features/ratings/components/ReviewCard";
import { ReviewDisputeModal } from "@/features/ratings/components/ReviewDisputeModal";

function EmployerReviewsContent() {
  const [disputingRatingId, setDisputingRatingId] = useState<number | null>(null);

  const {
    data: reputation,
    isLoading: repLoading,
    isError: repError,
    refetch: refetchRep
  } = useGetMyEmployerReputationQuery();

  const {
    data: ratings,
    isLoading: ratingsLoading,
    isError: ratingsError,
    refetch: refetchRatings
  } = useGetMyEmployerRatingsQuery();

  if (repLoading || ratingsLoading) {
    return (
      <DashboardLayout title="My Reviews">
        <LoadingState label="Loading reviews" />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="My Reviews"
      description="See what workers say about engagements you have managed."
    >
      <div className="space-y-6">
        {repError ? (
          <ErrorState
            description="Unable to load reputation profile."
            onRetry={() => void refetchRep()}
          />
        ) : reputation && reputation.totalRatings > 0 ? (
          <ReputationSummaryCard profile={reputation} />
        ) : null}

        <section>
          <h2 className="mb-4 text-lg font-semibold">Worker Reviews</h2>

          {ratingsError ? (
            <ErrorState
              description="Unable to load ratings."
              onRetry={() => void refetchRatings()}
            />
          ) : !ratings?.length ? (
            <div className="rounded-lg border border-dashed bg-card p-10 text-center">
              <Star className="mx-auto h-8 w-8 text-muted-foreground" aria-hidden="true" />
              <p className="mt-3 text-sm text-muted-foreground">
                No reviews yet. Workers can rate you after completing engagements.
              </p>
            </div>
          ) : (
            <div className="space-y-4">
              {ratings.map((rating) => (
                <div key={rating.ratingId}>
                  <ReviewCard rating={rating} />
                  {rating.review && (
                    <div className="mt-2 flex justify-end">
                      <button
                        type="button"
                        onClick={() => setDisputingRatingId(rating.ratingId)}
                        className="text-xs text-muted-foreground underline hover:text-foreground"
                      >
                        Dispute this review
                      </button>
                    </div>
                  )}
                </div>
              ))}
            </div>
          )}
        </section>
      </div>

      {disputingRatingId !== null && (
        <ReviewDisputeModal
          ratingId={disputingRatingId}
          onClose={() => setDisputingRatingId(null)}
        />
      )}
    </DashboardLayout>
  );
}

export default function EmployerReviewsPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerReviewsContent />
    </RequireAuth>
  );
}
