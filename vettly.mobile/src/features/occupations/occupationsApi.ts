import { baseApi } from '@/api/baseApi';
import type { OnboardingSaveResult } from '@/features/onboarding/types';

/** Vettly.Dto.Response.OccupationLookupDto */
export interface Occupation {
  id: number;
  code: string;
  name: string;
  categoryId: number | null;
  categoryCode: string;
  categoryName: string;
  description: string | null;
}

/** WorkerOccupationSelectionResponseDto / WorkerOccupationSelectionRequestDto */
export interface OccupationSelection {
  occupationIds: number[];
}

export const occupationsApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    getOccupations: build.query<Occupation[], void>({
      query: () => 'lookups/occupations',
      providesTags: ['Lookup'],
      keepUnusedDataFor: 3600,
    }),
    /** 404 until a profile exists. */
    getWorkerOccupations: build.query<OccupationSelection, void>({
      query: () => 'workers/occupations',
      providesTags: ['Worker'],
      extraOptions: { silent: true },
    }),
    saveWorkerOccupations: build.mutation<OnboardingSaveResult, OccupationSelection>({
      query: (body) => ({ url: 'workers/occupations', method: 'PUT', body }),
      // The selection decides which documents, capability fields and certifications apply.
      invalidatesTags: ['Worker', 'Requirement', 'Document', 'Capability', 'Payment'],
      extraOptions: { silent: true },
    }),
  }),
});

export const {
  useGetOccupationsQuery,
  useGetWorkerOccupationsQuery,
  useSaveWorkerOccupationsMutation,
} = occupationsApi;
