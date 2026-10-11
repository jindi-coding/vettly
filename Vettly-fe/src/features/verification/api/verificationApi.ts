import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type {
  OccupationRequirement,
  WorkerRequirementsResponse
} from "@/features/workers/types/requirements.types";
import type {
  AdminVerificationReviewRequest,
  IdentityVerificationStartRequest,
  IdentityVerificationStartResponse,
  TrustIndicator,
  UploadSelfieResponse,
  VerificationCheckSummary,
  VerifyWorkerIdentityRequest,
  VerifyWorkerIdentityResponse,
  VerifyWorkerSelfieRequest,
  VerifyWorkerSelfieResponse,
  VerificationAuditEvent,
  VerificationBackendRequest,
  VerificationBackendResponse,
  VerificationCheckConfiguration,
  CreateVerificationCheckConfigurationRequest,
  UpdateVerificationCheckConfigurationRequest,
  VerificationConsentRequest,
  VerificationQueueFilters,
  VerificationQueueItem,
  VerificationQueueResponse,
  VerificationRequirement,
  VerificationSummary,
  WorkerVerificationSummary
} from "@/features/verification/types/verification.types";

function unwrapApiResponse<TValue>(response: ApiResponse<TValue> | TValue) {
  return response && typeof response === "object" && "data" in response
    ? (response as ApiResponse<TValue>).data
    : (response as TValue);
}

function humanizeValue(value: unknown) {
  if (value === null || value === undefined || value === "") {
    return "Not started";
  }

  return String(value)
    .replace(/([a-z])([A-Z])/g, "$1 $2")
    .replace(/[_-]/g, " ")
    .toLowerCase()
    .replace(/^\w/, (letter) => letter.toUpperCase());
}

function normalizeRequirement(raw: Record<string, unknown>, index = 0): VerificationRequirement {
  const status = String(
    raw.status ??
      raw.Status ??
      raw.verificationStatus ??
      raw.VerificationStatus ??
      ((raw.isCompleted ?? raw.IsCompleted) ? "Verified" : "NotStarted")
  );
  const isCompleted = ["verified", "approved", "complete", "completed"].includes(
    status.toLowerCase()
  );
  const isMandatory = Boolean(
    raw.isMandatory ?? raw.IsMandatory ?? raw.isRequired ?? raw.IsRequired ?? false
  );
  const level = String(
    raw.level ??
      raw.Level ??
      raw.requirementLevel ??
      raw.RequirementLevel ??
      (isMandatory ? "Required" : "Optional")
  );

  return {
    id: Number(raw.id ?? raw.Id ?? index) || undefined,
    code: String(
      raw.code ??
        raw.Code ??
        raw.requirementCode ??
        raw.RequirementCode ??
        raw.documentType ??
        raw.DocumentType ??
        `requirement-${index}`
    ),
    name: String(
      raw.name ??
        raw.Name ??
        raw.requirementName ??
        raw.RequirementName ??
        humanizeValue(raw.documentType ?? raw.DocumentType ?? "Requirement")
    ),
    description: (raw.description ?? raw.Description) as string | null | undefined,
    level,
    status,
    isMandatory,
    isCompleted,
    isMissing: Boolean(raw.isMissing ?? raw.IsMissing ?? (!isCompleted && isMandatory)),
    actionHref: (raw.actionHref ?? raw.ActionHref) as string | undefined,
    actionLabel: (raw.actionLabel ?? raw.ActionLabel) as string | undefined,
    actionMethod: (raw.actionMethod ?? raw.ActionMethod) as string | undefined,
    actionEndpoint: (raw.actionEndpoint ?? raw.ActionEndpoint) as string | undefined,
    actionPayload: (raw.actionPayload ?? raw.ActionPayload) as
      | Record<string, unknown>
      | null
      | undefined,
    rejectionReason: (raw.rejectionReason ?? raw.RejectionReason) as string | null | undefined
  };
}

