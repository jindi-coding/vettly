import { useMemo } from "react";
import {
  AlertTriangle,
  BadgeCheck,
  BriefcaseBusiness,
  CalendarDays,
  CheckCircle2,
  ClipboardCheck,
  Clock3,
  FileCheck2,
  MapPin,
  Phone,
  Star,
  ToggleLeft,
  ToggleRight,
  UserRound,
  Wrench
} from "lucide-react";

import { useToast } from "@/components/feedback/ToastProvider";
import { Button } from "@/components/ui/button";
import { useGetMyWorkerReputationQuery } from "@/features/ratings/api/reputationApi";
import { useGetMyWorkerRatingsQuery } from "@/features/ratings/api/ratingsApi";
import type { RatingItem } from "@/features/ratings/types/rating.types";
import {
  useGetOccupationLookupsQuery,
  useGetWorkerAddressQuery,
  useGetWorkerDemandScoreQuery,
  useGetWorkerDocumentsQuery,
  useGetWorkerOccupationsQuery,
  useGetWorkerProfileQuery,
  useSaveWorkerProfileMutation
} from "@/features/workers/api/workersApi";
import type { WorkerCertification } from "@/features/workers/types/technicalCapability.types";
import type { WorkerRequirementsResponse } from "@/features/workers/types/requirements.types";
import type {
  WorkerAddressRequest,
  WorkerDocument,
  WorkerOnboardingProgress,
  WorkerOnboardingStepProgress,
  WorkerProfileRequest
} from "@/features/workers/types/worker.types";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

function getDocumentStatus(document: WorkerDocument) {
  const status = String(document.status);

  if (status === "2" || status === "Approved") {
    return { tone: "approved" };
  }

  if (status === "3" || status === "Rejected") {
    return { tone: "rejected" };
  }

  if (status === "4" || status === "Expired") {
    return { tone: "expired" };
  }

  if (status === "1" || status === "UnderReview" || status === "InReview") {
    return { tone: "pending" };
  }

  return { tone: "uploaded" };
}

function getWorkerDisplayName(profile?: WorkerProfileRequest) {
  const name = [profile?.firstName, profile?.lastName].filter(Boolean).join(" ").trim();
  return name || "Worker profile";
}

function getInitials(profile?: WorkerProfileRequest) {
  const initials = [profile?.firstName, profile?.lastName]
    .map((part) => part?.trim().charAt(0))
    .filter(Boolean)
    .join("")
    .slice(0, 2);

  return initials || "W";
}

function formatIdentityMethod(profile?: WorkerProfileRequest) {
  if (profile?.identityNumber) {
    return "SA ID captured";
  }

  if (profile?.passportNumber) {
    return "Passport captured";
  }

  return "Identity pending";
}

function formatDate(value?: string | null) {
  if (!value) {
    return "Pending";
  }

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return value;
  }

  return new Intl.DateTimeFormat("en-ZA", {
    year: "numeric",
    month: "short",
    day: "numeric"
  }).format(date);
}

function formatLocation(address?: WorkerAddressRequest) {
  const parts = [address?.city, address?.province].filter(Boolean);
  return parts.length ? parts.join(", ") : address?.location || "Location pending";
}

function getOccupationNames(occupationIds: number[], lookups: Array<{ id: number; name: string }>) {
  const lookupMap = new Map(lookups.map((occupation) => [occupation.id, occupation.name]));
  const names = occupationIds.map((id) => lookupMap.get(id)).filter(Boolean) as string[];
  return names.length ? names : ["Occupation selection pending"];
}

function formatScore(value?: number) {
  return `${Math.round(value ?? 0)}%`;
}

function formatTrustScore(value?: number) {
  return value && value > 0 ? formatScore(value) : "Not hired yet";
}

function formatDecimal(value?: number) {
  return Number(value ?? 0).toFixed(2);
}

function calculateAverageRating(ratings: RatingItem[]) {
  return ratings.length
    ? ratings.reduce((total, rating) => total + rating.overallScore, 0) / ratings.length
    : 0;
}

function calculateCriteriaAverage(ratings: RatingItem[], criteriaCode: string) {
  const scores = ratings.flatMap((rating) =>
    rating.criteriaScores
      .filter((criteria) => criteria.criteriaCode === criteriaCode)
      .map((criteria) => criteria.score)
  );

  return scores.length ? scores.reduce((total, score) => total + score, 0) / scores.length : 0;
}

