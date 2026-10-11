import { baseApi } from "@/services/api/baseApi";
import { SOUTH_AFRICA_COUNTRY_ID } from "@/features/workers/schemas/worker.schema";
import type { ApiResponse } from "@/types/api";
import type {
  CreateVerificationPaymentRequest,
  CountryLookup,
  DocumentRequirementLookup,
  OccupationCapabilityField,
  OccupationLookup,
  PaymentResponse,
  WorkerDocument,
  WorkerHireRequestFilters,
  WorkerHireRequestListItem,
  WorkerHireRequestsResponse,
  WorkerAddressRequest,
  WorkerDemandScore,
  WorkerOccupationSelectionRequest,
  WorkerOnboardingProgress,
  WorkerOnboardingResponse,
  WorkerPersistedOccupationSelection,
  WorkerProfileRequest,
  RejectHireRequestRequest,
  WorkerRequiredInformationRequest,
  VerificationPricingBreakdown
} from "@/features/workers/types/worker.types";

function normalizeOccupationLookup(occupation: OccupationLookup) {
  const rawOccupation = occupation as OccupationLookup & Record<string, unknown>;
  const category =
    rawOccupation.category && typeof rawOccupation.category === "object"
      ? (rawOccupation.category as Record<string, unknown>)
      : null;

  return {
    id: Number(rawOccupation.id ?? rawOccupation.Id ?? 0),
    code: (rawOccupation.code ?? rawOccupation.Code) as string | undefined,
    name: String(rawOccupation.name ?? rawOccupation.Name ?? ""),
    description: (rawOccupation.description ?? rawOccupation.Description) as string | undefined,
    categoryId:
      rawOccupation.categoryId != null
        ? Number(rawOccupation.categoryId)
        : rawOccupation.CategoryId != null
          ? Number(rawOccupation.CategoryId)
          : category?.id != null
            ? Number(category.id)
            : category?.Id != null
              ? Number(category.Id)
              : undefined,
    categoryCode: (rawOccupation.categoryCode ??
      rawOccupation.CategoryCode ??
      category?.code ??
      category?.Code) as string | undefined,
    categoryName: (rawOccupation.categoryName ??
      rawOccupation.CategoryName ??
      rawOccupation.occupationCategoryName ??
      rawOccupation.OccupationCategoryName ??
      category?.name ??
      category?.Name) as string | undefined
  };
}

function transformLookupResponse(response: ApiResponse<OccupationLookup[]> | OccupationLookup[]) {
  const occupations = Array.isArray(response) ? response : (response.data ?? []);

  return occupations
    .map(normalizeOccupationLookup)
    .filter(
      (occupation) =>
        Number.isFinite(occupation.id) && occupation.id > 0 && occupation.name.length > 0
    );
}

function transformCountryLookupResponse(response: ApiResponse<CountryLookup[]> | CountryLookup[]) {
  const countries = Array.isArray(response) ? response : response.data;

  return countries.map((country) => {
    const rawCountry = country as CountryLookup & Record<string, unknown>;

    return {
      id: (rawCountry.id ?? rawCountry.Id) as number,
      code: (rawCountry.code ?? rawCountry.Code) as string,
      name: (rawCountry.name ?? rawCountry.Name) as string,
      prefix: (rawCountry.prefix ?? rawCountry.Prefix) as string | undefined,
      currency: (rawCountry.currency ?? rawCountry.Currency) as string | undefined,
      timeZone: (rawCountry.timeZone ?? rawCountry.TimeZone) as string | undefined
    };
  });
}

function transformDocumentRequirementResponse(
  response: ApiResponse<DocumentRequirementLookup[]> | DocumentRequirementLookup[]
) {
  const requirements = Array.isArray(response) ? response : response.data;

  return requirements.map((requirement) => {
    const rawRequirement = requirement as DocumentRequirementLookup & Record<string, unknown>;

    return {
      id: (rawRequirement.id ?? rawRequirement.Id) as number | undefined,
      documentType: (rawRequirement.documentType ??
        rawRequirement.DocumentType) as DocumentRequirementLookup["documentType"],
      name: (rawRequirement.name ?? rawRequirement.Name) as string | undefined,
      label: (rawRequirement.label ?? rawRequirement.Label) as string | undefined,
      description: (rawRequirement.description ?? rawRequirement.Description) as string | undefined,
      isRequired: (rawRequirement.isRequired ?? rawRequirement.IsRequired) as boolean | undefined,
      occupationId: (rawRequirement.occupationId ?? rawRequirement.OccupationId) as
        | number
        | undefined,
      occupationName: (rawRequirement.occupationName ?? rawRequirement.OccupationName) as
        | string
        | undefined,
      allowedContentTypes: (rawRequirement.allowedContentTypes ??
        rawRequirement.AllowedContentTypes) as string[] | undefined,
      maxFileSizeBytes: (rawRequirement.maxFileSizeBytes ?? rawRequirement.MaxFileSizeBytes) as
        | number
        | undefined
    };
  });
}

