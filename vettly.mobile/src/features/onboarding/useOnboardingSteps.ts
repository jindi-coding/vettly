import { type Href, router } from 'expo-router';
import { useMemo } from 'react';

import { useGetCapabilityProfilesQuery } from '@/features/capability/capabilityApi';

import { isNotFoundError } from './apiErrors';
import { isCapabilityComplete, isCapabilityRequired } from './capabilityRequirements';
import { areCertificationsComplete, areCertificationsRequired } from './certificationRequirements';
import { getStepAfter } from './nextStep';
import { useGetOnboardingProgressQuery, useGetWorkerRequirementsQuery } from './onboardingApi';
import { buildOnboardingSteps, getNextIncompleteStep } from './onboardingProgress';
import type { WorkerOnboardingStep } from './types';

/**
 * The checklist as the dashboard and the submit screen see it: backend progress plus the
 * capability and certification requirements of the selected occupations.
 *
 * Served from the cache: every step's save invalidates the tags these queries provide, so
 * the checklist follows the worker's own changes. Review outcomes happen server-side; screens
 * pick those up through pull-to-refresh, which awaits `refetch`.
 */
export function useOnboardingSteps() {
  const progress = useGetOnboardingProgressQuery();
  const requirements = useGetWorkerRequirementsQuery();
  const capability = useGetCapabilityProfilesQuery();

  const steps = useMemo(() => {
    if (!progress.data) return [];
    return buildOnboardingSteps(progress.data, {
      capabilityComplete: isCapabilityComplete(capability.data),
      capabilityRequired: isCapabilityRequired(requirements.data),
      certificationsComplete: areCertificationsComplete({ requirements: requirements.data }),
      certificationsRequired: areCertificationsRequired(requirements.data),
    });
  }, [progress.data, requirements.data, capability.data]);

  return {
    progress,
    requirements,
    steps,
    nextStep: getNextIncompleteStep(steps),
    /** No profile has been saved yet. */
    notStarted: isNotFoundError(progress.error),
    isLoading: progress.isLoading || requirements.isLoading || capability.isLoading,
    refetch: () => Promise.all([progress.refetch(), requirements.refetch(), capability.refetch()]),
  };
}

/** Where a step's Continue button goes, past steps that aren't required (see getStepAfter). */
export function useContinueAfter(after: WorkerOnboardingStep) {
  const { steps } = useOnboardingSteps();
  const next = getStepAfter(steps, after);
  return {
    label: next ? `Continue to ${next.label.toLowerCase()}` : 'Back to onboarding',
    go: () => router.replace((next?.actionHref ?? '/onboarding') as Href),
  };
}
