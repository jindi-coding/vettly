import { baseApi } from "@/services/api/baseApi";
import type { WorkerPendingApprovalItem } from "@/features/admin/types/admin.types";

function normalizeItem(raw: Record<string, unknown>): WorkerPendingApprovalItem {
  return {
    workerProfileId: Number(raw.workerProfileId ?? raw.WorkerProfileId ?? 0),
    fullName: String(raw.fullName ?? raw.FullName ?? ""),
    identityNumber: String(raw.identityNumber ?? raw.IdentityNumber ?? ""),
    occupationNames: Array.isArray(raw.occupationNames ?? raw.OccupationNames)
      ? ((raw.occupationNames ?? raw.OccupationNames) as string[])
      : [],
    certificationCount: Number(raw.certificationCount ?? raw.CertificationCount ?? 0),
    onboardingSubmittedAt: (raw.onboardingSubmittedAt ?? raw.OnboardingSubmittedAt ?? null) as
      | string
      | null
  };
}

export const adminWorkerApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getPendingApprovalWorkers: builder.query<
      WorkerPendingApprovalItem[],
      { page?: number; pageSize?: number }
    >({
      query: ({ page = 1, pageSize = 20 } = {}) =>
        `/admin/workers/pending-approval?page=${page}&pageSize=${pageSize}`,
      transformResponse: (response: unknown) => {
        const list = Array.isArray(response) ? response : [];
        return list.map((item) => normalizeItem(item as Record<string, unknown>));
      },
      providesTags: ["WorkerApproval"]
    }),
    approveWorkerProfile: builder.mutation<void, { workerProfileId: number }>({
      query: ({ workerProfileId }) => ({
        url: `/admin/workers/${workerProfileId}/approve`,
        method: "POST"
      }),
      invalidatesTags: ["WorkerApproval", "Verification", "Document", "Review"]
    })
  })
});

export const { useGetPendingApprovalWorkersQuery, useApproveWorkerProfileMutation } =
  adminWorkerApi;
