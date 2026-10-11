import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type {
  AdminAccessRecord,
  AdminUsersFilters,
  AdminUsersResponse,
  AdminPaymentRetriesResponse,
  AdminPaymentRetryFilters,
  AdminPaymentRetryHistoryItem,
  AdminPaymentRetryItem,
  AdminVerificationOperationRequest,
  AdminVerificationOperationResult,
  AdminVerificationRestartRequest,
  AdminVerificationTransaction,
  CreateAdminUserRequest,
  DemandScoreHistoryItem,
  DemandScoreRecalculationResult,
  DemandScoreSearchFilters,
  DemandScoreSearchItem,
  DemandScoreSearchProfile,
  DemandScoreSearchResponse,
  DocumentReviewRequest,
  PlatformUser,
  PlatformUsersData,
  RevokeAdminUserRequest,
  UpdateAdminUserRequest,
  VerificationDocumentFilters,
  VerificationDocumentQueueItem,
  VerificationDocumentQueueResponse,
  VerificationDocumentReviewDetail,
  VerificationReviewHistoryItem,
  VerificationReviewRequest,
  VerificationReviewResult
} from "@/features/admin/types/admin.types";
import type {
  WorkerVerificationCertificationEvidence,
  WorkerVerificationCheckEvidence,
  WorkerVerificationDocumentEvidence,
  WorkerVerificationEvidence
} from "@/features/verification/types/verification.types";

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

function toBool(value: unknown, fallback = false) {
  if (typeof value === "boolean") return value;
  if (typeof value === "number") return value === 1;
  if (typeof value === "string") {
    const normalized = value.trim().toLowerCase();
    if (["true", "1", "yes"].includes(normalized)) return true;
    if (["false", "0", "no"].includes(normalized)) return false;
  }
  return fallback;
}

function normalizeDocumentQueueItem(item: VerificationDocumentQueueItem) {
  const rawItem = item as VerificationDocumentQueueItem & Record<string, unknown>;
  const firstName = (rawItem.firstName ?? rawItem.FirstName ?? "") as string;
  const lastName = (rawItem.lastName ?? rawItem.LastName ?? "") as string;
  const workerName = (rawItem.workerName ??
    rawItem.WorkerName ??
    rawItem.displayName ??
    rawItem.DisplayName ??
    [firstName, lastName].filter(Boolean).join(" ")) as string;

  return {
    profileDocumentId: Number(
      rawItem.profileDocumentId ??
        rawItem.ProfileDocumentId ??
        rawItem.documentId ??
        rawItem.DocumentId ??
        rawItem.id ??
        rawItem.Id
    ),
    verificationId: Number(rawItem.verificationId ?? rawItem.VerificationId ?? 0),
    workerProfileId: Number(rawItem.workerProfileId ?? rawItem.WorkerProfileId ?? 0),
    workerName: workerName || "Worker",
    documentType: humanizeValue(
      rawItem.documentType ?? rawItem.DocumentType ?? rawItem.type ?? rawItem.Type
    ),
    fileName: (rawItem.fileName ?? rawItem.FileName ?? "") as string,
    status: humanizeValue(rawItem.status ?? rawItem.Status ?? "Pending"),
    submittedAt: (rawItem.submittedAt ??
      rawItem.SubmittedAt ??
      rawItem.createdAt ??
      rawItem.CreatedAt ??
      new Date().toISOString()) as string,
    expiresAt: (rawItem.expiresAt ?? rawItem.ExpiresAt) as string | null | undefined,
    priorityLabel: (rawItem.priorityLabel ??
      rawItem.PriorityLabel ??
      rawItem.priority ??
      rawItem.Priority) as string | undefined,
    isAccountActive: Boolean(rawItem.isAccountActive ?? rawItem.IsAccountActive ?? false),
    replacementRequired: Boolean(
      rawItem.replacementRequired ?? rawItem.ReplacementRequired ?? false
    ),
    isLatestAttempt: Boolean(rawItem.isLatestAttempt ?? rawItem.IsLatestAttempt ?? true)
  };
}

function normalizeEvidenceCheck(raw: Record<string, unknown>): WorkerVerificationCheckEvidence {
  return {
    id: Number(raw.id ?? raw.Id ?? 0),
    verificationType: humanizeValue(raw.verificationType ?? raw.VerificationType ?? ""),
    checkType: (raw.checkType ?? raw.CheckType) as string | null | undefined,
    label: String(
      raw.label ??
        raw.Label ??
        humanizeValue(
          raw.checkType ?? raw.CheckType ?? raw.verificationType ?? raw.VerificationType
        )
    ),
    status: humanizeValue(raw.status ?? raw.Status ?? "Submitted"),
    providerType: humanizeValue(raw.providerType ?? raw.ProviderType ?? "Manual"),
    providerReferenceId: (raw.providerReferenceId ?? raw.ProviderReferenceId) as
      | string
      | null
      | undefined,
    providerStatus: (raw.providerStatus ?? raw.ProviderStatus) as string | null | undefined,
    summaryResult: (raw.summaryResult ?? raw.SummaryResult) as string | null | undefined,
    failureReason: (raw.failureReason ?? raw.FailureReason) as string | null | undefined,
    retryCount: Number(raw.retryCount ?? raw.RetryCount ?? 0),
    canRetry: toBool(raw.canRetry ?? raw.CanRetry ?? raw.retryEligible ?? raw.RetryEligible),
    canRestart: toBool(
      raw.canRestart ?? raw.CanRestart ?? raw.restartEligible ?? raw.RestartEligible
    ),
    canReconcile: toBool(
      raw.canReconcile ?? raw.CanReconcile ?? raw.reconcileEligible ?? raw.ReconcileEligible
    ),
    retryEligible: toBool(raw.retryEligible ?? raw.RetryEligible ?? raw.canRetry ?? raw.CanRetry),
    restartEligible: toBool(
      raw.restartEligible ?? raw.RestartEligible ?? raw.canRestart ?? raw.CanRestart
    ),
    reconcileEligible: toBool(
      raw.reconcileEligible ?? raw.ReconcileEligible ?? raw.canReconcile ?? raw.CanReconcile
    ),
    requestedAt: (raw.requestedAt ?? raw.RequestedAt) as string | null | undefined,
    completedAt: (raw.completedAt ?? raw.CompletedAt) as string | null | undefined,
    verifiedAt: (raw.verifiedAt ?? raw.VerifiedAt) as string | null | undefined,
    expiresAt: (raw.expiresAt ?? raw.ExpiresAt) as string | null | undefined,
    isLatestForCheckType: Boolean(raw.isLatestForCheckType ?? raw.IsLatestForCheckType ?? false),
    isManualReview: Boolean(raw.isManualReview ?? raw.IsManualReview ?? false)
  };
}

