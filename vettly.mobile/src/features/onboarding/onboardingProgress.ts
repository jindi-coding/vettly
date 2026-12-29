// Ported unchanged from Vettly-fe/src/features/workers/utils/onboardingProgress.ts, except that
// getStepAnchor returns this app's routes ("/profile", not "/worker/profile"). Pure TypeScript:
// callers cast actionHref to an expo-router Href. Keep the logic in step with the web.

import type {
  WorkerOnboardingProgress,
  WorkerOnboardingState,
  WorkerOnboardingStep,
  WorkerOnboardingStepProgress,
} from './types';

const stepByValue: Record<string, WorkerOnboardingStep> = {
  '0': 'profile',
  Profile: 'profile',
  profile: 'profile',
  '1': 'address',
  Address: 'address',
  address: 'address',
  '2': 'occupations',
  Occupations: 'occupations',
  occupations: 'occupations',
  '3': 'documents',
  Documents: 'documents',
  documents: 'documents',
  '4': 'capability',
  Capability: 'capability',
  capability: 'capability',
  '5': 'certifications',
  Certifications: 'certifications',
  certifications: 'certifications',
  '6': 'verificationSubmission',
  VerificationSubmission: 'verificationSubmission',
  verificationSubmission: 'verificationSubmission',
  '7': 'verificationPayment',
  VerificationPayment: 'verificationPayment',
  verificationPayment: 'verificationPayment',
  '8': 'reviewStatus',
  ReviewStatus: 'reviewStatus',
  reviewStatus: 'reviewStatus',
};

const stateByValue: Record<string, WorkerOnboardingState> = {
  '0': 'draft',
  Draft: 'draft',
  draft: 'draft',
  '1': 'readyForSubmission',
  ReadyForSubmission: 'readyForSubmission',
  readyForSubmission: 'readyForSubmission',
  '2': 'submittedForVerification',
  SubmittedForVerification: 'submittedForVerification',
  submittedForVerification: 'submittedForVerification',
  '3': 'verified',
  Verified: 'verified',
  verified: 'verified',
  '4': 'rejected',
  Rejected: 'rejected',
  rejected: 'rejected',
  '5': 'suspended',
  Suspended: 'suspended',
  suspended: 'suspended',
};

export const onboardingStepOrder: WorkerOnboardingStep[] = [
  'profile',
  'address',
  'occupations',
  'documents',
  'capability',
  'certifications',
  'verificationPayment',
  'verificationSubmission',
  'reviewStatus',
];

export const onboardingStepLabels: Record<WorkerOnboardingStep, string> = {
  profile: 'Profile Info',
  address: 'Address',
  occupations: 'Occupations',
  documents: 'Documents',
  capability: 'Capability Profile',
  certifications: 'Certifications',
  verificationSubmission: 'Verification Submission',
  verificationPayment: 'Verification Payment',
  reviewStatus: 'Review Status',
};

const actionLabels: Record<WorkerOnboardingStep, string> = {
  profile: 'Continue profile',
  address: 'Add address',
  occupations: 'Choose occupations',
  documents: 'Upload documents',
  capability: 'Complete capability profile',
  certifications: 'Upload certifications',
  verificationSubmission: 'Confirm identity and submit',
  verificationPayment: 'Complete payment',
  reviewStatus: 'View review status',
};

function normalizePaymentStatus(value?: string | number | null) {
  return String(value ?? '').toLowerCase();
}

export function isVerificationPaymentCompleted(
  progress: Pick<WorkerOnboardingProgress, 'paymentRequired' | 'paymentStatus'>,
) {
  if (!progress.paymentRequired) {
    return true;
  }

  const status = normalizePaymentStatus(progress.paymentStatus);
  return (
    status === '3' ||
    status === 'completed' ||
    status === 'complete' ||
    status === 'paid' ||
    status === 'approved'
  );
}

export function isVerificationPaymentPending(
  progress: Pick<WorkerOnboardingProgress, 'paymentRequired' | 'paymentStatus'>,
) {
  return Boolean(progress.paymentRequired) && !isVerificationPaymentCompleted(progress);
}

