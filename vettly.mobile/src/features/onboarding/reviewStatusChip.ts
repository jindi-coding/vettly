import type { StatusTone } from '@/components/StatusChip';

import {
  isApprovedReviewStatus,
  isExpiredReviewStatus,
  isRejectedReviewStatus,
  normalizeReviewStatus,
  type ReviewableStatus,
} from './reviewStatus';

/** The chip shown beside an uploaded document or certification. */
export function reviewStatusChip(status?: ReviewableStatus): { label: string; tone: StatusTone } {
  if (isApprovedReviewStatus(status)) return { label: 'Approved', tone: 'success' };
  if (isRejectedReviewStatus(status)) return { label: 'Rejected', tone: 'error' };
  if (isExpiredReviewStatus(status)) return { label: 'Expired', tone: 'warning' };
  if (['underreview', 'inreview'].includes(normalizeReviewStatus(status))) {
    return { label: 'Pending review', tone: 'info' };
  }
  return { label: 'Uploaded', tone: 'info' };
}
