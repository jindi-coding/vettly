---
name: vettly-frontend-new-page
description: Use when creating a new protected page in the Vettly Next.js frontend. Enforces the RequireAuth + content component split and loading/error/empty state handling.
---

# New Page

Create a new protected Next.js page for the Vettly frontend using the project page pattern.

## Arguments

`$ARGUMENTS` — Description of the page (e.g. "employer vehicle management page").

## Mandatory Page Structure

Every protected page splits into two components:

```tsx
// pages/<area>/<route>.tsx

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";
import { ErrorState } from "@/components/states/ErrorState";

export default function MyPage() {
  return (
    <RequireAuth roles={["employer"]}>   // one of: "worker" | "employer" | "admin"
      <MyPageContent />
    </RequireAuth>
  );
}

function MyPageContent() {
  const { data, isLoading, isError } = useMyQuery();

  if (isLoading) {
    return (
      <DashboardLayout title="My Page">
        <LoadingState label="Loading ..." />
      </DashboardLayout>
    );
  }

  if (isError) {
    return (
      <DashboardLayout title="My Page">
        <ErrorState message="Failed to load data." />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout title="My Page" description="Short description shown in header">
      {/* page content */}
    </DashboardLayout>
  );
}
```

**Why the split:** hooks must run unconditionally. `RequireAuth` redirects before hooks run if placed outside the content component.

## Rules

- `RequireAuth` is always the outermost element in the default export — nothing outside it.
- Roles must match the route area: `worker` pages → `["worker"]`, `employer` pages → `["employer"]`, `admin` pages → `["admin"]`.
- Loading state goes inside `DashboardLayout` so layout chrome is always visible.
- Never return `null` from the content component — show `EmptyState` instead.
- Use `EmptyState` from `src/components/states/` when the query succeeds but returns no data.

## State handling order

```
isLoading  → <LoadingState />
isError    → <ErrorState />
!data      → <EmptyState />
data       → render content
```

## Routing

| Role     | Path prefix       |
|----------|-------------------|
| Worker   | `pages/worker/`   |
| Employer | `pages/employer/` |
| Admin    | `pages/admin/`    |

Add a nav entry in `src/components/layouts/DashboardLayout.tsx`:
```ts
{ href: "/employer/my-page", label: "My Page", roles: ["employer"] }
```

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