function normalizeWorkerDocument(document: WorkerDocument) {
  const rawDocument = document as WorkerDocument & Record<string, unknown>;

  return {
    id: (rawDocument.id ?? rawDocument.Id) as number,
    documentType: (rawDocument.documentType ??
      rawDocument.DocumentType) as WorkerDocument["documentType"],
    status: (rawDocument.status ?? rawDocument.Status) as WorkerDocument["status"],
    fileName: (rawDocument.fileName ?? rawDocument.FileName) as string,
    contentType: (rawDocument.contentType ?? rawDocument.ContentType) as string,
    size: (rawDocument.size ?? rawDocument.Size) as number,
    submittedAt: (rawDocument.submittedAt ?? rawDocument.SubmittedAt) as string,
    expiresAt: (rawDocument.expiresAt ?? rawDocument.ExpiresAt) as string | null | undefined,
    reviewedAt: (rawDocument.reviewedAt ?? rawDocument.ReviewedAt) as string | null | undefined,
    reviewedByAdminId: (rawDocument.reviewedByAdminId ?? rawDocument.ReviewedByAdminId) as
      | string
      | null
      | undefined,
    rejectionReason: (rawDocument.rejectionReason ?? rawDocument.RejectionReason) as
      | string
      | null
      | undefined,
    expiryNote: (rawDocument.expiryNote ?? rawDocument.ExpiryNote) as string | null | undefined,
    replacementRequired: Boolean(
      rawDocument.replacementRequired ?? rawDocument.ReplacementRequired ?? false
    ),
    isLatestAttempt: Boolean(rawDocument.isLatestAttempt ?? rawDocument.IsLatestAttempt ?? true),
    fileBase64: (rawDocument.fileBase64 ?? rawDocument.FileBase64) as string | null | undefined
  };
}

function normalizePaymentResponse(payment: PaymentResponse) {
  const rawPayment = payment as PaymentResponse & Record<string, unknown>;

  return {
    paymentId: (rawPayment.paymentId ?? rawPayment.PaymentId) as number,
    paymentReference: (rawPayment.paymentReference ?? rawPayment.PaymentReference) as string,
    provider: (rawPayment.provider ?? rawPayment.Provider) as string,
    providerReference: (rawPayment.providerReference ?? rawPayment.ProviderReference) as string,
    paymentUrl: (rawPayment.paymentUrl ?? rawPayment.PaymentUrl) as string,
    amount: Number(rawPayment.amount ?? rawPayment.Amount),
    currency: (rawPayment.currency ?? rawPayment.Currency) as string,
    status: (rawPayment.status ?? rawPayment.Status) as PaymentResponse["status"],
    paymentType: (rawPayment.paymentType ??
      rawPayment.PaymentType) as PaymentResponse["paymentType"],
    paidAt: (rawPayment.paidAt ?? rawPayment.PaidAt) as string | null | undefined,
    retryCount: (rawPayment.retryCount ?? rawPayment.RetryCount) as number,
    nextRetryAt: (rawPayment.nextRetryAt ?? rawPayment.NextRetryAt) as string | null | undefined
  };
}

function unwrapApiResponse<TValue>(response: ApiResponse<TValue> | TValue) {
  return response && typeof response === "object" && "data" in response
    ? (response as ApiResponse<TValue>).data
    : (response as TValue);
}

