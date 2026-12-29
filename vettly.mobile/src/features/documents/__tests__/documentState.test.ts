import { describeTypes, formatFileSize, validateFile } from '@/features/uploads/blobUpload';

import type { DocumentRequirement, WorkerDocument } from '../documentsApi';
import {
  attemptsByType,
  defaultExpiryDate,
  documentProgress,
  latestAttempt,
} from '../documentState';

jest.mock('expo-document-picker', () => ({}));
jest.mock('expo-file-system', () => ({ File: class {}, UploadType: {} }));
jest.mock('expo-image-picker', () => ({}));

const document = (overrides: Partial<WorkerDocument>): WorkerDocument => ({
  id: 1,
  documentType: 'Identity',
  status: 'Submitted',
  fileName: 'id.pdf',
  contentType: 'application/pdf',
  size: 1000,
  submittedAt: '2026-10-01T00:00:00Z',
  expiresAt: null,
  reviewedAt: null,
  rejectionReason: '',
  expiryNote: '',
  replacementRequired: false,
  isLatestAttempt: true,
  uploadStatus: 'Uploaded',
  ...overrides,
});

const requirement = (overrides: Partial<DocumentRequirement>): DocumentRequirement => ({
  documentType: 'Identity',
  name: 'Identity document',
  label: '',
  description: '',
  isRequired: true,
  occupationId: null,
  occupationName: '',
  allowedContentTypes: ['application/pdf'],
  maxFileSizeBytes: 10 * 1024 * 1024,
  ...overrides,
});

describe('document attempts', () => {
  it('orders attempts newest first and picks the latest', () => {
    const attempts = attemptsByType([
      document({ id: 1, submittedAt: '2026-09-01T00:00:00Z', isLatestAttempt: false }),
      document({ id: 2, submittedAt: '2026-10-01T00:00:00Z' }),
    ]).get('Identity');

    expect(attempts?.map((attempt) => attempt.id)).toEqual([2, 1]);
    expect(latestAttempt(attempts)?.id).toBe(2);
  });

  it('counts a required document done unless its latest attempt needs replacing', () => {
    const requirements = [
      requirement({}),
      requirement({ documentType: 'ProofOfAddress' }),
      requirement({ documentType: 'Qualification', isRequired: false }),
    ];

    expect(documentProgress(requirements, [document({})])).toMatchObject({
      required: 2,
      done: 1,
      complete: false,
      percent: 50,
    });
    expect(
      documentProgress(requirements, [
        document({}),
        document({ id: 3, documentType: 'ProofOfAddress', status: 'Rejected' }),
      ]).done,
    ).toBe(1);
  });

  it('defaults expiry to six months out', () => {
    expect(defaultExpiryDate(new Date(2026, 0, 15)).getMonth()).toBe(6);
  });
});

describe('file checks', () => {
  it('enforces type and size like DocumentUploadPolicy', () => {
    expect(validateFile({ mimeType: 'image/webp', size: 10 })).toBe(
      'Upload a PDF, JPEG or PNG file.',
    );
    expect(validateFile({ mimeType: 'application/pdf', size: 11 * 1024 * 1024 })).toBe(
      'The file must be 10 MB or smaller.',
    );
    expect(validateFile({ mimeType: 'image/png', size: 2048 })).toBeNull();
  });

  it('formats sizes and type lists', () => {
    expect(formatFileSize(1536)).toBe('2 KB');
    expect(formatFileSize(2.5 * 1024 * 1024)).toBe('2.5 MB');
    expect(describeTypes(['application/pdf'])).toBe('PDF');
  });
});