function normalizeEvidenceDocument(
  raw: Record<string, unknown>
): WorkerVerificationDocumentEvidence {
  return {
    documentId: Number(raw.documentId ?? raw.DocumentId ?? 0),
    documentType: humanizeValue(raw.documentType ?? raw.DocumentType ?? ""),
    label: String(raw.label ?? raw.Label ?? humanizeValue(raw.documentType ?? raw.DocumentType)),
    status: humanizeValue(raw.status ?? raw.Status ?? "Submitted"),
    submittedAt: (raw.submittedAt ?? raw.SubmittedAt) as string | null | undefined,
    reviewedAt: (raw.reviewedAt ?? raw.ReviewedAt) as string | null | undefined,
    expiresAt: (raw.expiresAt ?? raw.ExpiresAt) as string | null | undefined,
    maskedDocumentReference: String(
      raw.maskedDocumentReference ?? raw.MaskedDocumentReference ?? ""
    ),
    isLatestAttempt: Boolean(raw.isLatestAttempt ?? raw.IsLatestAttempt ?? false)
  };
}

function normalizeEvidenceCertification(
  raw: Record<string, unknown>
): WorkerVerificationCertificationEvidence {
  return {
    certificationId: Number(raw.certificationId ?? raw.CertificationId ?? 0),
    occupationSlug: String(raw.occupationSlug ?? raw.OccupationSlug ?? ""),
    certificationTypeKey: String(raw.certificationTypeKey ?? raw.CertificationTypeKey ?? ""),
    certificateName: String(raw.certificateName ?? raw.CertificateName ?? "Certification"),
    issuingAuthority: (raw.issuingAuthority ?? raw.IssuingAuthority) as string | null | undefined,
    certificateNumber: (raw.certificateNumber ?? raw.CertificateNumber) as
      | string
      | null
      | undefined,
    status: humanizeValue(raw.status ?? raw.Status ?? "Uploaded"),
    uploadedAt: (raw.uploadedAt ?? raw.UploadedAt) as string | null | undefined,
    verifiedAt: (raw.verifiedAt ?? raw.VerifiedAt) as string | null | undefined,
    expiryDate: (raw.expiryDate ?? raw.ExpiryDate) as string | null | undefined,
    isLatestAttempt: Boolean(raw.isLatestAttempt ?? raw.IsLatestAttempt ?? false)
  };
}

function normalizeWorkerVerificationEvidence(
  response: ApiResponse<WorkerVerificationEvidence> | WorkerVerificationEvidence
): WorkerVerificationEvidence {
  const raw = unwrapApiResponse(response) as WorkerVerificationEvidence & Record<string, unknown>;
  const checks = (raw.checks ?? raw.Checks ?? []) as Record<string, unknown>[];
  const documents = (raw.documents ?? raw.Documents ?? []) as Record<string, unknown>[];
  const certifications = (raw.certifications ?? raw.Certifications ?? []) as Record<
    string,
    unknown
  >[];

  return {
    workerProfileId: Number(raw.workerProfileId ?? raw.WorkerProfileId ?? 0),
    workerName: String(raw.workerName ?? raw.WorkerName ?? "Worker"),
    primaryOccupation: String(raw.primaryOccupation ?? raw.PrimaryOccupation ?? ""),
    occupations: Array.isArray(raw.occupations ?? raw.Occupations)
      ? ((raw.occupations ?? raw.Occupations) as string[])
      : [],
    location: String(raw.location ?? raw.Location ?? ""),
    workerStatus: humanizeValue(raw.workerStatus ?? raw.WorkerStatus ?? ""),
    profileStatus: humanizeValue(raw.profileStatus ?? raw.ProfileStatus ?? ""),
    overallStatus: String(raw.overallStatus ?? raw.OverallStatus ?? ""),
    identityNumber: (raw.identityNumber ?? raw.IdentityNumber) as string | null | undefined,
    passportNumber: (raw.passportNumber ?? raw.PassportNumber) as string | null | undefined,
    isMasked: Boolean(raw.isMasked ?? raw.IsMasked ?? false),
    checks: Array.isArray(checks) ? checks.map(normalizeEvidenceCheck) : [],
    documents: Array.isArray(documents) ? documents.map(normalizeEvidenceDocument) : [],
    certifications: Array.isArray(certifications)
      ? certifications.map(normalizeEvidenceCertification)
      : []
  };
}

function normalizeDocumentQueueResponse(
  response:
    | ApiResponse<VerificationDocumentQueueResponse>
    | VerificationDocumentQueueResponse
    | VerificationDocumentQueueItem[]
) {
  const payload = unwrapApiResponse(response);

  if (Array.isArray(payload)) {
    return {
      data: payload.map(normalizeDocumentQueueItem),
      page: 1,
      pageSize: payload.length,
      total: payload.length
    };
  }

  const rawPayload = payload as VerificationDocumentQueueResponse & Record<string, unknown>;
  const data = rawPayload.data ?? rawPayload.Data ?? rawPayload.items ?? rawPayload.Items ?? [];

  return {
    data: Array.isArray(data) ? data.map(normalizeDocumentQueueItem) : [],
    page: Number(rawPayload.page ?? rawPayload.Page ?? 1),
    pageSize: Number(rawPayload.pageSize ?? rawPayload.PageSize ?? 10),
    total: Number(
      rawPayload.total ?? rawPayload.Total ?? rawPayload.totalCount ?? rawPayload.TotalCount ?? 0
    )
  };
}