export function hasSubmittedForVerification(
  progress: Pick<WorkerOnboardingProgress, 'submittedAt'>,
) {
  return Boolean(progress.submittedAt);
}

export function getWorkerVerificationStatusLabel(progress: WorkerOnboardingProgress) {
  if (isVerificationPaymentPending(progress)) {
    return 'Awaiting payment';
  }

  return formatStatus(progress.verificationStatus ?? progress.workerStatus ?? progress.state);
}

export function normalizeOnboardingStep(
  step: WorkerOnboardingStep | string | number,
): WorkerOnboardingStep {
  return stepByValue[String(step)] ?? 'profile';
}

export function normalizeOnboardingState(
  state: WorkerOnboardingProgress['state'],
): WorkerOnboardingState {
  return stateByValue[String(state)] ?? 'draft';
}

export function formatStatus(value?: string | number | null) {
  if (value === null || value === undefined || value === '') {
    return 'Not started';
  }

  return String(value)
    .replace(/([a-z])([A-Z])/g, '$1 $2')
    .replace(/_/g, ' ')
    .toLowerCase()
    .replace(/^\w/, (letter) => letter.toUpperCase());
}

export function getStepAnchor(step: WorkerOnboardingStep) {
  if (step === 'profile') {
    return '/profile';
  }

  if (step === 'address') {
    return '/address';
  }

  if (step === 'occupations') {
    return '/occupations';
  }

  if (step === 'documents') {
    return '/documents';
  }

  if (step === 'capability') {
    return '/capability';
  }

  if (step === 'certifications') {
    return '/certifications';
  }

  if (step === 'verificationSubmission') {
    return '/verification-submit';
  }

  if (step === 'verificationPayment') {
    return '/payment';
  }

  if (step === 'reviewStatus') {
    return '/verification-status';
  }

  return `#${step}`;
}

export function getNextIncompleteStep(steps: WorkerOnboardingStepProgress[]) {
  return steps.find((step) => step.isRequired && !step.isCompleted && !step.isLocked) ?? null;
}

export function calculateOnboardingCompletionPercentage(steps: WorkerOnboardingStepProgress[]) {
  if (steps.length === 0) {
    return 0;
  }

  const completedCount = steps.filter((step) => step.isCompleted).length;
  return Math.round((completedCount / steps.length) * 100);
}

export function lockFutureOnboardingSteps(steps: WorkerOnboardingStepProgress[]) {
  let activeMissingStep: WorkerOnboardingStepProgress | null = null;

  return steps.map((step) => {
    if (step.isCompleted || !step.isRequired) {
      return { ...step, isLocked: false, lockReason: undefined };
    }

    if (!activeMissingStep) {
      activeMissingStep = step;
      return { ...step, isLocked: false, lockReason: undefined };
    }

    return {
      ...step,
      isLocked: true,
      lockReason: `Complete ${activeMissingStep.label.toLowerCase()} before opening this section.`,
    };
  });
}

type BuildOnboardingStepsOptions = {
  capabilityComplete?: boolean;
  capabilityRequired?: boolean;
  certificationsComplete?: boolean;
  certificationsRequired?: boolean;
};

