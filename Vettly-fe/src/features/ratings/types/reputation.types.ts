export interface ReputationProfile {
  profileType: "Worker" | "Employer";
  averageRating: number;
  totalRatings: number;
  trustScore: number;
  reliabilityScore: number;
  communicationScore: number;
  professionalismScore: number;
  paymentReliabilityScore: number;
  completionScore: number;
  lastCalculatedDate?: string;
}

export interface EmployerTrustScore {
  employerProfileId: number;
  averageRatingScore: number;
  paymentReliabilityScore: number;
  communicationScore: number;
  workConditionsScore: number;
  respectProfessionalismScore: number;
  wouldWorkAgainScore: number;
  completedEngagementScore: number;
  disputePenaltyScore: number;
  finalEmployerTrustScore: number;
  lastCalculatedDate?: string;
}