function normalizeDocumentReviewDetail(
  response: ApiResponse<VerificationDocumentReviewDetail> | VerificationDocumentReviewDetail
) {
  const rawDetail = unwrapApiResponse(response) as VerificationDocumentReviewDetail &
    Record<string, unknown>;
  const queueItem = normalizeDocumentQueueItem(rawDetail);

  return {
    ...queueItem,
    contentType: (rawDetail.contentType ?? rawDetail.ContentType) as string | undefined,
    size: Number(rawDetail.size ?? rawDetail.Size ?? 0),
    documentUrl: (rawDetail.documentUrl ??
      rawDetail.DocumentUrl ??
      rawDetail.fileUrl ??
      rawDetail.FileUrl) as string | undefined,
    downloadUrl: (rawDetail.downloadUrl ??
      rawDetail.DownloadUrl ??
      rawDetail.documentUrl ??
      rawDetail.DocumentUrl) as string | undefined,
    identityNumber: (rawDetail.identityNumber ?? rawDetail.IdentityNumber) as string | undefined,
    passportNumber: (rawDetail.passportNumber ?? rawDetail.PassportNumber) as string | undefined,
    currentReviewNotes: (rawDetail.currentReviewNotes ??
      rawDetail.CurrentReviewNotes ??
      rawDetail.notes ??
      rawDetail.Notes) as string | undefined,
    rejectionReason: (rawDetail.rejectionReason ?? rawDetail.RejectionReason) as
      | string
      | null
      | undefined,
    expiryNote: (rawDetail.expiryNote ?? rawDetail.ExpiryNote) as string | null | undefined,
    replacementRequired: Boolean(
      rawDetail.replacementRequired ?? rawDetail.ReplacementRequired ?? false
    ),
    isLatestAttempt: Boolean(rawDetail.isLatestAttempt ?? rawDetail.IsLatestAttempt ?? true)
  };
}

function normalizeReviewHistoryItem(item: VerificationReviewHistoryItem) {
  const rawItem = item as VerificationReviewHistoryItem & Record<string, unknown>;

  return {
    id: Number(rawItem.id ?? rawItem.Id),
    profileDocumentId: Number(rawItem.profileDocumentId ?? rawItem.ProfileDocumentId ?? 0),
    reviewerName: (rawItem.reviewerName ??
      rawItem.ReviewerName ??
      rawItem.adminName ??
      rawItem.AdminName ??
      "Admin") as string,
    status: humanizeValue(rawItem.status ?? rawItem.Status),
    reason: (rawItem.reason ??
      rawItem.Reason ??
      rawItem.rejectionReason ??
      rawItem.RejectionReason) as string | null | undefined,
    notes: (rawItem.notes ?? rawItem.Notes) as string | null | undefined,
    reviewedAt: (rawItem.reviewedAt ??
      rawItem.ReviewedAt ??
      rawItem.createdAt ??
      rawItem.CreatedAt ??
      new Date().toISOString()) as string
  };
}

function normalizeReviewHistoryResponse(
  response: ApiResponse<VerificationReviewHistoryItem[]> | VerificationReviewHistoryItem[]
) {
  const history = unwrapApiResponse(response);

  return history.map(normalizeReviewHistoryItem);
}

function normalizeReviewResult(
  response: ApiResponse<VerificationReviewResult> | VerificationReviewResult
) {
  const rawResult = unwrapApiResponse(response) as VerificationReviewResult &
    Record<string, unknown>;

  return {
    id: Number(
      rawResult.id ??
        rawResult.Id ??
        rawResult.profileDocumentId ??
        rawResult.ProfileDocumentId ??
        rawResult.verificationId ??
        rawResult.VerificationId
    ),
    status: humanizeValue(rawResult.status ?? rawResult.Status),
    reviewedAt: (rawResult.reviewedAt ?? rawResult.ReviewedAt) as string | undefined
  };
}

function normalizeVerificationOperationResult(
  response: ApiResponse<AdminVerificationOperationResult> | AdminVerificationOperationResult
): AdminVerificationOperationResult {
  const raw = unwrapApiResponse(response) as AdminVerificationOperationResult &
    Record<string, unknown>;
  const creditsUsed = raw.creditsUsed ?? raw.CreditsUsed;
  const remainingCredits = raw.remainingCredits ?? raw.RemainingCredits;

  return {
    verificationId: Number(raw.verificationId ?? raw.VerificationId ?? raw.id ?? raw.Id ?? 0),
    status: humanizeValue(raw.status ?? raw.Status ?? "Submitted"),
    message: (raw.message ?? raw.Message) as string | null | undefined,
    operationType: (raw.operationType ?? raw.OperationType ?? raw.operation ?? raw.Operation) as
      | string
      | null
      | undefined,
    providerActionStarted:
      raw.providerActionStarted === undefined && raw.ProviderActionStarted === undefined
        ? null
        : toBool(raw.providerActionStarted ?? raw.ProviderActionStarted),
    creditsUsed:
      creditsUsed === null || creditsUsed === undefined || creditsUsed === ""
        ? null
        : Number(creditsUsed) || null,
    remainingCredits:
      remainingCredits === null || remainingCredits === undefined || remainingCredits === ""
        ? null
        : Number(remainingCredits) || null,
    retryEligible:
      raw.retryEligible === undefined && raw.RetryEligible === undefined
        ? null
        : toBool(raw.retryEligible ?? raw.RetryEligible),
    restartEligible:
      raw.restartEligible === undefined && raw.RestartEligible === undefined
        ? null
        : toBool(raw.restartEligible ?? raw.RestartEligible),
    reconcileEligible:
      raw.reconcileEligible === undefined && raw.ReconcileEligible === undefined
        ? null
        : toBool(raw.reconcileEligible ?? raw.ReconcileEligible),
    completedAt: (raw.completedAt ?? raw.CompletedAt ?? raw.updatedAt ?? raw.UpdatedAt) as
      | string
      | null
      | undefined
  };
}

function safeDisplayString(value: unknown, fieldName = "") {
  if (value === null || value === undefined || value === "") return undefined;
  if (/idempotency|api[-_ ]?key|secret|token|base64|payload|selfie|raw/i.test(fieldName))
    return undefined;
  const text = String(value).trim();
  if (/idempotency|api[-_ ]?key|secret|token|base64|payload|selfie|raw/i.test(text))
    return undefined;
  if (/^(?:data:)?[a-z]+\/[a-z0-9.+-]+;base64,/i.test(text)) return undefined;
  if (text.length > 160 && /^[A-Za-z0-9+/=\s_-]+$/.test(text)) return undefined;
  if (/^\d{13}$/.test(text)) return undefined;
  if (/\d{13}/.test(text)) return text.replace(/\d{9}(\d{4})/g, "*********$1");
  return text;
}

function parseNullableNumber(value: unknown) {
  if (value === null || value === undefined || value === "") return null;
  const numberValue = Number(value);
  return Number.isFinite(numberValue) ? numberValue : null;
}