function normalizeWorkerProfile(
  response: ApiResponse<WorkerProfileRequest> | WorkerProfileRequest
) {
  const rawProfile = unwrapApiResponse(response) as WorkerProfileRequest & Record<string, unknown>;

  return {
    nationalityId: Number(
      rawProfile.nationalityId ?? rawProfile.NationalityId ?? SOUTH_AFRICA_COUNTRY_ID
    ),
    currentCountryId: Number(
      rawProfile.currentCountryId ?? rawProfile.CurrentCountryId ?? SOUTH_AFRICA_COUNTRY_ID
    ),
    workCountryId: Number(
      rawProfile.workCountryId ?? rawProfile.WorkCountryId ?? SOUTH_AFRICA_COUNTRY_ID
    ),
    hasSouthAfricanId: Boolean(
      rawProfile.hasSouthAfricanId ?? rawProfile.HasSouthAfricanId ?? true
    ),
    firstName: (rawProfile.firstName ?? rawProfile.FirstName ?? "") as string,
    lastName: (rawProfile.lastName ?? rawProfile.LastName ?? "") as string,
    phoneNumber: (rawProfile.phoneNumber ?? rawProfile.PhoneNumber ?? "") as string,
    identityNumber: (rawProfile.identityNumber ?? rawProfile.IdentityNumber ?? "") as string,
    passportNumber: (rawProfile.passportNumber ?? rawProfile.PassportNumber ?? "") as string,
    yearsExperience: Number(rawProfile.yearsExperience ?? rawProfile.YearsExperience ?? 0),
    isAvailable: Boolean(rawProfile.isAvailable ?? rawProfile.IsAvailable ?? true)
  };
}

function normalizeWorkerAddress(
  response: ApiResponse<WorkerAddressRequest> | WorkerAddressRequest
) {
  const rawAddress = unwrapApiResponse(response) as WorkerAddressRequest & Record<string, unknown>;

  return {
    latitude: Number(rawAddress.latitude ?? rawAddress.Latitude ?? 0),
    longitude: Number(rawAddress.longitude ?? rawAddress.Longitude ?? 0),
    location: (rawAddress.location ?? rawAddress.Location ?? "") as string,
    city: (rawAddress.city ?? rawAddress.City ?? "") as string,
    province: (rawAddress.province ?? rawAddress.Province ?? "") as string,
    addressType: Number(rawAddress.addressType ?? rawAddress.AddressType ?? 0)
  };
}

function normalizeWorkerRequiredInformation(
  response: ApiResponse<WorkerRequiredInformationRequest> | WorkerRequiredInformationRequest
) {
  const rawInformation = unwrapApiResponse(response) as WorkerRequiredInformationRequest &
    Record<string, unknown>;

  return {
    hasSouthAfricanId: Boolean(
      rawInformation.hasSouthAfricanId ?? rawInformation.HasSouthAfricanId ?? true
    ),
    identityNumber: (rawInformation.identityNumber ??
      rawInformation.IdentityNumber ??
      "") as string,
    passportNumber: (rawInformation.passportNumber ?? rawInformation.PassportNumber ?? "") as string
  };
}

function normalizeWorkerOccupationSelection(
  response:
    | ApiResponse<WorkerPersistedOccupationSelection>
    | WorkerPersistedOccupationSelection
    | number[]
) {
  const rawSelection = unwrapApiResponse(response);

  if (Array.isArray(rawSelection)) {
    return { occupationIds: rawSelection.map(Number).filter(Number.isFinite) };
  }

  const selection = rawSelection as WorkerPersistedOccupationSelection & Record<string, unknown>;
  const rawIds = selection.occupationIds ?? selection.OccupationIds ?? [];

  return {
    occupationIds: Array.isArray(rawIds) ? rawIds.map(Number).filter(Number.isFinite) : []
  };
}

