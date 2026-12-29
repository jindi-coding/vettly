import { baseApi } from '@/api/baseApi';
import type { OnboardingSaveResult } from '@/features/onboarding/types';

/** Vettly.Dto.Response.WorkerProfileResponseDto; also the PUT body (WorkerProfileSetupRequestDto). */
export interface WorkerProfile {
  nationalityId: number;
  currentCountryId: number;
  workCountryId: number;
  hasSouthAfricanId: boolean;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  identityNumber: string;
  passportNumber: string;
  yearsExperience: number;
  isAvailable: boolean;
}

/** Vettly.Dto.Response.CountryLookupDto */
export interface Country {
  id: number;
  code: string;
  name: string;
  prefix: string;
  currency: string;
  timeZone: string;
}

/** Vettly.Dto.Response.WorkerRequiredInformationResponseDto */
export interface WorkerRequiredInformation {
  hasSouthAfricanId: boolean;
  identityNumber: string;
  passportNumber: string;
}

export const profileApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    /** 404 until the first save. */
    getWorkerProfile: build.query<WorkerProfile, void>({
      query: () => 'workers/profile',
      providesTags: ['Worker'],
      extraOptions: { silent: true },
    }),
    saveWorkerProfile: build.mutation<OnboardingSaveResult, WorkerProfile>({
      query: (body) => ({ url: 'workers/profile', method: 'PUT', body }),
      invalidatesTags: ['Worker', 'Requirement'],
      extraOptions: { silent: true },
    }),
    /** Read-only here: the web app's verification flow uses it only to prefill the ID number. */
    getRequiredInformation: build.query<WorkerRequiredInformation, void>({
      query: () => 'workers/required-information',
      providesTags: ['Worker'],
      extraOptions: { silent: true },
    }),
    getCountries: build.query<Country[], void>({
      query: () => 'lookups/countries',
      providesTags: ['Lookup'],
      keepUnusedDataFor: 3600,
    }),
  }),
});

export const {
  useGetWorkerProfileQuery,
  useSaveWorkerProfileMutation,
  useGetRequiredInformationQuery,
  useGetCountriesQuery,
} = profileApi;