function normalizeVerificationTransaction(
  raw: Record<string, unknown>,
  index: number
): AdminVerificationTransaction {
  const httpStatus = raw.httpStatus ?? raw.HttpStatus ?? raw.statusCode ?? raw.StatusCode;
  const remainingCredits = raw.remainingCredits ?? raw.RemainingCredits;
  const success = raw.success ?? raw.Success;

  return {
    id: String(
      raw.id ??
        raw.Id ??
        raw.transactionLogId ??
        raw.TransactionLogId ??
        raw.auditLogId ??
        raw.AuditLogId ??
        index
    ),
    verificationId: parseNullableNumber(raw.verificationId ?? raw.VerificationId),
    source: safeDisplayString(
      raw.source ?? raw.Source ?? raw.logType ?? raw.LogType,
      "source"
    ) as AdminVerificationTransaction["source"],
    providerType: safeDisplayString(
      raw.providerType ?? raw.ProviderType ?? raw.provider ?? raw.Provider,
      "providerType"
    ),
    operationType: safeDisplayString(
      raw.operationType ??
        raw.OperationType ??
        raw.operation ??
        raw.Operation ??
        raw.eventName ??
        raw.EventName,
      "operationType"
    ),
    reportType: safeDisplayString(
      raw.reportType ?? raw.ReportType ?? raw.providerReportType ?? raw.ProviderReportType,
      "reportType"
    ),
    httpStatus: parseNullableNumber(httpStatus),
    providerRequestId: safeDisplayString(
      raw.providerRequestId ?? raw.ProviderRequestId,
      "providerRequestId"
    ),
    providerTransactionId: safeDisplayString(
      raw.providerTransactionId ??
        raw.ProviderTransactionId ??
        raw.transactionId ??
        raw.TransactionId,
      "providerTransactionId"
    ),
    remainingCredits: parseNullableNumber(remainingCredits),
    success: success === null || success === undefined ? null : toBool(success),
    summary: safeDisplayString(raw.summary ?? raw.Summary ?? raw.message ?? raw.Message, "summary"),
    failureReason: safeDisplayString(
      raw.failureReason ?? raw.FailureReason ?? raw.errorSummary ?? raw.ErrorSummary,
      "failureReason"
    ),
    actorUserId: safeDisplayString(
      raw.actorUserId ?? raw.ActorUserId ?? raw.userId ?? raw.UserId,
      "actorUserId"
    ),
    actorName: safeDisplayString(
      raw.actorName ?? raw.ActorName ?? raw.adminName ?? raw.AdminName,
      "actorName"
    ),
    createdAt: String(
      raw.createdAt ?? raw.CreatedAt ?? raw.timestamp ?? raw.Timestamp ?? new Date().toISOString()
    )
  };
}

function normalizeVerificationTransactions(
  response:
    | ApiResponse<AdminVerificationTransaction[]>
    | ApiResponse<{
        items?: AdminVerificationTransaction[];
        transactions?: AdminVerificationTransaction[];
        logs?: AdminVerificationTransaction[];
      }>
    | AdminVerificationTransaction[]
    | {
        items?: AdminVerificationTransaction[];
        transactions?: AdminVerificationTransaction[];
        logs?: AdminVerificationTransaction[];
      }
): AdminVerificationTransaction[] {
  const payload = unwrapApiResponse(response) as unknown;
  const rawItems = Array.isArray(payload)
    ? payload
    : ((payload as Record<string, unknown> | null)?.items ??
      (payload as Record<string, unknown> | null)?.Items ??
      (payload as Record<string, unknown> | null)?.transactions ??
      (payload as Record<string, unknown> | null)?.Transactions ??
      (payload as Record<string, unknown> | null)?.logs ??
      (payload as Record<string, unknown> | null)?.Logs);
  if (!Array.isArray(rawItems)) return [];
  return rawItems
    .map((item, index) => normalizeVerificationTransaction(item as Record<string, unknown>, index))
    .sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime());
}

function normalizePaymentRetryHistoryItem(item: AdminPaymentRetryHistoryItem) {
  const rawItem = item as AdminPaymentRetryHistoryItem & Record<string, unknown>;

  return {
    id: Number(
      rawItem.id ?? rawItem.Id ?? rawItem.paymentRetryAttemptId ?? rawItem.PaymentRetryAttemptId
    ),
    paymentReference: (rawItem.paymentReference ?? rawItem.PaymentReference ?? "") as string,
    status: humanizeValue(rawItem.status ?? rawItem.Status),
    providerReference: (rawItem.providerReference ?? rawItem.ProviderReference) as
      | string
      | undefined,
    attemptedAt: (rawItem.attemptedAt ??
      rawItem.AttemptedAt ??
      rawItem.createdAt ??
      rawItem.CreatedAt ??
      new Date().toISOString()) as string,
    message: (rawItem.message ??
      rawItem.Message ??
      rawItem.errorMessage ??
      rawItem.ErrorMessage) as string | null | undefined
  };
}

function normalizePaymentRetryItem(item: AdminPaymentRetryItem) {
  const rawItem = item as AdminPaymentRetryItem & Record<string, unknown>;
  const history =
    rawItem.retryHistory ?? rawItem.RetryHistory ?? rawItem.history ?? rawItem.History ?? [];
  const status = humanizeValue(rawItem.status ?? rawItem.Status ?? "Pending");
  const normalizedStatus = status.toLowerCase();
  const rawCanRetry = rawItem.canRetry ?? rawItem.CanRetry;

  return {
    paymentId: Number(rawItem.paymentId ?? rawItem.PaymentId ?? rawItem.id ?? rawItem.Id),
    paymentReference: (rawItem.paymentReference ?? rawItem.PaymentReference ?? "") as string,
    provider: (rawItem.provider ?? rawItem.Provider ?? "") as string,
    providerReference: (rawItem.providerReference ?? rawItem.ProviderReference) as
      | string
      | undefined,
    paymentType: humanizeValue(
      rawItem.paymentType ?? rawItem.PaymentType ?? rawItem.type ?? rawItem.Type
    ),
    status,
    amount: Number(rawItem.amount ?? rawItem.Amount ?? 0),
    currency: (rawItem.currency ?? rawItem.Currency ?? "ZAR") as string,
    retryCount: Number(rawItem.retryCount ?? rawItem.RetryCount ?? 0),
    nextRetryAt: (rawItem.nextRetryAt ?? rawItem.NextRetryAt) as string | null | undefined,
    lastAttemptAt: (rawItem.lastAttemptAt ??
      rawItem.LastAttemptAt ??
      rawItem.lastRetriedAt ??
      rawItem.LastRetriedAt) as string | null | undefined,
    createdAt: (rawItem.createdAt ?? rawItem.CreatedAt) as string | null | undefined,
    ownerName: (rawItem.ownerName ??
      rawItem.OwnerName ??
      rawItem.customerName ??
      rawItem.CustomerName) as string | undefined,
    ownerType: humanizeValue(
      rawItem.ownerType ?? rawItem.OwnerType ?? rawItem.accountType ?? rawItem.AccountType
    ),
    canRetry:
      typeof rawCanRetry === "boolean"
        ? rawCanRetry
        : normalizedStatus === "failed" || normalizedStatus === "pending",
    retryHistory: Array.isArray(history) ? history.map(normalizePaymentRetryHistoryItem) : []
  };
}

