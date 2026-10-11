export type VerificationStatus =
  | "NotStarted"
  | "ConsentRequired"
  | "Pending"
  | "Processing"
  | "InReview"
  | "ManualReviewRequired"
  | "RequiresManualReview"
  | "RequiresResubmission"
  | "Verified"
  | "Approved"
  | "Rejected"
  | "Failed"
  | "ProviderUnavailable"
  | "Expired"
  | string;

export type VerificationRequirementLevel = "Required" | "Recommended" | "Optional" | string;

export type VerificationRequirement = {
  id?: number;
  code: string;
  name: string;
  description?: string | null;
  level: VerificationRequirementLevel;
  status: VerificationStatus;
  isMandatory: boolean;
  isCompleted: boolean;
  isMissing: boolean;
  actionHref?: string;
  actionLabel?: string;
  actionMethod?: string;
  actionEndpoint?: string;
  actionPayload?: Record<string, unknown> | null;
  rejectionReason?: string | null;
};

export type VerificationSummary = {
  subjectType: "Worker" | "Employer" | "Company" | "Vehicle" | string;
  subjectId?: number | string;
  status: VerificationStatus;
  identityStatus?: VerificationStatus;
  saIdStatus?: VerificationStatus;
  aliveDeathStatus?: VerificationStatus;
  selfieStatus?: VerificationStatus;
  livenessStatus?: VerificationStatus;
  faceMatchStatus?: VerificationStatus;
  passportStatus?: VerificationStatus;
  passportOcrStatus?: VerificationStatus;
  documentStatus?: VerificationStatus;
  companyDocumentStatus?: VerificationStatus;
  companyCipcStatus?: VerificationStatus;
  certificationStatus?: VerificationStatus;
  vehicleStatus?: VerificationStatus;
  companyStatus?: VerificationStatus;
  consentRequired: boolean;
  consentAcceptedAt?: string | null;
  progressPercent: number;
  nextAction?: string | null;
  requirements: VerificationRequirement[];
  missingDocuments: VerificationRequirement[];
  rejectionReason?: string | null;
  updatedAt?: string | null;
  trustIndicators: TrustIndicator[];
  checks: VerificationCheckSummary[];
  hasServerChecks?: boolean;
  hasServerRequirements?: boolean;
};

export type TrustIndicator = {
  key: string;
  label: string;
  status: VerificationStatus;
  description?: string;
};

export type VerificationConsentRequest = {
  subjectType: VerificationSubjectType;
  subjectId: number;
  verificationType: "Identity" | string;
  consentType: string;
  termsVersion: string;
};

export type IdentityVerificationStartRequest = {
  subjectType?: "Worker" | "Employer" | string;
  returnUrl?: string;
};

export type IdentityVerificationStartResponse = {
  verificationId?: string;
  status: VerificationStatus;
  redirectUrl?: string | null;
  requiresSelfie?: boolean;
  message?: string | null;
};

export type VerificationSubjectType =
  | "Worker"
  | "Employer"
  | "EmployerIndividual"
  | "EmployerCompany"
  | string;

/**
 * The Home Affairs alive/deceased fact for a South African identity number, independent of the
 * technical status of the check that produced it: a deceased result is a successfully completed
 * check, not a failed one.
 */
export type LifeStatus = "Alive" | "Deceased" | "Unknown" | string;

export type VerifyWorkerIdentityRequest = {
  profileId?: number;
  subjectType?: VerificationSubjectType;
  subjectId?: number;
  idNumber: string;
};

export type VerifyWorkerSelfieRequest = {
  profileId?: number;
  subjectType?: VerificationSubjectType;
  subjectId?: number;
  /** A raw or data-URL base64-encoded JPEG/PNG selfie image. */
  selfieBase64: string;
};

export type VerifyWorkerSelfieResponse = {
  verificationRequestId: number;
  status: VerificationStatus;
  message?: string | null;
  usedCachedResult: boolean;
};

export type VerificationBackendRequest = Record<string, unknown> | FormData;

