---
name: vettly-frontend-new-feature
description: Use when adding a new feature module to the Vettly frontend. Scaffolds the full feature structure with types, schemas, API slice, components, and page.
---

# New Frontend Feature

Scaffold and implement a complete new frontend feature module for the Vettly Next.js app.

## Arguments

`$ARGUMENTS` — A short description (e.g. "employer vehicle documents management").

## Feature Module Structure

Create under `vettly-frontend/src/features/<feature-name>/`:

```
features/<feature-name>/
  api/<feature-name>Api.ts       RTK Query endpoints
  components/                    Feature-specific UI components
  hooks/                         Feature-specific hooks
  schemas/<feature-name>.schema.ts   Zod validation schemas
  types/<feature-name>.types.ts     TypeScript types
```

## Implementation Steps

### 1. Types (`types/<feature-name>.types.ts`)
- Define request and response types explicitly.
- Use discriminated unions for workflow states.
- Keep domain-specific types inside the feature folder.
- No `any` — use `unknown` at boundaries.

### 2. Zod Schemas (`schemas/<feature-name>.schema.ts`)
- One Zod schema per form operation.
- Name schemas after their operation: `createVehicleSchema`, `updateVehicleSchema`.
- Export `type FormValues = z.infer<typeof schema>` alongside each schema.

### 3. RTK Query API (`api/<feature-name>Api.ts`)
- Inject into `baseApi` with `baseApi.injectEndpoints` — never create a new `createApi`.
- Add new tag types to `tagTypes` in `src/services/api/baseApi.ts` when needed.
- Wrap every `transformResponse` with `unwrapApiResponse` to handle both camelCase and PascalCase.
- Export typed hooks (`useGetXxxQuery`, `useXxxMutation`).

### 4. Components
- Build feature-specific components in `components/`.
- Use existing shadcn primitives from `src/components/ui/`.
- Use `LoadingState`, `ErrorState`, `EmptyState` from `src/components/states/`.
- Use `useToast()` for success/error feedback.
- Use `getApiErrorMessages(error)` from `src/features/workers/utils/apiErrors.ts`.

### 5. Forms
- React Hook Form with `zodResolver` for every submitted form.
- Use `FormField`, `SelectField`, `TextareaField` from `src/components/forms/`.
- For worker onboarding steps use `WorkerOnboardingFormShell`.

### 6. Page (`src/pages/<area>/<feature>.tsx`)
```tsx
export default function FeaturePage() {
  return (
    <RequireAuth roles={["employer"]}>
      <FeaturePageContent />
    </RequireAuth>
  );
}

function FeaturePageContent() {
  if (isLoading) {
    return (
      <DashboardLayout title="...">
        <LoadingState label="Loading ..." />
      </DashboardLayout>
    );
  }
  return (
    <DashboardLayout title="..." description="...">
      {/* content */}
    </DashboardLayout>
  );
}
```

### 7. Navigation
Add a `NavItem` in `src/components/layouts/DashboardLayout.tsx`:
```ts
{ href: "/employer/feature", label: "Feature Label", roles: ["employer"] }
```

## Rules

- All API calls go through RTK Query — never `fetch` directly from components.
- No new Redux slices for server data.
- Tailwind only — no inline styles, no CSS modules.
- Every page handles loading, empty, and error states.
- TypeScript strict — no `any`.
- Protected pages must use `RequireAuth`.
- Never put secrets in `NEXT_PUBLIC_` variables.
- Normalize API responses defensively — the .NET backend can return PascalCase.

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
