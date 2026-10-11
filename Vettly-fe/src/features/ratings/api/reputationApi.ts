import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type {
  ReputationProfile,
  EmployerTrustScore
} from "@/features/ratings/types/reputation.types";

function unwrap<T>(response: ApiResponse<T> | T): T {
  return response && typeof response === "object" && "data" in (response as object)
    ? (response as ApiResponse<T>).data
    : (response as T);
}

function normalizeReputation(raw: ReputationProfile & Record<string, unknown>): ReputationProfile {
  return {
    profileType: (raw.profileType ?? raw.ProfileType) as ReputationProfile["profileType"],
    averageRating: Number(raw.averageRating ?? raw.AverageRating ?? 0),
    totalRatings: Number(raw.totalRatings ?? raw.TotalRatings ?? 0),
    trustScore: Number(raw.trustScore ?? raw.TrustScore ?? 0),
    reliabilityScore: Number(raw.reliabilityScore ?? raw.ReliabilityScore ?? 0),
    communicationScore: Number(raw.communicationScore ?? raw.CommunicationScore ?? 0),
    professionalismScore: Number(raw.professionalismScore ?? raw.ProfessionalismScore ?? 0),
    paymentReliabilityScore: Number(
      raw.paymentReliabilityScore ?? raw.PaymentReliabilityScore ?? 0
    ),
    completionScore: Number(raw.completionScore ?? raw.CompletionScore ?? 0),
    lastCalculatedDate: (raw.lastCalculatedDate ?? raw.LastCalculatedDate) as string | undefined
  };
}

function normalizeEmployerTrust(
  raw: EmployerTrustScore & Record<string, unknown>
): EmployerTrustScore {
  return {
    employerProfileId: Number(raw.employerProfileId ?? raw.EmployerProfileId ?? 0),
    averageRatingScore: Number(raw.averageRatingScore ?? raw.AverageRatingScore ?? 0),
    paymentReliabilityScore: Number(
      raw.paymentReliabilityScore ?? raw.PaymentReliabilityScore ?? 0
    ),
    communicationScore: Number(raw.communicationScore ?? raw.CommunicationScore ?? 0),
    workConditionsScore: Number(raw.workConditionsScore ?? raw.WorkConditionsScore ?? 0),
    respectProfessionalismScore: Number(
      raw.respectProfessionalismScore ?? raw.RespectProfessionalismScore ?? 0
    ),
    wouldWorkAgainScore: Number(raw.wouldWorkAgainScore ?? raw.WouldWorkAgainScore ?? 0),
    completedEngagementScore: Number(
      raw.completedEngagementScore ?? raw.CompletedEngagementScore ?? 0
    ),
    disputePenaltyScore: Number(raw.disputePenaltyScore ?? raw.DisputePenaltyScore ?? 0),
    finalEmployerTrustScore: Number(
      raw.finalEmployerTrustScore ?? raw.FinalEmployerTrustScore ?? 0
    ),
    lastCalculatedDate: (raw.lastCalculatedDate ?? raw.LastCalculatedDate) as string | undefined
  };
}

export const reputationApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getWorkerReputation: builder.query<ReputationProfile, number>({
      query: (workerProfileId) => ({ url: `/reputation/worker/${workerProfileId}` }),
      transformResponse: (response: ApiResponse<ReputationProfile> | ReputationProfile) =>
        normalizeReputation(unwrap(response) as ReputationProfile & Record<string, unknown>),
      providesTags: (_result, _err, id) => [{ type: "Reputation", id: `worker-${id}` }]
    }),

    getMyWorkerReputation: builder.query<ReputationProfile, void>({
      query: () => ({ url: "/reputation/worker/me" }),
      transformResponse: (response: ApiResponse<ReputationProfile> | ReputationProfile) =>
        normalizeReputation(unwrap(response) as ReputationProfile & Record<string, unknown>),
      providesTags: [{ type: "Reputation", id: "worker-me" }]
    }),

    getEmployerReputation: builder.query<ReputationProfile, number>({
      query: (employerProfileId) => ({ url: `/reputation/employer/${employerProfileId}` }),
      transformResponse: (response: ApiResponse<ReputationProfile> | ReputationProfile) =>
        normalizeReputation(unwrap(response) as ReputationProfile & Record<string, unknown>),
      providesTags: (_result, _err, id) => [{ type: "Reputation", id: `employer-${id}` }]
    }),

    getMyEmployerReputation: builder.query<ReputationProfile, void>({
      query: () => ({ url: "/reputation/employer/me" }),
      transformResponse: (response: ApiResponse<ReputationProfile> | ReputationProfile) =>
        normalizeReputation(unwrap(response) as ReputationProfile & Record<string, unknown>),
      providesTags: [{ type: "Reputation", id: "employer-me" }]
    }),

    recalculateWorkerReputation: builder.mutation<ReputationProfile, number>({
      query: (workerProfileId) => ({
        url: `/reputation/worker/${workerProfileId}/recalculate`,
        method: "POST"
      }),
      transformResponse: (response: ApiResponse<ReputationProfile> | ReputationProfile) =>
        normalizeReputation(unwrap(response) as ReputationProfile & Record<string, unknown>),
      invalidatesTags: ["Reputation"]
    }),

    getEmployerTrustScore: builder.query<EmployerTrustScore, number>({
      query: (employerProfileId) => ({ url: `/employer-trust-scores/${employerProfileId}` }),
      transformResponse: (response: ApiResponse<EmployerTrustScore> | EmployerTrustScore) =>
        normalizeEmployerTrust(unwrap(response) as EmployerTrustScore & Record<string, unknown>),
      providesTags: (_result, _err, id) => [{ type: "EmployerTrustScore", id }]
    }),

    recalculateEmployerTrustScore: builder.mutation<EmployerTrustScore, number>({
      query: (employerProfileId) => ({
        url: `/employer-trust-scores/${employerProfileId}/recalculate`,
        method: "POST"
      }),
      transformResponse: (response: ApiResponse<EmployerTrustScore> | EmployerTrustScore) =>
        normalizeEmployerTrust(unwrap(response) as EmployerTrustScore & Record<string, unknown>),
      invalidatesTags: ["EmployerTrustScore"]
    })
  })
});

export const {
  useGetWorkerReputationQuery,
  useGetMyWorkerReputationQuery,
  useGetEmployerReputationQuery,
  useGetMyEmployerReputationQuery,
  useRecalculateWorkerReputationMutation,
  useGetEmployerTrustScoreQuery,
  useRecalculateEmployerTrustScoreMutation
} = reputationApi;
