import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type {
  RatingItem,
  RatingEligibility,
  SubmitRatingRequest,
  ReviewCycle,
  ReviewDto
} from "@/features/ratings/types/rating.types";

function unwrap<T>(response: ApiResponse<T> | T): T {
  return response && typeof response === "object" && "data" in (response as object)
    ? (response as ApiResponse<T>).data
    : (response as T);
}

function getText(raw: Record<string, unknown>, keys: string[]) {
  for (const key of keys) {
    const value = raw[key];
    if (typeof value === "string" && value.trim()) return value;
  }

  return undefined;
}

function normalizeReview(rawReview: unknown): ReviewDto | undefined {
  if (!rawReview || typeof rawReview !== "object") return undefined;

  const raw = rawReview as Record<string, unknown>;

  return {
    reviewId: Number(raw.reviewId ?? raw.ReviewId ?? 0),
    title: getText(raw, ["title", "Title"]),
    comment: getText(raw, ["comment", "Comment", "reviewComment", "ReviewComment"]) ?? "",
    isPublic: Boolean(raw.isPublic ?? raw.IsPublic ?? true),
    moderationStatus: String(raw.moderationStatus ?? raw.ModerationStatus ?? "")
  };
}

function normalizeRating(raw: RatingItem & Record<string, unknown>): RatingItem {
  const reviewer = (raw.reviewer ?? raw.Reviewer ?? raw.employer ?? raw.Employer) as
    | Record<string, unknown>
    | undefined;
  const company = (raw.company ?? raw.Company) as Record<string, unknown> | undefined;

  return {
    ratingId: Number(raw.ratingId ?? raw.RatingId),
    hireRequestId: Number(raw.hireRequestId ?? raw.HireRequestId),
    direction: (raw.direction ?? raw.Direction) as RatingItem["direction"],
    overallScore: Number(raw.overallScore ?? raw.OverallScore),
    status: String(raw.status ?? raw.Status ?? ""),
    submittedDate: String(raw.submittedDate ?? raw.SubmittedDate ?? ""),
    reviewerName:
      getText(raw, [
        "reviewerName",
        "ReviewerName",
        "reviewerDisplayName",
        "ReviewerDisplayName",
        "employerName",
        "EmployerName"
      ]) ??
      (reviewer
        ? getText(reviewer, ["displayName", "DisplayName", "name", "Name", "fullName", "FullName"])
        : undefined),
    reviewerCompanyName:
      getText(raw, [
        "reviewerCompanyName",
        "ReviewerCompanyName",
        "companyName",
        "CompanyName",
        "employerCompanyName",
        "EmployerCompanyName"
      ]) ??
      (reviewer ? getText(reviewer, ["companyName", "CompanyName"]) : undefined) ??
      (company ? getText(company, ["name", "Name", "companyName", "CompanyName"]) : undefined),
    criteriaScores: (Array.isArray(raw.criteriaScores ?? raw.CriteriaScores)
      ? ((raw.criteriaScores ?? raw.CriteriaScores) as unknown as Record<string, unknown>[])
      : []
    ).map((c) => ({
      criteriaCode: String(c.criteriaCode ?? c.CriteriaCode ?? ""),
      score: Number(c.score ?? c.Score ?? 0)
    })),
    review: normalizeReview(raw.review ?? raw.Review)
  };
}

function normalizeEligibility(raw: RatingEligibility & Record<string, unknown>): RatingEligibility {
  return {
    canRate: Boolean(raw.canRate ?? raw.CanRate),
    reason: String(raw.reason ?? raw.Reason ?? ""),
    direction: (raw.direction ?? raw.Direction) as RatingEligibility["direction"],
    existingRatingId:
      (raw.existingRatingId ?? raw.ExistingRatingId)
        ? Number(raw.existingRatingId ?? raw.ExistingRatingId)
        : undefined,
    reviewCycleId:
      (raw.reviewCycleId ?? raw.ReviewCycleId)
        ? Number(raw.reviewCycleId ?? raw.ReviewCycleId)
        : undefined
  };
}

