// Ported unchanged from Vettly-fe/src/features/workers/utils/reviewStatus.ts. Statuses arrive as
// Vettly.Enums.VerificationStatus names or their numeric values.

export type ReviewableStatus = string | number | null | undefined;

export type ReviewableAttempt = {
  status?: ReviewableStatus;
  replacementRequired?: boolean;
  isLatestAttempt?: boolean;
};

export function normalizeReviewStatus(status: ReviewableStatus) {
  return String(status ?? '')
    .replace(/([a-z])([A-Z])/g, '$1 $2')
    .replace(/[_-]/g, ' ')
    .toLowerCase()
    .replace(/\s+/g, '');
}

export function isRejectedReviewStatus(status: ReviewableStatus) {
  const normalized = normalizeReviewStatus(status);
  return normalized === '3' || normalized === 'rejected';
}

export function isExpiredReviewStatus(status: ReviewableStatus) {
  const normalized = normalizeReviewStatus(status);
  return normalized === '4' || normalized === 'expired';
}

export function isPendingReviewStatus(status: ReviewableStatus) {
  const normalized = normalizeReviewStatus(status);
  return ['0', '1', 'pending', 'uploaded', 'underreview', 'inreview'].includes(normalized);
}

export function isApprovedReviewStatus(status: ReviewableStatus) {
  const normalized = normalizeReviewStatus(status);
  return ['2', 'approved', 'verified'].includes(normalized);
}

export function requiresReplacement(attempt?: ReviewableAttempt | null) {
  if (!attempt || attempt.isLatestAttempt === false) {
    return false;
  }

  return (
    Boolean(attempt.replacementRequired) ||
    isRejectedReviewStatus(attempt.status) ||
    isExpiredReviewStatus(attempt.status)
  );
}

export function getReviewActionLabel(attempt?: ReviewableAttempt | null) {
  if (requiresReplacement(attempt)) {
    return 'Re-upload required';
  }

  if (isApprovedReviewStatus(attempt?.status)) {
    return 'Approved';
  }

  if (isPendingReviewStatus(attempt?.status)) {
    return 'Awaiting review';
  }

  return 'Uploaded';
}