export function buildOnboardingSteps(
  progress: WorkerOnboardingProgress,
  options: BuildOnboardingStepsOptions = {},
): WorkerOnboardingStepProgress[] {
  const backendSteps = new Map(
    progress.steps.map((step) => [
      normalizeOnboardingStep(step.step),
      {
        ...step,
        step: normalizeOnboardingStep(step.step),
      },
    ]),
  );

  const normalizedState = normalizeOnboardingState(progress.state);
  const paymentRequired = Boolean(progress.paymentRequired);
  const paymentComplete = isVerificationPaymentCompleted(progress);
  const paymentPending = isVerificationPaymentPending(progress);
  const submittedForVerification = hasSubmittedForVerification(progress);
  const reviewComplete =
    normalizedState === 'verified' ||
    normalizedState === 'rejected' ||
    normalizedState === 'suspended';
  const capabilityRequired = options.capabilityRequired ?? false;
  const capabilityComplete = Boolean(options.capabilityComplete);
  const certificationsRequired = options.certificationsRequired ?? false;
  const certificationsComplete = Boolean(options.certificationsComplete);
  const capabilityBlocksSubmission = capabilityRequired && !capabilityComplete;
  const certificationsBlocksSubmission = certificationsRequired && !certificationsComplete;
  const submissionBlocked = capabilityBlocksSubmission || certificationsBlocksSubmission;
  const submissionBlockStep = capabilityBlocksSubmission
    ? 'capability'
    : certificationsBlocksSubmission
      ? 'certifications'
      : null;

  const steps = onboardingStepOrder.map((step) => {
    const existing = backendSteps.get(step);

    if (existing) {
      if (step === 'capability' && options.capabilityRequired !== undefined) {
        return {
          ...existing,
          label: onboardingStepLabels[step],
          isCompleted: !capabilityRequired || capabilityComplete,
          isRequired: capabilityRequired,
          missingReason: 'Complete your capability profile for each occupation you work in.',
          actionLabel: actionLabels[step],
          actionHref: getStepAnchor(step),
          statusLabel: !capabilityRequired
            ? 'Not required'
            : capabilityComplete
              ? 'Profiles completed'
              : undefined,
        };
      }

      if (step === 'certifications' && options.certificationsRequired !== undefined) {
        return {
          ...existing,
          label: onboardingStepLabels[step],
          isCompleted: !certificationsRequired || certificationsComplete,
          isRequired: certificationsRequired,
          missingReason:
            'Upload your trade certificates and qualifications. Certification verification is reviewed alongside your verification submission.',
          actionLabel: actionLabels[step],
          actionHref: getStepAnchor(step),
          statusLabel: !certificationsRequired
            ? 'Not required'
            : certificationsComplete
              ? 'Certifications uploaded'
              : undefined,
        };
      }

      if (step === 'verificationSubmission' && submissionBlocked) {
        return {
          ...existing,
          label: onboardingStepLabels[step],
          isCompleted: false,
          isRequired: true,
          missingReason:
            submissionBlockStep === 'capability'
              ? 'Complete your capability profile before submitting for verification.'
              : 'Upload your trade certificates and qualifications before submitting for verification.',
          actionLabel:
            submissionBlockStep === 'capability'
              ? actionLabels.capability
              : actionLabels.certifications,
          actionHref: submissionBlockStep
            ? getStepAnchor(submissionBlockStep)
            : getStepAnchor(step),
          statusLabel: 'Requirements missing',
        };
      }

      if (step === 'verificationSubmission' && paymentPending) {
        return {
          ...existing,
          label: onboardingStepLabels[step],
          isCompleted: false,
          isRequired: true,
          missingReason:
            'Complete the verification payment before confirming identity and submitting your profile.',
          actionLabel: actionLabels[step],
          actionHref: getStepAnchor('verificationPayment'),
          statusLabel: 'Payment required',
        };
      }

      if (step === 'verificationPayment') {
        return {
          ...existing,
          label: onboardingStepLabels[step],
          isCompleted: !paymentRequired || paymentComplete,
          isRequired: paymentRequired,
          missingReason: paymentRequired
            ? 'Complete the verification payment to submit your profile for review.'
            : 'No payment is required right now.',
          actionLabel: paymentComplete ? 'Payment complete' : 'Complete payment',
          actionHref: getStepAnchor(step),
          statusLabel: paymentRequired ? formatStatus(progress.paymentStatus) : 'Not required',
        };
      }

      if (step === 'reviewStatus' && paymentPending) {
        return {
          ...existing,
          label: onboardingStepLabels[step],
          isCompleted: false,
          isRequired: true,
          missingReason:
            'Your profile will be submitted for review after payment and identity confirmation are completed.',
          actionLabel: actionLabels[step],
          actionHref: getStepAnchor(step),
          statusLabel: 'Not submitted yet',
        };
      }

      return {
        ...existing,
        label: onboardingStepLabels[step],
        actionLabel: actionLabels[step],
        actionHref: getStepAnchor(step),
      };
    }

    if (step === 'capability') {
      return {
        step,
        label: onboardingStepLabels[step],
        isCompleted: !capabilityRequired || capabilityComplete,
        isRequired: capabilityRequired,
        missingReason: 'Complete your capability profile for each occupation you work in.',
        actionLabel: actionLabels[step],
        actionHref: getStepAnchor(step),
        statusLabel: !capabilityRequired
          ? 'Not required'
          : capabilityComplete
            ? 'Profiles completed'
            : undefined,
      };
    }

    if (step === 'certifications') {
      return {
        step,
        label: onboardingStepLabels[step],
        isCompleted: !certificationsRequired || certificationsComplete,
        isRequired: certificationsRequired,
        missingReason:
          'Upload your trade certificates and qualifications. Certification verification is reviewed alongside your verification submission.',
        actionLabel: actionLabels[step],
        actionHref: getStepAnchor(step),
        statusLabel: !certificationsRequired
          ? 'Not required'
          : certificationsComplete
            ? 'Certifications uploaded'
            : undefined,
      };
    }

    if (step === 'verificationPayment') {
      return {
        step,
        label: onboardingStepLabels[step],
        isCompleted: !paymentRequired || paymentComplete,
        isRequired: paymentRequired,
        missingReason: paymentRequired
          ? 'Complete the verification payment to submit your profile for review.'
          : 'No payment is required right now.',
        actionLabel: paymentComplete ? 'Review payment' : 'Complete payment',
        actionHref: getStepAnchor(step),
        statusLabel: paymentRequired ? formatStatus(progress.paymentStatus) : 'Not required',
      };
    }

    if (step === 'verificationSubmission') {
      return {
        step,
        label: onboardingStepLabels[step],
        isCompleted: submittedForVerification && !submissionBlocked,
        isRequired: true,
        missingReason:
          submissionBlockStep === 'capability'
            ? 'Complete your capability profile before submitting for verification.'
            : submissionBlockStep === 'certifications'
              ? 'Upload your trade certificates and qualifications before submitting for verification.'
              : paymentPending
                ? 'Complete the verification payment before confirming identity and submitting your profile.'
                : 'Confirm your identity and submit your verification details.',
        actionLabel:
          submissionBlockStep === 'capability'
            ? actionLabels.capability
            : submissionBlockStep === 'certifications'
              ? actionLabels.certifications
              : paymentPending
                ? actionLabels.verificationPayment
                : actionLabels[step],
        actionHref: submissionBlockStep
          ? getStepAnchor(submissionBlockStep)
          : paymentPending
            ? getStepAnchor('verificationPayment')
            : getStepAnchor(step),
        statusLabel:
          submittedForVerification && !submissionBlocked
            ? 'Submitted'
            : submissionBlocked
              ? 'Requirements missing'
              : paymentPending
                ? 'Payment required'
                : undefined,
      };
    }

    if (step === 'reviewStatus' && paymentPending) {
      return {
        step,
        label: onboardingStepLabels[step],
        isCompleted: false,
        isRequired: true,
        missingReason:
          'Your profile will be submitted for review after payment and identity confirmation are completed.',
        actionLabel: actionLabels[step],
        actionHref: getStepAnchor(step),
        statusLabel: 'Not submitted yet',
      };
    }

    return {
      step,
      label: onboardingStepLabels[step],
      isCompleted: reviewComplete,
      isRequired: true,
      missingReason: 'Wait for the verification team to review your submission and certifications.',
      actionLabel: actionLabels[step],
      actionHref: getStepAnchor(step),
      statusLabel: formatStatus(progress.verificationStatus ?? normalizedState),
    };
  });

  return lockFutureOnboardingSteps(steps);
}
