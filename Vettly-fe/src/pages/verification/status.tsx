import Link from "next/link";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  VerificationProgressCard,
  VerificationRequirementList,
  VerificationResultSummaryCard
} from "@/features/verification/components/verificationUi";
import { useGetVerificationStatusQuery } from "@/features/verification/api/verificationApi";

export default function VerificationStatusPage() {
  return (
    <RequireAuth>
      <VerificationStatusContent />
    </RequireAuth>
  );
}

function VerificationStatusContent() {
  const { data, isLoading, isFetching, isError, refetch } = useGetVerificationStatusQuery();

  return (
    <DashboardLayout
      title="Verification status"
      description="Track the latest identity, document, and manual review status."
    >
      {isLoading || isFetching ? <LoadingState label="Loading verification status" /> : null}
      {!isLoading && !isFetching && isError ? (
        <ErrorState
          description="Unable to load verification status."
          onRetry={() => void refetch()}
        />
      ) : null}
      {data ? (
        <div className="space-y-6">
          <VerificationProgressCard summary={data} />
          <VerificationResultSummaryCard summary={data} />
          <VerificationRequirementList requirements={data.requirements} />
          <div className="flex justify-end">
            <Button asChild variant="outline">
              <Link
                href={
                  data.subjectType.toLowerCase() === "employer"
                    ? "/employer/verification"
                    : "/worker/verification"
                }
              >
                Open verification workspace
              </Link>
            </Button>
          </div>
        </div>
      ) : null}
    </DashboardLayout>
  );
}
