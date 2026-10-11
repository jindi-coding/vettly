import { ShieldCheck } from "lucide-react";

import {
  computeCapabilityReadiness,
  getReadinessBadge,
  getReadinessBadgeLabel
} from "@/features/workers/config/certificationConfig";
import type {
  WorkerCertification,
  OccupationCapabilityProfile
} from "@/features/workers/types/technicalCapability.types";

const BADGE_CLASSES = {
  "fully-ready": "border-teal-200 bg-teal-50 text-teal-700",
  "mostly-ready": "border-blue-200 bg-blue-50 text-blue-700",
  "getting-started": "border-amber-200 bg-amber-50 text-amber-700",
  incomplete: "border-muted bg-muted/50 text-muted-foreground"
};

const FILL_CLASSES = {
  "fully-ready": "bg-teal-500",
  "mostly-ready": "bg-blue-500",
  "getting-started": "bg-amber-400",
  incomplete: "bg-muted-foreground/30"
};

interface Props {
  profiles: Partial<Record<string, OccupationCapabilityProfile>>;
  certifications: WorkerCertification[];
}

export function TrustReadinessCard({ profiles, certifications }: Props) {
  const profileCount = Object.keys(profiles).length;
  const certCount = certifications.length;
  const verifiedCertCount = certifications.filter((c) => c.status === "Verified").length;

  const activeProfile = Object.values(profiles)[0];
  const yearsExperience = activeProfile?.yearsExperience ?? 0;
  const ownTools = activeProfile?.ownTools ?? false;
  const emergencyCallout = activeProfile?.emergencyCallout ?? false;
  const experienceLevel = activeProfile?.experienceLevel ?? null;

  const score = computeCapabilityReadiness(
    profileCount > 0,
    certCount,
    verifiedCertCount,
    yearsExperience,
    ownTools,
    emergencyCallout,
    experienceLevel
  );

  const badge = getReadinessBadge(score);
  const badgeClass = BADGE_CLASSES[badge];
  const fillClass = FILL_CLASSES[badge];

  const missing: string[] = [];
  if (profileCount === 0) missing.push("Complete your capability profile");
  if (certCount === 0) missing.push("Upload at least one certification");
  if (verifiedCertCount === 0 && certCount > 0) missing.push("Certifications pending verification");
  if (yearsExperience < 3) missing.push("3+ years experience boosts your score");

  return (
    <div className="rounded-lg border bg-card p-5 shadow-sm">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          <ShieldCheck className="h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
          <div>
            <p className="text-sm font-semibold">Workforce readiness</p>
            <p className="text-xs text-muted-foreground">
              How employers see your technical profile
            </p>
          </div>
        </div>
        <span
          className={[
            "inline-flex items-center rounded-md border px-2.5 py-1 text-xs font-medium",
            badgeClass
          ].join(" ")}
        >
          {getReadinessBadgeLabel(badge)}
        </span>
      </div>

      <div className="mt-4 space-y-1">
        <div className="flex justify-between text-xs text-muted-foreground">
          <span>Readiness score</span>
          <span className="font-medium">{score}%</span>
        </div>
        <div className="h-2 w-full overflow-hidden rounded-full bg-muted">
          <div
            className={["h-full rounded-full transition-all", fillClass].join(" ")}
            style={{ width: `${score}%` }}
            role="progressbar"
            aria-valuenow={score}
            aria-valuemin={0}
            aria-valuemax={100}
          />
        </div>
      </div>

      {missing.length > 0 ? (
        <div className="mt-4 space-y-1.5">
          <p className="text-xs font-medium text-muted-foreground">To improve your score:</p>
          <ul className="space-y-1">
            {missing.map((item) => (
              <li key={item} className="flex items-center gap-2 text-xs text-muted-foreground">
                <span
                  className="h-1 w-1 shrink-0 rounded-full bg-muted-foreground/60"
                  aria-hidden="true"
                />
                {item}
              </li>
            ))}
          </ul>
        </div>
      ) : null}

      <div className="mt-4 grid grid-cols-3 gap-3 border-t pt-4 text-center">
        {[
          { label: "Profiles", value: profileCount },
          { label: "Certifications", value: certCount },
          { label: "Verified", value: verifiedCertCount }
        ].map(({ label, value }) => (
          <div key={label}>
            <p className="text-lg font-semibold">{value}</p>
            <p className="text-xs text-muted-foreground">{label}</p>
          </div>
        ))}
      </div>
    </div>
  );
}
