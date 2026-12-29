import type { VerificationRequestRecord } from './verificationApi';

const normalize = (value?: string | null) =>
  String(value ?? '')
    .replace(/[\s_-]+/g, '')
    .toLowerCase();

/**
 * Vettly.Enums.VerificationCheckType names, including the aliases the API may serialize instead
 * (SaIdVerification for SAID, FaceMatchHomeAffairs for FaceMatch, and so on).
 */
const checkLabels: Record<string, string> = {
  said: 'SA ID verification',
  saidverification: 'SA ID verification',
  identity: 'Identity check',
  alivedeathstatus: 'Alive/death status',
  enhancedalivedeathstatus: 'Alive/death status',
  facematch: 'Face match',
  facematchhomeaffairs: 'Face match',
  facematchstandard: 'Face match',
  facematchverified: 'Face match',
  passiveliveness: 'Passive liveness',
  homeaffairsidphoto: 'Home Affairs ID photo',
  passportocr: 'Passport check',
  documentverification: 'Document check',
  iddocumentocr: 'Document check',
  manualdocumentreview: 'Manual document review',
  criminalcheck: 'Criminal record check',
  qualificationcheck: 'Qualification check',
  amlpepscreening: 'AML/PEP screening',
  amlpep: 'AML/PEP screening',
};

/** "BackgroundCheck" → "Background check" */
const humanize = (value: string) => {
  const words = value.replace(/([a-z0-9])([A-Z])/g, '$1 $2').toLowerCase();
  return words.charAt(0).toUpperCase() + words.slice(1);
};

export const requestLabel = (
  request: Pick<VerificationRequestRecord, 'checkType' | 'verificationType'>,
) =>
  (request.checkType && checkLabels[normalize(request.checkType)]) ??
  humanize(request.checkType || request.verificationType || 'Verification check');

/** Newest first, like the web's review timeline. */
export const sortTimeline = (requests: VerificationRequestRecord[]) =>
  [...requests].sort(
    (a, b) => new Date(b.requestedAt).getTime() - new Date(a.requestedAt).getTime() || b.id - a.id,
  );
