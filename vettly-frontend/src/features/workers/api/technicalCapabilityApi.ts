import { baseApi } from "@/services/api/baseApi";
import { env } from "@/config/env";
import type { ApiResponse } from "@/types/api";
import type {
  OccupationCapabilityProfile,
  TechCapabilityProfile,
  TechnicalOccupationSlug,
  WorkerCertification,
  CertificationStatus
} from "@/features/workers/types/technicalCapability.types";

function unwrap<T>(response: ApiResponse<T> | T): T {
  return response && typeof response === "object" && "data" in response
    ? (response as ApiResponse<T>).data
    : (response as T);
}

function normalizeCertification(raw: Record<string, unknown>): WorkerCertification {
  return {
    id: Number(raw.id ?? raw.Id),
    workerId: String(raw.workerId ?? raw.WorkerId ?? ""),
    occupationSlug: String(raw.occupationSlug ?? raw.OccupationSlug ?? ""),
    certificationTypeKey: String(raw.certificationTypeKey ?? raw.CertificationTypeKey ?? ""),
    certificateName: String(raw.certificateName ?? raw.CertificateName ?? ""),
    issuingAuthority: (raw.issuingAuthority ?? raw.IssuingAuthority) as string | undefined,
    certificateNumber: (raw.certificateNumber ?? raw.CertificateNumber) as string | undefined,
    issueDate: (raw.issueDate ?? raw.IssueDate) as string | undefined,
    expiryDate: (raw.expiryDate ?? raw.ExpiryDate) as string | undefined,
    status: String(raw.status ?? raw.Status ?? "Uploaded") as CertificationStatus,
    fileName: String(raw.fileName ?? raw.FileName ?? ""),
    contentType: (raw.contentType ?? raw.ContentType) as string | null | undefined,
    fileBase64: (raw.fileBase64 ?? raw.FileBase64) as string | null | undefined,
    uploadedAt: String(raw.uploadedAt ?? raw.UploadedAt ?? new Date().toISOString()),
    verifiedAt: (raw.verifiedAt ?? raw.VerifiedAt) as string | undefined,
    verificationNotes: (raw.verificationNotes ?? raw.VerificationNotes) as string | undefined,
    rejectionReason: (raw.rejectionReason ?? raw.RejectionReason) as string | null | undefined,
    expiryNote: (raw.expiryNote ?? raw.ExpiryNote) as string | null | undefined,
    replacementRequired: Boolean(raw.replacementRequired ?? raw.ReplacementRequired ?? false),
    isLatestAttempt: Boolean(raw.isLatestAttempt ?? raw.IsLatestAttempt ?? true),
    isExpired: Boolean(raw.isExpired ?? raw.IsExpired ?? false),
    isExpiringSoon: Boolean(raw.isExpiringSoon ?? raw.IsExpiringSoon ?? false),
    uploadStatus: (raw.uploadStatus ?? raw.UploadStatus) as string | undefined
  };
}

function normalizeTechCapabilityProfile(
  response: ApiResponse<TechCapabilityProfile> | TechCapabilityProfile
): TechCapabilityProfile {
  const raw = unwrap(response) as unknown as Record<string, unknown>;
  const profiles = (raw.profiles ?? raw.Profiles ?? {}) as Record<string, unknown>;
  const certs = (raw.certifications ?? raw.Certifications ?? []) as Record<string, unknown>[];

  return {
    workerId: String(raw.workerId ?? raw.WorkerId ?? ""),
    profiles: profiles as Partial<Record<TechnicalOccupationSlug, OccupationCapabilityProfile>>,
    certifications: Array.isArray(certs) ? certs.map(normalizeCertification) : []
  };
}

function normalizeCertifications(
  response: ApiResponse<WorkerCertification[]> | WorkerCertification[]
): WorkerCertification[] {
  const certs = unwrap(response);
  if (!Array.isArray(certs)) return [];
  return certs.map((c) => normalizeCertification(c as unknown as Record<string, unknown>));
}

export const technicalCapabilityApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getTechCapabilityProfile: builder.query<TechCapabilityProfile, void>({
      query: () => "/workers/me/capability",
      transformResponse: normalizeTechCapabilityProfile,
      providesTags: ["Capability"]
    }),
    saveTechCapabilityProfile: builder.mutation<
      void,
      { slug: TechnicalOccupationSlug; profile: OccupationCapabilityProfile }
    >({
      query: ({ slug, profile }) => ({
        url: `/workers/me/capability/${slug}`,
        method: "PUT",
        body: profile
      }),
      invalidatesTags: ["Capability"]
    }),
    saveGeneralCapabilityProfile: builder.mutation<
      void,
      { slug: string; data: Record<string, unknown> }
    >({
      query: ({ slug, data }) => ({
        url: `/workers/me/capability/${slug}`,
        method: "PUT",
        body: {
          occupationSlug: slug,
          yearsExperience: 0,
          experienceLevel: "junior",
          workTypes: [],
          emergencyCallout: false,
          ownTools: false,
          occupationSpecificData: data
        }
      }),
      invalidatesTags: ["Capability"]
    }),
    getWorkerCertifications: builder.query<WorkerCertification[], void>({
      query: () => "/workers/me/certifications",
      transformResponse: normalizeCertifications,
      providesTags: ["Certification"]
    }),
    deleteWorkerCertification: builder.mutation<void, number>({
      query: (id) => ({
        url: `/workers/me/certifications/${id}`,
        method: "DELETE"
      }),
      invalidatesTags: ["Certification", "Capability", "Requirement"]
    })
  })
});

