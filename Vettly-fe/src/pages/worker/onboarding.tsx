import Link from "next/link";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { Button } from "@/components/ui/button";
import { EmptyState } from "@/components/states/EmptyState";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import {
  useGetWorkerDocumentsQuery,
  useGetWorkerOnboardingProgressQuery
} from "@/features/workers/api/workersApi";
import {
  useGetTechCapabilityProfileQuery,
  useGetWorkerCertificationsQuery
} from "@/features/workers/api/technicalCapabilityApi";
import { useGetWorkerRequirementsQuery } from "@/features/workers/api/requirementsApi";
import { OnboardingProgressPanel } from "@/features/workers/components/OnboardingProgressPanel";
import { MissingRequirementsPanel } from "@/features/workers/components/MissingRequirementsPanel";
import { WorkerProfileReadinessOverview } from "@/features/workers/components/WorkerProfileReadinessOverview";
import {
  buildOnboardingSteps,
  getNextIncompleteStep
} from "@/features/workers/utils/onboardingProgress";
import { requiresReplacement } from "@/features/workers/utils/reviewStatus";
import { isNotFoundError } from "@/features/workers/utils/apiErrors";
import {
  areCertificationsComplete,
  areCertificationsRequired
} from "@/features/workers/utils/certificationRequirements";

function WorkerOnboardingDashboard() {
  const { data, error, isLoading, isFetching, isError, refetch } =
    useGetWorkerOnboardingProgressQuery(undefined, { refetchOnMountOrArgChange: true });
  const { data: capabilityData } = useGetTechCapabilityProfileQuery(undefined, {
    refetchOnMountOrArgChange: true
  });
  const { data: certifications = [] } = useGetWorkerCertificationsQuery(undefined, {
    refetchOnMountOrArgChange: true
  });
  const { data: documents = [] } = useGetWorkerDocumentsQuery(undefined, {
    refetchOnMountOrArgChange: true
  });
  const { data: requirements } = useGetWorkerRequirementsQuery(undefined, {
    refetchOnMountOrArgChange: true
  });
  const isEmpty = isNotFoundError(error);

  const capabilityComplete = Boolean(
    capabilityData && Object.keys(capabilityData.profiles).length > 0
  );
  const capabilityRequired = Boolean(
    requirements &&
    (requirements.missingMandatory.some((item) =>
      item.toLowerCase().includes("capability profile")
    ) ||
      requirements.mandatoryRequirements.some((req) => req.requirementType === "CapabilityProfile"))
  );

  const certificationsRequired = areCertificationsRequired(requirements);
  const certificationsComplete = areCertificationsComplete({
    requirements
  });

  const steps = data
    ? buildOnboardingSteps(data, {
        capabilityComplete,
        capabilityRequired,
        certificationsComplete,
        certificationsRequired
      })
    : [];
  const nextStep = getNextIncompleteStep(steps);
  const replacementRequiredDocuments = documents.filter(requiresReplacement);
  const replacementRequiredCertifications = certifications.filter(requiresReplacement);

  return (
    <DashboardLayout
      title="Worker onboarding"
      description="Track your profile, address, occupation, document, and submission progress."
    >
      {isLoading || isFetching ? <LoadingState label="Loading onboarding progress" /> : null}

      {!isLoading && !isFetching && isError && !isEmpty ? (
        <ErrorState
          description="Unable to load onboarding progress."
          onRetry={() => void refetch()}
        />
      ) : null}

      {!isLoading && !isFetching && isEmpty ? (
        <EmptyState
          title="Start your worker onboarding"
          description="Create your profile first, then Vettly will track each onboarding step from here."
          action={
            <Button asChild size="sm">
              <Link href="/worker/profile">Start profile</Link>
            </Button>
          }
        />
      ) : null}

      {!isLoading && !isFetching && data && steps.length > 0 ? (
        <div className="space-y-6">
          <OnboardingProgressPanel progress={data} steps={steps} nextStep={nextStep} />

          {replacementRequiredDocuments.length > 0 ||
          replacementRequiredCertifications.length > 0 ? (
            <section className="rounded-md border border-red-200 bg-red-50 p-5 text-red-950">
              <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
                <div>
                  <h2 className="font-semibold">Re-upload required</h2>
                  <p className="mt-1 text-sm">
                    Replace rejected or expired documents and certifications so your review can
                    continue.
                  </p>
                </div>
                <div className="flex flex-wrap gap-2">
                  {replacementRequiredDocuments.length > 0 ? (
                    <Button asChild size="sm" variant="outline">
                      <Link href="/worker/documents">Documents</Link>
                    </Button>
                  ) : null}
                  {replacementRequiredCertifications.length > 0 ? (
                    <Button asChild size="sm" variant="outline">
                      <Link href="/worker/certifications">Certifications</Link>
                    </Button>
                  ) : null}
                </div>
              </div>
            </section>
          ) : null}

          {requirements && requirements.missingMandatory.length > 0 ? (
            <MissingRequirementsPanel missingMandatory={requirements.missingMandatory} />
          ) : null}

          <WorkerProfileReadinessOverview
            certifications={certifications}
            progress={data}
            requirements={requirements}
            steps={steps}
          />
        </div>
      ) : null}
    </DashboardLayout>
  );
}

export default function WorkerOnboardingPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerOnboardingDashboard />
    </RequireAuth>
  );
}
