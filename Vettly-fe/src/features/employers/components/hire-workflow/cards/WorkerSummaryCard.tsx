import { FileCheck2, MapPin, ShieldCheck, Star } from "lucide-react";

import type { EmployerWorkerProfilePreview } from "@/features/employers/types/employer.types";
import { WorkerReviewsSummary } from "@/features/ratings/components/WorkerReviewsSummary";

interface Props {
  profile: EmployerWorkerProfilePreview;
}

export function WorkerSummaryCard({ profile }: Props) {
  const displayName = profile.displayName || profile.maskedName;
  const trustPct = Math.min(100, Math.max(0, Math.round(profile.trustScore)));
  const hasTrustScore = trustPct > 0;
  const trustLabel = trustPct > 0 ? `${trustPct}%` : "Not hired yet";

  return (
    <div className="rounded-lg border bg-card p-5 shadow-sm">
      <div className="flex items-start gap-4">
        <div className="flex h-12 w-12 flex-shrink-0 items-center justify-center rounded-full bg-teal-100 text-lg font-semibold text-teal-700">
          {displayName.charAt(0).toUpperCase()}
        </div>

        <div className="min-w-0 flex-1">
          <div className="flex flex-wrap items-center gap-2">
            <h2 className="text-base font-semibold">{displayName}</h2>
            {profile.verificationStatus.toLowerCase().includes("verified") ? (
              <>
                <span className="inline-flex items-center gap-1 rounded-full bg-teal-50 px-2 py-0.5 text-xs font-medium text-teal-700">
                  <ShieldCheck className="h-3 w-3" aria-hidden="true" />
                  Identity verified
                </span>
                <span className="inline-flex items-center gap-1 rounded-full bg-teal-50 px-2 py-0.5 text-xs font-medium text-teal-700">
                  <FileCheck2 className="h-3 w-3" aria-hidden="true" />
                  Documents verified
                </span>
              </>
            ) : null}
          </div>

          <p className="mt-0.5 text-sm text-muted-foreground">{profile.primaryOccupation}</p>

          <div className="mt-2 flex flex-wrap gap-3 text-xs text-muted-foreground">
            {profile.location ? (
              <span className="inline-flex items-center gap-1">
                <MapPin className="h-3 w-3" aria-hidden="true" />
                {profile.location}
              </span>
            ) : null}
            {profile.yearsExperience > 0 ? (
              <span>
                {profile.yearsExperience} yr{profile.yearsExperience !== 1 ? "s" : ""} experience
              </span>
            ) : null}
            <span className="inline-flex items-center gap-1">
              <Star className="h-3 w-3 fill-amber-400 text-amber-400" aria-hidden="true" />
              Trust profile:{" "}
              <span className={hasTrustScore ? "" : "text-[11px] italic text-muted-foreground"}>
                {trustLabel}
              </span>
            </span>
            <span className={profile.isAvailable ? "text-teal-600" : "text-muted-foreground"}>
              {profile.availabilityLabel}
            </span>
          </div>
        </div>
      </div>
      <WorkerReviewsSummary workerProfileId={Number(profile.id)} variant="compact" />
    </div>
  );
}
