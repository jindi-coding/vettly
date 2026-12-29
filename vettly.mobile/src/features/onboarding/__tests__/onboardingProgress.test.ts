import {
  buildOnboardingSteps,
  calculateOnboardingCompletionPercentage,
  formatStatus,
  getNextIncompleteStep,
  getStepAnchor,
  getWorkerVerificationStatusLabel,
  hasSubmittedForVerification,
  isVerificationPaymentCompleted,
  isVerificationPaymentPending,
  lockFutureOnboardingSteps,
  normalizeOnboardingState,
  normalizeOnboardingStep,
  onboardingStepOrder,
} from '../onboardingProgress';
import type {
  OnboardingProgress,
  WorkerOnboardingStep,
  WorkerOnboardingStepProgress,
} from '../types';

const backendStep = (step: string | number, isCompleted: boolean, statusLabel = '') => ({
  step: step as OnboardingProgress['steps'][number]['step'],
  label: String(step),
  isCompleted,
  isRequired: true,
  missingReason: `${step} missing`,
  actionLabel: 'Backend action',
  actionHref: '/worker/backend',
  statusLabel,
});

const progress = (overrides: Partial<OnboardingProgress> = {}): OnboardingProgress => ({
  profileId: 1,
  userId: 'u-1',
  workerStatus: 'Pending',
  state: 'Draft',
  completionPercentage: 40,
  isDraft: true,
  canSubmitForVerification: false,
  verificationStatus: null,
  paymentStatus: null,
  paymentRequired: true,
  submittedAt: null,
  steps: [
    backendStep('Profile', true),
    backendStep('Address', true),
    backendStep('Occupations', true),
    backendStep('Documents', false),
    backendStep('VerificationSubmission', false),
    backendStep('VerificationPayment', false),
    backendStep('ReviewStatus', false),
  ],
  missingSteps: [],
  missingStepLabels: [],
  ...overrides,
});

/** Everything up to submission done and paid; only submission and review remain. */
const readyToSubmit = (overrides: Partial<OnboardingProgress> = {}) =>
  progress({
    paymentStatus: 'Completed',
    steps: progress().steps.map((step) => ({
      ...step,
      isCompleted: !['VerificationSubmission', 'ReviewStatus'].includes(step.step),
    })),
    ...overrides,
  });

const byStep = (steps: WorkerOnboardingStepProgress[]) =>
  Object.fromEntries(steps.map((step) => [step.step, step])) as Record<
    WorkerOnboardingStep,
    WorkerOnboardingStepProgress
  >;

describe('step order and routes', () => {
  it('lists payment before submission, as the web checklist does', () => {
    expect(onboardingStepOrder).toEqual([
      'profile',
      'address',
      'occupations',
      'documents',
      'capability',
      'certifications',
      'verificationPayment',
      'verificationSubmission',
      'reviewStatus',
    ]);
  });

  it('maps every step to its screen in this app', () => {
    expect(onboardingStepOrder.map(getStepAnchor)).toEqual([
      '/profile',
      '/address',
      '/occupations',
      '/documents',
      '/capability',
      '/certifications',
      '/payment',
      '/verification-submit',
      '/verification-status',
    ]);
  });
});

