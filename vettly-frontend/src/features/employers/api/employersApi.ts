import { baseApi } from "@/services/api/baseApi";
import { formatSouthAfricanLicensePlate } from "@/features/employers/schemas/employer.schema";
import type { ApiResponse } from "@/types/api";
import type {
  AddVehicleRequest,
  UpdateVehicleRequest,
  ChangeSubscriptionPlanRequest,
  CreateHireRequestRequest,
  CreateProfileUnlockPaymentRequest,
  CreateSubscriptionPaymentRequest,
  EmployerAccessAction,
  EmployerAccessNextStep,
  EmployerAccessStatus,
  EmployerCompanyProfile,
  EmployerProfile,
  EmployerProfileRequest,
  EmployerHireRequestFilters,
  EmployerHireRequestListItem,
  EmployerHireRequestsResponse,
  EmployerWorkerProfilePreview,
  EmployerWorkerSearchFilters,
  EmployerWorkerSearchResponse,
  EmployerWorkerSearchResult,
  HireRequestResponse,
  ProvinceLookup,
  SubscriptionPaymentResponse,
  SubscriptionPlan,
  SubscriptionPlansResponse,
  VehicleManufacturerLookup,
  VehicleModelLookup,
  VehicleRegistration,
  EmployerWorkerCapabilityProfile,
  EmployerWorkerCapabilitySubProfile,
  EmployerWorkerCertification,
  CertificationFileResponse,
  EmployerWorkerDocumentSummary
} from "@/features/employers/types/employer.types";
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

function normalizeCompanyProfile(
  response: ApiResponse<EmployerCompanyProfile> | EmployerCompanyProfile
) {
  const rawProfile = unwrapApiResponse(response) as EmployerCompanyProfile &
    Record<string, unknown>;

  return {
    companyName: (rawProfile.companyName ?? rawProfile.CompanyName ?? "") as string,
    registrationNumber: (rawProfile.registrationNumber ??
      rawProfile.RegistrationNumber ??
      "") as string,
    taxNumber: (rawProfile.taxNumber ?? rawProfile.TaxNumber ?? "") as string,
    industry: (rawProfile.industry ?? rawProfile.Industry ?? "") as string,
    website: (rawProfile.website ?? rawProfile.Website ?? "") as string,
    companyEmail: (rawProfile.companyEmail ??
      rawProfile.CompanyEmail ??
      rawProfile.contactEmail ??
      rawProfile.ContactEmail ??
      "") as string,
    companyPhone: (rawProfile.companyPhone ??
      rawProfile.CompanyPhone ??
      rawProfile.contactPhone ??
      rawProfile.ContactPhone ??
      "") as string,
    addressLine1: (rawProfile.addressLine1 ?? rawProfile.AddressLine1 ?? "") as string,
    addressLine2: (rawProfile.addressLine2 ?? rawProfile.AddressLine2 ?? "") as string,
    city: (rawProfile.city ?? rawProfile.City ?? "") as string,
    province: (rawProfile.province ?? rawProfile.Province ?? "") as string,
    postalCode: (rawProfile.postalCode ?? rawProfile.PostalCode ?? "") as string,
    countryId: Number(rawProfile.countryId ?? rawProfile.CountryId ?? 0),
    description: (rawProfile.description ?? rawProfile.Description ?? "") as string
  };
}