export const {
  useGetTechCapabilityProfileQuery,
  useSaveTechCapabilityProfileMutation,
  useSaveGeneralCapabilityProfileMutation,
  useGetWorkerCertificationsQuery,
  useDeleteWorkerCertificationMutation
} = technicalCapabilityApi;

type CertificationUploadUrlResponse = {
  documentId: number;
  blobName: string;
  uploadUrl: string;
  expiresAt: string;
};

function normalizeUploadUrlResponse(raw: Record<string, unknown>): CertificationUploadUrlResponse {
  return {
    documentId: Number(raw.documentId ?? raw.DocumentId),
    blobName: String(raw.blobName ?? raw.BlobName ?? ""),
    uploadUrl: String(raw.uploadUrl ?? raw.UploadUrl ?? ""),
    expiresAt: String(raw.expiresAt ?? raw.ExpiresAt ?? "")
  };
}

async function extractErrorMessage(res: Response): Promise<string> {
  try {
    const body = (await res.json()) as unknown;
    if (Array.isArray(body)) {
      return body.length > 0 ? body.join(" ") : "Request failed.";
    }
    const record = body as Record<string, unknown>;
    return String(
      record.message ?? record.Message ?? record.title ?? record.Title ?? "Request failed."
    );
  } catch {
    return "Request failed.";
  }
}

function authHeaders(accessToken: string | null): Record<string, string> {
  return accessToken ? { Authorization: `Bearer ${accessToken}` } : {};
}

/**
 * Step 1 of the SAS upload flow: asks the API to validate the declared file metadata, create the pending
 * certification/attachment records, and issue a short-lived SAS URL for the direct-to-Azure PUT.
 */
async function requestCertificationUploadUrl(
  payload: {
    certificationTypeKey: string;
    occupationSlug: string;
    certificateNumber?: string;
    issueDate?: string;
    expiryDate?: string;
    fileName: string;
    contentType: string;
    fileSize: number;
  },
  accessToken: string | null
): Promise<CertificationUploadUrlResponse> {
  const res = await fetch(`${env.NEXT_PUBLIC_API_BASE_URL}/workers/me/certifications/upload-url`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      ...authHeaders(accessToken)
    },
    body: JSON.stringify(payload)
  });

  if (!res.ok) {
    throw new Error(await extractErrorMessage(res));
  }

  const body = (await res.json()) as Record<string, unknown>;
  return normalizeUploadUrlResponse(unwrap(body));
}

/**
 * Step 2 of the SAS upload flow: PUTs the raw file bytes directly to Azure Blob Storage using the SAS URL.
 * No Authorization header is sent — the SAS token embedded in the URL is the credential. Uses XHR (rather
 * than fetch) so upload progress can be reported.
 */
function putFileToBlobStorage(
  uploadUrl: string,
  file: File,
  onProgress: (pct: number) => void
): Promise<void> {
  return new Promise((resolve, reject) => {
    const xhr = new XMLHttpRequest();

    xhr.upload.onprogress = (event) => {
      if (event.lengthComputable) {
        onProgress(Math.round((event.loaded / event.total) * 100));
      }
    };

    xhr.onload = () => {
      if (xhr.status >= 200 && xhr.status < 300) {
        resolve();
      } else {
        reject(new Error("Upload to storage failed."));
      }
    };

    xhr.onerror = () => reject(new Error("Network error during upload."));
    xhr.open("PUT", uploadUrl);
    xhr.setRequestHeader("x-ms-blob-type", "BlockBlob");
    xhr.setRequestHeader("Content-Type", file.type);
    xhr.send(file);
  });
}

/**
 * Step 3 of the SAS upload flow: tells the API the upload finished so it can verify the blob against Azure
 * and flip the attachment's UploadStatus to Uploaded.
 */
async function completeCertificationUpload(
  documentId: number,
  accessToken: string | null
): Promise<void> {
  const res = await fetch(
    `${env.NEXT_PUBLIC_API_BASE_URL}/workers/me/certifications/${documentId}/complete`,
    {
      method: "POST",
      headers: authHeaders(accessToken)
    }
  );

  if (!res.ok) {
    throw new Error(await extractErrorMessage(res));
  }
}

export async function uploadCertification(
  certificationTypeKey: string,
  occupationSlug: string,
  file: File,
  accessToken: string | null,
  onProgress: (pct: number) => void
): Promise<void> {
  const uploadUrlResponse = await requestCertificationUploadUrl(
    {
      certificationTypeKey,
      occupationSlug,
      fileName: file.name,
      contentType: file.type,
      fileSize: file.size
    },
    accessToken
  );

  await putFileToBlobStorage(uploadUrlResponse.uploadUrl, file, onProgress);
  await completeCertificationUpload(uploadUrlResponse.documentId, accessToken);
}

/**
 * Fetches a short-lived, read-only SAS URL for viewing/downloading a previously uploaded certification
 * document. Used as a fallback preview source for certifications uploaded via the SAS flow, whose
 * FileBase64 is never populated (the bytes never pass through the API).
 */
export async function getCertificationDownloadUrl(
  certificationId: number,
  accessToken: string | null
): Promise<string> {
  const res = await fetch(
    `${env.NEXT_PUBLIC_API_BASE_URL}/workers/me/certifications/${certificationId}/download-url`,
    {
      method: "GET",
      headers: authHeaders(accessToken)
    }
  );

  if (!res.ok) {
    throw new Error(await extractErrorMessage(res));
  }

  const body = (await res.json()) as Record<string, unknown>;
  const data = unwrap(body);
  return String(data.downloadUrl ?? data.DownloadUrl ?? "");
}
