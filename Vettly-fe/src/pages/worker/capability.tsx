import Link from "next/link";
import { Wrench } from "lucide-react";
import { useState } from "react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { Button } from "@/components/ui/button";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { EmptyState } from "@/components/states/EmptyState";
import { useGetTechCapabilityProfileQuery } from "@/features/workers/api/technicalCapabilityApi";
import {
  useGetWorkerOccupationsQuery,
  useGetOccupationLookupsQuery,
  useGetOccupationCapabilityFieldsQuery
} from "@/features/workers/api/workersApi";
import { useGetWorkerRequirementsQuery } from "@/features/workers/api/requirementsApi";
import { CapabilityProfileCard } from "@/features/workers/components/capability/CapabilityProfileCard";
import { GeneralCapabilitySection } from "@/features/workers/components/capability/GeneralCapabilitySection";
import { TrustReadinessCard } from "@/features/workers/components/capability/TrustReadinessCard";
import { WorkerOnboardingBackLink } from "@/features/workers/components/WorkerOnboardingBackLink";
import type { TechnicalOccupationSlug } from "@/features/workers/types/technicalCapability.types";
import { OCCUPATION_LABELS } from "@/features/workers/config/certificationConfig";
import { toOccupationSlug } from "@/features/workers/config/generalCapabilityConfig";

const TECHNICAL_SLUG_SET = new Set(Object.keys(OCCUPATION_LABELS));

function GeneralCapabilitySectionWithApiFields({
  occ,
  savedData,
  selectedLicenseType,
  selectedPdpValid,
  onLicenseTypeSaved,
  onPdpValidSaved
}: {
  occ: { id: number; name: string };
  savedData?: Record<string, unknown>;
  selectedLicenseType?: string;
  selectedPdpValid?: boolean;
  onLicenseTypeSaved?: (v: string) => void;
  onPdpValidSaved?: () => void;
}) {
  const { data: apiFields } = useGetOccupationCapabilityFieldsQuery(occ.id);
  return (
    <GeneralCapabilitySection
      occupationName={occ.name}
      savedData={savedData}
      selectedLicenseType={selectedLicenseType}
      selectedPdpValid={selectedPdpValid}
      onLicenseTypeSaved={onLicenseTypeSaved}
      onPdpValidSaved={onPdpValidSaved}
      apiFields={apiFields}
    />
  );
}

