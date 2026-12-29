import { isCapabilityComplete, isCapabilityRequired } from '../capabilityRequirements';
import {
  areCertificationsComplete,
  areCertificationsRequired,
  getRequiredCertificationDocuments,
  getRequirementCertificationDocuments,
} from '../certificationRequirements';
import { missingRequirementHref } from '../missingRequirements';
import type { CertificationType, OccupationRequirement, WorkerRequirements } from '../types';

const certification = (overrides: Partial<CertificationType> = {}): CertificationType => ({
  id: 1,
  code: 'WIRE',
  name: 'Wireman licence',
  description: null,
  occupationCategoryId: null,
  occupationId: null,
  isMandatory: true,
  isRecommended: false,
  requiresExpiryDate: false,
  requiresCertificateNumber: false,
  acceptedFileTypes: 'application/pdf',
  trustWeightPercent: 10,
  displayOrder: 0,
  requirementLevel: 'Required',
  isUploaded: false,
  uploadedCertificationId: null,
  uploadedStatus: null,
  uploadedAt: null,
  ...overrides,
});

const requirement = (requirementType: string): OccupationRequirement => ({
  id: 1,
  occupationCategoryId: 1,
  occupationId: null,
  requirementCode: requirementType.toUpperCase(),
  requirementName: requirementType,
  requirementType,
  requirementLevel: 'Required',
  description: null,
  isMandatory: true,
  isRecommended: false,
  displayOrder: 0,
});

const requirements = (overrides: Partial<WorkerRequirements> = {}): WorkerRequirements => ({
  workerProfileId: 1,
  occupationCategoryId: 1,
  occupationCategoryName: 'Technical',
  occupationIds: [1],
  mandatoryRequirements: [],
  recommendedRequirements: [],
  optionalRequirements: [],
  requiredCertificationTypes: [],
  recommendedCertificationTypes: [],
  optionalCertificationTypes: [],
  missingMandatory: [],
  canSubmitForVerification: true,
  ...overrides,
});

describe('certificationRequirements', () => {
  const required = certification({ id: 1 });
  const recommended = certification({ id: 2, requirementLevel: 'Recommended' });
  const optional = certification({ id: 3, requirementLevel: 'Optional' });
  const all = requirements({
    requiredCertificationTypes: [required],
    recommendedCertificationTypes: [recommended],
    optionalCertificationTypes: [optional],
  });

  it('lists every level, and filters the Required ones by level', () => {
    expect(getRequirementCertificationDocuments(all)).toEqual([required, recommended, optional]);
    expect(getRequiredCertificationDocuments(all)).toEqual([required]);
    expect(getRequirementCertificationDocuments(undefined)).toEqual([]);
  });

  it('requires certifications only when a Required one exists', () => {
    expect(areCertificationsRequired(undefined)).toBe(false);
    expect(areCertificationsRequired(requirements())).toBe(false);
    expect(
      areCertificationsRequired(requirements({ recommendedCertificationTypes: [recommended] })),
    ).toBe(false);
    expect(areCertificationsRequired(all)).toBe(true);
  });

  it('is complete once every Required one is uploaded, and trivially with none', () => {
    expect(areCertificationsComplete({ requirements: all })).toBe(false);
    expect(
      areCertificationsComplete({
        requirements: requirements({
          requiredCertificationTypes: [certification({ isUploaded: true })],
          recommendedCertificationTypes: [recommended],
        }),
      }),
    ).toBe(true);
    expect(areCertificationsComplete({ requirements: undefined })).toBe(true);
  });
});

describe('capabilityRequirements', () => {
  it('requires a capability profile from the missing list or a mandatory rule', () => {
    expect(isCapabilityRequired(undefined)).toBe(false);
    expect(isCapabilityRequired(requirements())).toBe(false);
    expect(
      isCapabilityRequired(
        requirements({ missingMandatory: ['Complete your Capability Profile'] }),
      ),
    ).toBe(true);
    expect(
      isCapabilityRequired(
        requirements({ mandatoryRequirements: [requirement('CapabilityProfile')] }),
      ),
    ).toBe(true);
  });

  it('is complete once any occupation has a saved profile', () => {
    expect(isCapabilityComplete(undefined)).toBe(false);
    expect(isCapabilityComplete({ profiles: {} } as never)).toBe(false);
    expect(isCapabilityComplete({ profiles: { electrician: {} } } as never)).toBe(true);
  });
});

describe('missingRequirementHref', () => {
  it('routes each requirement to the screen that fixes it, case-insensitively', () => {
    expect(missingRequirementHref('Capability Profile')).toBe('/capability');
    expect(missingRequirementHref('Valid trade certificate')).toBe('/certifications');
    expect(missingRequirementHref('IDENTITY document')).toBe('/documents');
    expect(missingRequirementHref('Something else')).toBe('/onboarding');
  });
});
