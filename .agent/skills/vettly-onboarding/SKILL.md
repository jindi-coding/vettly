---
name: vettly-onboarding
description: "Use when onboarding a new team member or exploring the Vettly codebase for the first time. Covers project structure, architecture, getting started, and local dev setup."
---

# Vettly Onboarding Guide

## What is Vettly

Vettly is a vetted workforce marketplace. Workers create profiles, upload documents, select occupations, and become searchable. Employers browse and hire verified workers. Vehicles are optional employer assets used for e-hailing, delivery, and fleet operations.

## Project Structure

The repository is a three-application monorepo:

| Application | Directory | Technology |
|---|---|---|
| Backend API | `vettly.backend/` | ASP.NET Core, Entity Framework Core, SQL Server |
| Web frontend | `vettly-frontend/` | Next.js, React, Redux Toolkit, TypeScript |
| Mobile app | `vettly.mobile/` | Expo, React Native, TypeScript |

Backend projects live under `vettly.backend/`:

| Project | Role |
|---|---|
| `Vettly.Web` | ASP.NET Core host, controllers, middleware, filters, DI registration |
| `Vettly.Service` | Business logic, workflow orchestration, 25+ service classes |
| `Vettly.Interface` | All service and repository interfaces/contracts |
| `Vettly.Repository` | EF Core repository implementations, UnitOfWork |
| `Vettly.Data` | DbContext (`VettlyContext`), EF configurations, migrations, seeders |
| `Vettly.Entities` | Persistence entity models only, inheriting `BaseEntity` |
| `Vettly.Dto` | All request and response DTOs (no logic) |
| `Vettly.Validations` | FluentValidation validators, one per request DTO |
| `Vettly.Enums` | All shared enumerations |
| `Vettly.Mapping` | Mapster configuration only |
| `Vettly.Utilities` | Constants (`AuthPolicyConstants`, `RouteConstants`, etc.) |
| `Vettly.Common` | Shared helpers, base types |
| `Vettly.Test` | Unit and integration tests |

**Pattern:** Service Layer Architecture · Repository Pattern · Unit of Work · DTO contracts · FluentValidation · Mapster · DI

**Forbidden patterns:** CQRS · MediatR · Command Handlers · Query Handlers

## Dependency Flow

```
Vettly.Web
  └─► Vettly.Interface  (depends on service interfaces)
        └─► Vettly.Service  (implements interfaces)
              └─► Vettly.Interface  (depends on repository interfaces)
                    └─► Vettly.Repository  (implements interfaces)
                          └─► Vettly.Data  (DbContext)
                                └─► Vettly.Entities

Shared by all layers: Vettly.Dto · Vettly.Enums · Vettly.Entities · Vettly.Common · Vettly.Utilities
```

## Getting Started

1. Clone the repository.
2. Run `dotnet restore` from `vettly.backend/`.
3. Run `dotnet build --configuration Release` from `vettly.backend/`.
4. Run `dotnet test --configuration Release` from `vettly.backend/`.

## Local Development

- In VS Code, press `Ctrl+Shift+B` to run `Vettly: Start All`; it starts the backend, web, and mobile applications in parallel using `.vscode/tasks.json`. The local web application uses port `3001`.
- Validate formatting with `dotnet format --verify-no-changes` from `vettly.backend/`.
- Use the CI workflow in `.github/workflows/ci.yml` as the source of truth for checks.
- Keep secrets out of the repo; use environment variables.

## Docs and Templates

- `docs/templates/pr-checklist.md` — PR review readiness checklist
- `docs/templates/technical-spec-template.md` — Feature specification template
- `docs/adr/` — Architecture decision records
- `docs/coding-standards.md` — Full coding standards (use the `vettly-dotnet-standards` skill)
- `docs/architecture.md` — Architecture overview
- `docs/release_process.md` — Release and branch strategy (use the `vettly-release-process` skill)

## Key Architecture Decisions (ADRs)

- `docs/adr/0001-clean-onion-architecture.md` — Adopt Clean / Onion architecture
- `docs/adr/0002-ci-governance.md` — CI gating requirements
- `docs/adr/0003-global-middleware-and-analyzers.md` — Global middleware and analyzer rules

## Feature Implementation

When adding a new feature, follow the `vettly-feature-implementation` skill — it enforces the mandatory 12-step order from Entities through Tests.

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
