import { BadgeCheck } from "lucide-react";
import Link from "next/link";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";
import { ErrorState } from "@/components/states/ErrorState";
import { EmptyState } from "@/components/states/EmptyState";
import { Button } from "@/components/ui/button";
import { useGetTechCapabilityProfileQuery } from "@/features/workers/api/technicalCapabilityApi";
import {
  useGetWorkerOccupationsQuery,
  useGetOccupationLookupsQuery
} from "@/features/workers/api/workersApi";
import { useGetWorkerRequirementsQuery } from "@/features/workers/api/requirementsApi";
import { GeneralCertificationSection } from "@/features/workers/components/certifications/GeneralCertificationSection";
import { WorkerOnboardingBackLink } from "@/features/workers/components/WorkerOnboardingBackLink";
import type { OccupationCertificationType } from "@/features/workers/types/requirements.types";
import { toOccupationSlug } from "@/features/workers/config/generalCapabilityConfig";
import { getRequirementCertificationDocuments } from "@/features/workers/utils/certificationRequirements";

const STATUS_LEGEND = [
  { color: "bg-blue-400", label: "Uploaded — awaiting review" },
  { color: "bg-teal-500", label: "Verified" },
  { color: "bg-red-400", label: "Rejected" },
  { color: "bg-amber-400", label: "Expired" }
];

function getLevelDescription(certTypes: OccupationCertificationType[]) {
  const uploadedCount = certTypes.filter((certType) => certType.isUploaded).length;
  return `${uploadedCount} of ${certTypes.length} uploaded`;
}

function WorkerCertificationsContent() {
  const { isLoading, isError, refetch } = useGetTechCapabilityProfileQuery();
  const { data: occupationSelection, isLoading: occupationsLoading } =
    useGetWorkerOccupationsQuery();
  const { data: occupationLookups, isLoading: lookupsLoading } = useGetOccupationLookupsQuery();
  const { data: requirements } = useGetWorkerRequirementsQuery();

  if (isLoading || occupationsLoading || lookupsLoading) {
    return (
      <DashboardLayout
        title="Certifications"
        description="Upload and manage your occupation-specific certifications."
      >
        <LoadingState label="Loading certifications" />
      </DashboardLayout>
    );
  }

  if (isError) {
    return (
      <DashboardLayout
        title="Certifications"
        description="Upload and manage your occupation-specific certifications."
      >
        <ErrorState description="Unable to load certifications." onRetry={() => void refetch()} />
      </DashboardLayout>
    );
  }

  const selectedIds = new Set(occupationSelection?.occupationIds ?? []);
  const selectedOccupations = (occupationLookups ?? []).filter((o) => selectedIds.has(o.id));
  const occupationSlugById = new Map(
    selectedOccupations.map((occupation) => [occupation.id, toOccupationSlug(occupation.name)])
  );
  const fallbackOccupationSlug = selectedOccupations[0]
    ? toOccupationSlug(selectedOccupations[0].name)
    : "worker-shared";
  const documents = getRequirementCertificationDocuments(requirements);
  const requiredDocs = documents.filter((document) => document.requirementLevel === "Required");
  const recommendedDocs = documents.filter(
    (document) => document.requirementLevel === "Recommended"
  );
  const optionalDocs = documents.filter((document) => document.requirementLevel === "Optional");
  const canContinueToSubmit = requiredDocs.every((document) => document.isUploaded);
  const getOccupationSlug = (certType: OccupationCertificationType) =>
    certType.occupationId
      ? (occupationSlugById.get(certType.occupationId) ?? fallbackOccupationSlug)
      : fallbackOccupationSlug;

  const header = (
    <div className="mx-auto max-w-2xl space-y-5 py-4">
      <WorkerOnboardingBackLink />

      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          <BadgeCheck className="h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
          <div>
            <h2 className="text-base font-semibold">Your certifications</h2>
            <p className="text-sm text-muted-foreground">
              Verified certifications increase your trust score and employer confidence.
            </p>
          </div>
        </div>
        <Button asChild size="sm" variant="outline">
          <Link href="/worker/capability">View capability profile</Link>
        </Button>
      </div>

      <div className="flex flex-wrap gap-3 rounded-md border bg-muted/30 px-4 py-3 text-xs text-muted-foreground">
        {STATUS_LEGEND.map(({ color, label }) => (
          <div key={label} className="flex items-center gap-1.5">
            <div className={`h-2 w-2 shrink-0 rounded-full ${color}`} aria-hidden="true" />
            {label}
          </div>
        ))}
      </div>
    </div>
  );

  if (documents.length === 0) {
    return (
      <DashboardLayout
        title="Certifications"
        description="Upload trade certificates, registrations, and qualifications. These are reviewed and verified by Vettly."
      >
        {header}
        <div className="mx-auto max-w-2xl">
          <EmptyState
            title="No certifications required"
            description="Your selected occupations do not require any certifications. You can proceed to submit your profile for verification."
            action={
              <Button asChild>
                <Link href="/worker/verification-submit">Continue to Submit Verification</Link>
              </Button>
            }
          />
        </div>
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Certifications"
      description="Upload trade certificates, registrations, and qualifications. These are reviewed and verified by Vettly."
    >
      {header}
      <div className="mx-auto max-w-2xl space-y-3">
        {requiredDocs.length > 0 ? (
          <GeneralCertificationSection
            title="Required documents"
            description={getLevelDescription(requiredDocs)}
            certTypes={requiredDocs}
            getOccupationSlug={getOccupationSlug}
          />
        ) : null}
        {recommendedDocs.length > 0 ? (
          <GeneralCertificationSection
            title="Recommended documents"
            description={getLevelDescription(recommendedDocs)}
            certTypes={recommendedDocs}
            getOccupationSlug={getOccupationSlug}
          />
        ) : null}
        {optionalDocs.length > 0 ? (
          <GeneralCertificationSection
            title="Optional documents"
            description={getLevelDescription(optionalDocs)}
            certTypes={optionalDocs}
            getOccupationSlug={getOccupationSlug}
            defaultOpen={false}
          />
        ) : null}
        <div className="flex justify-end pt-2">
          {canContinueToSubmit ? (
            <Button asChild>
              <Link href="/worker/verification-submit">Continue to submit verification</Link>
            </Button>
          ) : (
            <Button disabled type="button">
              Continue to submit verification
            </Button>
          )}
        </div>
      </div>
    </DashboardLayout>
  );
}

export default function WorkerCertificationsPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerCertificationsContent />
    </RequireAuth>
  );
}
