import { baseApi } from '@/api/baseApi';
import type { DownloadUrl, UploadUrl } from '@/features/documents/documentsApi';

/** Vettly.Dto.Response.WorkerCertificationResponseDto */
export interface WorkerCertification {
  id: number;
  workerProfileId: number;
  occupationSlug: string;
  certificationTypeKey: string;
  certificateName: string;
  issuingAuthority: string | null;
  certificateNumber: string | null;
  issueDate: string | null;
  expiryDate: string | null;
  /** "PendingUpload" | "Uploaded" | "UnderReview" | "Verified" | "Rejected" | "Expired" */
  status: string;
  fileName: string;
  contentType: string;
  size: number | null;
  uploadedAt: string;
  verifiedAt: string | null;
  verificationNotes: string | null;
  rejectionReason: string | null;
  expiryNote: string | null;
  replacementRequired: boolean;
  isLatestAttempt: boolean;
  isExpired: boolean;
  isExpiringSoon: boolean;
  uploadStatus: string;
}

/** Vettly.Dto.Requests.UploadCertificationRequestDto */
export interface CertificationUploadRequest {
  certificationTypeKey: string;
  occupationSlug: string;
  certificateNumber?: string;
  issueDate?: string;
  expiryDate?: string;
  fileName: string;
  contentType: string;
  fileSize: number;
}

// WorkerCertificationsController returns DTOs bare and 400s as a bare string array; the base
// query handles both.
export const certificationsApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    getCertifications: build.query<WorkerCertification[], void>({
      query: () => 'workers/me/certifications',
      providesTags: ['Certification'],
      extraOptions: { silent: true },
    }),
    requestCertificationUploadUrl: build.mutation<UploadUrl, CertificationUploadRequest>({
      query: (body) => ({
        url: 'workers/me/certifications/upload-url',
        method: 'POST',
        body,
      }),
      extraOptions: { silent: true },
    }),
    completeCertificationUpload: build.mutation<WorkerCertification, number>({
      query: (certificationId) => ({
        url: `workers/me/certifications/${certificationId}/complete`,
        method: 'POST',
      }),
      invalidatesTags: ['Certification', 'Capability', 'Requirement', 'Worker'],
      extraOptions: { silent: true },
    }),
    getCertificationDownloadUrl: build.query<DownloadUrl, number>({
      query: (certificationId) => `workers/me/certifications/${certificationId}/download-url`,
      keepUnusedDataFor: 0,
    }),
    deleteCertification: build.mutation<void, number>({
      query: (certificationId) => ({
        url: `workers/me/certifications/${certificationId}`,
        method: 'DELETE',
      }),
      invalidatesTags: ['Certification', 'Capability', 'Requirement', 'Worker'],
    }),
  }),
});

export const {
  useGetCertificationsQuery,
  useRequestCertificationUploadUrlMutation,
  useCompleteCertificationUploadMutation,
  useLazyGetCertificationDownloadUrlQuery,
  useDeleteCertificationMutation,
} = certificationsApi;
