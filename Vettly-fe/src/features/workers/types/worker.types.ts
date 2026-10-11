export type WorkerVerificationStatus = "pending" | "verified" | "rejected" | "expired";

export type OccupationCapabilityField = {
  id: number;
  occupationCategoryId: number | null;
  occupationId: number | null;
  fieldKey: string;
  label: string;
  fieldType: "checkbox" | "select" | "multiselect" | "number";
  options: string[] | null;
  groupName: string | null;
  displayOrder: number;
};

export type Worker = {
  id: string;
  fullName: string;
  email: string;
  primarySkill: string;
  rating: number;
  verificationStatus: WorkerVerificationStatus;
  documentsCount: number;
  updatedAt: string;
};

export type WorkerFilters = {
  page?: number;
  pageSize?: number;
  search?: string;
  status?: WorkerVerificationStatus;
};

export type CreateWorkerRequest = {
  fullName: string;
  email: string;
  primarySkill: string;
};

export type WorkerOnboardingResponse = {
  profileId: number;
  userId: string;
  firstName: string;
  lastName: string;
  workerStatus: string | number;
  completenessPercentage: number;
  hasCoreProfile: boolean;
  hasOccupation: boolean;
  hasAddress: boolean;
  hasRequiredInformation: boolean;
};

export type WorkerProfileRequest = {
  nationalityId: number;
  currentCountryId: number;
  workCountryId: number;
  hasSouthAfricanId: boolean;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  identityNumber: string;
  passportNumber: string;
  yearsExperience: number;
  isAvailable: boolean;
};

export type WorkerAddressRequest = {
  latitude: number;
  longitude: number;
  location: string;
  city: string;
  province: string;
  addressType: number;
};

export type WorkerRequiredInformationRequest = {
  hasSouthAfricanId: boolean;
  identityNumber: string;
  passportNumber: string;
};

export type CountryLookup = {
  id: number;
  code: string;
  name: string;
  prefix?: string;
  currency?: string;
  timeZone?: string;
};

export type OccupationLookup = {
  id: number;
  code?: string;
  name: string;
  description?: string;
  categoryId?: number;
  categoryCode?: string;
  categoryName?: string;
};

export type WorkerOccupationSelectionRequest = {
  occupationIds: number[];
};

export type WorkerPersistedOccupationSelection = WorkerOccupationSelectionRequest;

export type DocumentTypeValue = number | string;

export type WorkerDocument = {
  id: number;
  documentType: DocumentTypeValue;
  status: number | string;
  fileName: string;
  contentType: string;
  size: number;
  submittedAt: string;
  expiresAt?: string | null;
  reviewedAt?: string | null;
  reviewedByAdminId?: string | null;
  rejectionReason?: string | null;
  expiryNote?: string | null;
  replacementRequired?: boolean;
  isLatestAttempt?: boolean;
  fileBase64?: string | null;
};

export type DocumentRequirementLookup = {
  id?: number;
  documentType: DocumentTypeValue;
  name?: string;
  label?: string;
  description?: string;
  isRequired?: boolean;
  occupationId?: number;
  occupationName?: string;
  allowedContentTypes?: string[];
  maxFileSizeBytes?: number;
};

export type PaymentStatusValue = number | string;

export type PaymentResponse = {
  paymentId: number;
  paymentReference: string;
  provider: string;
  providerReference: string;
  paymentUrl: string;
  amount: number;
  currency: string;
  status: PaymentStatusValue;
  paymentType: number | string;
  paidAt?: string | null;
  retryCount: number;
  nextRetryAt?: string | null;
};

export type CreateVerificationPaymentRequest = {
  profileOccupationId?: number;
  provider: string;
  idempotencyKey: string;
  callbackUrl: string;
  optionalCheckTypes?: Array<string | number>;
};

export type VerificationPricingCheck = {
  checkType: string;
  label: string;
  price: number;
  isRequired: boolean;
};

export type VerificationPricingBreakdown = {
  occupationName: string;
  occupationPricingId: number;
  baseVerificationFee: number;
  checks: VerificationPricingCheck[];
  totalAmount: number;
  currency: string;
};

export type WorkerOnboardingStep =
  | "profile"
  | "address"
  | "occupations"
  | "documents"
  | "capability"
  | "certifications"
  | "verificationSubmission"
  | "verificationPayment"
  | "reviewStatus";

export type WorkerOnboardingState =
  | "draft"
  | "readyForSubmission"
  | "submittedForVerification"
  | "verified"
  | "rejected"
  | "suspended";

export type WorkerOnboardingStepProgress = {
  step: WorkerOnboardingStep;
  label: string;
  isCompleted: boolean;
  isRequired: boolean;
  missingReason: string;
  actionLabel?: string;
  actionHref?: string;
  statusLabel?: string;
  isLocked?: boolean;
  lockReason?: string;
};

export type WorkerOnboardingProgress = {
  profileId: number;
  userId: string;
  workerStatus: string | number;
  state: WorkerOnboardingState | string | number;
  completionPercentage: number;
  isDraft: boolean;
  canSubmitForVerification: boolean;
  verificationStatus?: string | number | null;
  paymentStatus?: string | number | null;
  paymentRequired?: boolean;
  submittedAt?: string | null;
  steps: WorkerOnboardingStepProgress[];
  missingSteps: Array<WorkerOnboardingStep | string | number>;
  missingStepLabels: string[];
};

export type WorkerDemandScore = {
  workerProfileId: number;
  profileOccupationId?: number | null;
  occupationName: string;
  demandScore: number;
  suggestedHourlyRate: number;
  lastCalculated?: string | null;
};

export type WorkerHireRequestStatus =
  | "Pending"
  | "Accepted"
  | "Rejected"
  | "Started"
  | "Cancelled"
  | string;

export type WorkerHireRequestListItem = {
  id: number;
  employerId: string;
  employerName: string;
  companyName: string;
  companyIndustry?: string;
  companyEmail?: string;
  companyPhone?: string;
  role: string;
  status: WorkerHireRequestStatus;
  startDate?: string | null;
  endDate?: string | null;
  duration?: string;
  budgetRate: number;
  budgetTypeId?: number;
  budgetTypeName?: string;
  workLocation: string;
  message?: string;
  profileOccupationId?: number;
  occupationName?: string;
  employerVehicleId?: number;
  requirementDetails?: Record<string, unknown>;
  rejectionReason?: string | null;
  createdAt: string;
  respondedAt?: string | null;
  canAccept: boolean;
  canReject: boolean;
};

export type WorkerHireRequestsResponse = {
  data: WorkerHireRequestListItem[];
  page: number;
  pageSize: number;
  total: number;
};

export type WorkerHireRequestFilters = {
  page: number;
  pageSize: number;
  status?: string;
};

export type RejectHireRequestRequest = {
  hireRequestId: number;
  reason: string;
};
