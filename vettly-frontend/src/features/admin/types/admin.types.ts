export type VerificationReviewStatus = "Pending" | "Approved" | "Rejected" | "InReview" | string;

export type VerificationDocumentQueueItem = {
  profileDocumentId: number;
  verificationId: number;
  workerProfileId: number;
  workerName: string;
  documentType: string;
  fileName: string;
  status: VerificationReviewStatus;
  submittedAt: string;
  expiresAt?: string | null;
  priorityLabel?: string;
  isAccountActive?: boolean;
  replacementRequired?: boolean;
  isLatestAttempt?: boolean;
};

export type VerificationDocumentQueueResponse = {
  data: VerificationDocumentQueueItem[];
  page: number;
  pageSize: number;
  total: number;
};

export type VerificationDocumentFilters = {
  page: number;
  pageSize: number;
  status?: string;
};

export type VerificationDocumentReviewDetail = VerificationDocumentQueueItem & {
  contentType?: string;
  size?: number;
  documentUrl?: string;
  downloadUrl?: string;
  identityNumber?: string;
  passportNumber?: string;
  currentReviewNotes?: string;
  rejectionReason?: string | null;
  expiryNote?: string | null;
};

export type VerificationReviewHistoryItem = {
  id: number;
  profileDocumentId: number;
  reviewerName: string;
  status: VerificationReviewStatus;
  reason?: string | null;
  notes?: string | null;
  reviewedAt: string;
};

export type AdminReviewDecision = "UnderReview" | "Verified" | "Approved" | "Rejected" | "Expired";

export type DocumentReviewRequest = {
  profileDocumentId: number;
  decision: AdminReviewDecision;
  reason?: string;
  notes?: string;
  expiresAt?: string;
};

export type VerificationReviewRequest = {
  verificationId: number;
  decision: AdminReviewDecision;
  reason?: string;
  notes?: string;
  expiresAt?: string;
};

export type VerificationReviewResult = {
  id: number;
  status: VerificationReviewStatus;
  reviewedAt?: string;
};

export type AdminVerificationOperationRequest = {
  verificationId: number;
};

export type AdminVerificationRestartRequest = AdminVerificationOperationRequest & {
  reason: string;
};

export type AdminVerificationOperationResult = {
  verificationId: number;
  status: string;
  message?: string | null;
  operationType?: "reconcile" | "retry" | "restart" | string | null;
  providerActionStarted?: boolean | null;
  creditsUsed?: number | null;
  remainingCredits?: number | null;
  retryEligible?: boolean | null;
  restartEligible?: boolean | null;
  reconcileEligible?: boolean | null;
  completedAt?: string | null;
};

export type AdminVerificationTransaction = {
  id: string;
  verificationId?: number | null;
  source?: "Provider" | "Audit" | string | null;
  providerType?: string | null;
  operationType?: string | null;
  reportType?: string | null;
  httpStatus?: number | null;
  providerRequestId?: string | null;
  providerTransactionId?: string | null;
  remainingCredits?: number | null;
  success?: boolean | null;
  summary?: string | null;
  failureReason?: string | null;
  actorUserId?: string | null;
  actorName?: string | null;
  createdAt: string;
};

export type AdminCertificationStatus =
  | "Uploaded"
  | "UnderReview"
  | "Verified"
  | "Rejected"
  | "Expired"
  | string;

export type AdminCertificationQueueItem = {
  certificationId: number;
  workerProfileId: number;
  workerFullName: string;
  occupationSlug: string;
  certificationTypeKey: string;
  certificationTypeName?: string;
  certificationName: string;
  certificateNumber?: string | null;
  issuingAuthority?: string | null;
  issueDate?: string | null;
  expiryDate?: string | null;
  status: AdminCertificationStatus;
  fileName: string;
  fileSize?: number | null;
  uploadedAt: string;
  fileUrl?: string | null;
  contentType?: string | null;
  isAccountActive?: boolean;
  replacementRequired?: boolean;
  isLatestAttempt?: boolean;
};

export type AdminCertificationReviewRequest = {
  decision: AdminReviewDecision;
  notes?: string;
  rejectionReason?: string;
};

export type AdminPaymentStatus = "Pending" | "Failed" | "Completed" | "Cancelled" | string;

export type AdminPaymentRetryHistoryItem = {
  id: number;
  paymentReference: string;
  status: AdminPaymentStatus;
  providerReference?: string;
  attemptedAt: string;
  message?: string | null;
};

export type AdminPaymentRetryItem = {
  paymentId: number;
  paymentReference: string;
  provider: string;
  providerReference?: string;
  paymentType: string;
  status: AdminPaymentStatus;
  amount: number;
  currency: string;
  retryCount: number;
  nextRetryAt?: string | null;
  lastAttemptAt?: string | null;
  createdAt?: string | null;
  ownerName?: string;
  ownerType?: string;
  canRetry: boolean;
  retryHistory: AdminPaymentRetryHistoryItem[];
};

