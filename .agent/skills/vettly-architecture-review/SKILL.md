---
name: vettly-architecture-review
description: Use when reviewing a PR diff or any code changes in the Vettly backend. Enforces layer rules, naming, authorization, mapping, security, and documentation standards.
---

# Vettly Architecture Review

Review all changed files for architecture rule violations. Report every finding with file, line, and concrete fix.

## Scope

`$ARGUMENTS` — Optional: `backend`, `frontend`, or leave blank to check both.

## How to Run

1. `git diff main...HEAD` — get all changed files and their diffs.
2. Check every changed file against the rules below.
3. Report findings grouped by severity.

## Backend Rules to Check

### Controller layer
- Business logic present in a controller? → Move to the service.
- Direct repository or `VettlyContext` injection in a controller? → Inject the service instead.
- Manual mapping (`new ResponseDto { ... }`) in a controller? → Use Mapster in the service.
- Missing `[Authorize(Policy = ...)]` on a protected endpoint? → Add the policy attribute.
- Route string literals instead of `RouteConstants`? → Replace with constants.

### Service layer
- Non-async method (missing `async Task<T>` signature)? → Convert to async.
- Raw entity returned from a service method? → Map to a DTO with Mapster.
- Ownership validated using an ID from the request body instead of JWT claims? → Fix to use JWT identity.
- `VettlyContext` injected directly? → Inject `IUnitOfWork` instead.
- God service spanning multiple unrelated domains? → Propose a split.
- CQRS/MediatR/handler classes introduced? → Remove; use service methods.

### Repository layer
- Business logic or conditional branching on business rules inside a repository? → Move to service.
- `IUnitOfWork` called for transactions inside a repository? → Transactions belong in the service.
- Lazy loading (virtual navigation properties without explicit `.Include()`)? → Add `.Include()`.

### DTOs
- Entity object returned directly from an API endpoint? → Map to DTO.
- Request DTO reused as a response DTO? → Create separate types.
- Business logic inside a DTO? → Remove it.

### Validators
- Validator missing for a new request DTO? → Add `AbstractValidator<TDto>` in `Vettly.Validations`.
- Database calls inside a validator? → Remove; validators must be pure.
- Validator not registered in DI? → Register in `ServiceExtensions`.

### Mapping
- AutoMapper usage? → Replace with Mapster.
- Manual `new ResponseDto { ... }` in a service? → Register a Mapster map.

### Entities
- Data annotations on entity properties (e.g. `[Required]`, `[MaxLength]`)? → Move to Fluent API in `OnModelCreation.cs`.
- Entity not inheriting `BaseEntity`? → Add inheritance.

### Documentation
- Public service, repository, or controller method missing XML doc comments? → Add `<summary>`, `<param>`, `<returns>`, `<exception>` as required.

### Security
- Sensitive fields (passwords, tokens, internal flags) in a response DTO? → Remove them.
- Secrets, API keys, or credentials in source code? → Remove immediately and rotate.

## Frontend Rules to Check

### Module structure
- Feature code placed outside its feature module? → Move to `features/<name>/`.
- `fetch` called directly from a component? → Replace with RTK Query.
- New `createApi` instead of `baseApi.injectEndpoints`? → Merge into `baseApi`.
- New Redux slice created for server state? → Remove; use RTK Query cache.

### Pages
- Default export missing auth guard (`RequireAuth`)? → Add wrapper.
- Page not split into guard export + content component? → Split them.
- Business logic inside a Pages Router file? → Move to a feature component or hook.
- Missing loading / empty / error state handling? → Add all three.

### TypeScript
- `any` type used? → Replace with `unknown` + Zod parsing or an explicit type.
- API response not modelled explicitly? → Add a type in `types/<feature>.types.ts`.

### Forms
- Form without a Zod schema? → Add schema and `zodResolver`.
- Inline `<input>` instead of `FormField` / `SelectField`? → Use the shared component.

### Styling
- Inline styles (`style={...}`)? → Replace with Tailwind.
- CSS modules imported? → Replace with Tailwind.

### Security
- Secret or API key in a `NEXT_PUBLIC_` env variable? → Remove immediately.

## Output Format

For each finding:

```
[BLOCKING|ADVISORY] <file>:<line>
Rule: <which rule was violated>
Found: <what the code does>
Fix: <concrete change required>
```

End with:
- Total blocking issues: N
- Total advisory issues: N
- Overall verdict: **READY TO MERGE** / **NEEDS FIXES**

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
