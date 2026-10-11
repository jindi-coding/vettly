---
name: vettly-frontend-normalize-response
description: Use when writing a transformResponse normalization function for a Vettly frontend API slice. Enforces dual-casing, unwrapApiResponse, and correct type coercion for all field types.
---

# Normalize API Response

Write a `transformResponse` normalization function for a Vettly frontend API slice.

## Arguments

`$ARGUMENTS` — Description of the entity to normalize (e.g. "vehicle document entity").

## The Problem

The .NET backend returns JSON with PascalCase keys (`Id`, `Name`, `CreatedAt`). Normalization must handle **both** camelCase and PascalCase.

## Pattern

```ts
function unwrapApiResponse<T>(response: ApiResponse<T> | T): T {
  return response && typeof response === "object" && "data" in response
    ? (response as ApiResponse<T>).data
    : (response as T);
}

function normalizeMyEntity(raw: Record<string, unknown>): MyEntity {
  return {
    // Scalar fields — always ?? the PascalCase variant
    id:         Number(raw.id         ?? raw.Id),
    name:       String(raw.name       ?? raw.Name       ?? ""),
    status:     String(raw.status     ?? raw.Status     ?? "") as MyEntity["status"],

    // Optional fields — preserve undefined when absent
    description: (raw.description ?? raw.Description) as string | undefined,
    expiresAt:   (raw.expiresAt   ?? raw.ExpiresAt)   as string | undefined,

    // Boolean fields — never cast with String(); use Boolean()
    isActive:   Boolean(raw.isActive  ?? raw.IsActive  ?? false),

    // Nested object — null-check, then recurse
    address: (raw.address || raw.Address)
      ? normalizeAddress((raw.address ?? raw.Address) as Record<string, unknown>)
      : undefined,

    // Array field — always guard with Array.isArray
    tags: Array.isArray(raw.tags ?? raw.Tags)
      ? (raw.tags ?? raw.Tags as unknown[]).map(String)
      : [],
  };
}

function normalizeMyEntityList(
  response: ApiResponse<MyEntity[]> | MyEntity[]
): MyEntity[] {
  const items = unwrapApiResponse(response);
  if (!Array.isArray(items)) return [];
  return items.map((i) => normalizeMyEntity(i as unknown as Record<string, unknown>));
}
```

## Field type rules

| Type     | Coercion                                   |
|----------|--------------------------------------------|
| number   | `Number(raw.x ?? raw.X)`                   |
| string   | `String(raw.x ?? raw.X ?? "")`             |
| boolean  | `Boolean(raw.x ?? raw.X ?? false)`         |
| optional | `(raw.x ?? raw.X) as T \| undefined`      |
| enum     | `String(...) as MyType["fieldName"]`       |
| Date     | Keep as ISO string — convert in component  |
| array    | Guard with `Array.isArray` before `.map`   |
| object   | Null-check, then recurse with normalizer   |

## Common mistakes to avoid

- Do **not** assume camelCase arrives — always check `?? raw.PascalCase`
- Do **not** use `as any` — cast through `Record<string, unknown>` instead
- Do **not** silently drop array items — always guard `Array.isArray` and return `[]` as fallback
- Do **not** convert dates — return ISO strings and let components format them with `Intl.DateTimeFormat`
- Do **not** skip `unwrapApiResponse` — the backend wraps all responses in `{ data: T, success: bool, message: string }`

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
