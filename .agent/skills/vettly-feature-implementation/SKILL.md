---
name: vettly-feature-implementation
description: Use whenever adding or changing a feature in the Vettly backend. Enforces the mandatory 12-step implementation order from Entities through Tests.
---

# Vettly Feature Implementation Checklist

Follow this **exact 12-step order** for every new feature or change.

## The Order

1. **Entities** — add or update in `Vettly.Entities`; configure relationships and indexes in `OnModelCreation.cs`
2. **Enums** — add any new enums to `Vettly.Enums`
3. **DTOs** — add request + response DTOs in `Vettly.Dto` (`Requests/` and `Response/` folders)
4. **Validators** — add FluentValidation validators in `Vettly.Validations`
5. **Mapping** — register Mapster maps in `Vettly.Mapping/Extensions/MappingServiceExtension.cs`
6. **Repository interface** — add to `Vettly.Interface/Repositories`
7. **Repository implementation** — add to `Vettly.Repository`; extend `RepositoryBase<T>`
8. **Service interface** — add to `Vettly.Interface/Services`
9. **Service implementation** — add to `Vettly.Service`; inject `IUnitOfWork`, never `VettlyContext`
10. **Controller** — add thin endpoint to `vettly.backend/Vettly.Web/Controllers`; extract identity from JWT, call one service method
11. **DI registration** — register any new services/repos in the appropriate `ServiceExtensions`
12. **Tests** — add unit tests, integration tests, and authorization tests in `Vettly.Test`

## What "done" looks like

- All 12 steps are complete — no skipped steps.
- `dotnet build` succeeds.
- `dotnet test` passes (unit + integration + authorization).
- No layer violations (e.g., business logic not in controller, no entities returned from services).

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
