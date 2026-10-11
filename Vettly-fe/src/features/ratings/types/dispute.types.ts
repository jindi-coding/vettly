export interface ReviewDispute {
  id: number;
  ratingId: number;
  status: "Open" | "UnderReview" | "Resolved" | "Rejected" | "Removed";
  reason: string;
  description: string;
  adminDecision?: string;
  adminNotes?: string;
  createdDate: string;
  resolvedDate?: string;
}

export interface CreateDisputeRequest {
  ratingId: number;
  reason: string;
  description: string;
}

export interface ResolveDisputeRequest {
  decision: string;
  adminNotes?: string;
  removeReview: boolean;
}