function ratingToPercent(value: number) {
  return value > 0 ? (value / 5) * 100 : 0;
}

function getDocumentCounts(documents: WorkerDocument[]) {
  return documents
    .filter((document) => document.isLatestAttempt !== false)
    .reduce(
      (counts, document) => {
        const status = getDocumentStatus(document).tone;
        counts.total += 1;
        if (status === "approved") counts.approved += 1;
        if (status === "pending" || status === "uploaded") counts.inReview += 1;
        if (status === "rejected" || status === "expired") counts.needsWork += 1;
        return counts;
      },
      { approved: 0, inReview: 0, needsWork: 0, total: 0 }
    );
}

function ProfileFact({
  icon: Icon,
  label,
  value
}: {
  icon: typeof UserRound;
  label: string;
  value: string;
}) {
  return (
    <div className="flex min-w-0 items-start gap-3 rounded-md bg-muted/30 p-3">
      <Icon className="mt-0.5 h-4 w-4 shrink-0 text-primary" aria-hidden="true" />
      <div className="min-w-0">
        <p className="text-xs font-medium uppercase text-muted-foreground">{label}</p>
        <p className="mt-1 truncate text-sm font-medium">{value}</p>
      </div>
    </div>
  );
}

function ReadinessRow({
  icon: Icon,
  label,
  value,
  tone = "neutral"
}: {
  icon: typeof CheckCircle2;
  label: string;
  value: string;
  tone?: "good" | "warn" | "neutral";
}) {
  return (
    <div className="flex items-center justify-between gap-3 rounded-md bg-muted/30 px-3 py-2">
      <span className="inline-flex min-w-0 items-center gap-2 text-sm font-medium">
        <Icon
          className={cn(
            "h-4 w-4 shrink-0",
            tone === "good" && "text-emerald-600",
            tone === "warn" && "text-amber-600",
            tone === "neutral" && "text-muted-foreground"
          )}
          aria-hidden="true"
        />
        <span className="truncate">{label}</span>
      </span>
      <span className="shrink-0 text-sm text-muted-foreground">{value}</span>
    </div>
  );
}

type WorkerProfileReadinessOverviewProps = {
  certifications: WorkerCertification[];
  progress: WorkerOnboardingProgress;
  requirements?: WorkerRequirementsResponse;
  steps: WorkerOnboardingStepProgress[];
};

