import { baseApi } from '@/api/baseApi';

import type { OnboardingProgress, OnboardingSaveResult, WorkerRequirements } from './types';

export const onboardingApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    /** 404 until the worker saves a profile; the checklist shows "start your profile" then. */
    getOnboardingProgress: build.query<OnboardingProgress, void>({
      query: () => 'workers/onboarding/progress',
      providesTags: ['Worker'],
      extraOptions: { silent: true },
    }),
    /** What the selected occupations require: capability profile, certifications, and so on. */
    getWorkerRequirements: build.query<WorkerRequirements, void>({
      query: () => 'occupation-requirements/worker/me',
      providesTags: ['Requirement'],
      extraOptions: { silent: true },
    }),
    submitOnboarding: build.mutation<OnboardingSaveResult, void>({
      query: () => ({ url: 'workers/onboarding/submit', method: 'POST' }),
      invalidatesTags: ['Worker', 'Verification'],
      // The submit screen shows the error inline.
      extraOptions: { silent: true },
    }),
  }),
});

export const {
  useGetOnboardingProgressQuery,
  useGetWorkerRequirementsQuery,
  useSubmitOnboardingMutation,
} = onboardingApi;
