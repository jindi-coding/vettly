export type OccupationRequirement = {
  id: number;
  occupationCategoryId: number | null;
  occupationId: number | null;
  requirementCode: string;
  requirementName: string;
  requirementType: string;
  requirementLevel: "Required" | "Recommended" | "Optional";
  description: string | null;
  isMandatory: boolean;
  isRecommended: boolean;
  appliesToVerification: boolean;
  appliesToProfileCompleteness: boolean;
  appliesToTrustScore: boolean;
  displayOrder: number;
};

export type OccupationCertificationType = {
  id: number;
  code: string;
  name: string;
  description: string | null;
  requirementLevel: "Required" | "Recommended" | "Optional";
  occupationCategoryId: number | null;
  occupationId: number | null;
  isMandatory: boolean;
  isRecommended: boolean;
  requiresExpiryDate: boolean;
  requiresCertificateNumber: boolean;
  acceptedFileTypes: string;
  trustWeightPercent: number;
  displayOrder: number;
  isUploaded: boolean;
  uploadedCertificationId: number | null;
  uploadedStatus: string | null;
  uploadedAt: string | null;
};

export type WorkerRequirementsResponse = {
  workerProfileId: number;
  occupationCategoryId: number | null;
  occupationCategoryName: string | null;
  occupationIds: number[];
  mandatoryRequirements: OccupationRequirement[];
  recommendedRequirements: OccupationRequirement[];
  optionalRequirements: OccupationRequirement[];
  requiredCertificationTypes: OccupationCertificationType[];
  recommendedCertificationTypes: OccupationCertificationType[];
  optionalCertificationTypes: OccupationCertificationType[];
  missingMandatory: string[];
  canSubmitForVerification: boolean;
};