function WorkerCapabilityContent() {
  const { data, isLoading, isError, refetch } = useGetTechCapabilityProfileQuery();
  const { data: occupationSelection, isLoading: occupationsLoading } =
    useGetWorkerOccupationsQuery();
  const { data: occupationLookups, isLoading: lookupsLoading } = useGetOccupationLookupsQuery();
  const { data: requirements } = useGetWorkerRequirementsQuery();
  const [savedLicenseTypeOverride, setSavedLicenseTypeOverride] = useState<string | undefined>();
  const [savedPdpValidOverride, setSavedPdpValidOverride] = useState<boolean | undefined>();

  if (isLoading || occupationsLoading || lookupsLoading) {
    return (
      <DashboardLayout
        title="Capability profile"
        description="Define your technical skills, experience, and work types."
      >
        <LoadingState label="Loading capability profile" />
      </DashboardLayout>
    );
  }

  if (isError) {
    return (
      <DashboardLayout
        title="Capability profile"
        description="Define your technical skills, experience, and work types."
      >
        <ErrorState
          description="Unable to load your capability profile."
          onRetry={() => void refetch()}
        />
      </DashboardLayout>
    );
  }

  const selectedIds = new Set(occupationSelection?.occupationIds ?? []);
  const selectedOccupations = (occupationLookups ?? []).filter((o) => selectedIds.has(o.id));
  const savedLicenseType =
    Object.values(data?.profiles ?? {})
      .map((profile) => {
        const generalProfile = profile as unknown as Record<string, unknown>;
        const specificData = (generalProfile.occupationSpecificData ??
          generalProfile.OccupationSpecificData) as Record<string, unknown> | undefined;
        return String(specificData?.licenseType ?? "");
      })
      .find(Boolean) || undefined;
  const selectedLicenseType = savedLicenseTypeOverride ?? savedLicenseType;
  const savedPdpValid = Object.values(data?.profiles ?? {}).some((profile) => {
    const generalProfile = profile as unknown as Record<string, unknown>;
    const specificData = (generalProfile.occupationSpecificData ??
      generalProfile.OccupationSpecificData) as Record<string, unknown> | undefined;
    return specificData?.pdpValid === true;
  });
  const selectedPdpValid = savedPdpValidOverride ?? savedPdpValid;

  const isTechnical = requirements
    ? requirements.occupationCategoryName?.toUpperCase() === "TECHNICAL"
    : selectedOccupations.some((o) => TECHNICAL_SLUG_SET.has(o.name.toLowerCase()));

  // Technical category: show CapabilityProfileCard per selected technical slug
  if (isTechnical) {
    const activeOccupations = data ? (Object.keys(data.profiles) as TechnicalOccupationSlug[]) : [];
    const selectedTechnicalSlugs = selectedOccupations
      .filter((o) => TECHNICAL_SLUG_SET.has(o.name.toLowerCase()))
      .map((o) => o.name.toLowerCase() as TechnicalOccupationSlug);
    // Always show selected technical occupations alongside any existing saved profiles.
    // Preserve both selections and already-created profiles so a saved profile for one
    // occupation doesn't hide other selected occupations (e.g. plumber + electrician).
    const displaySlugs = Array.from(new Set([...selectedTechnicalSlugs, ...activeOccupations]));
    const canContinue =
      displaySlugs.length > 0 && displaySlugs.every((slug) => Boolean(data?.profiles[slug]));

    return (
      <DashboardLayout
        title="Capability profile"
        description="Define your technical skills, experience, and work types for each occupation."
      >
        <div className="mx-auto max-w-3xl space-y-5 py-4">
          <WorkerOnboardingBackLink />

          {data ? (
            <TrustReadinessCard profiles={data.profiles} certifications={data.certifications} />
          ) : null}

          <div className="rounded-md border border-blue-100 bg-blue-50 px-4 py-3 text-sm text-blue-800">
            <p className="font-medium">Your capability profile</p>
            <p className="mt-0.5 text-blue-700/80">
              Complete a profile for each technical occupation you work in. Employers see this
              alongside your verifications and certifications when reviewing hire requests.
            </p>
          </div>

          {displaySlugs.length === 0 ? (
            <EmptyState
              title="No technical occupations selected"
              description="Select technical occupations on your profile to unlock capability profiles."
            />
          ) : (
            <div className="space-y-4">
              <div className="flex items-center gap-2">
                <Wrench className="h-4 w-4 shrink-0 text-muted-foreground" aria-hidden="true" />
                <h2 className="text-sm font-semibold uppercase tracking-wide text-muted-foreground">
                  Occupation profiles
                </h2>
              </div>
              {displaySlugs.map((slug) => (
                <CapabilityProfileCard key={slug} slug={slug} savedProfile={data?.profiles[slug]} />
              ))}
            </div>
          )}
          <div className="flex justify-end">
            {canContinue ? (
              <Button asChild>
                <Link href="/worker/certifications">Continue to certifications</Link>
              </Button>
            ) : (
              <Button disabled type="button">
                Continue to certifications
              </Button>
            )}
          </div>
        </div>
      </DashboardLayout>
    );
  }

  // Non-technical category: show GeneralCapabilitySection per selected occupation
  const nonTechnicalOccupations = selectedOccupations.filter(
    (o) => !TECHNICAL_SLUG_SET.has(o.name.toLowerCase())
  );
  const canContinue =
    nonTechnicalOccupations.length > 0 &&
    nonTechnicalOccupations.every((occupation) => {
      const slug = toOccupationSlug(occupation.name) as TechnicalOccupationSlug;
      return Boolean(data?.profiles[slug]);
    });

  return (
    <DashboardLayout
      title="Capability profile"
      description="Tell employers about your experience, skills, and availability."
    >
      <div className="mx-auto max-w-3xl space-y-5 py-4">
        <WorkerOnboardingBackLink />

        <div className="rounded-md border border-blue-100 bg-blue-50 px-4 py-3 text-sm text-blue-800">
          <p className="font-medium">Your capability profile</p>
          <p className="mt-0.5 text-blue-700/80">
            Complete your capability profile so employers know what you can do. This helps match you
            to the right opportunities.
          </p>
        </div>

        {nonTechnicalOccupations.length === 0 ? (
          <EmptyState
            title="No occupations selected"
            description="Select occupations on your profile to set up your capability details."
          />
        ) : (
          <div className="space-y-4">
            {selectedLicenseType || selectedPdpValid ? (
              <div className="rounded-md border bg-muted/30 p-4">
                <p className="text-sm font-semibold">Shared driving details</p>
                <div className="mt-2 flex flex-wrap gap-2 text-xs">
                  {selectedLicenseType ? (
                    <span className="rounded-md border bg-background px-2 py-1">
                      License type: {selectedLicenseType}
                    </span>
                  ) : null}
                  {selectedPdpValid ? (
                    <span className="rounded-md border bg-background px-2 py-1">PDP valid</span>
                  ) : null}
                </div>
                <p className="mt-2 text-xs text-muted-foreground">
                  These common driving fields are shared across matching occupation profiles.
                </p>
              </div>
            ) : null}

            <div className="flex items-center gap-2">
              <Wrench className="h-4 w-4 shrink-0 text-muted-foreground" aria-hidden="true" />
              <h2 className="text-sm font-semibold uppercase tracking-wide text-muted-foreground">
                Occupation profiles
              </h2>
            </div>
            {nonTechnicalOccupations.map((occ) => {
              const slug = toOccupationSlug(occ.name);
              const profile = data?.profiles[slug as TechnicalOccupationSlug] as unknown as
                | Record<string, unknown>
                | undefined;
              const specificData = (profile?.occupationSpecificData ??
                profile?.OccupationSpecificData) as Record<string, unknown> | undefined;
              return (
                <GeneralCapabilitySectionWithApiFields
                  key={occ.id}
                  occ={occ}
                  savedData={specificData}
                  selectedLicenseType={
                    selectedLicenseType === "Code 8" ? selectedLicenseType : undefined
                  }
                  selectedPdpValid={selectedPdpValid}
                  onLicenseTypeSaved={setSavedLicenseTypeOverride}
                  onPdpValidSaved={() => setSavedPdpValidOverride(true)}
                />
              );
            })}
          </div>
        )}
        <div className="flex justify-end">
          {canContinue ? (
            <Button asChild>
              <Link href="/worker/certifications">Continue to certifications</Link>
            </Button>
          ) : (
            <Button disabled type="button">
              Continue to certifications
            </Button>
          )}
        </div>
      </div>
    </DashboardLayout>
  );
}

export default function WorkerCapabilityPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerCapabilityContent />
    </RequireAuth>
  );
}