export type VerificationBackendResponse = {
  verificationRequestId?: number;
  status: VerificationStatus;
  message?: string | null;
  provider?: string | null;
  transactionId?: string | null;
  requestId?: string | number | null;
  checks?: VerificationCheckSummary[];
};

export type VerifyWorkerIdentityResponse = {
  verificationRequestId: number;
  status: VerificationStatus;
  message?: string | null;
  saIdStatus?: VerificationStatus | null;
  aliveDeathStatus?: VerificationStatus | null;
  /** The Home Affairs alive/deceased fact, independent of the technical `aliveDeathStatus`. */
  lifeStatus?: LifeStatus | null;
  /** The recorded date of death, when `lifeStatus` is "Deceased". */
  deceasedDate?: string | null;
  /**
   * @deprecated Selfie verification is now a separate call (see `verifyWorkerSelfie`) and this
   * always stays empty/false on the identity response.
   */
  faceMatchStatus?: VerificationStatus | null;
  usedCachedSaIdResult: boolean;
  usedCachedAliveDeathResult: boolean;
  /** @deprecated Always false; selfie no longer runs as a side effect of the identity call. */
  usedCachedFaceMatchResult: boolean;
  retryAllowed?: boolean;
  nextAction?: string | null;
};

export type VerificationCheckSummary = {
  key:
    | "sa-id"
    | "alive-death"
    | "passive-liveness"
    | "face-match"
    | "passport"
    | "passport-ocr"
    | "company-cipc"
    | "company-document"
    | string;
  label: string;
  status: VerificationStatus;
  usedCachedResult?: boolean;
  retryAllowed?: boolean;
  isEnabled?: boolean;
  isRequired?: boolean;
  message?: string | null;
  provider?: string | null;
  transactionId?: string | null;
  requestId?: string | number | null;
  documentType?: string | null;
  ocrSummary?: string | null;
  faceSummary?: string | null;
  livenessSummary?: string | null;
  rejectionReason?: string | null;
  rawProviderResponse?: unknown;
};

export type VerificationCheckConfiguration = {
  id: number;
  subjectType: VerificationSubjectType;
  checkType: string;
  providerType: string;
  providerReportType?: string | null;
  displayLabel: string;
  isEnabled: boolean;
  isRequired: boolean;
  displayOrder: number;
  freshnessDays?: number | null;
  maxRetries: number;
  cooldownSeconds: number;
  requiresCompanyDocumentsSubmitted: boolean;
  isBillable: boolean;
  createdDate?: string | null;
  updatedDate?: string | null;
};

export type CreateVerificationCheckConfigurationRequest = {
  subjectType: VerificationSubjectType;
  checkType: string;
  providerType: string;
  providerReportType?: string | null;
  displayLabel: string;
  isEnabled: boolean;
  isRequired: boolean;
  displayOrder: number;
  freshnessDays?: number | null;
  maxRetries: number;
  cooldownSeconds: number;
  requiresCompanyDocumentsSubmitted: boolean;
  isBillable: boolean;
};

export type UpdateVerificationCheckConfigurationRequest =
  CreateVerificationCheckConfigurationRequest;

export type VerificationCheckConfigurationRequest = CreateVerificationCheckConfigurationRequest;

export type VerificationDocumentUploadRequest = {
  documentType: string;
  file: File;
  subjectType?: "Worker" | "Employer" | "Company" | "Vehicle" | string;
  vehicleId?: number;
  expiresAt?: string;
};

export type VerificationDocument = {
  id: number;
  documentType: string;
  status: VerificationStatus;
  fileName: string;
  submittedAt: string;
  expiresAt?: string | null;
  rejectionReason?: string | null;
};

export type VerificationAuditEvent = {
  id: number | string;
  status: VerificationStatus;
  label: string;
  description?: string | null;
  actorName?: string | null;
  createdAt: string;
};

export type UploadSelfieResponse = {
  selfieReference: string;
  selfieImageDataUrl?: string;
};

export type VerificationQueueFilters = {
  page?: number;
  pageSize?: number;
  status?: string;
  subjectType?: string;
};

