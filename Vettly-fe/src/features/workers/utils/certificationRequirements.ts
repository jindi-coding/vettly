import type { WorkerRequirementsResponse } from "@/features/workers/types/requirements.types";

export function getRequirementCertificationDocuments(requirements?: WorkerRequirementsResponse) {
  if (!requirements) return [];
  return [
    ...requirements.requiredCertificationTypes,
    ...requirements.recommendedCertificationTypes,
    ...(requirements.optionalCertificationTypes ?? [])
  ];
}

export function getRequiredCertificationDocuments(requirements?: WorkerRequirementsResponse) {
  return getRequirementCertificationDocuments(requirements).filter(
    (document) => document.requirementLevel === "Required"
  );
}

export function areCertificationsRequired(requirements?: WorkerRequirementsResponse) {
  if (!requirements) return false;
  return getRequiredCertificationDocuments(requirements).length > 0;
}

export function areCertificationsComplete({
  requirements
}: {
  requirements?: WorkerRequirementsResponse;
}) {
  return getRequiredCertificationDocuments(requirements).every((document) => document.isUploaded);
}
