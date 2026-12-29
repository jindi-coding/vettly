import { baseApi } from '@/api/baseApi';
import type { WorkerCertification } from '@/features/certifications/certificationsApi';

/** Vettly.Dto.Response.WorkerCapabilityProfileResponseDto */
export interface CapabilityProfile {
  workerProfileId: number;
  occupationSlug: string;
  yearsExperience: number;
  experienceLevel: string;
  workTypes: string[];
  emergencyCallout: boolean;
  ownTools: boolean;
  occupationSpecificData: Record<string, unknown> | null;
  updatedAt: string;
}

/**
 * Vettly.Dto.Response.TechCapabilityProfileResponseDto. TechnicalCapabilityController returns
 * it bare, not in an ApiResponse.
 */
export interface CapabilityProfiles {
  workerProfileId: number;
  /** Keyed by occupation slug (see toOccupationSlug). */
  profiles: Record<string, CapabilityProfile>;
  certifications: WorkerCertification[];
}

/**
 * Vettly.Dto.Requests.SaveCapabilityProfileRequestDto. Fields beyond the common ones must go in
 * `occupationSpecificData`: the backend keeps nothing else (WorkerCapabilityProfileEntity).
 */
export interface SaveCapabilityProfile {
  occupationSlug: string;
  yearsExperience: number;
  experienceLevel: string;
  workTypes: string[];
  emergencyCallout: boolean;
  ownTools: boolean;
  occupationSpecificData: Record<string, unknown>;
}

export type CapabilityFieldType = 'checkbox' | 'select' | 'multiselect' | 'number';

/** Vettly.Dto.Response.OccupationCapabilityFieldDto, seeded per general occupation. */
export interface CapabilityField {
  id: number;
  occupationCategoryId: number | null;
  occupationId: number | null;
  fieldKey: string;
  label: string;
  fieldType: CapabilityFieldType;
  options: string[] | null;
  groupName: string | null;
  displayOrder: number;
}

export const capabilityApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    getCapabilityProfiles: build.query<CapabilityProfiles, void>({
      query: () => 'workers/me/capability',
      providesTags: ['Capability'],
      extraOptions: { silent: true },
    }),
    saveCapabilityProfile: build.mutation<CapabilityProfile, SaveCapabilityProfile>({
      query: (body) => ({
        url: `workers/me/capability/${encodeURIComponent(body.occupationSlug)}`,
        method: 'PUT',
        body,
      }),
      invalidatesTags: ['Capability', 'Requirement', 'Worker'],
      extraOptions: { silent: true },
    }),
    getCapabilityFields: build.query<CapabilityField[], number>({
      query: (occupationId) => `lookups/capability-fields/${occupationId}`,
      providesTags: (_result, _error, occupationId) => [
        { type: 'Lookup' as const, id: `capability-fields-${occupationId}` },
      ],
    }),
  }),
});

export const {
  useGetCapabilityProfilesQuery,
  useSaveCapabilityProfileMutation,
  useGetCapabilityFieldsQuery,
} = capabilityApi;
