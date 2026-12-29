import { requiresReplacement } from '@/features/onboarding/reviewStatus';

import type { DocumentRequirement, DocumentType, WorkerDocument } from './documentsApi';

export const documentTypeLabels: Record<DocumentType, string> = {
  Identity: 'Identity document',
  Passport: 'Passport',
  DriverLicense: 'Driver licence',
  PoliceClearance: 'Police clearance',
  ProofOfAddress: 'Proof of address',
  Qualification: 'Qualification',
  VehicleRegistration: 'Vehicle registration',
  OperatingLicense: 'Operating licence',
};

/** Every attempt per document type, newest first. */
export function attemptsByType(documents: WorkerDocument[]) {
  const map = new Map<DocumentType, WorkerDocument[]>();
  for (const document of documents) {
    map.set(document.documentType, [...(map.get(document.documentType) ?? []), document]);
  }
  for (const attempts of map.values()) {
    attempts.sort((a, b) => new Date(b.submittedAt).getTime() - new Date(a.submittedAt).getTime());
  }
  return map;
}

/** The attempt that counts: the one flagged latest, else the newest. */
export const latestAttempt = (attempts: WorkerDocument[] = []) =>
  attempts.find((attempt) => attempt.isLatestAttempt !== false) ?? attempts[0];

/** A requirement is satisfied by a latest attempt that doesn't need replacing. */
export function documentProgress(requirements: DocumentRequirement[], documents: WorkerDocument[]) {
  const attempts = attemptsByType(documents);
  const required = requirements.filter((requirement) => requirement.isRequired !== false);
  const done = required.filter((requirement) => {
    const latest = latestAttempt(attempts.get(requirement.documentType));
    return Boolean(latest && !requiresReplacement(latest));
  }).length;

  return {
    required: required.length,
    done,
    complete: done === required.length,
    percent: required.length ? Math.round((done / required.length) * 100) : 100,
  };
}

/** Six months from today, the web's default document expiry. */
export function defaultExpiryDate(today = new Date()) {
  const date = new Date(today);
  date.setMonth(date.getMonth() + 6);
  return date;
}
