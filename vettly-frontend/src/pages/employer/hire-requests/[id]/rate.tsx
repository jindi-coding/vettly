import { useRouter } from "next/router";
import Link from "next/link";
import { ArrowLeft } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";
import { ErrorState } from "@/components/states/ErrorState";
import { Button } from "@/components/ui/button";
import { useGetRatingEligibilityQuery } from "@/features/ratings/api/ratingsApi";
import { RatingEligibilityBanner } from "@/features/ratings/components/RatingEligibilityBanner";
import { ReviewForm } from "@/features/ratings/components/ReviewForm";

function EmployerRatePageContent() {
  const router = useRouter();
  const hireRequestId = Number(router.query.id);

  const { data: eligibility, isLoading, isError, refetch } = useGetRatingEligibilityQuery(hireRequestId, {
    skip: !hireRequestId,
  });

  const handleSuccess = () => {
    void router.push("/employer/hire-requests");
  };

  if (isLoading || !hireRequestId) {
    return (
      <DashboardLayout title="Rate Worker">
        <LoadingState label="Checking eligibility" />
      </DashboardLayout>
    );
  }

  if (isError || !eligibility) {
    return (
      <DashboardLayout title="Rate Worker">
        <ErrorState description="Unable to check rating eligibility." onRetry={() => void refetch()} />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout title="Rate Worker" description="Share your experience to help build a trusted workforce.">
      <div className="max-w-2xl space-y-6">
        <Button asChild variant="ghost" size="sm" className="-ml-2">
          <Link href="/employer/hire-requests">
            <ArrowLeft className="h-4 w-4" aria-hidden="true" />
            Back to hire requests
          </Link>
        </Button>

        <RatingEligibilityBanner eligibility={eligibility} />

        {eligibility.canRate && (
          <div className="rounded-lg border bg-card p-6 shadow-sm">
            <h2 className="font-semibold mb-4">Submit your rating</h2>
            <ReviewForm
              eligibility={eligibility}
              hireRequestId={hireRequestId}
              onSuccess={handleSuccess}
            />
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}

export default function EmployerRatePage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerRatePageContent />
    </RequireAuth>
  );
}
