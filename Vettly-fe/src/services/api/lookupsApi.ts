import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";

export type BudgetTypeLookup = {
  id: number;
  name: string;
  slug: string;
};

export const lookupsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getBudgetTypes: builder.query<BudgetTypeLookup[], void>({
      query: () => "/lookups/budget-types",
      transformResponse: (response: ApiResponse<BudgetTypeLookup[]>) => response.data ?? [],
      providesTags: ["Lookup"]
    })
  })
});

export const { useGetBudgetTypesQuery } = lookupsApi;
