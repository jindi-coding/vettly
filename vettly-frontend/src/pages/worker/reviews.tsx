import { useState } from "react";
import { Star } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";
import { ErrorState } from "@/components/states/ErrorState";
import { useGetMyWorkerReputationQuery } from "@/features/ratings/api/reputationApi";
import { useGetMyWorkerRatingsQuery } from "@/features/ratings/api/ratingsApi";
import { ReputationSummaryCard } from "@/features/ratings/components/ReputationSummaryCard";
import { ReviewCard } from "@/features/ratings/components/ReviewCard";
import { ReviewDisputeModal } from "@/features/ratings/components/ReviewDisputeModal";

function WorkerReviewsContent() {
  const [disputingRatingId, setDisputingRatingId] = useState<number | null>(null);

  const {
    data: reputation,
    isLoading: repLoading,
    isError: repError,
    refetch: refetchRep
  } = useGetMyWorkerReputationQuery();

  const {
    data: ratings,
    isLoading: ratingsLoading,
    isError: ratingsError,
    refetch: refetchRatings
  } = useGetMyWorkerRatingsQuery();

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
      description="See what employers say about your work and track your reputation."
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
          <h2 className="mb-4 text-lg font-semibold">Employer Reviews</h2>

          {ratingsError ? (
            <ErrorState
              description="Unable to load ratings."
              onRetry={() => void refetchRatings()}
            />
          ) : !ratings?.length ? (
            <div className="rounded-lg border border-dashed bg-card p-10 text-center">
              <Star className="mx-auto h-8 w-8 text-muted-foreground" aria-hidden="true" />
              <p className="mt-3 text-sm text-muted-foreground">
                No reviews yet. Complete an engagement to receive your first rating.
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

export default function WorkerReviewsPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerReviewsContent />
    </RequireAuth>
  );
}
