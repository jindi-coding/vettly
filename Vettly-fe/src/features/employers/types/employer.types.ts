export type EmployerProfileType = "Individual" | "Company";

export type EmployerProfile = {
  id?: number;
  employerType: EmployerProfileType;
  firstName?: string;
  lastName?: string;
  phoneNumber?: string;
  email?: string;
  address?: string;
  hasSouthAfricanId?: boolean;
  identityNumber?: string;
  passportNumber?: string;
  companyName?: string;
  registrationNumber?: string;
  taxNumber?: string;
  contactPersonName?: string;
  companyPhone?: string;
  companyEmail?: string;
  companyAddress?: string;
  directorFirstName?: string;
  directorLastName?: string;
  directorHasSouthAfricanId?: boolean;
  directorIdentityNumber?: string;
  directorPassportNumber?: string;
};

export type EmployerProfileRequest = EmployerProfile;

export type EmployerCompanyProfile = {
  companyName: string;
  registrationNumber: string;
  taxNumber: string;
  industry: string;
  website: string;
  companyEmail: string;
  companyPhone: string;
  addressLine1: string;
  addressLine2: string;
  city: string;
  province: string;
  postalCode: string;
  countryId: number;
  description: string;
};

export type EmployerAccessAction = {
  key: string;
  label: string;
  description?: string;
  href?: string;
  reason?: string;
};

export type EmployerAccessNextStep = {
  key: string;
  label: string;
  description?: string;
  href?: string;
};

export type EmployerAccessStatus = {
  accessLevel: string;
  subscriptionStatus: string;
  allowedActions: EmployerAccessAction[];
  blockedActions: EmployerAccessAction[];
  nextStep: EmployerAccessNextStep | null;
};

export type VehicleManufacturerLookup = {
  id: number;
  name: string;
  code?: string;
};

export type VehicleModelLookup = {
  id: number;
  manufacturerId: number;
  name: string;
  code?: string;
};

export type AddVehicleRequest = {
  manufacturerId: number;
  modelId: number;
  year: number;
  licensePlate: string;
  usageType?: string;
  // E-Hailing
  eHailingPlatform?: string;
  rentalAmount?: number;
  depositRequired?: boolean;
  // Trucking
  truckType?: string;
  loadCapacity?: string;
  requiredLicenseCode?: string;
  pdpRequired?: boolean;
  longDistance?: boolean;
  // Document readiness
  hasInsuranceDoc?: boolean;
  hasLicenseDisk?: boolean;
  hasRoadworthyCert?: boolean;
  hasVehiclePhotos?: boolean;
};

export type UpdateVehicleRequest = { id: number } & AddVehicleRequest;

export type VehicleRegistration = AddVehicleRequest & {
  id?: number;
  manufacturerName?: string;
  modelName?: string;
  status?: string;
  createdAt?: string;
};

export type ProvinceLookup = {
  id: number;
  name: string;
  code?: string;
};

export type EmployerWorkerSearchFilters = {
  search?: string;
  occupationId?: number;
  provinceId?: number;
  city?: string;
  verificationStatus?: string;
  minExperience?: number;
  maxExperience?: number;
  isAvailable?: boolean;
  sortBy?: "demandScore" | "experience" | "trustScore";
  sortDirection?: "asc" | "desc";
  page: number;
  pageSize: number;
};

export type EmployerWorkerSearchResult = {
  id: string;
  displayName: string;
  maskedName: string;
  primaryOccupation: string;
  occupations: string[];
  city: string;
  province: string;
  verificationStatus: string;
  yearsExperience: number;
  isAvailable: boolean;
  demandScore: number;
  trustScore: number;
  isUnlocked: boolean;
};

export type WorkerCurrentEngagement = {
  role: string;
  budgetRate?: number;
  budgetTypeName?: string;
  endDate?: string;
};

export type EmployerWorkerProfilePreview = EmployerWorkerSearchResult & {
  email?: string;
  phone?: string;
  maskedEmail?: string;
  maskedPhone?: string;
  location: string;
  availabilityLabel: string;
  canSendHireRequest: boolean;
  hasHireCredits: boolean;
  hasPendingHireRequest?: boolean;
  canUnlock: boolean;
  unlockReason?: string;
  unlockPrice?: number;
  unlockCurrency?: string;
  summary?: string;
  profileOccupationId?: number;
  occupationId?: number;
  occupationCategoryId?: number;
  isCurrentlyEmployed?: boolean;
  currentEngagement?: WorkerCurrentEngagement;
};

