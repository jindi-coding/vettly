import { baseApi } from '@/api/baseApi';
import type { OnboardingSaveResult } from '@/features/onboarding/types';

/** Vettly.Enums.AddressType */
export type AddressType = 'Home' | 'Work' | 'Business' | 'ServiceArea';

export const addressTypes: { value: AddressType; label: string }[] = [
  { value: 'Home', label: 'Home' },
  { value: 'Work', label: 'Work' },
  { value: 'Business', label: 'Business' },
  { value: 'ServiceArea', label: 'Service area' },
];

/** Vettly.Dto.Response.WorkerAddressResponseDto; also the PUT body (WorkerAddressSetupRequestDto). */
export interface WorkerAddress {
  latitude: number;
  longitude: number;
  location: string;
  city: string;
  province: string;
  addressType: AddressType;
}

export const addressApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    /** 404 until the first save. */
    getWorkerAddress: build.query<WorkerAddress, void>({
      query: () => 'workers/address',
      providesTags: ['Worker'],
      extraOptions: { silent: true },
    }),
    saveWorkerAddress: build.mutation<OnboardingSaveResult, WorkerAddress>({
      query: (body) => ({ url: 'workers/address', method: 'PUT', body }),
      invalidatesTags: ['Worker'],
      extraOptions: { silent: true },
    }),
  }),
});

export const { useGetWorkerAddressQuery, useSaveWorkerAddressMutation } = addressApi;