function normalizePaymentRetriesResponse(
  response:
    | ApiResponse<AdminPaymentRetriesResponse>
    | AdminPaymentRetriesResponse
    | AdminPaymentRetryItem[]
) {
  const payload = unwrapApiResponse(response);

  if (Array.isArray(payload)) {
    return {
      data: payload.map(normalizePaymentRetryItem),
      page: 1,
      pageSize: payload.length,
      total: payload.length
    };
  }

  const rawPayload = payload as AdminPaymentRetriesResponse & Record<string, unknown>;
  const data = rawPayload.data ?? rawPayload.Data ?? rawPayload.items ?? rawPayload.Items ?? [];

  return {
    data: Array.isArray(data) ? data.map(normalizePaymentRetryItem) : [],
    page: Number(rawPayload.page ?? rawPayload.Page ?? 1),
    pageSize: Number(rawPayload.pageSize ?? rawPayload.PageSize ?? 10),
    total: Number(
      rawPayload.total ?? rawPayload.Total ?? rawPayload.totalCount ?? rawPayload.TotalCount ?? 0
    )
  };
}

function normalizeAdminAccessRecord(record: AdminAccessRecord) {
  const rawRecord = record as AdminAccessRecord & Record<string, unknown>;

  return {
    id: Number(rawRecord.id ?? rawRecord.Id ?? rawRecord.adminAccessId ?? rawRecord.AdminAccessId),
    email: (rawRecord.email ?? rawRecord.Email ?? "") as string,
    role: (rawRecord.role ?? rawRecord.Role ?? "SupportAdmin") as string,
    status: humanizeValue(rawRecord.status ?? rawRecord.Status ?? "Invited"),
    invitedAt: (rawRecord.invitedAt ??
      rawRecord.InvitedAt ??
      rawRecord.createdAt ??
      rawRecord.CreatedAt) as string | null | undefined,
    activatedAt: (rawRecord.activatedAt ?? rawRecord.ActivatedAt) as string | null | undefined,
    revokedAt: (rawRecord.revokedAt ?? rawRecord.RevokedAt) as string | null | undefined,
    revocationReason: (rawRecord.revocationReason ?? rawRecord.RevocationReason) as
      | string
      | null
      | undefined
  };
}

function normalizeAdminUsersResponse(
  response: ApiResponse<AdminUsersResponse> | AdminUsersResponse | AdminAccessRecord[]
) {
  const payload = unwrapApiResponse(response);

  if (Array.isArray(payload)) {
    return {
      data: payload.map(normalizeAdminAccessRecord),
      page: 1,
      pageSize: payload.length,
      total: payload.length
    };
  }

  const rawPayload = payload as AdminUsersResponse & Record<string, unknown>;
  const data = rawPayload.data ?? rawPayload.Data ?? rawPayload.items ?? rawPayload.Items ?? [];

  return {
    data: Array.isArray(data) ? data.map(normalizeAdminAccessRecord) : [],
    page: Number(rawPayload.page ?? rawPayload.Page ?? 1),
    pageSize: Number(rawPayload.pageSize ?? rawPayload.PageSize ?? 10),
    total: Number(
      rawPayload.total ?? rawPayload.Total ?? rawPayload.totalCount ?? rawPayload.TotalCount ?? 0
    )
  };
}

function normalizeDemandScoreResult(
  response: ApiResponse<DemandScoreRecalculationResult> | DemandScoreRecalculationResult
) {
  const rawResult = unwrapApiResponse(response) as DemandScoreRecalculationResult &
    Record<string, unknown>;

  return {
    id: Number(
      rawResult.id ??
        rawResult.Id ??
        rawResult.profileOccupationId ??
        rawResult.ProfileOccupationId ??
        rawResult.profileId ??
        rawResult.ProfileId ??
        0
    ),
    profileId: Number(rawResult.profileId ?? rawResult.ProfileId) || undefined,
    profileOccupationId:
      Number(rawResult.profileOccupationId ?? rawResult.ProfileOccupationId) || undefined,
    score: Number(
      rawResult.score ?? rawResult.Score ?? rawResult.demandScore ?? rawResult.DemandScore ?? 0
    ),
    previousScore: (rawResult.previousScore ?? rawResult.PreviousScore) as
      | number
      | null
      | undefined,
    status: humanizeValue(rawResult.status ?? rawResult.Status ?? "Completed"),
    recalculatedAt: (rawResult.recalculatedAt ??
      rawResult.RecalculatedAt ??
      rawResult.calculatedAt ??
      rawResult.CalculatedAt ??
      new Date().toISOString()) as string,
    message: (rawResult.message ?? rawResult.Message) as string | undefined
  };
}

function normalizeDemandScoreHistoryItem(item: DemandScoreHistoryItem) {
  const rawItem = item as DemandScoreHistoryItem & Record<string, unknown>;

  return {
    id: Number(
      rawItem.id ?? rawItem.Id ?? rawItem.demandScoreHistoryId ?? rawItem.DemandScoreHistoryId
    ),
    profileOccupationId: Number(rawItem.profileOccupationId ?? rawItem.ProfileOccupationId ?? 0),
    score: Number(
      rawItem.score ?? rawItem.Score ?? rawItem.demandScore ?? rawItem.DemandScore ?? 0
    ),
    previousScore: (rawItem.previousScore ?? rawItem.PreviousScore) as number | null | undefined,
    reason: (rawItem.reason ?? rawItem.Reason) as string | null | undefined,
    calculatedAt: (rawItem.calculatedAt ??
      rawItem.CalculatedAt ??
      rawItem.createdAt ??
      rawItem.CreatedAt ??
      new Date().toISOString()) as string,
    calculatedBy: (rawItem.calculatedBy ??
      rawItem.CalculatedBy ??
      rawItem.adminName ??
      rawItem.AdminName) as string | null | undefined
  };
}

