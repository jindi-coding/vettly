import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type {
  AdminCertificationQueueItem,
  AdminCertificationReviewRequest
} from "@/features/admin/types/admin.types";

function normalizeQueueItem(raw: Record<string, unknown>): AdminCertificationQueueItem {
  return {
    certificationId: Number(raw.certificationId ?? raw.CertificationId ?? raw.id ?? raw.Id ?? 0),
    workerProfileId: Number(raw.workerProfileId ?? raw.WorkerProfileId ?? 0),
    workerFullName: String(
      raw.workerFullName ?? raw.WorkerFullName ?? raw.workerName ?? raw.WorkerName ?? "Worker"
    ),
    occupationSlug: String(raw.occupationSlug ?? raw.OccupationSlug ?? ""),
    certificationTypeKey: String(raw.certificationTypeKey ?? raw.CertificationTypeKey ?? ""),
    certificationTypeName: (raw.certificationTypeName ?? raw.CertificationTypeName) as
      | string
      | undefined,
    certificationName: String(
      raw.certificationName ??
        raw.CertificationName ??
        raw.certificateName ??
        raw.CertificateName ??
        ""
    ),
    certificateNumber: (raw.certificateNumber ?? raw.CertificateNumber) as
      | string
      | null
      | undefined,
    issuingAuthority: (raw.issuingAuthority ?? raw.IssuingAuthority) as string | null | undefined,
    issueDate: (raw.issueDate ?? raw.IssueDate) as string | null | undefined,
    expiryDate: (raw.expiryDate ?? raw.ExpiryDate) as string | null | undefined,
    status: String(raw.status ?? raw.Status ?? "Uploaded"),
    fileName: String(raw.fileName ?? raw.FileName ?? ""),
    fileSize: (raw.fileSize ?? raw.FileSize ?? raw.size ?? raw.Size) as number | null | undefined,
    uploadedAt: String(raw.uploadedAt ?? raw.UploadedAt ?? new Date().toISOString()),
    fileUrl: (raw.fileUrl ?? raw.FileUrl) as string | null | undefined,
    contentType: (raw.contentType ?? raw.ContentType) as string | null | undefined,
    isAccountActive: Boolean(raw.isAccountActive ?? raw.IsAccountActive ?? false),
    replacementRequired: Boolean(raw.replacementRequired ?? raw.ReplacementRequired ?? false),
    isLatestAttempt: Boolean(raw.isLatestAttempt ?? raw.IsLatestAttempt ?? true)
  };
}

function normalizeList(
  response: ApiResponse<AdminCertificationQueueItem[]> | AdminCertificationQueueItem[]
): AdminCertificationQueueItem[] {
  const list = (
    response && typeof response === "object" && "data" in response
      ? (response as ApiResponse<AdminCertificationQueueItem[]>).data
      : response
  ) as unknown[];
  if (!Array.isArray(list)) return [];
  return list.map((item) => normalizeQueueItem(item as Record<string, unknown>));
}

export const adminCertificationApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getPendingCertifications: builder.query<
      AdminCertificationQueueItem[],
      { page?: number; pageSize?: number; status?: string }
    >({
      query: ({ page = 1, pageSize = 20, status } = {}) => {
        const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
        if (status) params.set("status", status);
        return `/admin/certifications/pending?${params.toString()}`;
      },
      transformResponse: normalizeList,
      providesTags: ["Certification"]
    }),
    reviewCertification: builder.mutation<
      void,
      { certificationId: number } & AdminCertificationReviewRequest
    >({
      query: ({ certificationId, ...body }) => ({
        url: `/admin/certifications/${certificationId}/review`,
        method: "PUT",
        body
      }),
      invalidatesTags: ["Certification"]
    })
  })
});

export const { useGetPendingCertificationsQuery, useReviewCertificationMutation } =
  adminCertificationApi;
