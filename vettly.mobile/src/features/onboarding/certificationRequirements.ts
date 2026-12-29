// Ported unchanged from Vettly-fe/src/features/workers/utils/certificationRequirements.ts.

import type { WorkerRequirements } from './types';

export function getRequirementCertificationDocuments(requirements?: WorkerRequirements) {
  if (!requirements) return [];
  return [
    ...requirements.requiredCertificationTypes,
    ...requirements.recommendedCertificationTypes,
    ...(requirements.optionalCertificationTypes ?? []),
  ];
}

export function getRequiredCertificationDocuments(requirements?: WorkerRequirements) {
  return getRequirementCertificationDocuments(requirements).filter(
    (document) => document.requirementLevel === 'Required',
  );
}

export function areCertificationsRequired(requirements?: WorkerRequirements) {
  if (!requirements) return false;
  return getRequiredCertificationDocuments(requirements).length > 0;
}

export function areCertificationsComplete({ requirements }: { requirements?: WorkerRequirements }) {
  return getRequiredCertificationDocuments(requirements).every((document) => document.isUploaded);
}
