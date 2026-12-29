import type { WorkerOnboardingStep, WorkerOnboardingStepProgress } from './types';

/**
 * The step a screen's Continue button leads to: the next one the worker has to do, skipping
 * any that aren't required (capability, certifications or payment, depending on occupation).
 * Null when nothing required follows, so the caller goes back to the hub.
 */
export function getStepAfter(
  steps: WorkerOnboardingStepProgress[],
  after: WorkerOnboardingStep,
): WorkerOnboardingStepProgress | null {
  const index = steps.findIndex((step) => step.step === after);
  return steps.slice(index + 1).find((step) => step.isRequired) ?? null;
}
