export interface CriteriaScoreDto {
  criteriaCode: string;
  score: number;
}

export interface ReviewDto {
  reviewId: number;
  title?: string;
  comment: string;
  isPublic: boolean;
  moderationStatus: string;
}

export interface RatingItem {
  ratingId: number;
  hireRequestId: number;
  direction: "EmployerToWorker" | "WorkerToEmployer";
  overallScore: number;
  status: string;
  submittedDate: string;
  reviewerName?: string;
  reviewerCompanyName?: string;
  criteriaScores: CriteriaScoreDto[];
  review?: ReviewDto;
}

export interface RatingEligibility {
  canRate: boolean;
  reason: string;
  direction?: "EmployerToWorker" | "WorkerToEmployer";
  existingRatingId?: number;
  reviewCycleId?: number;
}

export interface SubmitRatingRequest {
  hireRequestId: number;
  reviewCycleId?: number;
  overallScore: number;
  criteriaScores: CriteriaScoreDto[];
  reviewTitle?: string;
  reviewComment: string;
  isPublic: boolean;
}

export interface ReviewCycle {
  id: number;
  hireRequestId: number;
  cycleNumber: number;
  cycleStartDate: string;
  cycleEndDate: string;
  dueDate: string;
  status: string;
}
