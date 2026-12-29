import { baseApi } from '@/api/baseApi';

/** Vettly.Dto.Response.VerificationStatusResponseDto — GET verifications/me. Statuses are names. */
export interface VerificationSummary {
  subjectType: string | null;
  subjectId: number | null;
  status: string;
  identityStatus: string;
  saIdStatus: string;
  aliveDeathStatus: string;
  faceMatchStatus: string;
  selfieStatus: string;
  consentRequired: boolean;
  progressPercent: number;
  nextAction: string | null;
  rejectionReason: string | null;
  updatedAt: string | null;
}

/** Vettly.Dto.Requests.VerificationConsentRequestDto */
export interface VerificationConsent {
  subjectType: 'Worker';
  subjectId: number;
  verificationType: 'Identity';
  consentType: string;
  termsVersion: string;
}

/** Vettly.Dto.Requests.VerifyWorkerIdentityRequest */
export interface VerifyIdentityRequest {
  profileId: number;
  idNumber: string;
}

/** Vettly.Dto.Response.VerifyWorkerIdentityResponse */
export interface VerifyIdentityResponse {
  verificationRequestId: number;
  status: string;
  message: string | null;
  saIdStatus: string | null;
  aliveDeathStatus: string | null;
  lifeStatus: string | null;
  deceasedDate: string | null;
  faceMatchStatus: string | null;
  usedCachedSaIdResult: boolean;
  usedCachedAliveDeathResult: boolean;
  usedCachedFaceMatchResult: boolean;
}

/** Vettly.Dto.Requests.VerifyWorkerSelfieRequest */
export interface VerifySelfieRequest {
  profileId: number;
  /** A JPEG as base64 or a data: URI, at most 5 MB decoded (WorkerIdentityVerificationService). */
  selfieBase64: string;
}

/** Vettly.Dto.Response.VerifyWorkerSelfieResponse */
export interface VerifySelfieResponse {
  verificationRequestId: number;
  status: string;
  message: string | null;
  usedCachedResult: boolean;
}

/**
 * Vettly.Dto.Response.VerificationRequestResponseDto — one provider check run against the worker.
 * Only the fields shown in the app; provider references and raw results stay server-side.
 */
export interface VerificationRequestRecord {
  id: number;
  verificationType: string;
  checkType: string | null;
  status: string;
  failureReason: string | null;
  requestedAt: string;
  completedAt: string | null;
  isManualReview: boolean;
}

/** GET verifications/status without a request id: every request the user can see. */
export interface VerificationRequests {
  requests: VerificationRequestRecord[];
}

export const verificationApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    getMyVerification: build.query<VerificationSummary, void>({
      query: () => ({ url: 'verifications/me', params: { subjectType: 'Worker' } }),
      providesTags: ['Verification'],
    }),
    /** The review history; the summary fields are empty on this endpoint, only requests are set. */
    getVerificationRequests: build.query<VerificationRequests, void>({
      query: () => 'verifications/status',
      providesTags: ['Verification'],
      extraOptions: { silent: true },
    }),
    acceptConsent: build.mutation<void, VerificationConsent>({
      query: (body) => ({ url: 'verifications/consent', method: 'POST', body }),
      invalidatesTags: ['Verification'],
    }),
    verifyIdentity: build.mutation<VerifyIdentityResponse, VerifyIdentityRequest>({
      query: (body) => ({ url: 'worker-verifications/identity', method: 'POST', body }),
      invalidatesTags: ['Verification', 'Worker'],
      extraOptions: { silent: true },
    }),
    verifySelfie: build.mutation<VerifySelfieResponse, VerifySelfieRequest>({
      query: (body) => ({ url: 'worker-verifications/selfie', method: 'POST', body }),
      invalidatesTags: ['Verification', 'Worker'],
      extraOptions: { silent: true },
    }),
  }),
});

export const {
  useGetMyVerificationQuery,
  useGetVerificationRequestsQuery,
  useAcceptConsentMutation,
  useVerifyIdentityMutation,
  useVerifySelfieMutation,
} = verificationApi;