function normalizeEmployerProfile(response: ApiResponse<EmployerProfile> | EmployerProfile) {
  const rawProfile = unwrapApiResponse(response) as EmployerProfile & Record<string, unknown>;

  return {
    id:
      Number(
        rawProfile.id ??
          rawProfile.Id ??
          rawProfile.employerProfileId ??
          rawProfile.EmployerProfileId
      ) || undefined,
    employerType: (rawProfile.employerType ?? rawProfile.EmployerType ?? "Individual") as
      | "Individual"
      | "Company",
    firstName: (rawProfile.firstName ?? rawProfile.FirstName ?? "") as string,
    lastName: (rawProfile.lastName ?? rawProfile.LastName ?? "") as string,
    phoneNumber: (rawProfile.phoneNumber ??
      rawProfile.PhoneNumber ??
      rawProfile.phone ??
      rawProfile.Phone ??
      "") as string,
    email: (rawProfile.email ?? rawProfile.Email ?? "") as string,
    address: (rawProfile.address ?? rawProfile.Address ?? "") as string,
    hasSouthAfricanId: Boolean(
      rawProfile.hasSouthAfricanId ?? rawProfile.HasSouthAfricanId ?? true
    ),
    identityNumber: (rawProfile.identityNumber ?? rawProfile.IdentityNumber ?? "") as string,
    passportNumber: (rawProfile.passportNumber ?? rawProfile.PassportNumber ?? "") as string,
    companyName: (rawProfile.companyName ?? rawProfile.CompanyName ?? "") as string,
    registrationNumber: (rawProfile.registrationNumber ??
      rawProfile.RegistrationNumber ??
      rawProfile.companyRegistrationNumber ??
      rawProfile.CompanyRegistrationNumber ??
      "") as string,
    taxNumber: (rawProfile.taxNumber ?? rawProfile.TaxNumber ?? "") as string,
    contactPersonName: (rawProfile.contactPersonName ??
      rawProfile.ContactPersonName ??
      rawProfile.contactName ??
      rawProfile.ContactName ??
      "") as string,
    companyPhone: (rawProfile.companyPhone ??
      rawProfile.CompanyPhone ??
      rawProfile.companyPhoneNumber ??
      rawProfile.CompanyPhoneNumber ??
      "") as string,
    companyEmail: (rawProfile.companyEmail ??
      rawProfile.CompanyEmail ??
      rawProfile.contactEmail ??
      rawProfile.ContactEmail ??
      "") as string,
    companyAddress: (rawProfile.companyAddress ??
      rawProfile.CompanyAddress ??
      rawProfile.companyAddressLine1 ??
      rawProfile.CompanyAddressLine1 ??
      "") as string,
    directorFirstName: (rawProfile.directorFirstName ??
      rawProfile.DirectorFirstName ??
      "") as string,
    directorLastName: (rawProfile.directorLastName ?? rawProfile.DirectorLastName ?? "") as string,
    directorHasSouthAfricanId: Boolean(
      rawProfile.directorHasSouthAfricanId ?? rawProfile.DirectorHasSouthAfricanId ?? true
    ),
    directorIdentityNumber: (rawProfile.directorIdentityNumber ??
      rawProfile.DirectorIdentityNumber ??
      "") as string,
    directorPassportNumber: (rawProfile.directorPassportNumber ??
      rawProfile.DirectorPassportNumber ??
      "") as string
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

function booleanValue(value: unknown, fallback = false) {
  if (typeof value === "boolean") {
    return value;
  }

  if (typeof value === "string") {
    const normalizedValue = value.trim().toLowerCase();
    if (["true", "1", "yes"].includes(normalizedValue)) return true;
    if (["false", "0", "no"].includes(normalizedValue)) return false;
  }

  if (typeof value === "number") {
    return value === 1;
  }

  return fallback;
}

function getActionHref(key: string) {
  const normalizedKey = key.toLowerCase();

  if (
    normalizedKey.includes("profile") ||
    normalizedKey.includes("company") ||
    normalizedKey.includes("setup")
  ) {
    return "/employer/profile";
  }

  if (normalizedKey.includes("subscription") || normalizedKey.includes("plan")) {
    return "/employer/billing";
  }

  if (
    normalizedKey.includes("search") ||
    normalizedKey.includes("worker") ||
    normalizedKey.includes("unlock")
  ) {
    return "/employer/search";
  }

  return undefined;
}

function normalizeAction(action: unknown): EmployerAccessAction {
  if (!action || typeof action !== "object") {
    const key = String(action ?? "action");

    return {
      key,
      label: humanizeValue(key),
      href: getActionHref(key)
    };
  }

  const rawAction = action as Record<string, unknown>;
  const key = String(
    rawAction.key ??
      rawAction.Key ??
      rawAction.code ??
      rawAction.Code ??
      rawAction.action ??
      rawAction.Action ??
      rawAction.name ??
      rawAction.Name ??
      "action"
  );
  const label = String(
    rawAction.label ?? rawAction.Label ?? rawAction.name ?? rawAction.Name ?? humanizeValue(key)
  );
  const href =
    rawAction.href ?? rawAction.Href ?? rawAction.url ?? rawAction.Url ?? getActionHref(key);

  return {
    key,
    label,
    description: (rawAction.description ?? rawAction.Description) as string | undefined,
    href: typeof href === "string" ? href : undefined,
    reason: (rawAction.reason ??
      rawAction.Reason ??
      rawAction.blockedReason ??
      rawAction.BlockedReason) as string | undefined
  };
}

function normalizeNextStep(nextStep: unknown): EmployerAccessNextStep | null {
  if (!nextStep) {
    return null;
  }

  const action = normalizeAction(nextStep);

  return {
    key: action.key,
    label: action.label,
    description: action.description,
    href: action.href
  };
}

function normalizeAccessStatus(response: ApiResponse<EmployerAccessStatus> | EmployerAccessStatus) {
  const rawStatus = unwrapApiResponse(response) as EmployerAccessStatus & Record<string, unknown>;
  const rawAllowedActions = rawStatus.allowedActions ?? rawStatus.AllowedActions ?? [];
  const rawBlockedActions = rawStatus.blockedActions ?? rawStatus.BlockedActions ?? [];
  const rawNextStep = rawStatus.nextStep ?? rawStatus.NextStep ?? null;
  const rawSubscription =
    rawStatus.subscription && typeof rawStatus.subscription === "object"
      ? (rawStatus.subscription as Record<string, unknown>)
      : null;

  return {
    accessLevel: humanizeValue(
      rawStatus.accessLevel ??
        rawStatus.AccessLevel ??
        rawStatus.currentAccessLevel ??
        rawStatus.CurrentAccessLevel
    ),
    subscriptionStatus: humanizeValue(
      rawStatus.subscriptionStatus ??
        rawStatus.SubscriptionStatus ??
        rawSubscription?.status ??
        rawSubscription?.Status
    ),
    allowedActions: Array.isArray(rawAllowedActions) ? rawAllowedActions.map(normalizeAction) : [],
    blockedActions: Array.isArray(rawBlockedActions) ? rawBlockedActions.map(normalizeAction) : [],
    nextStep: normalizeNextStep(rawNextStep)
  };
}

function normalizeVehicleManufacturers(
  response: ApiResponse<VehicleManufacturerLookup[]> | VehicleManufacturerLookup[]
) {
  const manufacturers = unwrapApiResponse(response);

  return manufacturers
    .map((manufacturer) => {
      const rawManufacturer = manufacturer as VehicleManufacturerLookup & Record<string, unknown>;
      const id = Number(
        rawManufacturer.id ??
          rawManufacturer.Id ??
          rawManufacturer.manufacturerId ??
          rawManufacturer.ManufacturerId ??
          rawManufacturer.vehicleManufacturerId ??
          rawManufacturer.VehicleManufacturerId
      );

      return {
        id,
        name: (rawManufacturer.name ??
          rawManufacturer.Name ??
          rawManufacturer.manufacturerName ??
          rawManufacturer.ManufacturerName ??
          "") as string,
        code: (rawManufacturer.code ?? rawManufacturer.Code) as string | undefined
      };
    })
    .filter(
      (manufacturer) =>
        Number.isFinite(manufacturer.id) && manufacturer.id > 0 && manufacturer.name.length > 0
    );
}

function normalizeVehicleModels(
  response: ApiResponse<VehicleModelLookup[]> | VehicleModelLookup[]
) {
  const models = unwrapApiResponse(response);

  return models
    .map((model) => {
      const rawModel = model as VehicleModelLookup & Record<string, unknown>;
      const id = Number(
        rawModel.id ??
          rawModel.Id ??
          rawModel.modelId ??
          rawModel.ModelId ??
          rawModel.vehicleModelId ??
          rawModel.VehicleModelId
      );
      const manufacturerId = Number(
        rawModel.manufacturerId ??
          rawModel.ManufacturerId ??
          rawModel.vehicleManufacturerId ??
          rawModel.VehicleManufacturerId
      );

      return {
        id,
        manufacturerId,
        name: (rawModel.name ??
          rawModel.Name ??
          rawModel.modelName ??
          rawModel.ModelName ??
          "") as string,
        code: (rawModel.code ?? rawModel.Code) as string | undefined
      };
    })
    .filter(
      (model) =>
        Number.isFinite(model.id) &&
        model.id > 0 &&
        Number.isFinite(model.manufacturerId) &&
        model.manufacturerId > 0 &&
        model.name.length > 0
    );
}

function normalizeVehicleRegistration(
  response: ApiResponse<VehicleRegistration> | VehicleRegistration
) {
  const rawVehicle = unwrapApiResponse(response) as VehicleRegistration & Record<string, unknown>;

  return {
    id: (rawVehicle.id ?? rawVehicle.Id) as number | undefined,
    manufacturerId: Number(
      rawVehicle.manufacturerId ??
        rawVehicle.ManufacturerId ??
        rawVehicle.vehicleManufacturerId ??
        rawVehicle.VehicleManufacturerId
    ),
    modelId: Number(
      rawVehicle.modelId ??
        rawVehicle.ModelId ??
        rawVehicle.vehicleModelId ??
        rawVehicle.VehicleModelId
    ),
    year: Number(rawVehicle.year ?? rawVehicle.Year),
    licensePlate: formatSouthAfricanLicensePlate(
      String(
        rawVehicle.licensePlate ??
          rawVehicle.LicensePlate ??
          rawVehicle.registrationNumber ??
          rawVehicle.RegistrationNumber ??
          ""
      )
    ),
    manufacturerName: (rawVehicle.manufacturerName ?? rawVehicle.ManufacturerName) as
      | string
      | undefined,
    modelName: (rawVehicle.modelName ?? rawVehicle.ModelName) as string | undefined,
    status: (rawVehicle.status ?? rawVehicle.Status) as string | undefined,
    createdAt: (rawVehicle.createdAt ?? rawVehicle.CreatedAt) as string | undefined,
    usageType: (rawVehicle.usageType ?? rawVehicle.UsageType ?? "") as string,
    eHailingPlatform: (rawVehicle.eHailingPlatform ?? rawVehicle.EHailingPlatform ?? "") as string,
    rentalAmount: Number(rawVehicle.rentalAmount ?? rawVehicle.RentalAmount ?? 0),
    depositRequired: Boolean(rawVehicle.depositRequired ?? rawVehicle.DepositRequired),
    truckType: (rawVehicle.truckType ?? rawVehicle.TruckType ?? "") as string,
    loadCapacity: (rawVehicle.loadCapacity ?? rawVehicle.LoadCapacity ?? "") as string,
    requiredLicenseCode: (rawVehicle.requiredLicenseCode ??
      rawVehicle.RequiredLicenseCode ??
      "") as string,
    pdpRequired: Boolean(rawVehicle.pdpRequired ?? rawVehicle.PdpRequired),
    longDistance: Boolean(rawVehicle.longDistance ?? rawVehicle.LongDistance),
    hasInsuranceDoc: Boolean(rawVehicle.hasInsuranceDoc ?? rawVehicle.HasInsuranceDoc),
    hasLicenseDisk: Boolean(rawVehicle.hasLicenseDisk ?? rawVehicle.HasLicenseDisk),
    hasRoadworthyCert: Boolean(rawVehicle.hasRoadworthyCert ?? rawVehicle.HasRoadworthyCert),
    hasVehiclePhotos: Boolean(rawVehicle.hasVehiclePhotos ?? rawVehicle.HasVehiclePhotos)
  };
}

function normalizeVehicleRegistrations(
  response: ApiResponse<VehicleRegistration[]> | VehicleRegistration[]
) {
  const vehicles = unwrapApiResponse(response);

  return vehicles.map(normalizeVehicleRegistration);
}

function normalizeProvinceLookups(response: ApiResponse<ProvinceLookup[]> | ProvinceLookup[]) {
  const provinces = unwrapApiResponse(response);

  return provinces
    .map((province) => {
      const rawProvince = province as ProvinceLookup & Record<string, unknown>;

      return {
        id: Number(
          rawProvince.id ?? rawProvince.Id ?? rawProvince.provinceId ?? rawProvince.ProvinceId
        ),
        name: (rawProvince.name ??
          rawProvince.Name ??
          rawProvince.provinceName ??
          rawProvince.ProvinceName ??
          "") as string,
        code: (rawProvince.code ?? rawProvince.Code) as string | undefined
      };
    })
    .filter(
      (province) => Number.isFinite(province.id) && province.id > 0 && province.name.length > 0
    );
}

function normalizeWorkerSearchResult(worker: EmployerWorkerSearchResult) {
  const rawWorker = worker as EmployerWorkerSearchResult & Record<string, unknown>;
  const firstName = (rawWorker.firstName ?? rawWorker.FirstName ?? "") as string;
  const lastName = (rawWorker.lastName ?? rawWorker.LastName ?? "") as string;
  const displayName = (rawWorker.displayName ??
    rawWorker.DisplayName ??
    [firstName, lastName].filter(Boolean).join(" ") ??
    "") as string;
  const occupations = rawWorker.occupations ?? rawWorker.Occupations ?? [];

  return {
    id: String(rawWorker.id ?? rawWorker.Id ?? rawWorker.workerId ?? rawWorker.WorkerId ?? ""),
    displayName,
    maskedName: (rawWorker.maskedName ??
      rawWorker.MaskedName ??
      (displayName ? `${displayName.charAt(0)}***` : "Masked worker")) as string,
    primaryOccupation: (rawWorker.primaryOccupation ??
      rawWorker.PrimaryOccupation ??
      rawWorker.occupationName ??
      rawWorker.OccupationName ??
      "Worker") as string,
    occupations: Array.isArray(occupations) ? occupations.map(String) : [],
    city: (rawWorker.city ?? rawWorker.City ?? "") as string,
    province: (rawWorker.province ??
      rawWorker.Province ??
      rawWorker.provinceName ??
      rawWorker.ProvinceName ??
      "") as string,
    verificationStatus: humanizeValue(
      rawWorker.verificationStatus ??
        rawWorker.VerificationStatus ??
        rawWorker.workerStatus ??
        rawWorker.WorkerStatus
    ),
    yearsExperience: Number(rawWorker.yearsExperience ?? rawWorker.YearsExperience ?? 0),
    isAvailable: booleanValue(rawWorker.isAvailable ?? rawWorker.IsAvailable),
    demandScore: Number(rawWorker.demandScore ?? rawWorker.DemandScore ?? 0),
    trustScore: Number(rawWorker.trustScore ?? rawWorker.TrustScore ?? 0),
    isUnlocked: booleanValue(
      rawWorker.isUnlocked ??
        rawWorker.IsUnlocked ??
        rawWorker.isProfileUnlocked ??
        rawWorker.IsProfileUnlocked ??
        rawWorker.hasUnlocked ??
        rawWorker.HasUnlocked
    )
  };
}

function normalizeWorkerSearchResponse(
  response:
    | ApiResponse<EmployerWorkerSearchResponse>
    | EmployerWorkerSearchResponse
    | EmployerWorkerSearchResult[]
) {
  const payload = unwrapApiResponse(response);

  if (Array.isArray(payload)) {
    return {
      data: payload.map(normalizeWorkerSearchResult),
      page: 1,
      pageSize: payload.length,
      total: payload.length
    };
  }

  const rawPayload = payload as EmployerWorkerSearchResponse & Record<string, unknown>;
  const data = rawPayload.data ?? rawPayload.Data ?? rawPayload.items ?? rawPayload.Items ?? [];

  return {
    data: Array.isArray(data) ? data.map(normalizeWorkerSearchResult) : [],
    page: Number(rawPayload.page ?? rawPayload.Page ?? 1),
    pageSize: Number(rawPayload.pageSize ?? rawPayload.PageSize ?? 10),
    total: Number(
      rawPayload.total ?? rawPayload.Total ?? rawPayload.totalCount ?? rawPayload.TotalCount ?? 0
    )
  };
}

function normalizeWorkerProfilePreview(
  response: ApiResponse<EmployerWorkerProfilePreview> | EmployerWorkerProfilePreview
) {
  const rawPreview = unwrapApiResponse(response) as EmployerWorkerProfilePreview &
    Record<string, unknown>;
  const searchShape = normalizeWorkerSearchResult(rawPreview);
  const location =
    ((rawPreview.location ?? rawPreview.Location) as string | undefined) ??
    [searchShape.city, searchShape.province].filter(Boolean).join(", ");

  const rawOccupations = rawPreview.occupations ?? rawPreview.Occupations ?? [];
  const firstOccupation =
    Array.isArray(rawOccupations) &&
    rawOccupations.length > 0 &&
    typeof rawOccupations[0] === "object" &&
    rawOccupations[0] !== null
      ? (rawOccupations[0] as Record<string, unknown>)
      : null;
  const hasPendingHireRequest = booleanValue(
    rawPreview.hasPendingHireRequest ?? rawPreview.HasPendingHireRequest,
    false
  );
  const hasHireCredits = booleanValue(
    rawPreview.hasHireCredits ?? rawPreview.HasHireCredits,
    false
  );

  return {
    ...searchShape,
    email: (rawPreview.email ??
      rawPreview.Email ??
      rawPreview.contactEmail ??
      rawPreview.ContactEmail ??
      rawPreview.emailAddress ??
      rawPreview.EmailAddress) as string | undefined,
    phone: (rawPreview.phone ??
      rawPreview.Phone ??
      rawPreview.phoneNumber ??
      rawPreview.PhoneNumber ??
      rawPreview.contactPhone ??
      rawPreview.ContactPhone ??
      rawPreview.mobile ??
      rawPreview.Mobile ??
      rawPreview.mobileNumber ??
      rawPreview.MobileNumber ??
      rawPreview.cellNumber ??
      rawPreview.CellNumber) as string | undefined,
    maskedEmail: (rawPreview.maskedEmail ??
      rawPreview.MaskedEmail ??
      "Hidden until unlock") as string,
    maskedPhone: (rawPreview.maskedPhone ??
      rawPreview.MaskedPhone ??
      "Hidden until unlock") as string,
    location,
    availabilityLabel: (rawPreview.availabilityLabel ??
      rawPreview.AvailabilityLabel ??
      (searchShape.isAvailable ? "Available for work" : "Not available")) as string,
    canSendHireRequest: booleanValue(
      rawPreview.canSendHireRequest ?? rawPreview.CanSendHireRequest,
      searchShape.isUnlocked && hasHireCredits && !hasPendingHireRequest
    ),
    hasHireCredits,
    hasPendingHireRequest,
    canUnlock: booleanValue(rawPreview.canUnlock ?? rawPreview.CanUnlock, !searchShape.isUnlocked),
    unlockReason: (rawPreview.unlockReason ?? rawPreview.UnlockReason) as string | undefined,
    unlockPrice: Number(
      rawPreview.unlockPrice ??
        rawPreview.UnlockPrice ??
        rawPreview.unlockAmount ??
        rawPreview.UnlockAmount ??
        0
    ),
    unlockCurrency: (rawPreview.unlockCurrency ??
      rawPreview.UnlockCurrency ??
      rawPreview.currency ??
      rawPreview.Currency ??
      "ZAR") as string,
    summary: (rawPreview.summary ?? rawPreview.Summary) as string | undefined,
    profileOccupationId:
      Number(
        rawPreview.profileOccupationId ??
          rawPreview.ProfileOccupationId ??
          firstOccupation?.id ??
          firstOccupation?.Id ??
          0
      ) || undefined,
    occupationId:
      Number(
        rawPreview.occupationId ??
          rawPreview.OccupationId ??
          firstOccupation?.occupationId ??
          firstOccupation?.OccupationId ??
          0
      ) || undefined,
    occupationCategoryId:
      Number(
        rawPreview.occupationCategoryId ??
          rawPreview.OccupationCategoryId ??
          firstOccupation?.categoryId ??
          firstOccupation?.CategoryId ??
          firstOccupation?.occupationCategoryId ??
          firstOccupation?.OccupationCategoryId ??
          0
      ) || undefined
  };
}

function normalizeSubscriptionPlan(plan: SubscriptionPlan) {
  const rawPlan = plan as SubscriptionPlan & Record<string, unknown>;
  const features = rawPlan.features ?? rawPlan.Features ?? [];

  return {
    id: Number(
      rawPlan.id ?? rawPlan.Id ?? rawPlan.subscriptionPlanId ?? rawPlan.SubscriptionPlanId
    ),
    code: (rawPlan.code ?? rawPlan.Code ?? "") as string,
    name: (rawPlan.name ?? rawPlan.Name ?? "") as string,
    description: (rawPlan.description ?? rawPlan.Description ?? "") as string,
    amount: Number(rawPlan.amount ?? rawPlan.Amount ?? rawPlan.price ?? rawPlan.Price ?? 0),
    currency: (rawPlan.currency ?? rawPlan.Currency ?? "ZAR") as string,
    billingInterval: humanizeValue(
      rawPlan.billingInterval ??
        rawPlan.BillingInterval ??
        rawPlan.interval ??
        rawPlan.Interval ??
        "monthly"
    ),
    features: Array.isArray(features) ? features.map(String) : [],
    isCurrentPlan: Boolean(rawPlan.isCurrentPlan ?? rawPlan.IsCurrentPlan ?? false)
  };
}

function normalizeSubscriptionStatus(status: unknown) {
  if (!status || typeof status !== "object") {
    return null;
  }

  const rawStatus = status as Record<string, unknown>;

  return {
    planId:
      Number(
        rawStatus.planId ??
          rawStatus.PlanId ??
          rawStatus.subscriptionPlanId ??
          rawStatus.SubscriptionPlanId
      ) || undefined,
    planName: (rawStatus.planName ?? rawStatus.PlanName) as string | undefined,
    status: humanizeValue(rawStatus.status ?? rawStatus.Status),
    renewsAt: (rawStatus.renewsAt ?? rawStatus.RenewsAt) as string | null | undefined,
    expiresAt: (rawStatus.expiresAt ?? rawStatus.ExpiresAt) as string | null | undefined
  };
}

function normalizeSubscriptionPlansResponse(
  response:
    | ApiResponse<SubscriptionPlansResponse | SubscriptionPlan[]>
    | SubscriptionPlansResponse
    | SubscriptionPlan[]
) {
  const payload = unwrapApiResponse(response);

  if (Array.isArray(payload)) {
    return {
      plans: payload.map(normalizeSubscriptionPlan),
      activeSubscription: null
    };
  }

  const rawPayload = payload as SubscriptionPlansResponse & Record<string, unknown>;
  const plans = rawPayload.plans ?? rawPayload.Plans ?? rawPayload.data ?? rawPayload.Data ?? [];
  const activeSubscription =
    rawPayload.activeSubscription ??
    rawPayload.ActiveSubscription ??
    rawPayload.subscription ??
    rawPayload.Subscription ??
    null;

  return {
    plans: Array.isArray(plans) ? plans.map(normalizeSubscriptionPlan) : [],
    activeSubscription: normalizeSubscriptionStatus(activeSubscription)
  };
}

function normalizeSubscriptionPayment(payment: SubscriptionPaymentResponse) {
  const rawPayment = payment as SubscriptionPaymentResponse & Record<string, unknown>;

  return {
    paymentId: Number(rawPayment.paymentId ?? rawPayment.PaymentId),
    paymentReference: (rawPayment.paymentReference ?? rawPayment.PaymentReference ?? "") as string,
    provider: (rawPayment.provider ?? rawPayment.Provider ?? "") as string,
    providerReference: (rawPayment.providerReference ??
      rawPayment.ProviderReference ??
      "") as string,
    paymentUrl: (rawPayment.paymentUrl ?? rawPayment.PaymentUrl ?? "") as string,
    amount: Number(rawPayment.amount ?? rawPayment.Amount ?? 0),
    currency: (rawPayment.currency ?? rawPayment.Currency ?? "ZAR") as string,
    status: (rawPayment.status ?? rawPayment.Status ?? "Pending") as string | number,
    paymentType: (rawPayment.paymentType ?? rawPayment.PaymentType ?? "Subscription") as
      | string
      | number,
    paidAt: (rawPayment.paidAt ?? rawPayment.PaidAt) as string | null | undefined,
    retryCount: Number(rawPayment.retryCount ?? rawPayment.RetryCount ?? 0),
    nextRetryAt: (rawPayment.nextRetryAt ?? rawPayment.NextRetryAt) as string | null | undefined
  };
}

function normalizeHireRequest(response: ApiResponse<HireRequestResponse> | HireRequestResponse) {
  const rawRequest = unwrapApiResponse(response) as HireRequestResponse & Record<string, unknown>;

  const remainingHireCredits =
    rawRequest.remainingHireCredits !== undefined
      ? Number(rawRequest.remainingHireCredits)
      : rawRequest.RemainingHireCredits !== undefined
        ? Number(rawRequest.RemainingHireCredits)
        : undefined;

  return {
    id: Number(rawRequest.id ?? rawRequest.Id),
    workerProfileId: String(rawRequest.workerProfileId ?? rawRequest.WorkerProfileId ?? ""),
    role: (rawRequest.role ??
      rawRequest.Role ??
      rawRequest.jobTitle ??
      rawRequest.JobTitle ??
      "") as string,
    status: humanizeValue(rawRequest.status ?? rawRequest.Status ?? "Pending"),
    createdAt: (rawRequest.createdAt ?? rawRequest.CreatedAt ?? new Date().toISOString()) as string,
    ...(remainingHireCredits !== undefined && { remainingHireCredits })
  };
}

function normalizeEmployerHireRequestListItem(request: EmployerHireRequestListItem) {
  const rawRequest = request as EmployerHireRequestListItem & Record<string, unknown>;
  const workerName = (rawRequest.workerName ??
    rawRequest.WorkerName ??
    rawRequest.displayName ??
    rawRequest.DisplayName ??
    "") as string;
  const maskedWorkerName = (rawRequest.maskedWorkerName ??
    rawRequest.MaskedWorkerName ??
    rawRequest.maskedName ??
    rawRequest.MaskedName ??
    "") as string;
  const city = (rawRequest.city ?? rawRequest.City ?? "") as string;
  const province = (rawRequest.province ?? rawRequest.Province ?? "") as string;
  const location = (rawRequest.location ??
    rawRequest.Location ??
    [city, province].filter(Boolean).join(", ")) as string;
  const status = humanizeValue(rawRequest.status ?? rawRequest.Status ?? "Pending");
  const canStart = Boolean(
    rawRequest.canStart ?? rawRequest.CanStart ?? status.toLowerCase() === "accepted"
  );
  const canComplete = Boolean(rawRequest.canComplete ?? rawRequest.CanComplete ?? false);

  return {
    id: Number(
      rawRequest.id ?? rawRequest.Id ?? rawRequest.hireRequestId ?? rawRequest.HireRequestId
    ),
    workerProfileId: String(
      rawRequest.workerProfileId ??
        rawRequest.WorkerProfileId ??
        rawRequest.workerId ??
        rawRequest.WorkerId ??
        ""
    ),
    workerName,
    maskedWorkerName: maskedWorkerName || (workerName ? `${workerName.charAt(0)}***` : "Worker"),
    primaryOccupation: (rawRequest.primaryOccupation ??
      rawRequest.PrimaryOccupation ??
      rawRequest.occupationName ??
      rawRequest.OccupationName ??
      "Worker") as string,
    location: location || "Location not provided",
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
    workLocation: (rawRequest.workLocation ?? rawRequest.WorkLocation ?? "") as string,
    message: (rawRequest.message ?? rawRequest.Message ?? rawRequest.notes ?? rawRequest.Notes) as
      | string
      | undefined,
    createdAt: (rawRequest.createdAt ?? rawRequest.CreatedAt ?? new Date().toISOString()) as string,
    respondedAt: (rawRequest.respondedAt ?? rawRequest.RespondedAt) as string | null | undefined,
    canStart,
    canComplete
  };
}

function normalizeEmployerHireRequestsResponse(
  response:
    | ApiResponse<EmployerHireRequestsResponse>
    | EmployerHireRequestsResponse
    | EmployerHireRequestListItem[]
) {
  const payload = unwrapApiResponse(response);

  if (Array.isArray(payload)) {
    return {
      data: payload.map(normalizeEmployerHireRequestListItem),
      page: 1,
      pageSize: payload.length,
      total: payload.length
    };
  }

  const rawPayload = payload as EmployerHireRequestsResponse & Record<string, unknown>;
  const data = rawPayload.data ?? rawPayload.Data ?? rawPayload.items ?? rawPayload.Items ?? [];

  return {
    data: Array.isArray(data) ? data.map(normalizeEmployerHireRequestListItem) : [],
    page: Number(rawPayload.page ?? rawPayload.Page ?? 1),
    pageSize: Number(rawPayload.pageSize ?? rawPayload.PageSize ?? 10),
    total: Number(
      rawPayload.total ?? rawPayload.Total ?? rawPayload.totalCount ?? rawPayload.TotalCount ?? 0
    )
  };
}

function normalizeCapabilitySubProfile(
  raw: Record<string, unknown>
): EmployerWorkerCapabilitySubProfile {
  const specific = raw.occupationSpecificData ?? raw.OccupationSpecificData;
  return {
    workerProfileId: Number(raw.workerProfileId ?? raw.WorkerProfileId ?? 0),
    occupationSlug: String(raw.occupationSlug ?? raw.OccupationSlug ?? ""),
    yearsExperience: Number(raw.yearsExperience ?? raw.YearsExperience ?? 0),
    experienceLevel: String(raw.experienceLevel ?? raw.ExperienceLevel ?? "junior"),
    workTypes: Array.isArray(raw.workTypes ?? raw.WorkTypes)
      ? ((raw.workTypes ?? raw.WorkTypes) as string[])
      : [],
    emergencyCallout: Boolean(raw.emergencyCallout ?? raw.EmergencyCallout ?? false),
    ownTools: Boolean(raw.ownTools ?? raw.OwnTools ?? false),
    occupationSpecificData: specific ? (specific as Record<string, unknown>) : null,
    updatedAt: String(raw.updatedAt ?? raw.UpdatedAt ?? new Date().toISOString())
  };
}

function normalizeCapabilityCertification(
  raw: Record<string, unknown>
): EmployerWorkerCertification {
  return {
    id: Number(raw.id ?? raw.Id ?? 0),
    workerProfileId: Number(raw.workerProfileId ?? raw.WorkerProfileId ?? 0),
    occupationSlug: String(raw.occupationSlug ?? raw.OccupationSlug ?? ""),
    certificationTypeKey: String(raw.certificationTypeKey ?? raw.CertificationTypeKey ?? ""),
    certificateName: String(raw.certificateName ?? raw.CertificateName ?? ""),
    issuingAuthority: (raw.issuingAuthority ?? raw.IssuingAuthority) as string | undefined,
    certificateNumber: (raw.certificateNumber ?? raw.CertificateNumber) as string | undefined,
    issueDate: (raw.issueDate ?? raw.IssueDate) as string | undefined,
    expiryDate: (raw.expiryDate ?? raw.ExpiryDate) as string | undefined,
    status: String(raw.status ?? raw.Status ?? "Uploaded"),
    fileName: String(raw.fileName ?? raw.FileName ?? ""),
    contentType: String(raw.contentType ?? raw.ContentType ?? ""),
    size: (raw.size ?? raw.Size) as number | undefined,
    uploadedAt: String(raw.uploadedAt ?? raw.UploadedAt ?? new Date().toISOString()),
    verifiedAt: (raw.verifiedAt ?? raw.VerifiedAt) as string | undefined,
    verificationNotes: (raw.verificationNotes ?? raw.VerificationNotes) as string | undefined,
    isExpired: Boolean(raw.isExpired ?? raw.IsExpired ?? false),
    isExpiringSoon: Boolean(raw.isExpiringSoon ?? raw.IsExpiringSoon ?? false)
  };
}

function normalizeWorkerDocumentSummary(
  raw: Record<string, unknown>
): EmployerWorkerDocumentSummary {
  return {
    documentId: Number(raw.documentId ?? raw.DocumentId ?? 0),
    documentType: String(raw.documentType ?? raw.DocumentType ?? ""),
    verificationStatus: String(raw.verificationStatus ?? raw.VerificationStatus ?? "Submitted"),
    verifiedAt: (raw.verifiedAt ?? raw.VerifiedAt) as string | null | undefined,
    expiresAt: (raw.expiresAt ?? raw.ExpiresAt) as string | null | undefined,
    maskedDocumentReference: String(
      raw.maskedDocumentReference ?? raw.MaskedDocumentReference ?? ""
    ),
    isLatestAttempt: Boolean(raw.isLatestAttempt ?? raw.IsLatestAttempt ?? false)
  };
}

function normalizeWorkerDocumentSummaries(
  response: ApiResponse<EmployerWorkerDocumentSummary[]> | EmployerWorkerDocumentSummary[]
): EmployerWorkerDocumentSummary[] {
  const list = unwrapApiResponse(response) as unknown[];
  if (!Array.isArray(list)) return [];
  return list.map((item) => normalizeWorkerDocumentSummary(item as Record<string, unknown>));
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
    isMasked: Boolean(raw.isMasked ?? raw.IsMasked ?? true),
    checks: Array.isArray(checks) ? checks.map(normalizeEvidenceCheck) : [],
    documents: Array.isArray(documents) ? documents.map(normalizeEvidenceDocument) : [],
    certifications: Array.isArray(certifications)
      ? certifications.map(normalizeEvidenceCertification)
      : []
  };
}

function normalizeWorkerCapabilityProfile(
  response: ApiResponse<EmployerWorkerCapabilityProfile> | EmployerWorkerCapabilityProfile
): EmployerWorkerCapabilityProfile {
  const raw = unwrapApiResponse(response) as unknown as Record<string, unknown>;
  const profilesRaw = (raw.profiles ?? raw.Profiles ?? {}) as Record<string, unknown>;
  const certsRaw = (raw.certifications ?? raw.Certifications ?? []) as Record<string, unknown>[];

  const profiles: Record<string, EmployerWorkerCapabilitySubProfile> = {};
  for (const [slug, profile] of Object.entries(profilesRaw)) {
    profiles[slug] = normalizeCapabilitySubProfile(profile as Record<string, unknown>);
  }

  return {
    workerProfileId: Number(raw.workerProfileId ?? raw.WorkerProfileId ?? 0),
    profiles,
    certifications: Array.isArray(certsRaw) ? certsRaw.map(normalizeCapabilityCertification) : []
  };
}

function normalizeCertificationFile(
  response: ApiResponse<CertificationFileResponse> | CertificationFileResponse
): CertificationFileResponse {
  const raw = unwrapApiResponse(response) as unknown as Record<string, unknown>;
  return {
    fileName: String(raw.fileName ?? raw.FileName ?? ""),
    contentType: String(raw.contentType ?? raw.ContentType ?? ""),
    fileBase64: String(raw.fileBase64 ?? raw.FileBase64 ?? "")
  };
}

export const employersApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getEmployerCompanyProfile: builder.query<EmployerCompanyProfile, void>({
      query: () => "/employers/company-profile",
      transformResponse: normalizeCompanyProfile,
      providesTags: ["Employer"]
    }),
    saveEmployerCompanyProfile: builder.mutation<EmployerCompanyProfile, EmployerCompanyProfile>({
      query: (body) => ({
        url: "/employers/company-profile",
        method: "PUT",
        body
      }),
      transformResponse: normalizeCompanyProfile,
      invalidatesTags: ["Employer"]
    }),
    getEmployerProfile: builder.query<EmployerProfile, void>({
      query: () => "/employers/profile",
      transformResponse: normalizeEmployerProfile,
      providesTags: ["Employer"]
    }),
    saveEmployerProfile: builder.mutation<EmployerProfile, EmployerProfileRequest>({
      query: (body) => ({
        url: "/employers/profile",
        method: "PUT",
        body
      }),
      transformResponse: normalizeEmployerProfile,
      invalidatesTags: ["Employer"]
    }),
    getEmployerAccessStatus: builder.query<EmployerAccessStatus, void>({
      query: () => "/employers/access",
      transformResponse: normalizeAccessStatus,
      providesTags: ["Employer"]
    }),
    getVehicleManufacturers: builder.query<VehicleManufacturerLookup[], void>({
      query: () => "/lookups/vehicle-manufacturers",
      transformResponse: normalizeVehicleManufacturers,
      providesTags: ["Vehicle"]
    }),
    getVehicleModels: builder.query<VehicleModelLookup[], void>({
      query: () => "/lookups/vehicle-models",
      transformResponse: normalizeVehicleModels,
      providesTags: ["Vehicle"]
    }),
    addVehicle: builder.mutation<VehicleRegistration, AddVehicleRequest>({
      query: (body) => ({
        url: "/vehicle/add-vehicle",
        method: "POST",
        body
      }),
      transformResponse: normalizeVehicleRegistration,
      invalidatesTags: ["Vehicle", "Employer"]
    }),
    updateVehicle: builder.mutation<VehicleRegistration, UpdateVehicleRequest>({
      query: ({ id, ...body }) => ({
        url: `/vehicle/${id}`,
        method: "PUT",
        body
      }),
      transformResponse: normalizeVehicleRegistration,
      invalidatesTags: ["Vehicle", "Employer"]
    }),
    getEmployerVehicles: builder.query<VehicleRegistration[], void>({
      query: () => "/vehicle/employer-vehicles",
      transformResponse: normalizeVehicleRegistrations,
      providesTags: ["Vehicle"]
    }),
    getProvinceLookups: builder.query<ProvinceLookup[], void>({
      query: () => "/lookups/provinces",
      transformResponse: normalizeProvinceLookups,
      providesTags: ["Employer"]
    }),
    searchEmployerWorkers: builder.query<EmployerWorkerSearchResponse, EmployerWorkerSearchFilters>(
      {
        query: (params) => ({
          url: "/employers/workers/search",
          params
        }),
        transformResponse: normalizeWorkerSearchResponse,
        providesTags: ["Worker", "Employer"]
      }
    ),
    getEmployerWorkerProfilePreview: builder.query<EmployerWorkerProfilePreview, string>({
      query: (id) => `/employers/workers/${encodeURIComponent(id)}`,
      transformResponse: normalizeWorkerProfilePreview,
      providesTags: ["Worker", "Employer"]
    }),
    getSubscriptionPlans: builder.query<SubscriptionPlansResponse, void>({
      query: () => "/subscriptions",
      transformResponse: normalizeSubscriptionPlansResponse,
      providesTags: ["Employer"]
    }),
    createSubscriptionPayment: builder.mutation<
      SubscriptionPaymentResponse,
      CreateSubscriptionPaymentRequest
    >({
      query: (body) => ({
        url: "/subscriptions/payments",
        method: "POST",
        body
      }),
      transformResponse: (
        response: ApiResponse<SubscriptionPaymentResponse> | SubscriptionPaymentResponse
      ) => normalizeSubscriptionPayment(unwrapApiResponse(response)),
      invalidatesTags: ["Employer"]
    }),
    changeSubscriptionPlan: builder.mutation<
      SubscriptionPaymentResponse,
      ChangeSubscriptionPlanRequest
    >({
      query: (body) => ({
        url: "/subscriptions/change",
        method: "POST",
        body
      }),
      transformResponse: (
        response: ApiResponse<SubscriptionPaymentResponse> | SubscriptionPaymentResponse
      ) => normalizeSubscriptionPayment(unwrapApiResponse(response)),
      invalidatesTags: ["Payment", "Employer"]
    }),
    getSubscriptionPayment: builder.query<SubscriptionPaymentResponse, string>({
      query: (paymentReference) => `/payments/${encodeURIComponent(paymentReference)}`,
      transformResponse: (
        response: ApiResponse<SubscriptionPaymentResponse> | SubscriptionPaymentResponse
      ) => normalizeSubscriptionPayment(unwrapApiResponse(response)),
      providesTags: ["Payment", "Employer"]
    }),
    createProfileUnlockPayment: builder.mutation<
      SubscriptionPaymentResponse,
      CreateProfileUnlockPaymentRequest
    >({
      query: (body) => ({
        url: "/payments/profile-unlocks",
        method: "POST",
        body
      }),
      transformResponse: (
        response: ApiResponse<SubscriptionPaymentResponse> | SubscriptionPaymentResponse
      ) => normalizeSubscriptionPayment(unwrapApiResponse(response)),
      invalidatesTags: ["Payment", "Worker", "Employer"]
    }),
    createHireRequest: builder.mutation<HireRequestResponse, CreateHireRequestRequest>({
      query: (body) => ({
        url: "/hiring/employer/requests",
        method: "POST",
        body
      }),
      transformResponse: normalizeHireRequest,
      invalidatesTags: ["Billing", "Employer", "Worker"]
    }),
    getEmployerHireRequests: builder.query<
      EmployerHireRequestsResponse,
      EmployerHireRequestFilters
    >({
      query: (params) => ({
        url: "/hiring/employer/requests",
        params
      }),
      transformResponse: normalizeEmployerHireRequestsResponse,
      providesTags: ["Employer"]
    }),
    startHireRequest: builder.mutation<HireRequestResponse, number>({
      query: (hireRequestId) => ({
        url: `/hiring/requests/${encodeURIComponent(String(hireRequestId))}/start`,
        method: "POST"
      }),
      transformResponse: normalizeHireRequest,
      invalidatesTags: ["Employer", "Worker"]
    }),
    getEmployerWorkerCapabilityProfile: builder.query<EmployerWorkerCapabilityProfile, number>({
      query: (workerProfileId) =>
        `/employers/workers/${encodeURIComponent(String(workerProfileId))}/capability`,
      transformResponse: normalizeWorkerCapabilityProfile,
      providesTags: ["Worker"]
    }),
    getEmployerWorkerCertificationFile: builder.query<
      CertificationFileResponse,
      { workerProfileId: number; certificationId: number }
    >({
      query: ({ workerProfileId, certificationId }) =>
        `/employers/workers/${encodeURIComponent(String(workerProfileId))}/certifications/${encodeURIComponent(String(certificationId))}/file`,
      transformResponse: normalizeCertificationFile
    }),
    getEmployerWorkerDocuments: builder.query<EmployerWorkerDocumentSummary[], number>({
      query: (workerProfileId) =>
        `/employers/workers/${encodeURIComponent(String(workerProfileId))}/documents`,
      transformResponse: normalizeWorkerDocumentSummaries,
      providesTags: ["Worker"]
    }),
    getEmployerWorkerVerificationEvidence: builder.query<WorkerVerificationEvidence, number>({
      query: (workerProfileId) =>
        `/employers/workers/${encodeURIComponent(String(workerProfileId))}/verification-evidence`,
      transformResponse: normalizeWorkerVerificationEvidence,
      providesTags: ["Worker", "Verification"]
    })
  })
});

export const {
  useGetEmployerCompanyProfileQuery,
  useSaveEmployerCompanyProfileMutation,
  useGetEmployerProfileQuery,
  useSaveEmployerProfileMutation,
  useGetEmployerAccessStatusQuery,
  useGetVehicleManufacturersQuery,
  useGetVehicleModelsQuery,
  useAddVehicleMutation,
  useUpdateVehicleMutation,
  useGetEmployerVehiclesQuery,
  useGetProvinceLookupsQuery,
  useSearchEmployerWorkersQuery,
  useGetEmployerWorkerProfilePreviewQuery,
  useGetSubscriptionPlansQuery,
  useCreateSubscriptionPaymentMutation,
  useChangeSubscriptionPlanMutation,
  useGetSubscriptionPaymentQuery,
  useCreateProfileUnlockPaymentMutation,
  useCreateHireRequestMutation,
  useGetEmployerHireRequestsQuery,
  useStartHireRequestMutation,
  useGetEmployerWorkerCapabilityProfileQuery,
  useGetEmployerWorkerCertificationFileQuery,
  useLazyGetEmployerWorkerCertificationFileQuery,
  useGetEmployerWorkerDocumentsQuery,
  useGetEmployerWorkerVerificationEvidenceQuery
} = employersApi;