export type AdminPaymentRetriesResponse = {
  data: AdminPaymentRetryItem[];
  page: number;
  pageSize: number;
  total: number;
};

export type AdminPaymentRetryFilters = {
  page: number;
  pageSize: number;
  status?: string;
};

export type AdminAccessRole = "SuperAdmin" | "VerificationAdmin" | "PaymentAdmin" | "SupportAdmin";

export type AdminAccessStatus = "Invited" | "Active" | "Revoked" | string;

export type AdminAccessRecord = {
  id: number;
  email: string;
  role: AdminAccessRole | string;
  status: AdminAccessStatus;
  invitedAt?: string | null;
  activatedAt?: string | null;
  revokedAt?: string | null;
  revocationReason?: string | null;
};

export type AdminUsersResponse = {
  data: AdminAccessRecord[];
  page: number;
  pageSize: number;
  total: number;
};

export type AdminUsersFilters = {
  page: number;
  pageSize: number;
};

export type CreateAdminUserRequest = {
  email: string;
  role: AdminAccessRole;
};

export type UpdateAdminUserRequest = {
  adminAccessId: number;
  role: AdminAccessRole;
};

export type RevokeAdminUserRequest = {
  adminAccessId: number;
  reason: string;
};

export type DemandScoreRecalculationResult = {
  id: number;
  profileId?: number;
  profileOccupationId?: number;
  score: number;
  previousScore?: number | null;
  status: string;
  recalculatedAt: string;
  message?: string;
};

export type DemandScoreHistoryItem = {
  id: number;
  profileOccupationId: number;
  score: number;
  previousScore?: number | null;
  reason?: string | null;
  calculatedAt: string;
  calculatedBy?: string | null;
};

export type DemandScoreSearchItem = {
  profileId: number;
  profileOccupationId: number;
  workerName: string;
  workerEmail?: string;
  occupationName: string;
  currentScore: number;
  previousScore?: number | null;
  status?: string;
  lastCalculatedAt?: string | null;
};

export type DemandScoreSearchProfile = {
  profileId: number;
  workerName: string;
  workerEmail?: string;
  profileDemandScore?: number | null;
  lastCalculatedAt?: string | null;
  occupations: Array<{
    profileOccupationId: number;
    occupationName: string;
    currentScore: number;
    previousScore?: number | null;
    status?: string;
    lastCalculatedAt?: string | null;
  }>;
};

export type DemandScoreSearchResponse = {
  data: DemandScoreSearchItem[];
  page: number;
  pageSize: number;
  total: number;
};

export type DemandScoreSearchFilters = {
  search?: string;
  page: number;
  pageSize: number;
};

export type WorkerPendingApprovalItem = {
  workerProfileId: number;
  fullName: string;
  identityNumber: string;
  occupationNames: string[];
  certificationCount: number;
  onboardingSubmittedAt: string | null;
};

export type PlatformUser = {
  id: string;
  email: string;
  userName: string;
  phoneNumber: string;
  userType: string;
  accountStatus: string;
  emailConfirmed: boolean;
  phoneNumberConfirmed: boolean;
  lockoutEnabled: boolean;
  lockoutEnd: string | null;
  accessFailedCount: number;
  lastLoginAt: string | null;
  suspendedAt: string | null;
  suspendedReason: string;
  deletedAt: string | null;
  workerProfileId: number | null;
  employerProfileId: number | null;
  adminProfileId: number | null;
};

export type PlatformUsersData = {
  count: number;
  users: PlatformUser[];
};

export type PlatformUsersFilters = {
  search?: string;
  userType?: string;
  accountStatus?: string;
};

export type AdminEmployerDocumentListItem = {
  id: number;
  employerProfileId: number;
  employerName: string;
  documentType: string;
  status: string;
  uploadedAt: string;
  reviewedAt?: string | null;
};

export type AdminEmployerDocumentDetail = AdminEmployerDocumentListItem & {
  downloadUrl: string;
  rejectionReason?: string | null;
  reviewedByAdminId?: string | null;
};

export type AdminEmployerDocumentFilters = {
  status?: string;
  employerProfileId?: number;
  page: number;
  pageSize: number;
};

export type AdminEmployerDocumentQueueResponse = {
  data: AdminEmployerDocumentListItem[];
  page: number;
  pageSize: number;
  total: number;
};

export type AdminEmployerDocumentReviewRequest = {
  documentId: number;
  status: "Approved" | "Rejected";
  rejectionReason?: string;
};

export type EmailLogEntry = {
  id: number;
  recipientEmail: string;
  emailType: string;
  subject: string;
  success: boolean;
  errorMessage?: string;
  sentAt: string;
};
