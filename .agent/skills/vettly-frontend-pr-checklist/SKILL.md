---
name: vettly-frontend-pr-checklist
description: Use before opening a pull request in the Vettly frontend. Enforces TypeScript strictness, RTK Query patterns, page structure, form conventions, component standards, and security.
---

# Vettly Frontend PR Checklist

Review the current frontend changes against Vettly frontend standards.

Report each item as: ✅ passes · ❌ fails (with file + line) · ➖ not applicable.

## TypeScript

- [ ] No `any` types — use `unknown` at API boundaries and narrow with Zod or type guards
- [ ] All API response types are explicitly modelled in the feature's `types/` file
- [ ] Inferred Zod types exported with `z.infer<typeof schema>` — not duplicated manually

## API Slices (RTK Query)

- [ ] All endpoints use `baseApi.injectEndpoints` — no standalone `createApi` calls
- [ ] Every `transformResponse` normalizes both camelCase and PascalCase (`raw.fieldName ?? raw.FieldName`)
- [ ] `unwrapApiResponse` used before mapping arrays/objects from `ApiResponse<T>` wrappers
- [ ] Every query has `providesTags`
- [ ] Every mutation has `invalidatesTags`
- [ ] Any new cache tag added to `tagTypes` in `src/services/api/baseApi.ts`
- [ ] No `fetch` or `axios` calls — RTK Query only

## Pages

- [ ] Default export wraps content in `<RequireAuth roles={[...]}>`
- [ ] Content is a **separate named component** — not inlined in the default export
- [ ] `isLoading` → `<LoadingState />` inside `<DashboardLayout>`
- [ ] `isError` → `<ErrorState />` inside `<DashboardLayout>`
- [ ] Empty data → `<EmptyState />` (never returns `null` silently)
- [ ] New page has a `NavItem` entry in `DashboardLayout.tsx` if it should appear in nav

## Forms

- [ ] Zod schema defined before the form component
- [ ] `zodResolver` wired into `useForm`
- [ ] `defaultValues` covers every field
- [ ] Form primitives used: `FormField`, `SelectField`, `TextareaField` — no raw `<input>`
- [ ] API errors displayed at form level via `getApiErrorMessages` + `apiErrors` state
- [ ] Success feedback via `useToast` after `.unwrap()` resolves
- [ ] Submit button disabled while `isLoading`

## Components & Styling

- [ ] Tailwind only — no inline `style={{}}`, no CSS modules
- [ ] shadcn primitives used from `src/components/ui/` — not rebuilt
- [ ] Card pattern: `rounded-lg border bg-card p-6 shadow-sm`
- [ ] Muted text uses `text-muted-foreground text-sm`

## State Management

- [ ] No new Redux slice for server data — RTK Query used instead
- [ ] New Redux slice added only for true global UI state (not API data)
- [ ] Local state kept local — not lifted into Redux unnecessarily

## Security

- [ ] No secrets or API keys in `NEXT_PUBLIC_` variables
- [ ] No auth logic in pages — `RequireAuth` handles redirects
- [ ] Role checks protect UI only; backend enforces the real rules

## General

- [ ] TypeScript compiles with no errors (`tsc --noEmit`)
- [ ] ESLint passes with no new warnings
- [ ] No commented-out code committed
- [ ] No `console.log` left in production paths

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