function indicator(
  key: string,
  label: string,
  status: unknown,
  description?: string
): TrustIndicator {
  return {
    key,
    label,
    status: String(status ?? "NotStarted"),
    description
  };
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

function normalizeCheckStatus(status: unknown): string | undefined {
  if (status === null || status === undefined || status === "") return undefined;
  return String(status);
}

function normalizeCheckSummary(raw: Record<string, unknown>, index = 0): VerificationCheckSummary {
  const checkType = String(
    raw.checkType ?? raw.CheckType ?? raw.key ?? raw.Key ?? raw.type ?? raw.Type ?? `check-${index}`
  );
  const normalized = checkType
    .replace(/([a-z])([A-Z])/g, "$1-$2")
    .replace(/[_\s]+/g, "-")
    .toLowerCase();
  const retryValue = raw.retryAllowed ?? raw.RetryAllowed ?? raw.canRetry ?? raw.CanRetry;
  let key = normalized;
  if (normalized.includes("alive") || normalized.includes("death")) key = "alive-death";
  else if (normalized.includes("liveness")) key = "passive-liveness";
  else if (normalized.includes("passport") && normalized.includes("ocr")) key = "passport-ocr";
  else if (normalized.includes("passport")) key = "passport";
  else if (normalized.includes("cipc") || normalized.includes("company-match"))
    key = "company-cipc";
  else if (normalized.includes("company") && normalized.includes("document"))
    key = "company-document";
  else if (normalized.includes("face") || normalized.includes("selfie")) key = "face-match";
  else if (
    normalized.includes("said") ||
    normalized.includes("sa-id") ||
    normalized.includes("identity")
  )
    key = "sa-id";

  return {
    key,
    label: String(raw.label ?? raw.Label ?? checkLabel(key)),
    status: String(raw.status ?? raw.Status ?? "NotStarted"),
    usedCachedResult: toBool(
      raw.usedCachedResult ?? raw.UsedCachedResult ?? raw.isCached ?? raw.IsCached
    ),
    retryAllowed: retryValue === undefined ? undefined : toBool(retryValue),
    isEnabled:
      raw.isEnabled === undefined && raw.IsEnabled === undefined
        ? undefined
        : toBool(raw.isEnabled ?? raw.IsEnabled),
    isRequired:
      raw.isRequired === undefined && raw.IsRequired === undefined
        ? undefined
        : toBool(raw.isRequired ?? raw.IsRequired),
    message: (raw.message ?? raw.Message ?? raw.failureReason ?? raw.FailureReason) as
      | string
      | null
      | undefined,
    provider: (raw.provider ?? raw.Provider ?? raw.providerType ?? raw.ProviderType) as
      | string
      | null
      | undefined,
    transactionId: (raw.transactionId ??
      raw.TransactionId ??
      raw.providerTransactionId ??
      raw.ProviderTransactionId) as string | null | undefined,
    requestId: (raw.requestId ??
      raw.RequestId ??
      raw.providerRequestId ??
      raw.ProviderRequestId ??
      raw.id ??
      raw.Id) as string | number | null | undefined,
    documentType: (raw.documentType ?? raw.DocumentType) as string | null | undefined,
    ocrSummary: (raw.ocrSummary ?? raw.OcrSummary ?? raw.ocrResult ?? raw.OcrResult) as
      | string
      | null
      | undefined,
    faceSummary: (raw.faceSummary ??
      raw.FaceSummary ??
      raw.faceMatchSummary ??
      raw.FaceMatchSummary) as string | null | undefined,
    livenessSummary: (raw.livenessSummary ?? raw.LivenessSummary) as string | null | undefined,
    rejectionReason: (raw.rejectionReason ?? raw.RejectionReason) as string | null | undefined,
    rawProviderResponse:
      raw.rawProviderResponse ??
      raw.RawProviderResponse ??
      raw.providerResponse ??
      raw.ProviderResponse
  };
}

function checkLabel(key: string) {
  if (key === "sa-id") return "ID verified";
  if (key === "alive-death") return "Alive/death status checked";
  if (key === "passive-liveness") return "Passive liveness";
  if (key === "face-match") return "Selfie matched";
  if (key === "passport") return "Passport verification";
  if (key === "passport-ocr") return "Passport OCR";
  if (key === "company-cipc") return "CIPC company match";
  if (key === "company-document") return "Company documents";
  return humanizeValue(key);
}

function checkFromRequirement(requirement: VerificationRequirement): VerificationCheckSummary {
  return {
    key: requirement.code,
    label: requirement.name,
    status: requirement.status,
    isRequired: requirement.isMandatory,
    message: requirement.description
  };
}

function normalizeNullableNumber(value: unknown) {
  if (value === null || value === undefined || value === "") return null;
  const numberValue = Number(value);
  return Number.isFinite(numberValue) ? numberValue : null;
}

function normalizeCheckConfiguration(raw: Record<string, unknown>): VerificationCheckConfiguration {
  return {
    id: Number(raw.id ?? raw.Id ?? 0),
    subjectType: String(raw.subjectType ?? raw.SubjectType ?? "EmployerCompany"),
    checkType: String(raw.checkType ?? raw.CheckType ?? ""),
    providerType: String(raw.providerType ?? raw.ProviderType ?? ""),
    providerReportType: (raw.providerReportType ?? raw.ProviderReportType) as
      | string
      | null
      | undefined,
    displayLabel: String(
      raw.displayLabel ??
        raw.DisplayLabel ??
        checkLabel(String(raw.checkType ?? raw.CheckType ?? ""))
    ),
    isEnabled: toBool(raw.isEnabled ?? raw.IsEnabled),
    isRequired: toBool(raw.isRequired ?? raw.IsRequired),
    displayOrder: Number(raw.displayOrder ?? raw.DisplayOrder ?? 0),
    freshnessDays: normalizeNullableNumber(raw.freshnessDays ?? raw.FreshnessDays),
    maxRetries: Number(raw.maxRetries ?? raw.MaxRetries ?? 0),
    cooldownSeconds: Number(raw.cooldownSeconds ?? raw.CooldownSeconds ?? 0),
    requiresCompanyDocumentsSubmitted: toBool(
      raw.requiresCompanyDocumentsSubmitted ?? raw.RequiresCompanyDocumentsSubmitted
    ),
    isBillable: toBool(raw.isBillable ?? raw.IsBillable),
    createdDate: (raw.createdDate ?? raw.CreatedDate) as string | null | undefined,
    updatedDate: (raw.updatedDate ?? raw.UpdatedDate) as string | null | undefined
  };
}

function normalizeCheckConfigurations(
  response: ApiResponse<VerificationCheckConfiguration[]> | VerificationCheckConfiguration[]
): VerificationCheckConfiguration[] {
  const payload = unwrapApiResponse(response) as unknown;
  if (!Array.isArray(payload)) return [];
  return payload.map((item) => normalizeCheckConfiguration(item as Record<string, unknown>));
}

function checkFromStatus(
  key: VerificationCheckSummary["key"],
  status: unknown
): VerificationCheckSummary | null {
  const normalizedStatus = normalizeCheckStatus(status);
  if (!normalizedStatus) return null;
  return {
    key,
    label: checkLabel(key),
    status: normalizedStatus
  };
}

function getRequestStatus(raw: Record<string, unknown>) {
  return String(raw.status ?? raw.Status ?? "");
}

function isIdentityRequest(raw: Record<string, unknown>) {
  const type = String(raw.verificationType ?? raw.VerificationType ?? "").toLowerCase();
  return type === "identity" || type === "0";
}

function getRequestTimestamp(raw: Record<string, unknown>) {
  const value =
    raw.completedAt ??
    raw.CompletedAt ??
    raw.requestedAt ??
    raw.RequestedAt ??
    raw.createdAt ??
    raw.CreatedAt;
  const timestamp = value ? new Date(String(value)).getTime() : Number.NaN;
  return Number.isNaN(timestamp) ? 0 : timestamp;
}

function getRequestId(raw: Record<string, unknown>) {
  return Number(raw.id ?? raw.Id ?? raw.verificationRequestId ?? raw.VerificationRequestId ?? 0);
}

function isVerifiedStatus(status: string) {
  return ["verified", "approved", "2"].includes(status.toLowerCase());
}

function pickIdentityStatus(requests: Array<Record<string, unknown>>) {
  const identityRequests = requests.filter(isIdentityRequest);

  if (!identityRequests.length) {
    return undefined;
  }

  const sorted = [...identityRequests].sort((a, b) => {
    const timestampDiff = getRequestTimestamp(b) - getRequestTimestamp(a);
    if (timestampDiff !== 0) return timestampDiff;

    const aVerified = isVerifiedStatus(getRequestStatus(a));
    const bVerified = isVerifiedStatus(getRequestStatus(b));
    if (aVerified !== bVerified) return bVerified ? 1 : -1;

    return getRequestId(b) - getRequestId(a);
  });

  const latest = sorted[0];
  return latest ? getRequestStatus(latest) : undefined;
}

function pickCheckTypeStatus(
  requests: Array<Record<string, unknown>>,
  checkTypeKeys: string[]
): string | undefined {
  const matched = requests.filter((r) => {
    const ct = String(r.checkType ?? r.CheckType ?? "")
      .toLowerCase()
      .replace(/[^a-z]/g, "");
    return checkTypeKeys.some((key) => ct === key);
  });
  if (!matched.length) return undefined;
  const sorted = [...matched].sort((a, b) => getRequestTimestamp(b) - getRequestTimestamp(a));
  return sorted[0] ? getRequestStatus(sorted[0]) : undefined;
}

function normalizeSummary(
  response: ApiResponse<VerificationSummary> | VerificationSummary
): VerificationSummary {
  const raw = unwrapApiResponse(response) as VerificationSummary & Record<string, unknown>;

  // GET /verifications/me returns { requests: [...] } — derive per-type statuses from the array
  const requestsRaw = (raw.requests ?? raw.Requests) as Array<Record<string, unknown>> | undefined;
  let derivedIdentityStatus: string | undefined;
  let derivedSaIdStatus: string | undefined;
  let derivedAliveDeathStatus: string | undefined;
  let derivedPassportStatus: string | undefined;
  let derivedPassportOcrStatus: string | undefined;
  let derivedLivenessStatus: string | undefined;
  let derivedFaceMatchStatus: string | undefined;
  let derivedCompanyCipcStatus: string | undefined;
  let derivedCompanyDocumentStatus: string | undefined;
  let derivedOverallStatus: string | undefined;
  if (Array.isArray(requestsRaw) && requestsRaw.length > 0) {
    const identityRequests = requestsRaw.filter(isIdentityRequest);
    derivedSaIdStatus = pickCheckTypeStatus(identityRequests, ["said", "saidentity", "saidcheck"]);
    derivedAliveDeathStatus = pickCheckTypeStatus(identityRequests, [
      "alivedeath",
      "alivedeathstatus"
    ]);
    derivedPassportStatus = pickCheckTypeStatus(requestsRaw, ["passport", "passportverification"]);
    derivedPassportOcrStatus = pickCheckTypeStatus(requestsRaw, [
      "passportocr",
      "documentocr",
      "ocr"
    ]);
    derivedLivenessStatus = pickCheckTypeStatus(requestsRaw, ["passiveliveness", "liveness"]);
    derivedFaceMatchStatus = pickCheckTypeStatus(identityRequests, [
      "facematch",
      "selfie",
      "facematchcheck"
    ]);
    derivedCompanyCipcStatus = pickCheckTypeStatus(requestsRaw, [
      "companycipc",
      "cipccompanymatch",
      "companymatch"
    ]);
    derivedCompanyDocumentStatus = pickCheckTypeStatus(requestsRaw, [
      "companydocument",
      "companydocuments"
    ]);
    // Identity status follows the SA ID check; fall back to most recent identity request
    derivedIdentityStatus = derivedSaIdStatus ?? pickIdentityStatus(requestsRaw);
    // Derive overall status as the best status across all requests
    const statusPriority = [
      "approved",
      "verified",
      "2",
      "underreview",
      "inreview",
      "inprogress",
      "1",
      "requiresmanualreview",
      "9",
      "submitted",
      "pending",
      "0"
    ];
    const allStatuses = requestsRaw.map((r) => getRequestStatus(r).toLowerCase());
    const bestStatus = statusPriority.find((p) => allStatuses.includes(p));
    derivedOverallStatus = bestStatus;
  }

  const requirementsRaw = raw.requirements ?? raw.Requirements;
  const missingRaw = raw.missingDocuments ?? raw.MissingDocuments;
  const indicatorsRaw = raw.trustIndicators ?? raw.TrustIndicators ?? [];
  const checksRaw = raw.checks ?? raw.Checks ?? raw.checkStatuses ?? raw.CheckStatuses;
  const hasServerChecks = Array.isArray(checksRaw);
  const hasServerRequirements = Array.isArray(requirementsRaw);
  const status = String(
    raw.status ??
      raw.Status ??
      raw.verificationStatus ??
      raw.VerificationStatus ??
      derivedOverallStatus ??
      "NotStarted"
  );
  const saIdStatus = ((raw.saIdStatus ?? raw.SaIdStatus ?? raw.saidStatus ?? raw.SaidStatus) ||
    derivedSaIdStatus ||
    undefined) as string | undefined;
  const aliveDeathStatus = ((raw.aliveDeathStatus ?? raw.AliveDeathStatus) ||
    derivedAliveDeathStatus ||
    undefined) as string | undefined;
  const passportStatus = ((raw.passportStatus ?? raw.PassportStatus) ||
    derivedPassportStatus ||
    undefined) as string | undefined;
  const passportOcrStatus = ((raw.passportOcrStatus ??
    raw.PassportOcrStatus ??
    raw.documentOcrStatus ??
    raw.DocumentOcrStatus) ||
    derivedPassportOcrStatus ||
    undefined) as string | undefined;
  const livenessStatus = ((raw.livenessStatus ??
    raw.LivenessStatus ??
    raw.passiveLivenessStatus ??
    raw.PassiveLivenessStatus) ||
    derivedLivenessStatus ||
    undefined) as string | undefined;
  const faceMatchStatus = ((raw.faceMatchStatus ??
    raw.FaceMatchStatus ??
    raw.selfieStatus ??
    raw.SelfieStatus) ||
    derivedFaceMatchStatus ||
    undefined) as string | undefined;
  const companyCipcStatus = ((raw.companyCipcStatus ??
    raw.CompanyCipcStatus ??
    raw.companyStatus ??
    raw.CompanyStatus) ||
    derivedCompanyCipcStatus ||
    undefined) as string | undefined;
  const companyDocumentStatus = ((raw.companyDocumentStatus ?? raw.CompanyDocumentStatus) ||
    derivedCompanyDocumentStatus ||
    undefined) as string | undefined;

  const requirements = hasServerRequirements
    ? requirementsRaw.map((item, index) =>
        normalizeRequirement(item as Record<string, unknown>, index)
      )
    : [];
  const missingDocuments = Array.isArray(missingRaw)
    ? missingRaw.map((item, index) => normalizeRequirement(item as Record<string, unknown>, index))
    : requirements.filter((requirement) => requirement.isMissing);
  const trustIndicators =
    Array.isArray(indicatorsRaw) && indicatorsRaw.length
      ? indicatorsRaw.map((item, index) => {
          const rawItem = item as Record<string, unknown>;
          return indicator(
            String(rawItem.key ?? rawItem.Key ?? `indicator-${index}`),
            String(rawItem.label ?? rawItem.Label ?? "Verification badge"),
            rawItem.status ?? rawItem.Status,
            (rawItem.description ?? rawItem.Description) as string | undefined
          );
        })
      : [
          indicator(
            "identity",
            "Identity verified",
            raw.identityStatus ?? raw.IdentityStatus ?? status
          ),
          indicator(
            "documents",
            "Documents verified",
            raw.documentStatus ?? raw.DocumentStatus ?? status
          ),
          indicator(
            "certifications",
            "Certification verified",
            raw.certificationStatus ?? raw.CertificationStatus
          ),
          indicator("vehicle", "Vehicle verified", raw.vehicleStatus ?? raw.VehicleStatus),
          indicator("company", "Company verified", raw.companyStatus ?? raw.CompanyStatus)
        ].filter((item) => item.status !== "NotStarted");
  const checks = hasServerChecks
    ? checksRaw
        .map((item, index) => normalizeCheckSummary(item as Record<string, unknown>, index))
        .filter((check) => check.isEnabled !== false)
    : hasServerRequirements
      ? requirements.map(checkFromRequirement)
      : [
          checkFromStatus(
            "sa-id",
            saIdStatus ?? raw.identityStatus ?? raw.IdentityStatus ?? derivedIdentityStatus
          ),
          checkFromStatus("alive-death", aliveDeathStatus),
          checkFromStatus("passport", passportStatus),
          checkFromStatus("passport-ocr", passportOcrStatus),
          checkFromStatus("passive-liveness", livenessStatus),
          checkFromStatus("face-match", faceMatchStatus)
        ].filter((item): item is VerificationCheckSummary => Boolean(item));

  return {
    subjectType: String(raw.subjectType ?? raw.SubjectType ?? "Worker"),
    subjectId: (raw.subjectId ?? raw.SubjectId) as string | number | undefined,
    status,
    identityStatus: ((raw.identityStatus ?? raw.IdentityStatus ?? derivedIdentityStatus) ||
      undefined) as string | undefined,
    saIdStatus,
    aliveDeathStatus,
    livenessStatus,
    selfieStatus: faceMatchStatus,
    faceMatchStatus,
    passportStatus,
    passportOcrStatus,
    documentStatus: (raw.documentStatus ?? raw.DocumentStatus) as string | undefined,
    companyDocumentStatus,
    certificationStatus: (raw.certificationStatus ?? raw.CertificationStatus) as string | undefined,
    vehicleStatus: (raw.vehicleStatus ?? raw.VehicleStatus) as string | undefined,
    companyStatus: companyCipcStatus,
    companyCipcStatus,
    consentRequired: Boolean(raw.consentRequired ?? raw.ConsentRequired ?? false),
    consentAcceptedAt: (raw.consentAcceptedAt ?? raw.ConsentAcceptedAt) as
      | string
      | null
      | undefined,
    progressPercent: Number(
      raw.progressPercent ??
        raw.ProgressPercent ??
        raw.trustProfileProgress ??
        raw.TrustProfileProgress ??
        0
    ),
    nextAction: (raw.nextAction ?? raw.NextAction) as string | null | undefined,
    requirements,
    missingDocuments,
    rejectionReason: (raw.rejectionReason ?? raw.RejectionReason) as string | null | undefined,
    updatedAt: (raw.updatedAt ?? raw.UpdatedAt) as string | null | undefined,
    trustIndicators,
    checks,
    hasServerChecks,
    hasServerRequirements
  };
}

function normalizeIdentityStart(
  response: ApiResponse<IdentityVerificationStartResponse> | IdentityVerificationStartResponse
): IdentityVerificationStartResponse {
  const raw = unwrapApiResponse(response) as IdentityVerificationStartResponse &
    Record<string, unknown>;
  return {
    verificationId: (raw.verificationId ?? raw.VerificationId) as string | undefined,
    status: String(raw.status ?? raw.Status ?? "Pending"),
    redirectUrl: (raw.redirectUrl ?? raw.RedirectUrl ?? raw.url ?? raw.Url) as
      | string
      | null
      | undefined,
    requiresSelfie: Boolean(raw.requiresSelfie ?? raw.RequiresSelfie ?? false),
    message: (raw.message ?? raw.Message) as string | null | undefined
  };
}

function normalizeUploadSelfieResponse(
  response: ApiResponse<UploadSelfieResponse> | UploadSelfieResponse
): UploadSelfieResponse {
  const raw = unwrapApiResponse(response) as UploadSelfieResponse & Record<string, unknown>;
  return {
    selfieReference: String(raw.selfieReference ?? raw.SelfieReference ?? ""),
    selfieImageDataUrl: (raw.selfieImageDataUrl ?? raw.SelfieImageDataUrl) as string | undefined
  };
}

function normalizeWorkerIdentityResponse(
  response: ApiResponse<VerifyWorkerIdentityResponse> | VerifyWorkerIdentityResponse
): VerifyWorkerIdentityResponse {
  const raw = unwrapApiResponse(response) as VerifyWorkerIdentityResponse & Record<string, unknown>;
  const retryValue = raw.retryAllowed ?? raw.RetryAllowed ?? raw.canRetry ?? raw.CanRetry;
  return {
    verificationRequestId: Number(raw.verificationRequestId ?? raw.VerificationRequestId ?? 0),
    status: String(raw.status ?? raw.Status ?? "Processing"),
    message: (raw.message ?? raw.Message) as string | null | undefined,
    saIdStatus: (raw.saIdStatus ?? raw.SaIdStatus ?? raw.saidStatus ?? raw.SaidStatus) as
      | string
      | null
      | undefined,
    aliveDeathStatus: (raw.aliveDeathStatus ?? raw.AliveDeathStatus) as string | null | undefined,
    lifeStatus: (raw.lifeStatus ?? raw.LifeStatus) as string | null | undefined,
    deceasedDate: (raw.deceasedDate ?? raw.DeceasedDate) as string | null | undefined,
    faceMatchStatus: (raw.faceMatchStatus ??
      raw.FaceMatchStatus ??
      raw.selfieStatus ??
      raw.SelfieStatus) as string | null | undefined,
    usedCachedSaIdResult: toBool(raw.usedCachedSaIdResult ?? raw.UsedCachedSaIdResult),
    usedCachedAliveDeathResult: toBool(
      raw.usedCachedAliveDeathResult ?? raw.UsedCachedAliveDeathResult
    ),
    usedCachedFaceMatchResult: toBool(
      raw.usedCachedFaceMatchResult ?? raw.UsedCachedFaceMatchResult
    ),
    retryAllowed: retryValue === undefined ? undefined : toBool(retryValue),
    nextAction: (raw.nextAction ?? raw.NextAction) as string | null | undefined
  };
}

function normalizeWorkerSelfieResponse(
  response: ApiResponse<VerifyWorkerSelfieResponse> | VerifyWorkerSelfieResponse
): VerifyWorkerSelfieResponse {
  const raw = unwrapApiResponse(response) as VerifyWorkerSelfieResponse & Record<string, unknown>;
  return {
    verificationRequestId: Number(raw.verificationRequestId ?? raw.VerificationRequestId ?? 0),
    status: String(raw.status ?? raw.Status ?? "Processing"),
    message: (raw.message ?? raw.Message) as string | null | undefined,
    usedCachedResult: toBool(raw.usedCachedResult ?? raw.UsedCachedResult)
  };
}

function normalizeWorkerCheckStatus(raw: Record<string, unknown> | undefined) {
  return {
    status: String(raw?.status ?? raw?.Status ?? "NotStarted"),
    verifiedAt: (raw?.verifiedAt ?? raw?.VerifiedAt) as string | null | undefined
  };
}

function normalizeWorkerVerificationSummary(
  response: ApiResponse<WorkerVerificationSummary> | WorkerVerificationSummary
): WorkerVerificationSummary {
  const raw = unwrapApiResponse(response) as WorkerVerificationSummary & Record<string, unknown>;
  const identityRaw = (raw.identity ?? raw.Identity) as Record<string, unknown> | undefined;
  const aliveRaw = (raw.aliveStatus ?? raw.AliveStatus) as Record<string, unknown> | undefined;
  const selfieRaw = (raw.selfie ?? raw.Selfie) as Record<string, unknown> | undefined;
  return {
    profileId: Number(raw.profileId ?? raw.ProfileId ?? 0),
    identity: normalizeWorkerCheckStatus(identityRaw),
    aliveStatus: {
      status: String(aliveRaw?.status ?? aliveRaw?.Status ?? "NotStarted"),
      result: (aliveRaw?.result ?? aliveRaw?.Result) as string | null | undefined,
      checkedAt: (aliveRaw?.checkedAt ?? aliveRaw?.CheckedAt) as string | null | undefined
    },
    selfie: normalizeWorkerCheckStatus(selfieRaw),
    overallStatus: String(raw.overallStatus ?? raw.OverallStatus ?? "NotStarted")
  };
}

function normalizeBackendVerificationResponse(
  response: ApiResponse<VerificationBackendResponse> | VerificationBackendResponse
): VerificationBackendResponse {
  const raw = unwrapApiResponse(response) as VerificationBackendResponse & Record<string, unknown>;
  const checks = raw.checks ?? raw.Checks ?? [];
  return {
    verificationRequestId:
      Number(raw.verificationRequestId ?? raw.VerificationRequestId ?? raw.id ?? raw.Id ?? 0) ||
      undefined,
    status: String(raw.status ?? raw.Status ?? "Processing"),
    message: (raw.message ?? raw.Message) as string | null | undefined,
    provider: (raw.provider ?? raw.Provider ?? raw.providerType ?? raw.ProviderType) as
      | string
      | null
      | undefined,
    transactionId: (raw.transactionId ??
      raw.TransactionId ??
      raw.providerTransactionId ??
      raw.ProviderTransactionId) as string | null | undefined,
    requestId: (raw.requestId ??
      raw.RequestId ??
      raw.providerRequestId ??
      raw.ProviderRequestId) as string | number | null | undefined,
    checks: Array.isArray(checks)
      ? checks.map((item, index) => normalizeCheckSummary(item as Record<string, unknown>, index))
      : []
  };
}

function normalizeQueueItem(raw: Record<string, unknown>): VerificationQueueItem {
  const firstName = String(raw.firstName ?? raw.FirstName ?? "");
  const lastName = String(raw.lastName ?? raw.LastName ?? "");
  return {
    id: Number(raw.id ?? raw.Id ?? raw.verificationId ?? raw.VerificationId ?? 0),
    subjectId: (raw.subjectId ?? raw.SubjectId ?? raw.workerProfileId ?? raw.WorkerProfileId) as
      | number
      | string
      | undefined,
    subjectType: humanizeValue(raw.subjectType ?? raw.SubjectType ?? "Worker"),
    subjectName: String(
      (raw.subjectName ??
        raw.SubjectName ??
        raw.workerName ??
        raw.WorkerName ??
        [firstName, lastName].filter(Boolean).join(" ")) ||
        "Profile"
    ),
    status: humanizeValue(raw.status ?? raw.Status ?? "Pending"),
    submittedAt: (raw.submittedAt ?? raw.SubmittedAt ?? raw.createdAt ?? raw.CreatedAt) as
      | string
      | null
      | undefined,
    nextReviewType: (raw.nextReviewType ?? raw.NextReviewType) as string | null | undefined,
    missingCount: Number(raw.missingCount ?? raw.MissingCount ?? 0)
  };
}

function normalizeQueueResponse(
  response:
    | ApiResponse<VerificationQueueResponse>
    | VerificationQueueResponse
    | VerificationQueueItem[]
): VerificationQueueResponse {
  const payload = unwrapApiResponse(response);

  if (Array.isArray(payload)) {
    return {
      data: payload.map((item) => normalizeQueueItem(item as unknown as Record<string, unknown>)),
      page: 1,
      pageSize: payload.length,
      total: payload.length
    };
  }

  const raw = payload as VerificationQueueResponse & Record<string, unknown>;
  const data = raw.data ?? raw.Data ?? raw.items ?? raw.Items ?? [];
  return {
    data: Array.isArray(data)
      ? data.map((item) => normalizeQueueItem(item as Record<string, unknown>))
      : [],
    page: Number(raw.page ?? raw.Page ?? 1),
    pageSize: Number(raw.pageSize ?? raw.PageSize ?? 20),
    total: Number(raw.total ?? raw.Total ?? raw.totalCount ?? raw.TotalCount ?? 0)
  };
}

function normalizeAuditEvents(
  response: ApiResponse<VerificationAuditEvent[]> | VerificationAuditEvent[]
): VerificationAuditEvent[] {
  const list = unwrapApiResponse(response) as unknown[];
  if (!Array.isArray(list)) return [];
  return list.map((item, index) => {
    const raw = item as Record<string, unknown>;
    return {
      id: (raw.id ?? raw.Id ?? index) as number | string,
      status: humanizeValue(raw.status ?? raw.Status ?? "Pending"),
      label: String(raw.label ?? raw.Label ?? raw.eventName ?? raw.EventName ?? "Review event"),
      description: (raw.description ?? raw.Description ?? raw.notes ?? raw.Notes) as
        | string
        | null
        | undefined,
      actorName: (raw.actorName ?? raw.ActorName ?? raw.reviewerName ?? raw.ReviewerName) as
        | string
        | null
        | undefined,
      createdAt: String(
        raw.createdAt ??
          raw.CreatedAt ??
          raw.reviewedAt ??
          raw.ReviewedAt ??
          new Date().toISOString()
      )
    };
  });
}

function normalizeOccupationRequirements(
  response: ApiResponse<OccupationRequirement[]> | OccupationRequirement[]
): OccupationRequirement[] {
  const list = unwrapApiResponse(response) as unknown[];
  if (!Array.isArray(list)) return [];
  return list as OccupationRequirement[];
}

export const verificationApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    acceptVerificationConsent: builder.mutation<void, VerificationConsentRequest>({
      query: (body) => ({
        url: "/verifications/consent",
        method: "POST",
        body
      }),
      invalidatesTags: ["Verification"]
    }),
    startIdentityVerification: builder.mutation<
      IdentityVerificationStartResponse,
      IdentityVerificationStartRequest
    >({
      query: (body) => ({
        url: "/verifications/identity/start",
        method: "POST",
        body
      }),
      transformResponse: normalizeIdentityStart,
      invalidatesTags: ["Verification"]
    }),
    uploadSelfie: builder.mutation<UploadSelfieResponse, FormData>({
      query: (body) => ({
        url: "/verifications/selfie",
        method: "POST",
        body
      }),
      transformResponse: normalizeUploadSelfieResponse
    }),
    verifyWorkerIdentity: builder.mutation<
      VerifyWorkerIdentityResponse,
      VerifyWorkerIdentityRequest
    >({
      query: (body) => {
        if (body.subjectId && body.subjectType) {
          return {
            url: "/verifications/identity",
            method: "POST",
            body: {
              subjectType: body.subjectType,
              subjectId: body.subjectId,
              idNumber: body.idNumber
            }
          };
        }

        return {
          url: "/worker-verifications/identity",
          method: "POST",
          body
        };
      },
      transformResponse: normalizeWorkerIdentityResponse,
      invalidatesTags: ["Verification", "Worker", "Employer"]
    }),
    verifyWorkerSelfie: builder.mutation<VerifyWorkerSelfieResponse, VerifyWorkerSelfieRequest>({
      query: (body) => {
        if (body.subjectId && body.subjectType) {
          return {
            url: "/verifications/verifynow/selfie",
            method: "POST",
            body: {
              subjectType: body.subjectType,
              subjectId: body.subjectId,
              selfieBase64: body.selfieBase64
            }
          };
        }

        return {
          url: "/worker-verifications/selfie",
          method: "POST",
          body: {
            profileId: body.profileId,
            selfieBase64: body.selfieBase64
          }
        };
      },
      transformResponse: normalizeWorkerSelfieResponse,
      invalidatesTags: ["Verification", "Worker", "Employer"]
    }),
    getWorkerVerificationSummary: builder.query<WorkerVerificationSummary, number>({
      query: (workerId) => `/worker-verifications/${encodeURIComponent(String(workerId))}`,
      transformResponse: normalizeWorkerVerificationSummary,
      providesTags: ["Verification"]
    }),
    verifyNowDocumentOcr: builder.mutation<VerificationBackendResponse, VerificationBackendRequest>(
      {
        query: (body) => ({ url: "/verifications/verifynow/document-ocr", method: "POST", body }),
        transformResponse: normalizeBackendVerificationResponse,
        invalidatesTags: ["Verification"]
      }
    ),
    verifyNowPassport: builder.mutation<VerificationBackendResponse, VerificationBackendRequest>({
      query: (body) => ({ url: "/verifications/verifynow/passport", method: "POST", body }),
      transformResponse: normalizeBackendVerificationResponse,
      invalidatesTags: ["Verification"]
    }),
    verifyNowCompany: builder.mutation<VerificationBackendResponse, VerificationBackendRequest>({
      query: (body) => ({ url: "/verifications/verifynow/company", method: "POST", body }),
      transformResponse: normalizeBackendVerificationResponse,
      invalidatesTags: ["Verification", "Employer"]
    }),
    verifyNowVehicle: builder.mutation<VerificationBackendResponse, VerificationBackendRequest>({
      query: (body) => ({ url: "/verifications/verifynow/vehicle", method: "POST", body }),
      transformResponse: normalizeBackendVerificationResponse,
      invalidatesTags: ["Verification", "Employer"]
    }),
    verifyNowBankAccount: builder.mutation<VerificationBackendResponse, VerificationBackendRequest>(
      {
        query: (body) => ({ url: "/verifications/verifynow/bank-account", method: "POST", body }),
        transformResponse: normalizeBackendVerificationResponse,
        invalidatesTags: ["Verification"]
      }
    ),
    verifyNowAmlScreening: builder.mutation<
      VerificationBackendResponse,
      VerificationBackendRequest
    >({
      query: (body) => ({ url: "/verifications/verifynow/aml-screening", method: "POST", body }),
      transformResponse: normalizeBackendVerificationResponse,
      invalidatesTags: ["Verification"]
    }),
    getVerificationStatus: builder.query<VerificationSummary, void>({
      query: () => "/verifications/status",
      transformResponse: normalizeSummary,
      providesTags: ["Verification"]
    }),
    getMyVerificationSummary: builder.query<
      VerificationSummary,
      { subjectType?: "Worker" | "Employer" | string } | void
    >({
      query: (args) => ({
        url: "/verifications/me",
        params: args?.subjectType ? { subjectType: args.subjectType } : undefined
      }),
      transformResponse: normalizeSummary,
      providesTags: ["Verification"]
    }),
    getWorkerVerificationRequirements: builder.query<WorkerRequirementsResponse, void>({
      query: () => "/workers/me/requirements",
      providesTags: ["Requirement", "Verification"]
    }),
    getOccupationVerificationRequirementsByCategory: builder.query<OccupationRequirement[], number>(
      {
        query: (categoryId) =>
          `/occupation-verification-requirements/category/${encodeURIComponent(String(categoryId))}`,
        transformResponse: normalizeOccupationRequirements,
        providesTags: ["Requirement"]
      }
    ),
    getOccupationVerificationRequirementsByOccupation: builder.query<
      OccupationRequirement[],
      number
    >({
      query: (occupationId) =>
        `/occupation-verification-requirements/occupation/${encodeURIComponent(String(occupationId))}`,
      transformResponse: normalizeOccupationRequirements,
      providesTags: ["Requirement"]
    }),
    getAdminVerificationCheckConfigurations: builder.query<
      VerificationCheckConfiguration[],
      { subjectType?: string } | void
    >({
      query: (args) => ({
        url: "/admin/verification-check-configurations",
        params: args?.subjectType ? { subjectType: args.subjectType } : undefined
      }),
      transformResponse: normalizeCheckConfigurations,
      providesTags: (result) =>
        result
          ? [
              { type: "VerificationCheckConfiguration" as const, id: "LIST" },
              ...result.map((config) => ({
                type: "VerificationCheckConfiguration" as const,
                id: config.id
              }))
            ]
          : [{ type: "VerificationCheckConfiguration" as const, id: "LIST" }]
    }),
    createAdminVerificationCheckConfiguration: builder.mutation<
      VerificationCheckConfiguration,
      CreateVerificationCheckConfigurationRequest
    >({
      query: (body) => ({
        url: "/admin/verification-check-configurations",
        method: "POST",
        body
      }),
      transformResponse: (
        response: ApiResponse<VerificationCheckConfiguration> | VerificationCheckConfiguration
      ) => normalizeCheckConfiguration(unwrapApiResponse(response) as Record<string, unknown>),
      invalidatesTags: ["VerificationCheckConfiguration", "Verification"]
    }),
    updateAdminVerificationCheckConfiguration: builder.mutation<
      VerificationCheckConfiguration,
      { id: number; body: UpdateVerificationCheckConfigurationRequest }
    >({
      query: ({ id, body }) => ({
        url: `/admin/verification-check-configurations/${encodeURIComponent(String(id))}`,
        method: "PUT",
        body
      }),
      transformResponse: (
        response: ApiResponse<VerificationCheckConfiguration> | VerificationCheckConfiguration
      ) => normalizeCheckConfiguration(unwrapApiResponse(response) as Record<string, unknown>),
      invalidatesTags: (_result, _error, { id }) => [
        { type: "VerificationCheckConfiguration" as const, id },
        { type: "VerificationCheckConfiguration" as const, id: "LIST" },
        "Verification"
      ]
    }),
    deleteAdminVerificationCheckConfiguration: builder.mutation<void, number>({
      query: (id) => ({
        url: `/admin/verification-check-configurations/${encodeURIComponent(String(id))}`,
        method: "DELETE"
      }),
      invalidatesTags: (_result, _error, id) => [
        { type: "VerificationCheckConfiguration" as const, id },
        { type: "VerificationCheckConfiguration" as const, id: "LIST" },
        "Verification"
      ]
    }),
    getVerificationAuditTimeline: builder.query<VerificationAuditEvent[], void>({
      query: () => "/verifications/status",
      transformResponse: normalizeAuditEvents,
      providesTags: ["Verification", "Review"]
    }),
    getAdminVerificationQueue: builder.query<VerificationQueueResponse, VerificationQueueFilters>({
      query: (params) => ({
        url: "/admin/verifications",
        params
      }),
      transformResponse: normalizeQueueResponse,
      providesTags: ["Verification", "Review"]
    }),
    reviewAdminVerification: builder.mutation<void, AdminVerificationReviewRequest>({
      query: ({ verificationId, decision, notes, rejectionReason, expiresAt }) => ({
        url: `/admin/verifications/${encodeURIComponent(String(verificationId))}/review`,
        method: "PUT",
        body: { decision, notes, rejectionReason, expiresAt }
      }),
      invalidatesTags: ["Verification", "Document", "Review"]
    })
  })
});

export const {
  useAcceptVerificationConsentMutation,
  useStartIdentityVerificationMutation,
  useUploadSelfieMutation,
  useVerifyWorkerIdentityMutation,
  useVerifyWorkerSelfieMutation,
  useGetWorkerVerificationSummaryQuery,
  useVerifyNowDocumentOcrMutation,
  useVerifyNowPassportMutation,
  useVerifyNowCompanyMutation,
  useVerifyNowVehicleMutation,
  useVerifyNowBankAccountMutation,
  useVerifyNowAmlScreeningMutation,
  useGetVerificationStatusQuery,
  useGetMyVerificationSummaryQuery,
  useGetWorkerVerificationRequirementsQuery,
  useGetOccupationVerificationRequirementsByCategoryQuery,
  useGetOccupationVerificationRequirementsByOccupationQuery,
  useGetAdminVerificationCheckConfigurationsQuery,
  useCreateAdminVerificationCheckConfigurationMutation,
  useUpdateAdminVerificationCheckConfigurationMutation,
  useDeleteAdminVerificationCheckConfigurationMutation,
  useGetVerificationAuditTimelineQuery,
  useGetAdminVerificationQueueQuery,
  useReviewAdminVerificationMutation
} = verificationApi;