export type EmployerWorkerSearchResponse = {
  data: EmployerWorkerSearchResult[];
  page: number;
  pageSize: number;
  total: number;
};

export type SubscriptionPlan = {
  id: number;
  code: string;
  name: string;
  description: string;
  amount: number;
  currency: string;
  billingInterval: string;
  features: string[];
  isCurrentPlan: boolean;
};

export type EmployerSubscriptionStatus = {
  planId?: number;
  planName?: string;
  status: string;
  renewsAt?: string | null;
  expiresAt?: string | null;
};

export type SubscriptionPlansResponse = {
  plans: SubscriptionPlan[];
  activeSubscription?: EmployerSubscriptionStatus | null;
};

export type CreateSubscriptionPaymentRequest = {
  subscriptionPlanId: number;
  provider: string;
  idempotencyKey: string;
};

export type ChangeSubscriptionPlanRequest = {
  subscriptionPlanId: number;
  provider?: string;
  idempotencyKey: string;
  autoRenew?: boolean;
};

export type CreateProfileUnlockPaymentRequest = {
  workerProfileId: string;
  provider: string;
  idempotencyKey: string;
  callbackUrl: string;
};

export type SubscriptionPaymentResponse = {
  paymentId: number;
  paymentReference: string;
  provider: string;
  providerReference: string;
  paymentUrl: string;
  amount: number;
  currency: string;
  status: string | number;
  paymentType: string | number;
  paidAt?: string | null;
  retryCount: number;
  nextRetryAt?: string | null;
};

export type CreateHireRequestRequest = {
  workerProfileId: string;
  role: string;
  startDate: string;
  endDate: string | null;
  duration: string;
  budgetRate: number;
  budgetTypeId?: number;
  workLocation: string;
  message: string;
  profileOccupationId?: number;
  employerVehicleId?: number;
  requirementDetails?: Record<string, unknown>;
};

export type HireRequestResponse = {
  id: number;
  workerProfileId: string;
  role: string;
  status: string;
  createdAt: string;
  remainingHireCredits?: number;
};

export type EmployerHireRequestStatus =
  | "Pending"
  | "Accepted"
  | "Rejected"
  | "Started"
  | "Cancelled"
  | string;

export type EmployerHireRequestListItem = {
  id: number;
  workerProfileId: string;
  workerName: string;
  maskedWorkerName: string;
  primaryOccupation: string;
  location: string;
  role: string;
  status: EmployerHireRequestStatus;
  startDate?: string | null;
  endDate?: string | null;
  duration?: string;
  budgetRate: number;
  workLocation: string;
  message?: string;
  createdAt: string;
  respondedAt?: string | null;
  canStart: boolean;
  canComplete?: boolean;
};

export type EmployerHireRequestsResponse = {
  data: EmployerHireRequestListItem[];
  page: number;
  pageSize: number;
  total: number;
};

export type EmployerHireRequestFilters = {
  page: number;
  pageSize: number;
  status?: string;
};

export type EmployerWorkerCapabilitySubProfile = {
  workerProfileId: number;
  occupationSlug: string;
  yearsExperience: number;
  experienceLevel: string;
  workTypes: string[];
  emergencyCallout: boolean;
  ownTools: boolean;
  occupationSpecificData: Record<string, unknown> | null;
  updatedAt: string;
};

export type EmployerWorkerCertification = {
  id: number;
  workerProfileId: number;
  occupationSlug: string;
  certificationTypeKey: string;
  certificateName: string;
  issuingAuthority?: string;
  certificateNumber?: string;
  issueDate?: string;
  expiryDate?: string;
  status: string;
  fileName: string;
  contentType: string;
  size?: number;
  uploadedAt: string;
  verifiedAt?: string;
  verificationNotes?: string;
  isExpired: boolean;
  isExpiringSoon: boolean;
};

export type EmployerWorkerCapabilityProfile = {
  workerProfileId: number;
  profiles: Record<string, EmployerWorkerCapabilitySubProfile>;
  certifications: EmployerWorkerCertification[];
};

export type CertificationFileResponse = {
  fileName: string;
  contentType: string;
  fileBase64: string;
};

export type EmployerWorkerDocumentSummary = {
  documentId: number;
  documentType: string;
  verificationStatus: string;
  verifiedAt?: string | null;
  expiresAt?: string | null;
  maskedDocumentReference: string;
  isLatestAttempt: boolean;
};