export function WorkerProfileReadinessOverview({
  certifications,
  progress,
  requirements,
  steps
}: WorkerProfileReadinessOverviewProps) {
  const { showToast } = useToast();
  const profileQuery = useGetWorkerProfileQuery();
  const addressQuery = useGetWorkerAddressQuery();
  const documentsQuery = useGetWorkerDocumentsQuery();
  const occupationsQuery = useGetWorkerOccupationsQuery();
  const occupationLookupsQuery = useGetOccupationLookupsQuery();
  const reputationQuery = useGetMyWorkerReputationQuery();
  const ratingsQuery = useGetMyWorkerRatingsQuery();
  const demandScoreQuery = useGetWorkerDemandScoreQuery();
  const [saveWorkerProfile, saveWorkerProfileState] = useSaveWorkerProfileMutation();

  const documents = useMemo(() => documentsQuery.data ?? [], [documentsQuery.data]);
  const profile = profileQuery.data;
  const address = addressQuery.data;
  const documentCounts = useMemo(() => getDocumentCounts(documents), [documents]);
  const completedStepCount = steps.filter((step) => step.isCompleted).length;
  const workerRatings = useMemo(
    () => (ratingsQuery.data ?? []).filter((rating) => rating.direction === "EmployerToWorker"),
    [ratingsQuery.data]
  );
  const calculatedAverageRating = calculateAverageRating(workerRatings);
  const ratingCount = reputationQuery.data?.totalRatings || workerRatings.length;
  const averageRating =
    ratingCount > 0 ? reputationQuery.data?.averageRating || calculatedAverageRating : 0;
  const trustScore = reputationQuery.data?.trustScore ?? 0;
  const hasTrustScore = trustScore > 0;
  const reliabilityScore =
    reputationQuery.data?.reliabilityScore ||
    ratingToPercent(calculateCriteriaAverage(workerRatings, "Reliability"));
  const communicationScore =
    reputationQuery.data?.communicationScore ||
    ratingToPercent(calculateCriteriaAverage(workerRatings, "Communication"));
  const professionalismScore =
    reputationQuery.data?.professionalismScore ||
    ratingToPercent(calculateCriteriaAverage(workerRatings, "Professionalism"));
  const selectedOccupationNames = useMemo(
    () =>
      getOccupationNames(
        occupationsQuery.data?.occupationIds ?? requirements?.occupationIds ?? [],
        occupationLookupsQuery.data ?? []
      ),
    [occupationLookupsQuery.data, occupationsQuery.data?.occupationIds, requirements?.occupationIds]
  );
  const hasOccupationSelection = selectedOccupationNames[0] !== "Occupation selection pending";
  const AvailabilityIcon = profile?.isAvailable ? ToggleRight : ToggleLeft;
  const availabilityActionLabel = profile?.isAvailable ? "Mark unavailable" : "Mark available";

  const handleAvailabilityChange = async () => {
    if (!profile || saveWorkerProfileState.isLoading) {
      return;
    }

    const nextIsAvailable = !profile.isAvailable;

    try {
      await saveWorkerProfile({
        ...profile,
        isAvailable: nextIsAvailable
      }).unwrap();
      showToast({
        title: nextIsAvailable ? "Availability opened" : "Availability closed",
        description: nextIsAvailable
          ? "Employers can see that you are available for work."
          : "Employers will see that you are not currently available.",
        variant: "success"
      });
    } catch (error) {
      showToast({
        title: "Availability not saved",
        description: getApiErrorMessages(error).join(" ") || "Please try again.",
        variant: "error"
      });
    }
  };

  return (
    <div className="space-y-6">
      <section className="grid gap-4 xl:grid-cols-[1.25fr_0.75fr]">
        <div className="rounded-md border bg-card p-5">
          <div className="flex flex-col gap-5 lg:flex-row lg:items-start">
            <div className="flex min-w-0 flex-1 items-start gap-4">
              <div className="flex h-14 w-14 shrink-0 items-center justify-center rounded-md bg-primary/10 text-lg font-semibold text-primary">
                {getInitials(profile)}
              </div>
              <div className="min-w-0">
                <p className="text-sm text-muted-foreground">Worker snapshot</p>
                <h2 className="mt-1 truncate text-xl font-semibold">
                  {getWorkerDisplayName(profile)}
                </h2>
                <div className="mt-3 flex flex-wrap gap-2">
                  {selectedOccupationNames.slice(0, 3).map((occupation) => (
                    <span
                      className="rounded-md bg-slate-100 px-2.5 py-1 text-xs font-medium text-slate-700"
                      key={occupation}
                    >
                      {occupation}
                    </span>
                  ))}
                </div>
              </div>
            </div>
            <div className="flex w-fit flex-col items-start gap-2 sm:items-end">
              <div
                className={cn(
                  "w-fit rounded-md px-3 py-1 text-sm font-medium",
                  profile?.isAvailable
                    ? "bg-emerald-50 text-emerald-700"
                    : "bg-slate-100 text-slate-700"
                )}
              >
                {profile?.isAvailable ? "Available for work" : "Availability not open"}
              </div>
              <Button
                disabled={!profile || saveWorkerProfileState.isLoading}
                onClick={() => void handleAvailabilityChange()}
                size="sm"
                type="button"
                variant="outline"
              >
                <AvailabilityIcon className="h-4 w-4" aria-hidden="true" />
                {saveWorkerProfileState.isLoading ? "Saving" : availabilityActionLabel}
              </Button>
            </div>
          </div>

          <div className="mt-5 grid gap-3 md:grid-cols-2 xl:grid-cols-4">
            <ProfileFact
              icon={BriefcaseBusiness}
              label="Experience"
              value={`${profile?.yearsExperience ?? 0} years`}
            />
            <ProfileFact icon={MapPin} label="Location" value={formatLocation(address)} />
            <ProfileFact
              icon={Phone}
              label="Contact"
              value={profile?.phoneNumber || "Phone pending"}
            />
            <ProfileFact icon={UserRound} label="Identity" value={formatIdentityMethod(profile)} />
          </div>
        </div>

        <div className="rounded-md border bg-card p-5">
          <div className="flex items-center justify-between gap-3">
            <div>
              <h2 className="font-semibold">Trust profile</h2>
              <p className="mt-1 text-sm text-muted-foreground">
                Signals employers will care about after approval.
              </p>
            </div>
            <Star className="h-5 w-5 text-amber-500" aria-hidden="true" />
          </div>
          <div className="mt-4 grid grid-cols-2 gap-3 sm:grid-cols-4">
            <div className="rounded-md bg-muted/30 p-3">
              <p className="text-xs text-muted-foreground">Demand</p>
              <p className="mt-1 text-lg font-semibold">
                {formatDecimal(demandScoreQuery.data?.demandScore)}
              </p>
            </div>
            <div className="rounded-md bg-muted/30 p-3">
              <p className="text-xs text-muted-foreground">Trust</p>
              <p
                className={cn(
                  "mt-1 font-semibold",
                  hasTrustScore ? "text-lg" : "text-sm italic text-muted-foreground"
                )}
              >
                {formatTrustScore(trustScore)}
              </p>
            </div>
            <div className="rounded-md bg-muted/30 p-3">
              <p className="text-xs text-muted-foreground">Rating</p>
              <p className="mt-1 text-lg font-semibold">{averageRating.toFixed(1)}</p>
            </div>
            <div className="rounded-md bg-muted/30 p-3">
              <p className="text-xs text-muted-foreground">Reviews</p>
              <p className="mt-1 text-lg font-semibold">{ratingCount}</p>
            </div>
          </div>
          <p className="mt-4 text-sm text-muted-foreground">
            Reliability {formatScore(reliabilityScore)} - communication{" "}
            {formatScore(communicationScore)} - professionalism {formatScore(professionalismScore)}
          </p>
        </div>
      </section>

      <section className="grid gap-4 lg:grid-cols-3">
        <div className="rounded-md border bg-card p-5">
          <div className="flex items-center gap-2">
            <ClipboardCheck className="h-5 w-5 text-primary" aria-hidden="true" />
            <h2 className="font-semibold">Onboarding readiness</h2>
          </div>
          <div className="mt-4 space-y-2">
            <ReadinessRow
              icon={CheckCircle2}
              label="Completed steps"
              tone={completedStepCount === steps.length ? "good" : "warn"}
              value={`${completedStepCount}/${steps.length || 0}`}
            />
            <ReadinessRow
              icon={BadgeCheck}
              label="Profile completeness"
              tone={(progress.completionPercentage ?? 0) >= 100 ? "good" : "warn"}
              value={`${progress.completionPercentage ?? 0}%`}
            />
            <ReadinessRow
              icon={CalendarDays}
              label="Submitted"
              tone={progress.submittedAt ? "good" : "warn"}
              value={formatDate(progress.submittedAt)}
            />
          </div>
        </div>

        <div className="rounded-md border bg-card p-5">
          <div className="flex items-center gap-2">
            <FileCheck2 className="h-5 w-5 text-primary" aria-hidden="true" />
            <h2 className="font-semibold">Document health</h2>
          </div>
          <div className="mt-4 space-y-2">
            <ReadinessRow
              icon={CheckCircle2}
              label="Approved"
              tone="good"
              value={String(documentCounts.approved)}
            />
            <ReadinessRow
              icon={Clock3}
              label="In review"
              tone="neutral"
              value={String(documentCounts.inReview)}
            />
            <ReadinessRow
              icon={AlertTriangle}
              label="Needs attention"
              tone={documentCounts.needsWork ? "warn" : "good"}
              value={String(documentCounts.needsWork)}
            />
          </div>
        </div>

        <div className="rounded-md border bg-card p-5">
          <div className="flex items-center gap-2">
            <Wrench className="h-5 w-5 text-primary" aria-hidden="true" />
            <h2 className="font-semibold">Capability checks</h2>
          </div>
          <div className="mt-4 space-y-2">
            <ReadinessRow
              icon={BriefcaseBusiness}
              label="Selected occupations"
              tone={hasOccupationSelection ? "good" : "warn"}
              value={String(hasOccupationSelection ? selectedOccupationNames.length : 0)}
            />
            <ReadinessRow
              icon={FileCheck2}
              label="Certificates uploaded"
              tone={certifications.length ? "good" : "neutral"}
              value={String(certifications.length)}
            />
            <ReadinessRow
              icon={AlertTriangle}
              label="Missing mandatory"
              tone={requirements?.missingMandatory.length ? "warn" : "good"}
              value={String(requirements?.missingMandatory.length ?? 0)}
            />
          </div>
        </div>
      </section>
    </div>
  );
}
