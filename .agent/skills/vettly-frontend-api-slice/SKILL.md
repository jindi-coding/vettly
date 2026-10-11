---
name: vettly-frontend-api-slice
description: Use when adding RTK Query endpoints for a Vettly frontend feature. Enforces baseApi.injectEndpoints, dual-casing normalization, unwrapApiResponse, and cache tag conventions.
---

# New API Slice

Add RTK Query endpoints for a Vettly frontend feature following the project API slice pattern.

## File location

`src/features/<feature>/api/<feature>Api.ts`

## Template

```ts
import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type { MyItem, CreateMyItemRequest } from "@/features/<feature>/types/<feature>.types";

// ── Helpers ───────────────────────────────────────────────────────────────────

function unwrapApiResponse<T>(response: ApiResponse<T> | T): T {
  return response && typeof response === "object" && "data" in response
    ? (response as ApiResponse<T>).data
    : (response as T);
}

function normalizeMyItem(raw: Record<string, unknown>): MyItem {
  return {
    id: Number(raw.id ?? raw.Id),
    name: String(raw.name ?? raw.Name ?? ""),
    status: String(raw.status ?? raw.Status ?? "") as MyItem["status"],
  };
}

function normalizeMyItemList(response: ApiResponse<MyItem[]> | MyItem[]): MyItem[] {
  const items = unwrapApiResponse(response);
  if (!Array.isArray(items)) return [];
  return items.map((i) => normalizeMyItem(i as unknown as Record<string, unknown>));
}

// ── Slice ──────────────────────────────────────────────────────────────────────

export const myFeatureApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getMyItems: builder.query<MyItem[], void>({
      query: () => "/my-items",
      transformResponse: normalizeMyItemList,
      providesTags: ["MyFeature"],
    }),

    getMyItem: builder.query<MyItem, number>({
      query: (id) => `/my-items/${id}`,
      transformResponse: (response: ApiResponse<MyItem> | MyItem) =>
        normalizeMyItem(unwrapApiResponse(response) as unknown as Record<string, unknown>),
      providesTags: (_result, _error, id) => [{ type: "MyFeature", id }],
    }),

    createMyItem: builder.mutation<MyItem, CreateMyItemRequest>({
      query: (body) => ({ url: "/my-items", method: "POST", body }),
      transformResponse: (response: ApiResponse<MyItem> | MyItem) =>
        normalizeMyItem(unwrapApiResponse(response) as unknown as Record<string, unknown>),
      invalidatesTags: ["MyFeature"],
    }),

    deleteMyItem: builder.mutation<void, number>({
      query: (id) => ({ url: `/my-items/${id}`, method: "DELETE" }),
      invalidatesTags: ["MyFeature"],
    }),
  }),
});

export const {
  useGetMyItemsQuery,
  useGetMyItemQuery,
  useCreateMyItemMutation,
  useDeleteMyItemMutation,
} = myFeatureApi;
```

## Rules

1. **Always normalize both casings** — `raw.fieldName ?? raw.FieldName`. The .NET backend returns PascalCase.
2. **Always unwrap `ApiResponse<T>`** — use `unwrapApiResponse` before mapping.
3. **Every query needs `providesTags`** — collection tag `["TagName"]` for lists, item tag `[{ type: "TagName", id }]` for single-item queries.
4. **Every mutation needs `invalidatesTags`** — invalidate the related collection tag so lists refetch.
5. **New tags must be added to `baseApi.tagTypes`** in `src/services/api/baseApi.ts`.
6. **No direct `fetch` calls** — everything goes through RTK Query.
7. **Export named hooks** — convention is `use<EndpointName>Query` / `use<EndpointName>Mutation`.

## Registered tag types

`AuthUser` · `Worker` · `Employer` · `Vehicle` · `VehicleDoc` · `Verification` · `Document` · `Payment` · `Review` · `Rating` · `Reputation` · `EmployerTrustScore` · `ReviewDispute` · `ReviewCycle` · `Capability` · `Certification` · `Requirement`

If your feature needs a different tag, add it to `tagTypes` in `baseApi.ts`.

## File upload endpoints

Skip `Content-Type` header for `multipart/form-data` — let the browser set it with the boundary:
```ts
uploadDocument: builder.mutation<MyItem, FormData>({
  query: (formData) => ({
    url: "/my-items/upload",
    method: "POST",
    body: formData,
  }),
  invalidatesTags: ["Document"],
}),
```

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
