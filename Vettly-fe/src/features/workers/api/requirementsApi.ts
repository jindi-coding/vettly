import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type {
  OccupationCertificationType,
  OccupationRequirement,
  WorkerRequirementsResponse
} from "@/features/workers/types/requirements.types";

function normalizeRequirement(raw: Record<string, unknown>): OccupationRequirement {
  const requirementLevel = String(
    raw.requirementLevel ?? raw.RequirementLevel ?? "Optional"
  ) as OccupationRequirement["requirementLevel"];
  const normalizedRequirementLevel = requirementLevel.toLowerCase();

  return {
    id: Number(raw.id ?? raw.Id ?? 0),
    occupationCategoryId:
      raw.occupationCategoryId != null
        ? Number(raw.occupationCategoryId)
        : raw.OccupationCategoryId != null
          ? Number(raw.OccupationCategoryId)
          : null,
    occupationId:
      raw.occupationId != null
        ? Number(raw.occupationId)
        : raw.OccupationId != null
          ? Number(raw.OccupationId)
          : null,
    requirementCode: String(raw.requirementCode ?? raw.RequirementCode ?? ""),
    requirementName: String(raw.requirementName ?? raw.RequirementName ?? ""),
    requirementType: String(raw.requirementType ?? raw.RequirementType ?? ""),
    requirementLevel,
    description: ((raw.description ?? raw.Description) as string | null) ?? null,
    isMandatory: Boolean(
      raw.isMandatory ?? raw.IsMandatory ?? normalizedRequirementLevel === "required"
    ),
    isRecommended: Boolean(
      raw.isRecommended ?? raw.IsRecommended ?? normalizedRequirementLevel === "recommended"
    ),
    appliesToVerification: Boolean(raw.appliesToVerification ?? raw.AppliesToVerification ?? false),
    appliesToProfileCompleteness: Boolean(
      raw.appliesToProfileCompleteness ?? raw.AppliesToProfileCompleteness ?? false
    ),
    appliesToTrustScore: Boolean(raw.appliesToTrustScore ?? raw.AppliesToTrustScore ?? false),
    displayOrder: Number(raw.displayOrder ?? raw.DisplayOrder ?? 0)
  };
}

function normalizeCertType(raw: Record<string, unknown>): OccupationCertificationType {
  const requirementLevel = String(
    raw.requirementLevel ?? raw.RequirementLevel ?? "Optional"
  ) as OccupationCertificationType["requirementLevel"];
  const normalizedRequirementLevel = requirementLevel.toLowerCase();

  return {
    id: Number(raw.id ?? raw.Id ?? 0),
    code: String(raw.code ?? raw.Code ?? ""),
    name: String(raw.name ?? raw.Name ?? ""),
    description: ((raw.description ?? raw.Description) as string | null) ?? null,
    requirementLevel,
    occupationCategoryId:
      raw.occupationCategoryId != null
        ? Number(raw.occupationCategoryId)
        : raw.OccupationCategoryId != null
          ? Number(raw.OccupationCategoryId)
          : null,
    occupationId:
      raw.occupationId != null
        ? Number(raw.occupationId)
        : raw.OccupationId != null
          ? Number(raw.OccupationId)
          : null,
    isMandatory: Boolean(
      raw.isMandatory ?? raw.IsMandatory ?? normalizedRequirementLevel === "required"
    ),
    isRecommended: Boolean(
      raw.isRecommended ?? raw.IsRecommended ?? normalizedRequirementLevel === "recommended"
    ),
    requiresExpiryDate: Boolean(raw.requiresExpiryDate ?? raw.RequiresExpiryDate ?? false),
    requiresCertificateNumber: Boolean(
      raw.requiresCertificateNumber ?? raw.RequiresCertificateNumber ?? false
    ),
    acceptedFileTypes: String(
      raw.acceptedFileTypes ?? raw.AcceptedFileTypes ?? "application/pdf,image/jpeg,image/png"
    ),
    trustWeightPercent: Number(raw.trustWeightPercent ?? raw.TrustWeightPercent ?? 0),
    displayOrder: Number(raw.displayOrder ?? raw.DisplayOrder ?? 0),
    isUploaded: Boolean(raw.isUploaded ?? raw.IsUploaded ?? false),
    uploadedCertificationId:
      raw.uploadedCertificationId != null
        ? Number(raw.uploadedCertificationId)
        : raw.UploadedCertificationId != null
          ? Number(raw.UploadedCertificationId)
          : null,
    uploadedStatus: ((raw.uploadedStatus ?? raw.UploadedStatus) as string | null) ?? null,
    uploadedAt: ((raw.uploadedAt ?? raw.UploadedAt) as string | null) ?? null
  };
}