function normalizeWorkerDemandScore(response: ApiResponse<WorkerDemandScore> | WorkerDemandScore) {
  const rawScore = unwrapApiResponse(response) as WorkerDemandScore & Record<string, unknown>;

  return {
    workerProfileId: Number(rawScore.workerProfileId ?? rawScore.WorkerProfileId ?? 0),
    profileOccupationId:
      rawScore.profileOccupationId != null
        ? Number(rawScore.profileOccupationId)
        : rawScore.ProfileOccupationId != null
          ? Number(rawScore.ProfileOccupationId)
          : null,
    occupationName: (rawScore.occupationName ?? rawScore.OccupationName ?? "") as string,
    demandScore: Number(rawScore.demandScore ?? rawScore.DemandScore ?? 0),
    suggestedHourlyRate: Number(rawScore.suggestedHourlyRate ?? rawScore.SuggestedHourlyRate ?? 0),
    lastCalculated: (rawScore.lastCalculated ?? rawScore.LastCalculated) as
      | string
      | null
      | undefined
  };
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

function normalizeWorkerHireRequest(request: WorkerHireRequestListItem) {
  const rawRequest = request as WorkerHireRequestListItem & Record<string, unknown>;
  const status = humanizeValue(rawRequest.status ?? rawRequest.Status ?? "Pending");
  const normalizedStatus = status.toLowerCase();
  const company =
    rawRequest.company && typeof rawRequest.company === "object"
      ? (rawRequest.company as Record<string, unknown>)
      : null;
  const employer =
    rawRequest.employer && typeof rawRequest.employer === "object"
      ? (rawRequest.employer as Record<string, unknown>)
      : null;
  const rawRequirements =
    rawRequest.requirementDetails ??
    rawRequest.RequirementDetails ??
    rawRequest.requirements ??
    rawRequest.Requirements;
  const requirementDetails =
    rawRequirements && typeof rawRequirements === "object" && !Array.isArray(rawRequirements)
      ? (rawRequirements as Record<string, unknown>)
      : undefined;
  const rawVehicleId =
    rawRequest.employerVehicleId ??
    rawRequest.EmployerVehicleId ??
    requirementDetails?.employerVehicleId ??
    requirementDetails?.EmployerVehicleId;
  const employerVehicleId =
    rawVehicleId === undefined || rawVehicleId === null || rawVehicleId === ""
      ? undefined
      : Number(rawVehicleId);
  const rawProfileOccupationId = rawRequest.profileOccupationId ?? rawRequest.ProfileOccupationId;
  const profileOccupationId =
    rawProfileOccupationId === undefined ||
    rawProfileOccupationId === null ||
    rawProfileOccupationId === ""
      ? undefined
      : Number(rawProfileOccupationId);
  const rawBudgetTypeId = rawRequest.budgetTypeId ?? rawRequest.BudgetTypeId;
  const budgetTypeId =
    rawBudgetTypeId === undefined || rawBudgetTypeId === null || rawBudgetTypeId === ""
      ? undefined
      : Number(rawBudgetTypeId);

  return {
    id: Number(
      rawRequest.id ?? rawRequest.Id ?? rawRequest.hireRequestId ?? rawRequest.HireRequestId
    ),
    employerId: String(
      rawRequest.employerId ?? rawRequest.EmployerId ?? employer?.id ?? employer?.Id ?? ""
    ),
    employerName: (rawRequest.employerName ??
      rawRequest.EmployerName ??
      employer?.name ??
      employer?.Name ??
      "") as string,
    companyName: (rawRequest.companyName ??
      rawRequest.CompanyName ??
      company?.companyName ??
      company?.CompanyName ??
      company?.name ??
      company?.Name ??
      "Employer") as string,
    companyIndustry: (rawRequest.companyIndustry ??
      rawRequest.CompanyIndustry ??
      company?.industry ??
      company?.Industry) as string | undefined,
    companyEmail: (rawRequest.companyEmail ??
      rawRequest.CompanyEmail ??
      company?.companyEmail ??
      company?.CompanyEmail) as string | undefined,
    companyPhone: (rawRequest.companyPhone ??
      rawRequest.CompanyPhone ??
      company?.companyPhone ??
      company?.CompanyPhone) as string | undefined,
    role: (rawRequest.role ??
      rawRequest.Role ??
      rawRequest.jobTitle ??
      rawRequest.JobTitle ??
      "") as string,
    status,
    startDate: (rawRequest.startDate ?? rawRequest.StartDate) as string | null | undefined,
    endDate: (rawRequest.endDate ?? rawRequest.EndDate) as string | null | undefined,
    duration: (rawRequest.duration ?? rawRequest.Duration) as string | undefined,
    budgetRate: Number(
      rawRequest.budgetRate ?? rawRequest.BudgetRate ?? rawRequest.rate ?? rawRequest.Rate ?? 0
    ),
    budgetTypeId,
    budgetTypeName: (rawRequest.budgetTypeName ??
      rawRequest.BudgetTypeName ??
      rawRequest.budgetType ??
      rawRequest.BudgetType) as string | undefined,
    workLocation: (rawRequest.workLocation ?? rawRequest.WorkLocation ?? "") as string,
    message: (rawRequest.message ?? rawRequest.Message ?? rawRequest.notes ?? rawRequest.Notes) as
      | string
      | undefined,
    profileOccupationId,
    occupationName: (rawRequest.occupationName ??
      rawRequest.OccupationName ??
      rawRequest.primaryOccupation ??
      rawRequest.PrimaryOccupation) as string | undefined,
    employerVehicleId: Number.isFinite(employerVehicleId) ? employerVehicleId : undefined,
    requirementDetails,
    rejectionReason: (rawRequest.rejectionReason ?? rawRequest.RejectionReason) as
      | string
      | null
      | undefined,
    createdAt: (rawRequest.createdAt ?? rawRequest.CreatedAt ?? new Date().toISOString()) as string,
    respondedAt: (rawRequest.respondedAt ?? rawRequest.RespondedAt) as string | null | undefined,
    canAccept: Boolean(
      rawRequest.canAccept ?? rawRequest.CanAccept ?? normalizedStatus === "pending"
    ),
    canReject: Boolean(
      rawRequest.canReject ?? rawRequest.CanReject ?? normalizedStatus === "pending"
    )
  };
}

function normalizeWorkerHireRequestsResponse(
  response:
    | ApiResponse<WorkerHireRequestsResponse>
    | WorkerHireRequestsResponse
    | WorkerHireRequestListItem[]
) {
  const payload = unwrapApiResponse(response);

  if (Array.isArray(payload)) {
    return {
      data: payload.map(normalizeWorkerHireRequest),
      page: 1,
      pageSize: payload.length,
      total: payload.length
    };
  }

  const rawPayload = payload as WorkerHireRequestsResponse & Record<string, unknown>;
  const data = rawPayload.data ?? rawPayload.Data ?? rawPayload.items ?? rawPayload.Items ?? [];

  return {
    data: Array.isArray(data) ? data.map(normalizeWorkerHireRequest) : [],
    page: Number(rawPayload.page ?? rawPayload.Page ?? 1),
    pageSize: Number(rawPayload.pageSize ?? rawPayload.PageSize ?? 10),
    total: Number(
      rawPayload.total ?? rawPayload.Total ?? rawPayload.totalCount ?? rawPayload.TotalCount ?? 0
    )
  };
}

function normalizeVerificationPricingBreakdown(
  response: ApiResponse<VerificationPricingBreakdown | null> | VerificationPricingBreakdown | null
): VerificationPricingBreakdown | null {
  const raw = unwrapApiResponse(response as ApiResponse<VerificationPricingBreakdown | null>);

  if (!raw) {
    return null;
  }

  const rawBreakdown = raw as VerificationPricingBreakdown & Record<string, unknown>;
  const checks = (rawBreakdown.checks ?? rawBreakdown.Checks ?? []) as Array<
    Record<string, unknown>
  >;

  return {
    occupationName: (rawBreakdown.occupationName ?? rawBreakdown.OccupationName ?? "") as string,
    occupationPricingId: Number(
      rawBreakdown.occupationPricingId ?? rawBreakdown.OccupationPricingId ?? 0
    ),
    baseVerificationFee: Number(
      rawBreakdown.baseVerificationFee ?? rawBreakdown.BaseVerificationFee ?? 0
    ),
    checks: checks.map((check) => ({
      checkType: String(check.checkType ?? check.CheckType ?? ""),
      label: (check.label ?? check.Label ?? "") as string,
      price: Number(check.price ?? check.Price ?? 0),
      isRequired: Boolean(check.isRequired ?? check.IsRequired ?? false)
    })),
    totalAmount: Number(rawBreakdown.totalAmount ?? rawBreakdown.TotalAmount ?? 0),
    currency: (rawBreakdown.currency ?? rawBreakdown.Currency ?? "ZAR") as string
  };
}

export const workersApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getWorkerOnboardingProgress: builder.query<WorkerOnboardingProgress, void>({
      query: () => "/workers/onboarding/progress",
      transformResponse: (response: ApiResponse<WorkerOnboardingProgress>) => response.data,
      providesTags: ["Worker"]
    }),
    getWorkerDemandScore: builder.query<WorkerDemandScore, void>({
      query: () => "/workers/demand-score",
      transformResponse: normalizeWorkerDemandScore,
      providesTags: ["Worker"]
    }),
    getWorkerProfile: builder.query<WorkerProfileRequest, void>({
      query: () => "/workers/profile",
      transformResponse: normalizeWorkerProfile,
      providesTags: ["Worker"]
    }),
    saveWorkerProfile: builder.mutation<WorkerOnboardingResponse, WorkerProfileRequest>({
      query: (body) => ({
        url: "/workers/profile",
        method: "PUT",
        body
      }),
      transformResponse: (response: ApiResponse<WorkerOnboardingResponse>) => response.data,
      invalidatesTags: ["Worker"]
    }),
    getWorkerAddress: builder.query<WorkerAddressRequest, void>({
      query: () => "/workers/address",
      transformResponse: normalizeWorkerAddress,
      providesTags: ["Worker"]
    }),
    saveWorkerAddress: builder.mutation<WorkerOnboardingResponse, WorkerAddressRequest>({
      query: (body) => ({
        url: "/workers/address",
        method: "PUT",
        body
      }),
      transformResponse: (response: ApiResponse<WorkerOnboardingResponse>) => response.data,
      invalidatesTags: ["Worker"]
    }),
    getWorkerRequiredInformation: builder.query<WorkerRequiredInformationRequest, void>({
      query: () => "/workers/required-information",
      transformResponse: normalizeWorkerRequiredInformation,
      providesTags: ["Worker"]
    }),
    saveWorkerRequiredInformation: builder.mutation<
      WorkerOnboardingResponse,
      WorkerRequiredInformationRequest
    >({
      query: (body) => ({
        url: "/workers/required-information",
        method: "PUT",
        body
      }),
      transformResponse: (response: ApiResponse<WorkerOnboardingResponse>) => response.data,
      invalidatesTags: ["Worker"]
    }),
    getOccupationLookups: builder.query<OccupationLookup[], void>({
      query: () => "/lookups/occupations",
      transformResponse: transformLookupResponse,
      providesTags: ["Worker"]
    }),
    getCountryLookups: builder.query<CountryLookup[], void>({
      query: () => "/lookups/countries",
      transformResponse: transformCountryLookupResponse,
      providesTags: ["Worker"]
    }),
    getWorkerDocuments: builder.query<WorkerDocument[], void>({
      query: () => "/workers/documents",
      transformResponse: (response: ApiResponse<WorkerDocument[]>) =>
        response.data.map(normalizeWorkerDocument),
      providesTags: ["Document", "Worker"]
    }),
    getDocumentRequirements: builder.query<DocumentRequirementLookup[], void>({
      query: () => "/lookups/document-requirements",
      transformResponse: transformDocumentRequirementResponse,
      providesTags: ["Document"]
    }),
    getWorkerOccupations: builder.query<WorkerPersistedOccupationSelection, void>({
      query: () => "/workers/occupations",
      transformResponse: normalizeWorkerOccupationSelection,
      providesTags: ["Worker"]
    }),
    saveWorkerOccupations: builder.mutation<
      WorkerOnboardingResponse,
      WorkerOccupationSelectionRequest
    >({
      query: (body) => ({
        url: "/workers/occupations",
        method: "PUT",
        body
      }),
      transformResponse: (response: ApiResponse<WorkerOnboardingResponse>) => response.data,
      invalidatesTags: ["Worker"]
    }),
    submitWorkerOnboarding: builder.mutation<WorkerOnboardingResponse, void>({
      query: () => ({
        url: "/workers/onboarding/submit",
        method: "POST"
      }),
      transformResponse: (response: ApiResponse<WorkerOnboardingResponse>) => response.data
    }),
    getWorkerVerificationPricing: builder.query<VerificationPricingBreakdown | null, void>({
      query: () => "/WorkerBilling/verification-pricing",
      transformResponse: normalizeVerificationPricingBreakdown,
      providesTags: ["Payment", "Worker"]
    }),
    createVerificationPayment: builder.mutation<PaymentResponse, CreateVerificationPaymentRequest>({
      query: (body) => ({
        url: "/payments/verification",
        method: "POST",
        body
      }),
      transformResponse: (response: ApiResponse<PaymentResponse>) =>
        normalizePaymentResponse(response.data),
      invalidatesTags: ["Payment", "Worker"]
    }),
    getPayment: builder.query<PaymentResponse, string>({
      query: (paymentReference) => `/payments/${encodeURIComponent(paymentReference)}`,
      transformResponse: (response: ApiResponse<PaymentResponse>) =>
        normalizePaymentResponse(response.data),
      providesTags: ["Payment"]
    }),
    retryPayment: builder.mutation<PaymentResponse, string>({
      query: (paymentReference) => ({
        url: `/payments/${encodeURIComponent(paymentReference)}/retry`,
        method: "POST"
      }),
      transformResponse: (response: ApiResponse<PaymentResponse>) =>
        normalizePaymentResponse(response.data),
      invalidatesTags: ["Payment", "Worker"]
    }),
    verifyPayment: builder.mutation<PaymentResponse, string>({
      query: (paymentReference) => ({
        url: `/payments/${encodeURIComponent(paymentReference)}/verify`,
        method: "POST"
      }),
      transformResponse: (response: ApiResponse<PaymentResponse>) =>
        normalizePaymentResponse(response.data),
      invalidatesTags: ["Payment", "Worker"]
    }),
    devVerifyPayment: builder.mutation<PaymentResponse, string>({
      query: (paymentReference) => ({
        url: `/payments/${encodeURIComponent(paymentReference)}/dev-verify`,
        method: "POST"
      }),
      transformResponse: (response: ApiResponse<PaymentResponse>) =>
        normalizePaymentResponse(response.data),
      invalidatesTags: ["Payment", "Worker"]
    }),
    getWorkerHireRequests: builder.query<WorkerHireRequestsResponse, WorkerHireRequestFilters>({
      query: (params) => ({
        url: "/hiring/worker/requests",
        params
      }),
      transformResponse: normalizeWorkerHireRequestsResponse,
      providesTags: ["Worker"]
    }),
    acceptHireRequest: builder.mutation<WorkerHireRequestListItem, number>({
      query: (hireRequestId) => ({
        url: `/hiring/requests/${encodeURIComponent(String(hireRequestId))}/accept`,
        method: "POST",
        body: {}
      }),
      transformResponse: (
        response: ApiResponse<WorkerHireRequestListItem> | WorkerHireRequestListItem
      ) => normalizeWorkerHireRequest(unwrapApiResponse(response)),
      invalidatesTags: ["Worker"]
    }),
    rejectHireRequest: builder.mutation<WorkerHireRequestListItem, RejectHireRequestRequest>({
      query: ({ hireRequestId, reason }) => ({
        url: `/hiring/requests/${encodeURIComponent(String(hireRequestId))}/reject`,
        method: "POST",
        body: { reason }
      }),
      transformResponse: (
        response: ApiResponse<WorkerHireRequestListItem> | WorkerHireRequestListItem
      ) => normalizeWorkerHireRequest(unwrapApiResponse(response)),
      invalidatesTags: ["Worker"]
    }),
    deleteWorkerDocument: builder.mutation<void, number>({
      query: (documentId) => ({
        url: `/workers/documents/${encodeURIComponent(String(documentId))}`,
        method: "DELETE"
      }),
      invalidatesTags: ["Document", "Worker"]
    }),
    getOccupationCapabilityFields: builder.query<OccupationCapabilityField[], number>({
      query: (occupationId) =>
        `/lookups/capability-fields/${encodeURIComponent(String(occupationId))}`,
      transformResponse: (response: ApiResponse<OccupationCapabilityField[]>) =>
        response.data ?? [],
      providesTags: (_result, _error, occupationId) => [
        { type: "Lookup" as const, id: `capability-fields-${occupationId}` }
      ]
    })
  })
});

export const {
  useGetWorkerOnboardingProgressQuery,
  useGetWorkerDemandScoreQuery,
  useGetWorkerVerificationPricingQuery,
  useGetWorkerProfileQuery,
  useGetWorkerAddressQuery,
  useGetWorkerRequiredInformationQuery,
  useGetOccupationLookupsQuery,
  useGetCountryLookupsQuery,
  useGetWorkerDocumentsQuery,
  useGetDocumentRequirementsQuery,
  useGetWorkerOccupationsQuery,
  useSaveWorkerProfileMutation,
  useSaveWorkerAddressMutation,
  useSaveWorkerRequiredInformationMutation,
  useSaveWorkerOccupationsMutation,
  useSubmitWorkerOnboardingMutation,
  useCreateVerificationPaymentMutation,
  useGetPaymentQuery,
  useRetryPaymentMutation,
  useVerifyPaymentMutation,
  useDevVerifyPaymentMutation,
  useGetWorkerHireRequestsQuery,
  useAcceptHireRequestMutation,
  useRejectHireRequestMutation,
  useDeleteWorkerDocumentMutation,
  useGetOccupationCapabilityFieldsQuery
} = workersApi;