describe('buildOnboardingSteps', () => {
  it('opens only the first missing required step and locks the rest behind it', () => {
    const steps = buildOnboardingSteps(progress(), {
      capabilityRequired: false,
      certificationsRequired: false,
    });
    const map = byStep(steps);

    expect(steps.map((step) => step.step)).toEqual(onboardingStepOrder);
    expect(getNextIncompleteStep(steps)?.step).toBe('documents');
    expect(map.documents).toMatchObject({ isLocked: false, actionHref: '/documents' });
    expect(map.verificationPayment).toMatchObject({
      isLocked: true,
      lockReason: 'Complete documents before opening this section.',
    });
  });

  it('replaces backend labels and hrefs with the client ones', () => {
    const map = byStep(buildOnboardingSteps(progress()));

    expect(map.profile).toMatchObject({
      label: 'Profile Info',
      actionLabel: 'Continue profile',
      actionHref: '/profile',
      missingReason: 'Profile missing',
    });
  });

  it('marks capability and certifications not required when no occupation needs them', () => {
    const map = byStep(buildOnboardingSteps(progress()));

    expect(map.capability).toMatchObject({
      isCompleted: true,
      isRequired: false,
      statusLabel: 'Not required',
      isLocked: false,
    });
    expect(map.certifications).toMatchObject({ isCompleted: true, isRequired: false });
  });

  it('sends submission to the capability step while a required profile is missing', () => {
    const steps = buildOnboardingSteps(readyToSubmit(), {
      capabilityRequired: true,
      capabilityComplete: false,
    });
    const map = byStep(steps);

    expect(getNextIncompleteStep(steps)?.step).toBe('capability');
    expect(map.verificationSubmission).toMatchObject({
      isCompleted: false,
      actionLabel: 'Complete capability profile',
      actionHref: '/capability',
      statusLabel: 'Requirements missing',
      isLocked: true,
      lockReason: 'Complete capability profile before opening this section.',
    });
  });

  it('sends submission to certifications when only certifications are missing', () => {
    const map = byStep(
      buildOnboardingSteps(readyToSubmit(), {
        capabilityRequired: true,
        capabilityComplete: true,
        certificationsRequired: true,
        certificationsComplete: false,
      }),
    );

    expect(map.capability).toMatchObject({ isCompleted: true, statusLabel: 'Profiles completed' });
    expect(map.certifications).toMatchObject({ isCompleted: false, isRequired: true });
    expect(map.verificationSubmission).toMatchObject({
      actionHref: '/certifications',
      missingReason:
        'Upload your trade certificates and qualifications before submitting for verification.',
    });
  });

  it('points submission and review at payment while payment is pending', () => {
    const map = byStep(
      buildOnboardingSteps(
        progress({
          paymentStatus: 'Pending',
          steps: progress().steps.map((step) => ({
            ...step,
            isCompleted: step.step === 'Documents' ? true : step.isCompleted,
          })),
        }),
      ),
    );

    expect(map.verificationPayment).toMatchObject({
      isCompleted: false,
      isLocked: false,
      statusLabel: 'Pending',
      actionLabel: 'Complete payment',
    });
    expect(map.verificationSubmission).toMatchObject({
      actionHref: '/payment',
      statusLabel: 'Payment required',
    });
    expect(map.reviewStatus.statusLabel).toBe('Not submitted yet');
  });

  it('treats payment as done when none is required', () => {
    const map = byStep(buildOnboardingSteps(progress({ paymentRequired: false })));

    expect(map.verificationPayment).toMatchObject({
      isCompleted: true,
      isRequired: false,
      statusLabel: 'Not required',
      actionLabel: 'Payment complete',
    });
  });

  it('keeps the backend submission and review state once paid', () => {
    const steps = buildOnboardingSteps(
      progress({
        paymentStatus: 'Completed',
        state: 'SubmittedForVerification',
        verificationStatus: 'UnderReview',
        submittedAt: '2026-10-01T10:00:00Z',
        steps: progress().steps.map((step) =>
          step.step === 'ReviewStatus'
            ? backendStep('ReviewStatus', false, 'Under review')
            : { ...step, isCompleted: true },
        ),
      }),
    );
    const map = byStep(steps);

    expect(map.verificationSubmission.isCompleted).toBe(true);
    expect(map.reviewStatus).toMatchObject({ isCompleted: false, statusLabel: 'Under review' });
    expect(getNextIncompleteStep(steps)?.step).toBe('reviewStatus');
    expect(calculateOnboardingCompletionPercentage(steps)).toBe(89);
  });

  it('derives submission and review from progress when the backend omits those steps', () => {
    const map = byStep(
      buildOnboardingSteps(
        progress({
          state: 'Verified',
          paymentRequired: false,
          submittedAt: '2026-10-01T10:00:00Z',
          steps: progress()
            .steps.slice(0, 4)
            .map((step) => ({ ...step, isCompleted: true })),
        }),
      ),
    );

    expect(map.verificationPayment.actionLabel).toBe('Review payment');
    expect(map.verificationSubmission).toMatchObject({
      isCompleted: true,
      statusLabel: 'Submitted',
    });
    expect(map.reviewStatus).toMatchObject({ isCompleted: true, statusLabel: 'Verified' });
  });

  it('accepts steps, states and payment statuses as enum numbers', () => {
    const map = byStep(
      buildOnboardingSteps(
        progress({
          state: 3 as unknown as OnboardingProgress['state'],
          paymentStatus: 3 as unknown as OnboardingProgress['paymentStatus'],
          steps: [0, 1, 2, 3].map((step) => backendStep(step, true)),
        }),
      ),
    );

    expect(map.documents).toMatchObject({ isCompleted: true, label: 'Documents' });
    expect(map.verificationPayment.isCompleted).toBe(true);
    expect(map.reviewStatus.isCompleted).toBe(true);
  });
});

