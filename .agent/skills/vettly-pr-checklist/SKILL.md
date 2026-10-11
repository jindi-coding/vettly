---
name: vettly-pr-checklist
description: Use before opening a pull request in Vettly. Runs a full readiness check across backend and frontend — architecture, tests, CI gating, security, and documentation.
---

# Vettly PR Checklist

Run the full Vettly PR readiness checklist against the current branch diff.

## Arguments

`$ARGUMENTS` — Optional: a PR number or branch name. Defaults to the current branch.

## How to Run

1. `git diff main...HEAD` to inspect all changes.
2. `git log main...HEAD --oneline` to review commit history.
3. Work through every item below and report PASS / FAIL / N/A.

## Backend Checklist

### Architecture
- [ ] Controllers contain no business logic — they call one service method and return a DTO.
- [ ] Service methods are `async Task<T>` all the way through.
- [ ] No entity objects returned from service methods — all responses map to DTOs.
- [ ] No direct `VettlyContext` injection in services — repositories used through `IUnitOfWork`.
- [ ] No CQRS, MediatR, or handler classes introduced.
- [ ] Application layer depends on interfaces, not concrete infrastructure types.

### DTOs and Validation
- [ ] Every new request DTO has a corresponding FluentValidation validator in `Vettly.Validations`.
- [ ] Validators are pure — no database calls inside validators.
- [ ] Request DTOs in `Vettly.Dto/Requests/`, response DTOs in `Vettly.Dto/Response/`.

### Mapping
- [ ] All mapping done through Mapster registered in `MappingServiceExtension`.
- [ ] No manual `new ResponseDto { ... }` mapping in services.
- [ ] No AutoMapper usage.

### Database
- [ ] EF Core Fluent API used in `OnModelCreation.cs` — no data annotations on entities.
- [ ] Indexes added for all new foreign keys and frequently-filtered columns.
- [ ] No N+1 queries — `.Include()` used explicitly.
- [ ] Schema changes include a migration file.

### Security
- [ ] All protected endpoints use `[Authorize(Policy = AuthPolicyConstants.XxxPolicy)]`.
- [ ] Ownership validated using JWT identity, not request body IDs.
- [ ] No sensitive fields (passwords, tokens, internal flags) in response DTOs.
- [ ] No secrets or credentials committed.

### Documentation
- [ ] Every public service, repository, and controller method has XML doc comments.
- [ ] `<summary>`, `<param>`, `<returns>`, and `<exception>` tags present where required.

### Tests
- [ ] Unit tests added for new service logic with mocked repositories.
- [ ] Integration tests cover database or external dependency changes.
- [ ] Authorization tests verify unauthenticated and wrong-role callers are rejected.

## Frontend Checklist

### Architecture
- [ ] New feature follows the module template (`api/`, `components/`, `hooks/`, `schemas/`, `types/`).
- [ ] Pages split into auth guard export + content component.
- [ ] No business logic in Pages Router files.
- [ ] No `fetch` calls directly from components — RTK Query used throughout.
- [ ] No new Redux slices for server state.

### TypeScript
- [ ] No `any` usage — `unknown` used at boundaries with Zod parsing.
- [ ] API responses have explicit TypeScript types.

### UI
- [ ] Every page handles loading, empty, and error states using shared components.
- [ ] `RequireAuth` used on all protected pages with correct roles.
- [ ] `useToast` used for mutation success/error feedback.
- [ ] Tailwind only — no inline styles, no CSS modules.

### Forms
- [ ] Every submitted form has a Zod schema with `zodResolver`.
- [ ] `FormField`, `SelectField`, or `TextareaField` used for inputs.

### Security
- [ ] No secrets in `NEXT_PUBLIC_` environment variables.

## CI Gate
- [ ] Build passes: `dotnet build --configuration Release` (backend).
- [ ] Tests pass: `dotnet test --configuration Release` (backend).
- [ ] Formatting: `dotnet format --verify-no-changes` (backend).
- [ ] TypeScript: `npx tsc --noEmit` (frontend).
- [ ] Lint: `npm run lint` (frontend).

## Summary

Provide:
1. Count of PASS / FAIL / N/A.
2. Prioritized list of blocking issues the author must fix before merge.
3. Non-blocking suggestions.

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