function normalizeDemandScoreHistoryResponse(
  response: ApiResponse<DemandScoreHistoryItem[]> | DemandScoreHistoryItem[]
) {
  const history = unwrapApiResponse(response);

  return history.map(normalizeDemandScoreHistoryItem);
}

function normalizeDemandScoreSearchItem(item: DemandScoreSearchItem) {
  const rawItem = item as DemandScoreSearchItem & Record<string, unknown>;
  const firstName = (rawItem.firstName ?? rawItem.FirstName ?? "") as string;
  const lastName = (rawItem.lastName ?? rawItem.LastName ?? "") as string;
  const workerName = (rawItem.workerName ??
    rawItem.WorkerName ??
    rawItem.displayName ??
    rawItem.DisplayName ??
    [firstName, lastName].filter(Boolean).join(" ")) as string;

  return {
    profileId: Number(
      rawItem.profileId ?? rawItem.ProfileId ?? rawItem.workerProfileId ?? rawItem.WorkerProfileId
    ),
    profileOccupationId: Number(rawItem.profileOccupationId ?? rawItem.ProfileOccupationId),
    workerName: workerName || "Worker",
    workerEmail: (rawItem.workerEmail ?? rawItem.WorkerEmail ?? rawItem.email ?? rawItem.Email) as
      | string
      | undefined,
    occupationName: (rawItem.occupationName ??
      rawItem.OccupationName ??
      rawItem.occupation ??
      rawItem.Occupation ??
      "Occupation") as string,
    currentScore: Number(
      rawItem.currentScore ??
        rawItem.CurrentScore ??
        rawItem.score ??
        rawItem.Score ??
        rawItem.demandScore ??
        rawItem.DemandScore ??
        0
    ),
    previousScore: (rawItem.previousScore ?? rawItem.PreviousScore) as number | null | undefined,
    status: humanizeValue(rawItem.status ?? rawItem.Status ?? "Current"),
    lastCalculatedAt: (rawItem.lastCalculatedAt ??
      rawItem.LastCalculatedAt ??
      rawItem.calculatedAt ??
      rawItem.CalculatedAt) as string | null | undefined
  };
}

function flattenDemandScoreSearchProfile(profile: DemandScoreSearchProfile) {
  const rawProfile = profile as DemandScoreSearchProfile & Record<string, unknown>;
  const occupations = rawProfile.occupations ?? rawProfile.Occupations ?? [];
  const firstName = (rawProfile.firstName ?? rawProfile.FirstName ?? "") as string;
  const lastName = (rawProfile.lastName ?? rawProfile.LastName ?? "") as string;
  const workerName = (rawProfile.workerName ??
    rawProfile.WorkerName ??
    rawProfile.displayName ??
    rawProfile.DisplayName ??
    [firstName, lastName].filter(Boolean).join(" ")) as string;
  const profileId = Number(
    rawProfile.profileId ??
      rawProfile.ProfileId ??
      rawProfile.workerProfileId ??
      rawProfile.WorkerProfileId
  );
  const workerEmail = (rawProfile.workerEmail ??
    rawProfile.WorkerEmail ??
    rawProfile.email ??
    rawProfile.Email) as string | undefined;
  const profileLastCalculatedAt = (rawProfile.lastCalculatedAt ?? rawProfile.LastCalculatedAt) as
    | string
    | null
    | undefined;

  if (!Array.isArray(occupations)) {
    return [];
  }

  return occupations.map((occupation) => {
    const rawOccupation = occupation as Record<string, unknown>;

    return normalizeDemandScoreSearchItem({
      profileId,
      profileOccupationId: Number(
        rawOccupation.profileOccupationId ?? rawOccupation.ProfileOccupationId
      ),
      workerName: workerName || "Worker",
      workerEmail,
      occupationName: (rawOccupation.occupationName ??
        rawOccupation.OccupationName ??
        rawOccupation.occupation ??
        rawOccupation.Occupation ??
        "Occupation") as string,
      currentScore: Number(
        rawOccupation.currentScore ??
          rawOccupation.CurrentScore ??
          rawOccupation.score ??
          rawOccupation.Score ??
          rawOccupation.demandScore ??
          rawOccupation.DemandScore ??
          rawProfile.profileDemandScore ??
          rawProfile.ProfileDemandScore ??
          0
      ),
      previousScore: (rawOccupation.previousScore ?? rawOccupation.PreviousScore) as
        | number
        | null
        | undefined,
      status: (rawOccupation.status ?? rawOccupation.Status ?? "Current") as string,
      lastCalculatedAt: (rawOccupation.lastCalculatedAt ??
        rawOccupation.LastCalculatedAt ??
        profileLastCalculatedAt) as string | null | undefined
    });
  });
}

function normalizeDemandScoreSearchResponse(
  response:
    | ApiResponse<DemandScoreSearchResponse>
    | DemandScoreSearchResponse
    | DemandScoreSearchItem[]
) {
  const payload = unwrapApiResponse(response);

  if (Array.isArray(payload)) {
    const data = payload.flatMap((item) => {
      const rawItem = item as Record<string, unknown>;

      return Array.isArray(rawItem.occupations ?? rawItem.Occupations)
        ? flattenDemandScoreSearchProfile(item as unknown as DemandScoreSearchProfile)
        : [normalizeDemandScoreSearchItem(item)];
    });

    return {
      data,
      page: 1,
      pageSize: data.length,
      total: data.length
    };
  }

  const rawPayload = payload as DemandScoreSearchResponse & Record<string, unknown>;
  const data = rawPayload.data ?? rawPayload.Data ?? rawPayload.items ?? rawPayload.Items ?? [];

  const normalizedData = Array.isArray(data)
    ? data.flatMap((item) => {
        const rawItem = item as Record<string, unknown>;

        return Array.isArray(rawItem.occupations ?? rawItem.Occupations)
          ? flattenDemandScoreSearchProfile(item as unknown as DemandScoreSearchProfile)
          : [normalizeDemandScoreSearchItem(item)];
      })
    : [];

  return {
    data: normalizedData,
    page: Number(rawPayload.page ?? rawPayload.Page ?? 1),
    pageSize: Number(rawPayload.pageSize ?? rawPayload.PageSize ?? 10),
    total: Number(
      rawPayload.total ?? rawPayload.Total ?? rawPayload.totalCount ?? rawPayload.TotalCount ?? 0
    )
  };
}

