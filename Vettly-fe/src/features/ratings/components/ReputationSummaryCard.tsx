import { TrendingUp } from "lucide-react";
import { RatingStars } from "./RatingStars";
import type { ReputationProfile } from "@/features/ratings/types/reputation.types";

interface ScoreBarProps {
  label: string;
  value: number;
  max?: number;
}

function ScoreBar({ label, value, max = 100 }: ScoreBarProps) {
  const pct = Math.min((value / max) * 100, 100);
  return (
    <div className="space-y-1">
      <div className="flex justify-between text-xs">
        <span className="text-muted-foreground">{label}</span>
        <span className="font-medium">{value.toFixed(1)}</span>
      </div>
      <div className="h-1.5 overflow-hidden rounded-full bg-muted">
        <div
          className="h-full rounded-full bg-primary transition-all"
          style={{ width: `${pct}%` }}
        />
      </div>
    </div>
  );
}

interface ReputationSummaryCardProps {
  profile: ReputationProfile;
  className?: string;
}

export function ReputationSummaryCard({ profile, className }: ReputationSummaryCardProps) {
  const isWorker = profile.profileType === "Worker";

  return (
    <div className={`space-y-5 rounded-lg border bg-card p-6 shadow-sm ${className ?? ""}`}>
      <div className="flex items-center gap-2">
        <TrendingUp className="h-5 w-5 text-primary" aria-hidden="true" />
        <h3 className="font-semibold">Reputation</h3>
      </div>

      <div className="flex items-center gap-4">
        <div className="text-center">
          <p className="text-3xl font-bold">{profile.averageRating.toFixed(1)}</p>
          <RatingStars value={profile.averageRating} size="sm" />
          <p className="mt-1 text-xs text-muted-foreground">
            {profile.totalRatings} rating{profile.totalRatings !== 1 ? "s" : ""}
          </p>
        </div>
        <div className="flex-1">
          <div className="mb-1 flex items-center justify-between text-sm">
            <span className="text-muted-foreground">Trust Score</span>
            <span className="font-semibold text-primary">{profile.trustScore.toFixed(0)}/100</span>
          </div>
          <div className="h-2 overflow-hidden rounded-full bg-muted">
            <div
              className="h-full rounded-full bg-primary transition-all"
              style={{ width: `${Math.min(profile.trustScore, 100)}%` }}
            />
          </div>
        </div>
      </div>

      <div className="space-y-2 border-t pt-2">
        <ScoreBar label="Reliability" value={profile.reliabilityScore} max={5} />
        <ScoreBar label="Communication" value={profile.communicationScore} max={5} />
        {isWorker ? (
          <ScoreBar label="Professionalism" value={profile.professionalismScore} max={5} />
        ) : (
          <ScoreBar label="Payment Reliability" value={profile.paymentReliabilityScore} max={5} />
        )}
        <ScoreBar label="Completion" value={profile.completionScore} max={5} />
      </div>

      {profile.lastCalculatedDate && (
        <p className="text-xs text-muted-foreground">
          Last updated{" "}
          {new Intl.DateTimeFormat("en-ZA", {
            day: "numeric",
            month: "short",
            year: "numeric"
          }).format(new Date(profile.lastCalculatedDate))}
        </p>
      )}
    </div>
  );
}
