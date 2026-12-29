import {
  getReviewActionLabel,
  isApprovedReviewStatus,
  isExpiredReviewStatus,
  isPendingReviewStatus,
  isRejectedReviewStatus,
  normalizeReviewStatus,
  requiresReplacement,
} from '../reviewStatus';
import { reviewStatusChip } from '../reviewStatusChip';

describe('reviewStatus', () => {
  it('normalizes case, separators and camel case', () => {
    expect(normalizeReviewStatus('UnderReview')).toBe('underreview');
    expect(normalizeReviewStatus('under_review')).toBe('underreview');
    expect(normalizeReviewStatus('In-Review')).toBe('inreview');
    expect(normalizeReviewStatus(null)).toBe('');
  });

  it('classifies names and numeric enum values', () => {
    expect([isRejectedReviewStatus('Rejected'), isRejectedReviewStatus(3)]).toEqual([true, true]);
    expect([isExpiredReviewStatus('expired'), isExpiredReviewStatus('4')]).toEqual([true, true]);
    expect(['Approved', 'Verified', 2].map(isApprovedReviewStatus)).toEqual([true, true, true]);
    expect(
      [0, 1, 'Pending', 'Uploaded', 'UnderReview', 'InReview'].map(isPendingReviewStatus),
    ).toEqual([true, true, true, true, true, true]);
    expect(isPendingReviewStatus('Approved')).toBe(false);
  });

  it('requires a replacement for a rejected, expired or flagged latest attempt only', () => {
    expect(requiresReplacement({ status: 'Rejected' })).toBe(true);
    expect(requiresReplacement({ status: 4 })).toBe(true);
    expect(requiresReplacement({ status: 'Approved', replacementRequired: true })).toBe(true);
    expect(requiresReplacement({ status: 'Rejected', isLatestAttempt: false })).toBe(false);
    expect(requiresReplacement({ status: 'UnderReview' })).toBe(false);
    expect(requiresReplacement(null)).toBe(false);
  });

  it('labels the action for an attempt', () => {
    expect(getReviewActionLabel({ status: 'Expired' })).toBe('Re-upload required');
    expect(getReviewActionLabel({ status: 'Verified' })).toBe('Approved');
    expect(getReviewActionLabel({ status: 'Uploaded' })).toBe('Awaiting review');
    expect(getReviewActionLabel({ status: 'Unknown' })).toBe('Uploaded');
    expect(getReviewActionLabel(undefined)).toBe('Uploaded');
  });
});

describe('reviewStatusChip', () => {
  it('maps statuses to chip labels and tones', () => {
    expect(reviewStatusChip('Approved')).toEqual({ label: 'Approved', tone: 'success' });
    expect(reviewStatusChip(3)).toEqual({ label: 'Rejected', tone: 'error' });
    expect(reviewStatusChip('Expired')).toEqual({ label: 'Expired', tone: 'warning' });
    expect(reviewStatusChip('InReview')).toEqual({ label: 'Pending review', tone: 'info' });
    expect(reviewStatusChip('Pending')).toEqual({ label: 'Uploaded', tone: 'info' });
  });
});
