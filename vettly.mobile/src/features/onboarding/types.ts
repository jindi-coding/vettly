// Vettly.Dto shapes for the worker onboarding endpoints. Enums arrive as their names: the API
// registers JsonStringEnumConverter (Vettly.Web/Program.cs).

/** Vettly.Enums.WorkerOnboardingStep */
export type BackendOnboardingStep =
  | 'Profile'
  | 'Address'
  | 'Occupations'
  | 'Documents'
  | 'VerificationSubmission'
  | 'VerificationPayment'
  | 'ReviewStatus';

/** Vettly.Enums.WorkerOnboardingState */
export type OnboardingState =
  | 'Draft'
  | 'ReadyForSubmission'
  | 'SubmittedForVerification'
  | 'Verified'
  | 'Rejected'
  | 'Suspended';

/** Vettly.Enums.PaymentStatus */
export type PaymentStatus =
  'Pending' | 'Processing' | 'Completed' | 'Failed' | 'Cancelled' | 'Refunded' | 'RetryPending';

/** Vettly.Dto.Response.WorkerOnboardingStepProgressDto */
export interface BackendStepProgress {
  step: BackendOnboardingStep;
  label: string;
  isCompleted: boolean;
  isRequired: boolean;
  missingReason: string;
  actionLabel: string;
  actionHref: string;
  statusLabel: string;
}

/** Vettly.Dto.Response.WorkerOnboardingProgressDto — GET workers/onboarding/progress. */
export interface OnboardingProgress {
  profileId: number;
  userId: string;
  workerStatus: string;
  state: OnboardingState;
  completionPercentage: number;
  isDraft: boolean;
  canSubmitForVerification: boolean;
  verificationStatus: string | null;
  paymentStatus: PaymentStatus | null;
  paymentRequired: boolean;
  submittedAt: string | null;
  steps: BackendStepProgress[];
  missingSteps: BackendOnboardingStep[];
  missingStepLabels: string[];
}

/** Vettly.Dto.Response.OccupationRequirementResponseDto */
export interface OccupationRequirement {
  id: number;
  occupationCategoryId: number | null;
  occupationId: number | null;
  requirementCode: string;
  requirementName: string;
  requirementType: string;
  requirementLevel: string;
  description: string | null;
  isMandatory: boolean;
  isRecommended: boolean;
  displayOrder: number;
}

export type RequirementLevel = 'Required' | 'Recommended' | 'Optional';

/** Vettly.Dto.Response.CertificationTypeResponseDto */
export interface CertificationType {
  id: number;
  code: string;
  name: string;
  description: string | null;
  occupationCategoryId: number | null;
  occupationId: number | null;
  isMandatory: boolean;
  isRecommended: boolean;
  requiresExpiryDate: boolean;
  requiresCertificateNumber: boolean;
  /** Comma-separated MIME types. */
  acceptedFileTypes: string;
  trustWeightPercent: number;
  displayOrder: number;
  requirementLevel: RequirementLevel;
  isUploaded: boolean;
  uploadedCertificationId: number | null;
  uploadedStatus: string | null;
  uploadedAt: string | null;
}

/** Vettly.Dto.Response.WorkerRequirementsResponseDto — GET occupation-requirements/worker/me. */
export interface WorkerRequirements {
  workerProfileId: number;
  occupationCategoryId: number | null;
  occupationCategoryName: string | null;
  occupationIds: number[];
  mandatoryRequirements: OccupationRequirement[];
  recommendedRequirements: OccupationRequirement[];
  optionalRequirements: OccupationRequirement[];
  requiredCertificationTypes: CertificationType[];
  recommendedCertificationTypes: CertificationType[];
  optionalCertificationTypes: CertificationType[];
  missingMandatory: string[];
  canSubmitForVerification: boolean;
}

/** Vettly.Dto.Response.WorkerOnboardingResponseDto — what every onboarding save returns. */
export interface OnboardingSaveResult {
  profileId: number;
  userId: string;
  firstName: string;
  lastName: string;
  workerStatus: string;
  completenessPercentage: number;
}

// The client-side checklist (Vettly-fe/src/features/workers/types/worker.types.ts). The
// backend sends seven steps; onboardingProgress adds capability and certifications.

export type WorkerOnboardingStep =
  | 'profile'
  | 'address'
  | 'occupations'
  | 'documents'
  | 'capability'
  | 'certifications'
  | 'verificationSubmission'
  | 'verificationPayment'
  | 'reviewStatus';

export type WorkerOnboardingState =
  | 'draft'
  | 'readyForSubmission'
  | 'submittedForVerification'
  | 'verified'
  | 'rejected'
  | 'suspended';

export interface WorkerOnboardingStepProgress {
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
}

/**
 * What buildOnboardingSteps reads. Looser than OnboardingProgress, as on the web: steps and
 * states may arrive as enum names or numbers, and are normalized before use.
 */
export interface WorkerOnboardingProgress {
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
  steps: (Omit<WorkerOnboardingStepProgress, 'step'> & { step: string | number })[];
  missingSteps: (string | number)[];
  missingStepLabels: string[];
}
