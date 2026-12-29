import { baseApi } from '@/api/baseApi';

/** Vettly.Enums.DocumentType */
export type DocumentType =
  | 'Identity'
  | 'Passport'
  | 'DriverLicense'
  | 'PoliceClearance'
  | 'ProofOfAddress'
  | 'Qualification'
  | 'VehicleRegistration'
  | 'OperatingLicense';

/** Vettly.Dto.Response.WorkerDocumentResponseDto */
export interface WorkerDocument {
  id: number;
  documentType: DocumentType;
  /** Vettly.Enums.VerificationStatus name, e.g. "Submitted", "UnderReview", "Approved". */
  status: string;
  fileName: string;
  contentType: string;
  size: number;
  submittedAt: string;
  expiresAt: string | null;
  reviewedAt: string | null;
  rejectionReason: string;
  expiryNote: string;
  replacementRequired: boolean;
  isLatestAttempt: boolean;
  uploadStatus: string;
}

/** Vettly.Dto.Response.DocumentRequirementLookupDto */
export interface DocumentRequirement {
  documentType: DocumentType;
  name: string;
  label: string;
  description: string;
  isRequired: boolean;
  occupationId: number | null;
  occupationName: string;
  allowedContentTypes: string[];
  maxFileSizeBytes: number;
}

/** Vettly.Dto.Requests.WorkerDocumentUploadRequestDto */
export interface DocumentUploadRequest {
  documentType: DocumentType;
  /** Must be in the future (WorkerDocumentUploadRequestDtoValidator). */
  expiresAt?: string;
  fileName: string;
  contentType: string;
  fileSize: number;
}

/** Vettly.Dto.Response.DocumentUploadUrlResponseDto, shared with certifications. */
export interface UploadUrl {
  documentId: number;
  blobName: string;
  uploadUrl: string;
  expiresAt: string;
}

/** Vettly.Dto.Response.DocumentDownloadUrlResponseDto, shared with certifications. */
export interface DownloadUrl {
  downloadUrl: string;
  expiresAt: string;
}

export const documentsApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    getWorkerDocuments: build.query<WorkerDocument[], void>({
      query: () => 'workers/documents',
      providesTags: ['Document'],
    }),
    getDocumentRequirements: build.query<DocumentRequirement[], void>({
      query: () => 'lookups/document-requirements',
      providesTags: ['Document'],
    }),
    // Step 1 of 3: validates the file and returns a short-lived SAS URL for a direct PUT.
    requestDocumentUploadUrl: build.mutation<UploadUrl, DocumentUploadRequest>({
      query: (body) => ({ url: 'workers/documents/upload-url', method: 'POST', body }),
      extraOptions: { silent: true },
    }),
    // Step 3 of 3: the API checks the blob exists and submits the document for review.
    completeDocumentUpload: build.mutation<WorkerDocument, number>({
      query: (documentId) => ({
        url: `workers/documents/${documentId}/complete`,
        method: 'POST',
      }),
      invalidatesTags: ['Document', 'Worker'],
      extraOptions: { silent: true },
    }),
    /** A read-only link that expires after a few minutes, so it is fetched on tap and never cached. */
    getDocumentDownloadUrl: build.query<DownloadUrl, number>({
      query: (documentId) => `workers/documents/${documentId}/download-url`,
      keepUnusedDataFor: 0,
    }),
    deleteWorkerDocument: build.mutation<void, number>({
      query: (documentId) => ({ url: `workers/documents/${documentId}`, method: 'DELETE' }),
      invalidatesTags: ['Document', 'Worker'],
    }),
  }),
});

export const {
  useGetWorkerDocumentsQuery,
  useGetDocumentRequirementsQuery,
  useRequestDocumentUploadUrlMutation,
  useCompleteDocumentUploadMutation,
  useLazyGetDocumentDownloadUrlQuery,
  useDeleteWorkerDocumentMutation,
} = documentsApi;
