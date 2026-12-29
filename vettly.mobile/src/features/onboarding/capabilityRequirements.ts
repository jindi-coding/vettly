import type { CapabilityProfiles } from '@/features/capability/capabilityApi';

import type { WorkerRequirements } from './types';

// The capability options for buildOnboardingSteps, as Vettly-fe/src/pages/worker/onboarding.tsx
// computes them inline.

/** An occupation needs a capability profile, by either the missing list or a mandatory rule. */
export function isCapabilityRequired(requirements?: WorkerRequirements) {
  return Boolean(
    requirements &&
    (requirements.missingMandatory.some((item) =>
      item.toLowerCase().includes('capability profile'),
    ) ||
      requirements.mandatoryRequirements.some(
        (requirement) => requirement.requirementType === 'CapabilityProfile',
      )),
  );
}

export function isCapabilityComplete(capability?: CapabilityProfiles) {
  return Boolean(capability && Object.keys(capability.profiles).length > 0);
}