describe('lockFutureOnboardingSteps', () => {
  const step = (
    name: WorkerOnboardingStep,
    isCompleted: boolean,
    isRequired = true,
  ): WorkerOnboardingStepProgress => ({
    step: name,
    label: name,
    isCompleted,
    isRequired,
    missingReason: '',
    isLocked: true,
    lockReason: 'stale',
  });

  it('never locks optional or completed steps, and clears their stale lock', () => {
    const steps = lockFutureOnboardingSteps([
      step('profile', true),
      step('address', false),
      step('capability', false, false),
      step('documents', false),
    ]);

    expect(steps.map((item) => item.isLocked)).toEqual([false, false, false, true]);
    expect(steps[0].lockReason).toBeUndefined();
    expect(steps[3].lockReason).toBe('Complete address before opening this section.');
  });

  it('reports no next step when the checklist is done', () => {
    expect(getNextIncompleteStep(lockFutureOnboardingSteps([step('profile', true)]))).toBeNull();
    expect(calculateOnboardingCompletionPercentage([])).toBe(0);
  });
});

describe('payment and status helpers', () => {
  it('recognises every completed payment spelling', () => {
    for (const paymentStatus of ['Completed', 'complete', 'PAID', 'approved', '3', 3]) {
      expect(isVerificationPaymentCompleted({ paymentRequired: true, paymentStatus })).toBe(true);
    }
    expect(isVerificationPaymentCompleted({ paymentRequired: true, paymentStatus: 'Failed' })).toBe(
      false,
    );
    expect(isVerificationPaymentCompleted({ paymentRequired: false, paymentStatus: null })).toBe(
      true,
    );
    expect(isVerificationPaymentPending({ paymentRequired: true, paymentStatus: 'Pending' })).toBe(
      true,
    );
    expect(isVerificationPaymentPending({ paymentRequired: false, paymentStatus: null })).toBe(
      false,
    );
  });

  it('labels the verification status, awaiting payment first', () => {
    expect(getWorkerVerificationStatusLabel(progress({ paymentStatus: 'Pending' }))).toBe(
      'Awaiting payment',
    );
    expect(
      getWorkerVerificationStatusLabel(
        progress({ paymentStatus: 'Completed', verificationStatus: 'UnderReview' }),
      ),
    ).toBe('Under review');
    expect(getWorkerVerificationStatusLabel(progress({ paymentRequired: false }))).toBe('Pending');
  });

  it('knows whether the profile was submitted', () => {
    expect(hasSubmittedForVerification({ submittedAt: null })).toBe(false);
    expect(hasSubmittedForVerification({ submittedAt: '2026-10-01T10:00:00Z' })).toBe(true);
  });

  it('formats enum names as sentences', () => {
    expect(formatStatus('ReadyForSubmission')).toBe('Ready for submission');
    expect(formatStatus('retry_pending')).toBe('Retry pending');
    expect(formatStatus(null)).toBe('Not started');
    expect(formatStatus('')).toBe('Not started');
    expect(formatStatus(0)).toBe('0');
  });

  it('normalizes steps and states, falling back to the first of each', () => {
    expect(normalizeOnboardingStep('VerificationPayment')).toBe('verificationPayment');
    expect(normalizeOnboardingStep(5)).toBe('certifications');
    expect(normalizeOnboardingStep('Unknown')).toBe('profile');
    expect(normalizeOnboardingState('SubmittedForVerification')).toBe('submittedForVerification');
    expect(normalizeOnboardingState(5)).toBe('suspended');
    expect(normalizeOnboardingState('Unknown')).toBe('draft');
  });
});