export type VerificationQueueItem = {
  id: number;
  subjectId?: number | string;
  subjectType: string;
  subjectName: string;
  status: VerificationStatus;
  submittedAt?: string | null;
  nextReviewType?: string | null;
  missingCount?: number;
};

export type VerificationQueueResponse = {
  data: VerificationQueueItem[];
  page: number;
  pageSize: number;
  total: number;
};

export type AdminVerificationDecision =
  | "UnderReview"
  | "Verified"
  | "Approved"
  | "Rejected"
  | "Expired";

export type AdminVerificationReviewRequest = {
  verificationId: number;
  decision: AdminVerificationDecision;
  notes?: string;
  rejectionReason?: string;
  expiresAt?: string;
};

export type WorkerVerificationCheckStatus = {
  status: VerificationStatus;
  verifiedAt?: string | null;
};

export type WorkerVerificationAliveStatus = {
  status: VerificationStatus;
  /** The Home Affairs alive/deceased fact: "Alive", "Deceased", "Unknown", or null if not yet checked. */
  result?: LifeStatus | null;
  checkedAt?: string | null;
};

export type WorkerVerificationOverallStatus =
  | "NotStarted"
  | "IdentityPending"
  | "SelfiePending"
  | "Verified"
  | "VerificationFailed"
  | string;

/** Consolidated identity, alive/deceased, and selfie status for a worker, from GET /worker-verifications/{workerId}. */
export type WorkerVerificationSummary = {
  profileId: number;
  identity: WorkerVerificationCheckStatus;
  aliveStatus: WorkerVerificationAliveStatus;
  selfie: WorkerVerificationCheckStatus;
  overallStatus: WorkerVerificationOverallStatus;
};

export type WorkerVerificationCheckEvidence = {
  id: number;
  verificationType: string;
  checkType?: string | null;
  label: string;
  status: VerificationStatus;
  providerType: string;
  provider?: string | null;
  transactionId?: string | null;
  requestId?: string | number | null;
  documentType?: string | null;
  providerReferenceId?: string | null;
  providerStatus?: string | null;
  ocrSummary?: string | null;
  faceSummary?: string | null;
  livenessSummary?: string | null;
  summaryResult?: string | null;
  rejectionReason?: string | null;
  failureReason?: string | null;
  rawProviderResponse?: unknown;
  retryCount: number;
  canRetry?: boolean;
  canRestart?: boolean;
  canReconcile?: boolean;
  retryEligible?: boolean;
  restartEligible?: boolean;
  reconcileEligible?: boolean;
  requestedAt?: string | null;
  completedAt?: string | null;
  verifiedAt?: string | null;
  expiresAt?: string | null;
  isLatestForCheckType: boolean;
  isManualReview: boolean;
};

export type WorkerVerificationDocumentEvidence = {
  documentId: number;
  documentType: string;
  label: string;
  status: VerificationStatus;
  submittedAt?: string | null;
  reviewedAt?: string | null;
  expiresAt?: string | null;
  maskedDocumentReference: string;
  isLatestAttempt: boolean;
};

export type WorkerVerificationCertificationEvidence = {
  certificationId: number;
  occupationSlug: string;
  certificationTypeKey: string;
  certificateName: string;
  issuingAuthority?: string | null;
  certificateNumber?: string | null;
  status: string;
  uploadedAt?: string | null;
  verifiedAt?: string | null;
  expiryDate?: string | null;
  isLatestAttempt: boolean;
};

export type WorkerVerificationEvidence = {
  workerProfileId: number;
  workerName: string;
  primaryOccupation: string;
  occupations: string[];
  location: string;
  workerStatus: string;
  profileStatus: string;
  overallStatus: string;
  identityNumber?: string | null;
  passportNumber?: string | null;
  isMasked: boolean;
  checks: WorkerVerificationCheckEvidence[];
  documents: WorkerVerificationDocumentEvidence[];
  certifications: WorkerVerificationCertificationEvidence[];
};
