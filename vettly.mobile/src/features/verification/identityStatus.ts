import type { StatusTone } from '@/components/StatusChip';

import type { VerifyIdentityResponse, VerifySelfieResponse } from './verificationApi';

/**
 * Identity and selfie check statuses (Vettly.Enums.VerificationStatus names), ported from
 * Vettly-fe/src/features/verification/components/WorkerIdentityVerificationForm.tsx.
 */

const normalize = (status?: string | null) =>
  String(status ?? '')
    .replace(/\s+/g, '')
    .toLowerCase();

export const isAcceptable = (status?: string | null) =>
  ['verified', 'approved'].includes(normalize(status));
export const isProcessing = (status?: string | null) =>
  ['processing', 'inprogress'].includes(normalize(status));
export const isFailed = (status?: string | null) =>
  ['failed', 'rejected', 'providerunavailable'].includes(normalize(status));
export const isDeceased = (lifeStatus?: string | null) => normalize(lifeStatus) === 'deceased';

function rank(status?: string | null) {
  const value = normalize(status);
  if (value === 'verified' || value === 'approved') return 5;
  if (value === 'processing' || value === 'inprogress') return 4;
  if (['submitted', 'pending', 'requiresmanualreview', 'manualreviewrequired'].includes(value)) {
    return 3;
  }
  if (isFailed(status)) return 2;
  if (value === 'notstarted' || value === '') return 1;
  return 0;
}

/** The further-along of a just-returned status and the stored summary's. */
export function pickStatus(local?: string | null, summary?: string | null) {
  if (!local) return summary ?? null;
  if (!summary) return local;
  return rank(summary) >= rank(local) ? summary : local;
}

export function statusChip(status?: string | null): { label: string; tone: StatusTone } {
  const value = normalize(status);
  if (isAcceptable(status)) return { label: 'Verified', tone: 'success' };
  if (isProcessing(status)) return { label: 'Processing', tone: 'info' };
  if (value === 'providerunavailable') return { label: 'Unavailable', tone: 'warning' };
  if (isFailed(status)) return { label: 'Failed', tone: 'error' };
  if (value === 'requiresmanualreview' || value === 'manualreviewrequired') {
    return { label: 'Manual review', tone: 'warning' };
  }
  if (value === 'submitted' || value === 'pending') return { label: 'Pending', tone: 'info' };
  if (value === 'underreview' || value === 'inreview') {
    return { label: 'Under review', tone: 'info' };
  }
  if (value === 'requiresresubmission') return { label: 'Resubmit', tone: 'warning' };
  if (value === 'expired') return { label: 'Expired', tone: 'warning' };
  if (value === 'revoked') return { label: 'Revoked', tone: 'error' };
  return { label: 'Not started', tone: 'neutral' };
}

export type IdentityCheckKey = 'sa-id' | 'alive-death' | 'face-match';

export const checkDescription: Record<IdentityCheckKey, string> = {
  'sa-id': 'Confirms the saved South African ID number is valid and matches your profile.',
  'alive-death':
    'Confirms whether Home Affairs holds a death record for the saved South African ID number.',
  'face-match': 'Matches your selfie against the verified ID record before final submission.',
};

/** The first six digits only, e.g. "900101*******". */
export const maskIdNumber = (idNumber: string) =>
  `${idNumber.slice(0, 6)}${'*'.repeat(Math.max(idNumber.length - 6, 0))}`;

export function identityMessage(result: VerifyIdentityResponse) {
  const status = normalize(result.status);
  if (result.usedCachedSaIdResult || result.usedCachedAliveDeathResult) {
    return 'Already verified with a recent result.';
  }
  if (status === 'processing') return 'Verification is still running and may update shortly.';
  if (status === 'providerunavailable') {
    return 'Verification is temporarily unavailable. Please try again later.';
  }
  if (result.message?.trim()) return result.message;
  if (isAcceptable(result.status)) return 'ID verified.';
  if (status === 'failed') return 'We could not verify the ID from the details provided.';
  if (status === 'requiresmanualreview') return 'This check needs a manual Vettly review.';
  return 'Verification status updated.';
}

export function selfieMessage(result: VerifySelfieResponse) {
  const status = normalize(result.status);
  if (result.usedCachedResult) return 'Already verified with a recent result.';
  if (status === 'processing') {
    return 'Selfie verification is still running and may update shortly.';
  }
  if (status === 'providerunavailable') {
    return 'Selfie verification is temporarily unavailable. Please try again later.';
  }
  if (result.message?.trim()) return result.message;
  if (isAcceptable(result.status)) return 'Selfie matched.';
  if (status === 'failed') return 'We could not match the selfie to the verified ID.';
  if (status === 'requiresmanualreview') return 'This check needs a manual Vettly review.';
  return 'Selfie verification status updated.';
}