export const ratingsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getRatingEligibility: builder.query<RatingEligibility, number>({
      query: (hireRequestId) => ({ url: `/ratings/eligibility/${hireRequestId}` }),
      transformResponse: (response: ApiResponse<RatingEligibility> | RatingEligibility) =>
        normalizeEligibility(unwrap(response) as RatingEligibility & Record<string, unknown>),
      providesTags: (_result, _err, hireRequestId) => [
        { type: "Rating", id: `eligibility-${hireRequestId}` }
      ]
    }),

    submitRating: builder.mutation<RatingItem, SubmitRatingRequest>({
      query: (body) => ({ url: "/ratings", method: "POST", body }),
      transformResponse: (response: ApiResponse<RatingItem> | RatingItem) =>
        normalizeRating(unwrap(response) as RatingItem & Record<string, unknown>),
      invalidatesTags: (_result, _err, body) => [
        { type: "Rating", id: `eligibility-${body.hireRequestId}` },
        { type: "Rating", id: `hire-request-${body.hireRequestId}` },
        "Reputation",
        "EmployerTrustScore"
      ]
    }),

    getRatingsByHireRequest: builder.query<RatingItem[], number>({
      query: (hireRequestId) => ({ url: `/ratings/hire-request/${hireRequestId}` }),
      transformResponse: (response: ApiResponse<RatingItem[]> | RatingItem[]) =>
        (unwrap(response) as (RatingItem & Record<string, unknown>)[]).map(normalizeRating),
      providesTags: (_result, _err, hireRequestId) => [
        { type: "Rating", id: `hire-request-${hireRequestId}` }
      ]
    }),

    getWorkerRatings: builder.query<RatingItem[], number>({
      query: (workerProfileId) => ({ url: `/ratings/worker/${workerProfileId}` }),
      transformResponse: (response: ApiResponse<RatingItem[]> | RatingItem[]) =>
        (unwrap(response) as (RatingItem & Record<string, unknown>)[]).map(normalizeRating),
      providesTags: (_result, _err, workerProfileId) => [
        { type: "Rating", id: `worker-${workerProfileId}` }
      ]
    }),

    getMyWorkerRatings: builder.query<RatingItem[], void>({
      query: () => ({ url: "/ratings/worker/me" }),
      transformResponse: (response: ApiResponse<RatingItem[]> | RatingItem[]) =>
        (unwrap(response) as (RatingItem & Record<string, unknown>)[]).map(normalizeRating),
      providesTags: [{ type: "Rating", id: "worker-me" }]
    }),

    getEmployerRatings: builder.query<RatingItem[], number>({
      query: (employerProfileId) => ({ url: `/ratings/employer/${employerProfileId}` }),
      transformResponse: (response: ApiResponse<RatingItem[]> | RatingItem[]) =>
        (unwrap(response) as (RatingItem & Record<string, unknown>)[]).map(normalizeRating),
      providesTags: (_result, _err, employerProfileId) => [
        { type: "Rating", id: `employer-${employerProfileId}` }
      ]
    }),

    getMyEmployerRatings: builder.query<RatingItem[], void>({
      query: () => ({ url: "/ratings/employer/me" }),
      transformResponse: (response: ApiResponse<RatingItem[]> | RatingItem[]) =>
        (unwrap(response) as (RatingItem & Record<string, unknown>)[]).map(normalizeRating),
      providesTags: [{ type: "Rating", id: "employer-me" }]
    }),

    getReviewCycles: builder.query<ReviewCycle[], number>({
      query: (hireRequestId) => ({ url: `/hiring/requests/${hireRequestId}/review-cycles` }),
      transformResponse: (response: ApiResponse<ReviewCycle[]> | ReviewCycle[]) => unwrap(response),
      providesTags: ["ReviewCycle"]
    }),

    completeHireRequest: builder.mutation<
      void,
      { hireRequestId: number; completionNotes?: string }
    >({
      query: ({ hireRequestId, completionNotes }) => ({
        url: `/hiring/requests/${hireRequestId}/complete`,
        method: "POST",
        body: { completionNotes }
      }),
      invalidatesTags: ["Rating", "Employer"]
    })
  })
});

export const {
  useGetRatingEligibilityQuery,
  useSubmitRatingMutation,
  useGetRatingsByHireRequestQuery,
  useGetWorkerRatingsQuery,
  useGetMyWorkerRatingsQuery,
  useGetEmployerRatingsQuery,
  useGetMyEmployerRatingsQuery,
  useGetReviewCyclesQuery,
  useCompleteHireRequestMutation
} = ratingsApi;
