import { getStepAfter } from '../nextStep';
import { onboardingStepOrder } from '../onboardingProgress';
import type { WorkerOnboardingStep, WorkerOnboardingStepProgress } from '../types';

const steps = (notRequired: WorkerOnboardingStep[]): WorkerOnboardingStepProgress[] =>
  onboardingStepOrder.map((step) => ({
    step,
    label: step,
    isCompleted: notRequired.includes(step),
    isRequired: !notRequired.includes(step),
    missingReason: '',
  }));

describe('getStepAfter', () => {
  it('goes to the next step when it is required', () => {
    expect(getStepAfter(steps([]), 'documents')?.step).toBe('capability');
    expect(getStepAfter(steps([]), 'capability')?.step).toBe('certifications');
  });

  it('skips steps that are not required', () => {
    expect(getStepAfter(steps(['capability']), 'documents')?.step).toBe('certifications');
    expect(getStepAfter(steps(['capability', 'certifications']), 'documents')?.step).toBe(
      'verificationPayment',
    );
    expect(getStepAfter(steps(['certifications', 'verificationPayment']), 'capability')?.step).toBe(
      'verificationSubmission',
    );
  });

  it('does not skip a required step that is already complete', () => {
    const list = steps([]).map((step) =>
      step.step === 'capability' ? { ...step, isCompleted: true } : step,
    );
    expect(getStepAfter(list, 'documents')?.step).toBe('capability');
  });

  it('returns null when nothing required follows', () => {
    expect(getStepAfter(steps([]), 'reviewStatus')).toBeNull();
  });
});
