import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type {
  EmployerDocument,
  EmployerDocumentDownloadUrl
} from "@/features/employers/types/employerDocument.types";

function unwrapApiResponse<T>(response: ApiResponse<T> | T): T {
  return response && typeof response === "object" && "data" in response
    ? (response as ApiResponse<T>).data
    : (response as T);
}

function normalizeEmployerDocument(raw: Record<string, unknown>): EmployerDocument {
  const documentType = String(raw.documentType ?? raw.DocumentType ?? "");

  return {
    id: Number(raw.id ?? raw.Id),
    employerProfileId: Number(raw.employerProfileId ?? raw.EmployerProfileId),
    documentType,
    documentTypeName: String(raw.documentTypeName ?? raw.DocumentTypeName ?? documentType),
    status: String(raw.status ?? raw.Status ?? "Submitted"),
    fileName: String(raw.fileName ?? raw.FileName ?? ""),
    contentType: String(raw.contentType ?? raw.ContentType ?? ""),
    size: Number(raw.size ?? raw.Size ?? 0),
    uploadedAt: String(raw.uploadedAt ?? raw.UploadedAt ?? new Date().toISOString()),
    expiresAt: (raw.expiresAt ?? raw.ExpiresAt) as string | null | undefined,
    isExpired: Boolean(raw.isExpired ?? raw.IsExpired ?? false),
    rejectionReason: (raw.rejectionReason ?? raw.RejectionReason) as string | null | undefined,
    uploadStatus: String(raw.uploadStatus ?? raw.UploadStatus ?? "Uploaded")
  };
}

function normalizeEmployerDocuments(
  response: ApiResponse<EmployerDocument[]> | EmployerDocument[]
): EmployerDocument[] {
  const docs = unwrapApiResponse(response);
  if (!Array.isArray(docs)) return [];
  return docs.map((doc) => normalizeEmployerDocument(doc as unknown as Record<string, unknown>));
}

function normalizeDownloadUrl(
  response: ApiResponse<EmployerDocumentDownloadUrl> | EmployerDocumentDownloadUrl
): EmployerDocumentDownloadUrl {
  const raw = unwrapApiResponse(response) as EmployerDocumentDownloadUrl & Record<string, unknown>;

  return {
    downloadUrl: String(raw.downloadUrl ?? raw.DownloadUrl ?? ""),
    expiresAt: String(raw.expiresAt ?? raw.ExpiresAt ?? "")
  };
}

export const employerDocumentsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getEmployerDocuments: builder.query<EmployerDocument[], void>({
      query: () => "/employers/documents",
      transformResponse: normalizeEmployerDocuments,
      providesTags: ["Document", "Verification"]
    }),
    deleteEmployerDocument: builder.mutation<void, number>({
      query: (documentId) => ({
        url: `/employers/documents/${encodeURIComponent(String(documentId))}`,
        method: "DELETE"
      }),
      invalidatesTags: ["Document", "Verification"]
    }),
    getEmployerDocumentDownloadUrl: builder.query<EmployerDocumentDownloadUrl, number>({
      query: (documentId) =>
        `/employers/documents/${encodeURIComponent(String(documentId))}/download-url`,
      transformResponse: normalizeDownloadUrl
    })
  })
});

export const {
  useDeleteEmployerDocumentMutation,
  useGetEmployerDocumentsQuery,
  useLazyGetEmployerDocumentDownloadUrlQuery
} = employerDocumentsApi;