function normalizeWorkerRequirements(
  response: ApiResponse<WorkerRequirementsResponse> | WorkerRequirementsResponse
): WorkerRequirementsResponse {
  const raw = (
    response && typeof response === "object" && "data" in response
      ? (response as ApiResponse<WorkerRequirementsResponse>).data
      : response
  ) as Record<string, unknown>;

  const toArray = (val: unknown) => (Array.isArray(val) ? val : []) as Record<string, unknown>[];
  const toIds = (val: unknown) =>
    Array.isArray(val) ? (val as unknown[]).map(Number).filter(Number.isFinite) : [];

  return {
    workerProfileId: Number(raw.workerProfileId ?? raw.WorkerProfileId ?? 0),
    occupationCategoryId:
      raw.occupationCategoryId != null
        ? Number(raw.occupationCategoryId)
        : raw.OccupationCategoryId != null
          ? Number(raw.OccupationCategoryId)
          : null,
    occupationCategoryName:
      ((raw.occupationCategoryName ?? raw.OccupationCategoryName) as string | null) ?? null,
    occupationIds: toIds(raw.occupationIds ?? raw.OccupationIds),
    mandatoryRequirements: toArray(raw.mandatoryRequirements ?? raw.MandatoryRequirements).map(
      normalizeRequirement
    ),
    recommendedRequirements: toArray(
      raw.recommendedRequirements ?? raw.RecommendedRequirements
    ).map(normalizeRequirement),
    optionalRequirements: toArray(raw.optionalRequirements ?? raw.OptionalRequirements).map(
      normalizeRequirement
    ),
    requiredCertificationTypes: toArray(
      raw.requiredCertificationTypes ?? raw.RequiredCertificationTypes
    ).map(normalizeCertType),
    recommendedCertificationTypes: toArray(
      raw.recommendedCertificationTypes ?? raw.RecommendedCertificationTypes
    ).map(normalizeCertType),
    optionalCertificationTypes: toArray(
      raw.optionalCertificationTypes ?? raw.OptionalCertificationTypes
    ).map(normalizeCertType),
    missingMandatory: (Array.isArray(raw.missingMandatory ?? raw.MissingMandatory)
      ? (raw.missingMandatory ?? raw.MissingMandatory)
      : []) as string[],
    canSubmitForVerification: Boolean(
      raw.canSubmitForVerification ?? raw.CanSubmitForVerification ?? true
    )
  };
}

function normalizeRequirementList(
  response: ApiResponse<OccupationRequirement[]> | OccupationRequirement[]
): OccupationRequirement[] {
  const list = (
    response && typeof response === "object" && "data" in response
      ? (response as ApiResponse<OccupationRequirement[]>).data
      : response
  ) as unknown[];
  if (!Array.isArray(list)) return [];
  return list.map((r) => normalizeRequirement(r as Record<string, unknown>));
}

export const requirementsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getWorkerRequirements: builder.query<WorkerRequirementsResponse, void>({
      query: () => "/occupation-requirements/worker/me",
      transformResponse: normalizeWorkerRequirements,
      providesTags: ["Requirement"]
    }),
    getCategoryRequirements: builder.query<OccupationRequirement[], number>({
      query: (categoryId) => `/occupation-verification-requirements/category/${categoryId}`,
      transformResponse: normalizeRequirementList
    }),
    getOccupationRequirements: builder.query<OccupationRequirement[], number>({
      query: (occupationId) => `/occupation-verification-requirements/occupation/${occupationId}`,
      transformResponse: normalizeRequirementList
    })
  })
});

export const {
  useGetWorkerRequirementsQuery,
  useGetCategoryRequirementsQuery,
  useGetOccupationRequirementsQuery
} = requirementsApi;