function normalizePlatformUser(raw: Record<string, unknown>): PlatformUser {
  return {
    id: String(raw.id ?? raw.Id ?? ""),
    email: String(raw.email ?? raw.Email ?? ""),
    userName: String(raw.userName ?? raw.UserName ?? raw.username ?? ""),
    phoneNumber: String(raw.phoneNumber ?? raw.PhoneNumber ?? ""),
    userType: String(raw.userType ?? raw.UserType ?? ""),
    accountStatus: String(raw.accountStatus ?? raw.AccountStatus ?? ""),
    emailConfirmed: Boolean(raw.emailConfirmed ?? raw.EmailConfirmed ?? false),
    phoneNumberConfirmed: Boolean(raw.phoneNumberConfirmed ?? raw.PhoneNumberConfirmed ?? false),
    lockoutEnabled: Boolean(raw.lockoutEnabled ?? raw.LockoutEnabled ?? false),
    lockoutEnd: (raw.lockoutEnd ?? raw.LockoutEnd ?? null) as string | null,
    accessFailedCount: Number(raw.accessFailedCount ?? raw.AccessFailedCount ?? 0),
    lastLoginAt: (raw.lastLoginAt ?? raw.LastLoginAt ?? null) as string | null,
    suspendedAt: (raw.suspendedAt ?? raw.SuspendedAt ?? null) as string | null,
    suspendedReason: String(raw.suspendedReason ?? raw.SuspendedReason ?? ""),
    deletedAt: (raw.deletedAt ?? raw.DeletedAt ?? null) as string | null,
    workerProfileId:
      raw.workerProfileId != null
        ? Number(raw.workerProfileId)
        : raw.WorkerProfileId != null
          ? Number(raw.WorkerProfileId)
          : null,
    employerProfileId:
      raw.employerProfileId != null
        ? Number(raw.employerProfileId)
        : raw.EmployerProfileId != null
          ? Number(raw.EmployerProfileId)
          : null,
    adminProfileId:
      raw.adminProfileId != null
        ? Number(raw.adminProfileId)
        : raw.AdminProfileId != null
          ? Number(raw.AdminProfileId)
          : null
  };
}

function normalizePlatformUsersResponse(
  response: ApiResponse<PlatformUsersData> | PlatformUsersData
): PlatformUsersData {
  const payload = unwrapApiResponse(response) as PlatformUsersData & Record<string, unknown>;
  const users = (payload.users ?? payload.Users ?? []) as Record<string, unknown>[];

  return {
    count: Number(payload.count ?? payload.Count ?? users.length),
    users: Array.isArray(users) ? users.map(normalizePlatformUser) : []
  };
}

