import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type {
  AdminEmployerDocumentDetail,
  AdminEmployerDocumentFilters,
  AdminEmployerDocumentListItem,
  AdminEmployerDocumentQueueResponse,
  AdminEmployerDocumentReviewRequest
} from "@/features/admin/types/admin.types";

function unwrapApiResponse<TValue>(response: ApiResponse<TValue> | TValue) {
  return response && typeof response === "object" && "data" in response
    ? (response as ApiResponse<TValue>).data
    : (response as TValue);
}

function humanizeValue(value: unknown) {
  if (value === null || value === undefined || value === "") {
    return "Not available";
  }

  return String(value)
    .replace(/([a-z])([A-Z])/g, "$1 $2")
    .replace(/[_-]/g, " ")
    .toLowerCase()
    .replace(/^\w/, (letter) => letter.toUpperCase());
}

function normalizeListItem(raw: Record<string, unknown>): AdminEmployerDocumentListItem {
  return {
    id: Number(raw.id ?? raw.Id ?? 0),
    employerProfileId: Number(raw.employerProfileId ?? raw.EmployerProfileId ?? 0),
    employerName: String(raw.employerName ?? raw.EmployerName ?? "Employer"),
    documentType: String(raw.documentType ?? raw.DocumentType ?? "Document"),
    status: humanizeValue(raw.status ?? raw.Status ?? "Submitted"),
    uploadedAt: String(raw.uploadedAt ?? raw.UploadedAt ?? new Date().toISOString()),
    reviewedAt: (raw.reviewedAt ?? raw.ReviewedAt ?? null) as string | null | undefined
  };
}

function normalizeQueueResponse(
  response:
    | ApiResponse<AdminEmployerDocumentQueueResponse>
    | AdminEmployerDocumentQueueResponse
    | AdminEmployerDocumentListItem[]
): AdminEmployerDocumentQueueResponse {
  const payload = unwrapApiResponse(response);

  if (Array.isArray(payload)) {
    return {
      data: (payload as Record<string, unknown>[]).map(normalizeListItem),
      page: 1,
      pageSize: (payload as unknown[]).length,
      total: (payload as unknown[]).length
    };
  }

  const raw = payload as AdminEmployerDocumentQueueResponse & Record<string, unknown>;
  const data = raw.data ?? raw.Data ?? raw.items ?? raw.Items ?? [];

  return {
    data: Array.isArray(data) ? (data as Record<string, unknown>[]).map(normalizeListItem) : [],
    page: Number(raw.page ?? raw.Page ?? 1),
    pageSize: Number(raw.pageSize ?? raw.PageSize ?? 20),
    total: Number(raw.total ?? raw.Total ?? raw.totalCount ?? raw.TotalCount ?? 0)
  };
}

function normalizeDetail(
  response: ApiResponse<AdminEmployerDocumentDetail> | AdminEmployerDocumentDetail
): AdminEmployerDocumentDetail {
  const raw = unwrapApiResponse(response) as AdminEmployerDocumentDetail & Record<string, unknown>;
  const base = normalizeListItem(raw);

  return {
    ...base,
    downloadUrl: String(raw.downloadUrl ?? raw.DownloadUrl ?? ""),
    rejectionReason: (raw.rejectionReason ?? raw.RejectionReason ?? null) as
      | string
      | null
      | undefined,
    reviewedByAdminId: (raw.reviewedByAdminId ?? raw.ReviewedByAdminId ?? null) as
      | string
      | null
      | undefined
  };
}

export const adminEmployerDocumentsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getAdminEmployerDocuments: builder.query<
      AdminEmployerDocumentQueueResponse,
      AdminEmployerDocumentFilters
    >({
      query: (params) => ({
        url: "/admin/employer-documents",
        params
      }),
      transformResponse: normalizeQueueResponse,
      providesTags: ["EmployerDocument"]
    }),
    getAdminEmployerDocument: builder.query<AdminEmployerDocumentDetail, number>({
      query: (id) => `/admin/employer-documents/${encodeURIComponent(String(id))}`,
      transformResponse: normalizeDetail,
      providesTags: ["EmployerDocument"]
    }),
    reviewAdminEmployerDocument: builder.mutation<
      AdminEmployerDocumentDetail,
      AdminEmployerDocumentReviewRequest
    >({
      query: ({ documentId, status, rejectionReason }) => ({
        url: `/admin/employer-documents/${encodeURIComponent(String(documentId))}/review`,
        method: "PUT",
        body: { status, rejectionReason }
      }),
      transformResponse: normalizeDetail,
      invalidatesTags: ["EmployerDocument"]
    })
  })
});

export const {
  useGetAdminEmployerDocumentsQuery,
  useGetAdminEmployerDocumentQuery,
  useReviewAdminEmployerDocumentMutation
} = adminEmployerDocumentsApi;
