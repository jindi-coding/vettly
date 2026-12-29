---
name: vettly-frontend-standards
description: Use whenever writing TypeScript/React code in the Vettly frontend (Next.js, Redux Toolkit, RTK Query, Tailwind, react-hook-form + Zod, shadcn/ui).
---

# Vettly Frontend Standards

## Tech Stack

- **Framework:** Next.js (Pages Router)
- **Language:** TypeScript (strict — no `any`)
- **State / data fetching:** Redux Toolkit + RTK Query via a single `baseApi`
- **Forms:** react-hook-form + Zod (`zodResolver`)
- **UI:** Tailwind CSS + shadcn/ui (`src/components/ui/`)
- **Auth:** JWT access token + refresh token; auto-refresh wired into `baseApi`

## Directory Structure

```
src/
  features/
    auth/           api, components, hooks, schemas, store, types, utils
    workers/        api, components, hooks, schemas, types, utils
    employers/      api, components, hooks, schemas, types, utils
    admin/          api, types
  components/
    ui/             shadcn primitives (Button, Input, Select, Textarea, Label)
    forms/          FormField, SelectField, TextareaField
    layouts/        DashboardLayout
    states/         LoadingState, ErrorState, EmptyState
    business/auth/  RequireAuth
    feedback/       ToastProvider (useToast hook)
  pages/
    auth/           login, register, choose-account-type, callback
    worker/         profile, address, documents, occupations, onboarding, ...
    employer/       profile, search, hire-requests, vehicles, billing, ...
    admin/          verification, payments, users, demand-scores
  services/api/    baseApi.ts  ← single RTK Query API root
  store/            store.ts, hooks.ts (useAppDispatch, useAppSelector)
  types/            api.ts, roles.ts
  config/           env.ts
```

## Page Pattern

Every protected page splits into auth guard + content component:

```tsx
export default function SomePage() {
  return (
    <RequireAuth roles={["worker"]}>   // or ["employer"] / ["admin"]
      <SomePageContent />
    </RequireAuth>
  );
}

function SomePageContent() {
  if (isLoading) {
    return (
      <DashboardLayout title="...">
        <LoadingState label="Loading ..." />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout title="..." description="...">
      {/* page content */}
    </DashboardLayout>
  );
}
```

Split so hooks run unconditionally — `RequireAuth` redirects before hooks would fire if placed outside.

## API Slice Pattern

All feature APIs inject into `baseApi`:

```ts
export const featureApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getSomething: builder.query<ReturnType, ArgType>({
      query: (arg) => ({ url: "/something", params: arg }),
      transformResponse: normalizeResponse,
      providesTags: ["TagName"]
    }),
    doSomething: builder.mutation<ReturnType, BodyType>({
      query: (body) => ({ url: "/something", method: "POST", body }),
      transformResponse: normalizeResponse,
      invalidatesTags: ["TagName"]
    })
  })
});
```

**Tag types** in `baseApi`: `AuthUser` · `Worker` · `Employer` · `Vehicle` · `VehicleDoc` · `Verification` · `Document` · `Payment` · `Review` · `Rating` · `Reputation` · `EmployerTrustScore` · `ReviewDispute` · `ReviewCycle` · `Capability` · `Certification` · `Requirement`

When adding a new tag, add it to `tagTypes` in `src/services/api/baseApi.ts`.

### Response normalization

The .NET backend returns PascalCase JSON. All `transformResponse` functions normalize both:

```ts
function normalizeItem(response: ApiResponse<Item> | Item) {
  const raw = unwrapApiResponse(response) as Item & Record<string, unknown>;
  return {
    id: Number(raw.id ?? raw.Id),
    name: (raw.name ?? raw.Name ?? "") as string
  };
}
```

Always use `unwrapApiResponse` to unwrap `ApiResponse<T> | T` before mapping.

## Form Pattern

```ts
// schema
export const mySchema = z.object({ name: z.string().min(1) });
export type MyFormValues = z.infer<typeof mySchema>;
```

```tsx
const onSubmit = form.handleSubmit(async (values) => {
  try {
    setApiErrors([]);
    await doMutation(values).unwrap();
    showToast({ title: "Saved", variant: "success" });
  } catch (error) {
    setApiErrors(getApiErrorMessages(error));
  }
});
```

- Use `FormField`, `SelectField`, `TextareaField` from `src/components/forms/`
- Use `WorkerOnboardingFormShell` for worker onboarding steps
- Use `useToast()` for feedback after mutations

## State Management

- **Server state:** RTK Query — always prefer over `useEffect` + `fetch`
- **Local UI state:** `useState` — keep it local, lift only when needed
- **Global auth state:** `authSlice` in Redux store — access via `useAuth()` hook
- **No new Redux slices** for server data

## Navigation

Add nav items in `src/components/layouts/DashboardLayout.tsx`:
```ts
{ href: "/employer/forms", label: "Forms", roles: ["employer"] }
```

## Components

- Use existing shadcn primitives — don't rebuild them
- `LoadingState`, `ErrorState`, `EmptyState` on every page
- `useToast()` from `ToastProvider` for feedback
- `getApiErrorMessages(error)` from `src/features/workers/utils/apiErrors.ts`

## Styling

- Tailwind only — no inline styles, no CSS modules
- Card pattern: `rounded-lg border bg-card p-6 shadow-sm`
- Muted text: `text-muted-foreground text-sm`
- Status badges follow `WorkerStatusBadge` pattern
- Keep web fonts self-hosted through the existing Fontsource packages; do not use `next/font/google`, because remote Google stylesheet responses can make Next.js 16 Turbopack builds fail nondeterministically.

## Routing Conventions

| Area     | Routes |
|----------|--------|
| Worker   | `/worker/profile`, `/worker/address`, `/worker/documents`, `/worker/occupations`, `/worker/onboarding`, `/worker/hire-requests` |
| Employer | `/employer/profile`, `/employer/search`, `/employer/hire-requests`, `/employer/vehicles`, `/employer/billing`, `/employer/subscription` |
| Admin    | `/admin/verification`, `/admin/payments`, `/admin/users`, `/admin/demand-scores` |

## Dos and Don'ts

**Do:**
- Split pages into `<DefaultExport (auth guard)>` + `<ContentComponent>`
- Normalize API responses defensively (both camelCase and PascalCase)
- Handle loading / empty / error states on every page
- Use `useToast` for feedback after mutations
- Add new tag types to `baseApi.tagTypes` when needed

**Don't:**
- Create new Redux slices for server data — use RTK Query
- Build giant forms — split into sections or steps
- Add global state for things that can stay local
- Skip loading/error/empty states
- Use inline styles or CSS modules

## What "done" looks like

- `tsc --noEmit` passes.
- No `any` types.
- Every page has auth guard, loading, error, and empty states.
- All API responses normalized for both casings.
- All mutations use `.unwrap()` and surface errors via `getApiErrorMessages`.

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
