import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type {
  VehicleDocument,
  VehicleReadiness
} from "@/features/employers/types/vehicleDocument.types";

function unwrapApiResponse<T>(response: ApiResponse<T> | T): T {
  return response && typeof response === "object" && "data" in response
    ? (response as ApiResponse<T>).data
    : (response as T);
}

function normalizeVehicleDocument(raw: Record<string, unknown>): VehicleDocument {
  const documentType = String(
    raw.documentType ?? raw.DocumentType ?? raw.documentTypeName ?? raw.DocumentTypeName ?? ""
  );
  const documentTypeName = String(raw.documentTypeName ?? raw.DocumentTypeName ?? documentType);

  return {
    id: Number(raw.id ?? raw.Id),
    vehicleId: Number(raw.vehicleId ?? raw.VehicleId),
    documentType,
    documentTypeName,
    status: String(raw.status ?? raw.Status ?? "Submitted") as VehicleDocument["status"],
    fileName: String(raw.fileName ?? raw.FileName ?? ""),
    contentType: String(raw.contentType ?? raw.ContentType ?? ""),
    size: raw.size != null ? Number(raw.size ?? raw.Size) : undefined,
    uploadedAt: String(raw.uploadedAt ?? raw.UploadedAt ?? new Date().toISOString()),
    expiresAt: (raw.expiresAt ?? raw.ExpiresAt) as string | undefined,
    isExpired: Boolean(raw.isExpired ?? raw.IsExpired ?? false),
    rejectionReason: (raw.rejectionReason ?? raw.RejectionReason) as string | undefined
  };
}

function normalizeVehicleDocuments(
  response: ApiResponse<VehicleDocument[]> | VehicleDocument[]
): VehicleDocument[] {
  const docs = unwrapApiResponse(response);
  if (!Array.isArray(docs)) return [];
  return docs.map((d) => normalizeVehicleDocument(d as unknown as Record<string, unknown>));
}

function normalizeVehicleReadiness(
  response: ApiResponse<VehicleReadiness> | VehicleReadiness
): VehicleReadiness {
  const raw = unwrapApiResponse(response) as unknown as Record<string, unknown>;
  const docs = (raw.documents ?? raw.Documents ?? []) as Record<string, unknown>[];
  const missing = (raw.missingRecommendedTypes ?? raw.MissingRecommendedTypes ?? []) as string[];

  return {
    vehicleId: Number(raw.vehicleId ?? raw.VehicleId),
    readinessScore: Number(raw.readinessScore ?? raw.ReadinessScore ?? 0),
    readinessBadge: String(raw.readinessBadge ?? raw.ReadinessBadge ?? "Docs Pending"),
    documents: Array.isArray(docs) ? docs.map(normalizeVehicleDocument) : [],
    missingRecommendedTypes: Array.isArray(missing) ? missing.map(String) : []
  };
}

export const vehicleDocumentsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getVehicleDocuments: builder.query<VehicleDocument[], number>({
      query: (vehicleId) => `/vehicle/${vehicleId}/documents`,
      transformResponse: normalizeVehicleDocuments,
      providesTags: (_result, _error, vehicleId) => [{ type: "VehicleDoc", id: vehicleId }]
    }),
    getVehicleReadiness: builder.query<VehicleReadiness, number>({
      query: (vehicleId) => `/vehicle/${vehicleId}/readiness`,
      transformResponse: normalizeVehicleReadiness,
      providesTags: (_result, _error, vehicleId) => [{ type: "VehicleDoc", id: vehicleId }]
    }),
    deleteVehicleDocument: builder.mutation<void, { vehicleId: number; documentId: number }>({
      query: ({ vehicleId, documentId }) => ({
        url: `/vehicle/${vehicleId}/documents/${documentId}`,
        method: "DELETE"
      }),
      invalidatesTags: ["VehicleDoc"]
    }),
    getVehicleDocumentDownloadUrl: builder.mutation<
      { downloadUrl: string; expiresAt: string },
      { vehicleId: number; documentId: number }
    >({
      query: ({ vehicleId, documentId }) => ({
        url: `/vehicle/${vehicleId}/documents/${documentId}/download-url`,
        method: "GET"
      }),
      transformResponse: (response: ApiResponse<{ downloadUrl: string; expiresAt: string }>) =>
        unwrapApiResponse(response)
    })
  })
});

export const {
  useGetVehicleDocumentsQuery,
  useGetVehicleReadinessQuery,
  useDeleteVehicleDocumentMutation,
  useGetVehicleDocumentDownloadUrlMutation
} = vehicleDocumentsApi;
