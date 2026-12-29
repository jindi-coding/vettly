import { statusChip } from '../identityStatus';
import { requestLabel, sortTimeline } from '../reviewTimeline';
import { base64Bytes, toJpegDataUri } from '../selfie';
import type { VerificationRequestRecord } from '../verificationApi';

jest.mock('expo-image-manipulator', () => ({ ImageManipulator: {}, SaveFormat: {} }));

const request = (overrides: Partial<VerificationRequestRecord>): VerificationRequestRecord => ({
  id: 1,
  verificationType: 'Identity',
  checkType: null,
  status: 'Submitted',
  failureReason: null,
  requestedAt: '2026-10-01T10:00:00Z',
  completedAt: null,
  isManualReview: false,
  ...overrides,
});

describe('selfie', () => {
  it('measures decoded base64 size, ignoring padding', () => {
    expect(base64Bytes('QUJD')).toBe(3);
    expect(base64Bytes('QUI=')).toBe(2);
    expect(base64Bytes('QQ==')).toBe(1);
  });

  it('builds a JPEG data URI the API can read the content type from', () => {
    expect(toJpegDataUri('QUJD')).toBe('data:image/jpeg;base64,QUJD');
  });
});

describe('statusChip', () => {
  it('labels every VerificationStatus name', () => {
    expect(statusChip('Approved')).toEqual({ label: 'Verified', tone: 'success' });
    expect(statusChip('InProgress').label).toBe('Processing');
    expect(statusChip('UnderReview').label).toBe('Under review');
    expect(statusChip('RequiresManualReview').label).toBe('Manual review');
    expect(statusChip('RequiresResubmission').label).toBe('Resubmit');
    expect(statusChip('ProviderUnavailable').label).toBe('Unavailable');
    expect(statusChip('Revoked').tone).toBe('error');
    expect(statusChip(null).label).toBe('Not started');
  });
});

describe('review timeline', () => {
  it('labels check types, including enum aliases', () => {
    expect(requestLabel(request({ checkType: 'SAID' }))).toBe('SA ID verification');
    expect(requestLabel(request({ checkType: 'SaIdVerification' }))).toBe('SA ID verification');
    expect(requestLabel(request({ checkType: 'FaceMatchHomeAffairs' }))).toBe('Face match');
    expect(requestLabel(request({ checkType: 'AliveDeathStatus' }))).toBe('Alive/death status');
  });

  it('falls back to a readable check or verification type', () => {
    expect(requestLabel(request({ checkType: 'VinDecode' }))).toBe('Vin decode');
    expect(requestLabel(request({ verificationType: 'BackgroundCheck' }))).toBe('Background check');
  });

  it('lists the newest request first', () => {
    const sorted = sortTimeline([
      request({ id: 1, requestedAt: '2026-10-01T10:00:00Z' }),
      request({ id: 2, requestedAt: '2026-10-03T10:00:00Z' }),
      request({ id: 3, requestedAt: '2026-10-03T10:00:00Z' }),
    ]);
    expect(sorted.map((item) => item.id)).toEqual([3, 2, 1]);
  });
});