export const adminApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getVerificationDocuments: builder.query<
      VerificationDocumentQueueResponse,
      VerificationDocumentFilters
    >({
      query: (params) => ({
        url: "/admin/verification-documents",
        params
      }),
      transformResponse: normalizeDocumentQueueResponse,
      providesTags: ["Verification", "Document", "Review"]
    }),
    getVerificationDocumentReview: builder.query<VerificationDocumentReviewDetail, number>({
      query: (profileDocumentId) =>
        `/admin/verification-documents/${encodeURIComponent(String(profileDocumentId))}`,
      transformResponse: normalizeDocumentReviewDetail,
      providesTags: ["Verification", "Document", "Review"]
    }),
    reviewVerificationDocument: builder.mutation<VerificationReviewResult, DocumentReviewRequest>({
      query: ({ profileDocumentId, decision, reason, notes, expiresAt }) => ({
        url: `/admin/verification-documents/${encodeURIComponent(String(profileDocumentId))}/review`,
        method: "PUT",
        body: { decision, reason, notes, expiresAt }
      }),
      transformResponse: normalizeReviewResult,
      invalidatesTags: ["Verification", "Document", "Review"]
    }),
    getVerificationDocumentHistory: builder.query<VerificationReviewHistoryItem[], number>({
      query: (profileDocumentId) =>
        `/admin/verification-documents/${encodeURIComponent(String(profileDocumentId))}/history`,
      transformResponse: normalizeReviewHistoryResponse,
      providesTags: ["Review"]
    }),
    getAdminWorkerVerificationEvidence: builder.query<WorkerVerificationEvidence, number>({
      query: (workerProfileId) =>
        `/admin/verifications/workers/${encodeURIComponent(String(workerProfileId))}/evidence`,
      transformResponse: normalizeWorkerVerificationEvidence,
      providesTags: ["Verification", "Worker", "Review"]
    }),
    reviewVerification: builder.mutation<VerificationReviewResult, VerificationReviewRequest>({
      query: ({ verificationId, decision, reason, notes, expiresAt }) => ({
        url: `/admin/verifications/${encodeURIComponent(String(verificationId))}/review`,
        method: "PUT",
        body: { decision, reason, notes, expiresAt }
      }),
      transformResponse: normalizeReviewResult,
      invalidatesTags: ["Verification", "Document", "Review"]
    }),
    reconcileVerification: builder.mutation<
      AdminVerificationOperationResult,
      AdminVerificationOperationRequest
    >({
      query: ({ verificationId }) => ({
        url: `/admin/verifications/${encodeURIComponent(String(verificationId))}/reconcile`,
        method: "POST"
      }),
      transformResponse: normalizeVerificationOperationResult,
      invalidatesTags: ["Verification", "VerificationHistory", "Document", "Review"]
    }),
    retryVerification: builder.mutation<
      AdminVerificationOperationResult,
      AdminVerificationOperationRequest
    >({
      query: ({ verificationId }) => ({
        url: `/admin/verifications/${encodeURIComponent(String(verificationId))}/retry`,
        method: "POST"
      }),
      transformResponse: normalizeVerificationOperationResult,
      invalidatesTags: ["Verification", "VerificationHistory", "Document", "Review"]
    }),
    restartVerification: builder.mutation<
      AdminVerificationOperationResult,
      AdminVerificationRestartRequest
    >({
      query: ({ verificationId, reason }) => ({
        url: `/admin/verifications/${encodeURIComponent(String(verificationId))}/restart`,
        method: "POST",
        body: { reason }
      }),
      transformResponse: normalizeVerificationOperationResult,
      invalidatesTags: ["Verification", "VerificationHistory", "Document", "Review"]
    }),
    getVerificationTransactions: builder.query<AdminVerificationTransaction[], number>({
      query: (verificationId) =>
        `/admin/verifications/${encodeURIComponent(String(verificationId))}/transactions`,
      transformResponse: normalizeVerificationTransactions,
      providesTags: (_result, _error, verificationId) => [
        "VerificationHistory",
        { type: "VerificationHistory" as const, id: verificationId }
      ]
    }),
    getPaymentRetries: builder.query<AdminPaymentRetriesResponse, AdminPaymentRetryFilters>({
      query: (params) => ({
        url: "/payments/retries",
        params
      }),
      transformResponse: normalizePaymentRetriesResponse,
      providesTags: ["Payment"]
    }),
    retryAdminPayment: builder.mutation<AdminPaymentRetryItem, string>({
      query: (paymentReference) => ({
        url: `/payments/${encodeURIComponent(paymentReference)}/retry`,
        method: "POST"
      }),
      transformResponse: (response: ApiResponse<AdminPaymentRetryItem> | AdminPaymentRetryItem) =>
        normalizePaymentRetryItem(unwrapApiResponse(response)),
      invalidatesTags: ["Payment"]
    }),
    getAdminUsers: builder.query<AdminUsersResponse, AdminUsersFilters>({
      query: (params) => ({
        url: "/admin/users",
        params
      }),
      transformResponse: normalizeAdminUsersResponse,
      providesTags: ["AuthUser"]
    }),
    createAdminUser: builder.mutation<AdminAccessRecord, CreateAdminUserRequest>({
      query: (body) => ({
        url: "/admin/users",
        method: "POST",
        body
      }),
      transformResponse: (response: ApiResponse<AdminAccessRecord> | AdminAccessRecord) =>
        normalizeAdminAccessRecord(unwrapApiResponse(response)),
      invalidatesTags: ["AuthUser"]
    }),
    updateAdminUser: builder.mutation<AdminAccessRecord, UpdateAdminUserRequest>({
      query: ({ adminAccessId, role }) => ({
        url: `/admin/users/${encodeURIComponent(String(adminAccessId))}`,
        method: "PUT",
        body: { role }
      }),
      transformResponse: (response: ApiResponse<AdminAccessRecord> | AdminAccessRecord) =>
        normalizeAdminAccessRecord(unwrapApiResponse(response)),
      invalidatesTags: ["AuthUser"]
    }),
    revokeAdminUser: builder.mutation<AdminAccessRecord, RevokeAdminUserRequest>({
      query: ({ adminAccessId, reason }) => ({
        url: `/admin/users/${encodeURIComponent(String(adminAccessId))}/revoke`,
        method: "POST",
        body: { reason }
      }),
      transformResponse: (response: ApiResponse<AdminAccessRecord> | AdminAccessRecord) =>
        normalizeAdminAccessRecord(unwrapApiResponse(response)),
      invalidatesTags: ["AuthUser"]
    }),
    recalculateProfileOccupationDemandScore: builder.mutation<
      DemandScoreRecalculationResult,
      number
    >({
      query: (profileOccupationId) => ({
        url: `/demand-scores/profile-occupations/${encodeURIComponent(String(profileOccupationId))}/recalculate`,
        method: "POST"
      }),
      transformResponse: normalizeDemandScoreResult,
      invalidatesTags: ["Worker", "Review"]
    }),
    recalculateProfileDemandScores: builder.mutation<DemandScoreRecalculationResult, number>({
      query: (profileId) => ({
        url: `/demand-scores/profiles/${encodeURIComponent(String(profileId))}/recalculate`,
        method: "POST"
      }),
      transformResponse: normalizeDemandScoreResult,
      invalidatesTags: ["Worker", "Review"]
    }),
    recalculateAllDemandScores: builder.mutation<DemandScoreRecalculationResult, void>({
      query: () => ({
        url: "/demand-scores/recalculate",
        method: "POST"
      }),
      transformResponse: normalizeDemandScoreResult,
      invalidatesTags: ["Worker", "Review"]
    }),
    getProfileOccupationDemandScoreHistory: builder.query<DemandScoreHistoryItem[], number>({
      query: (profileOccupationId) =>
        `/demand-scores/profile-occupations/${encodeURIComponent(String(profileOccupationId))}/history`,
      transformResponse: normalizeDemandScoreHistoryResponse,
      providesTags: ["Review"]
    }),
    searchDemandScores: builder.query<DemandScoreSearchResponse, DemandScoreSearchFilters>({
      query: (params) => ({
        url: "/demand-scores/search",
        params
      }),
      transformResponse: normalizeDemandScoreSearchResponse,
      providesTags: ["Worker", "Review"]
    }),
    getPlatformUsers: builder.query<PlatformUsersData, void>({
      query: () => "/admin/platform-users",
      transformResponse: normalizePlatformUsersResponse,
      providesTags: ["AuthUser"]
    })
  })
});

export const {
  useGetVerificationDocumentsQuery,
  useGetVerificationDocumentReviewQuery,
  useReviewVerificationDocumentMutation,
  useGetVerificationDocumentHistoryQuery,
  useGetAdminWorkerVerificationEvidenceQuery,
  useReviewVerificationMutation,
  useReconcileVerificationMutation,
  useRetryVerificationMutation,
  useRestartVerificationMutation,
  useGetVerificationTransactionsQuery,
  useGetPaymentRetriesQuery,
  useRetryAdminPaymentMutation,
  useGetAdminUsersQuery,
  useCreateAdminUserMutation,
  useUpdateAdminUserMutation,
  useRevokeAdminUserMutation,
  useRecalculateProfileOccupationDemandScoreMutation,
  useRecalculateProfileDemandScoresMutation,
  useRecalculateAllDemandScoresMutation,
  useGetProfileOccupationDemandScoreHistoryQuery,
  useSearchDemandScoresQuery,
  useGetPlatformUsersQuery
} = adminApi;
