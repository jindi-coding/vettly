import type {
  ReadinessBadge,
  TechnicalOccupationSlug
} from "@/features/workers/types/technicalCapability.types";

export const OCCUPATION_LABELS: Record<TechnicalOccupationSlug, string> = {
  electrician: "Electrician",
  plumber: "Plumber",
  mechanic: "Mechanic",
  technician: "Technician"
};

export const EXPERIENCE_LEVEL_LABELS: Record<string, string> = {
  junior: "Junior (0-2 years)",
  intermediate: "Intermediate (2-5 years)",
  senior: "Senior (5-10 years)",
  masterArtisan: "Master Artisan (10+ years)"
};

export function computeCapabilityReadiness(
  hasProfile: boolean,
  certCount: number,
  verifiedCertCount: number,
  yearsExperience: number,
  ownTools: boolean,
  emergencyCallout: boolean,
  experienceLevel: string | null
): number {
  let score = 0;
  if (hasProfile) score += 20;
  if (certCount > 0) score += 20;
  if (verifiedCertCount > 0) score += 20;
  if (yearsExperience >= 3) score += 15;
  if (ownTools) score += 10;
  if (emergencyCallout) score += 10;
  if (experienceLevel === "senior" || experienceLevel === "masterArtisan") score += 5;
  return Math.min(100, score);
}

export function getReadinessBadge(score: number): ReadinessBadge {
  if (score >= 85) return "fully-ready";
  if (score >= 60) return "mostly-ready";
  if (score >= 30) return "getting-started";
  return "incomplete";
}

export function getReadinessBadgeLabel(badge: ReadinessBadge): string {
  switch (badge) {
    case "fully-ready":
      return "Fully Ready";
    case "mostly-ready":
      return "Mostly Ready";
    case "getting-started":
      return "Getting Started";
    case "incomplete":
      return "Profile Incomplete";
  }
}
