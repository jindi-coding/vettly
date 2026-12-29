import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type {
  ReviewDispute,
  CreateDisputeRequest,
  ResolveDisputeRequest
} from "@/features/ratings/types/dispute.types";

function unwrap<T>(response: ApiResponse<T> | T): T {
  return response && typeof response === "object" && "data" in (response as object)
    ? (response as ApiResponse<T>).data
    : (response as T);
}

function normalizeDispute(raw: ReviewDispute & Record<string, unknown>): ReviewDispute {
  return {
    id: Number(raw.id ?? raw.Id),
    ratingId: Number(raw.ratingId ?? raw.RatingId),
    status: (raw.status ?? raw.Status) as ReviewDispute["status"],
    reason: String(raw.reason ?? raw.Reason ?? ""),
    description: String(raw.description ?? raw.Description ?? ""),
    adminDecision: (raw.adminDecision ?? raw.AdminDecision) as string | undefined,
    adminNotes: (raw.adminNotes ?? raw.AdminNotes) as string | undefined,
    createdDate: String(raw.createdDate ?? raw.CreatedDate ?? ""),
    resolvedDate: (raw.resolvedDate ?? raw.ResolvedDate) as string | undefined
  };
}

export const disputesApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    createDispute: builder.mutation<ReviewDispute, CreateDisputeRequest>({
      query: (body) => ({ url: "/review-disputes", method: "POST", body }),
      transformResponse: (response: ApiResponse<ReviewDispute> | ReviewDispute) =>
        normalizeDispute(unwrap(response) as ReviewDispute & Record<string, unknown>),
      invalidatesTags: ["ReviewDispute"]
    }),

    getMyDisputes: builder.query<ReviewDispute[], void>({
      query: () => ({ url: "/review-disputes/my" }),
      transformResponse: (response: ApiResponse<ReviewDispute[]> | ReviewDispute[]) =>
        (unwrap(response) as (ReviewDispute & Record<string, unknown>)[]).map(normalizeDispute),
      providesTags: ["ReviewDispute"]
    }),

    getAllDisputes: builder.query<ReviewDispute[], void>({
      query: () => ({ url: "/review-disputes/admin/all" }),
      transformResponse: (response: ApiResponse<ReviewDispute[]> | ReviewDispute[]) =>
        (unwrap(response) as (ReviewDispute & Record<string, unknown>)[]).map(normalizeDispute),
      providesTags: ["ReviewDispute"]
    }),

    resolveDispute: builder.mutation<ReviewDispute, { disputeId: number } & ResolveDisputeRequest>({
      query: ({ disputeId, ...body }) => ({
        url: `/review-disputes/${disputeId}/resolve`,
        method: "PUT",
        body
      }),
      transformResponse: (response: ApiResponse<ReviewDispute> | ReviewDispute) =>
        normalizeDispute(unwrap(response) as ReviewDispute & Record<string, unknown>),
      invalidatesTags: ["ReviewDispute", "Rating", "Reputation", "EmployerTrustScore"]
    })
  })
});

export const {
  useCreateDisputeMutation,
  useGetMyDisputesQuery,
  useGetAllDisputesQuery,
  useResolveDisputeMutation
} = disputesApi;
