---
name: vettly-technical-spec
description: Use when generating a new technical specification for a Vettly feature. Fills the project standard template covering API contract, architecture impact, data changes, testing, and rollout.
---

# Vettly Technical Spec

Generate a complete technical specification for a new feature using the Vettly standard template.

## Arguments

`$ARGUMENTS` — A description of the feature (e.g. "add vehicle document expiry date tracking with employer notifications").

## Steps

1. Ask any clarifying questions needed before writing, or note assumptions inline.
2. Fill in every section of the template below with concrete, actionable content.
3. Save the spec to `docs/specs/<kebab-case-feature-name>.md`.

## Template

```markdown
# Technical Spec — {Title}

**Issue / ticket:** <!-- link or N/A -->
**Author:** <!-- name -->
**Date:** <!-- YYYY-MM-DD -->
**Status:** Draft

---

## Purpose
<!-- Why this feature exists, business value, and success criteria / KPIs. -->

## Scope
<!-- What is in scope, what is NOT in scope, and any assumptions. -->

---

## API Contract

| Field | Value |
|---|---|
| Path | |
| Method | |
| Auth required | Yes / No |
| Authorization | Which policy / role |
| Rate limit | |

**Request DTO:** `Vettly.Dto/Requests/XxxRequestDto.cs`
**Response DTO:** `Vettly.Dto/Response/XxxResponseDto.cs`

**Status codes:**
| Code | Scenario |
|---|---|
| 200 / 201 | |
| 400 | |
| 401 | |
| 403 | |
| 404 | |

---

## Architecture Impact

**Layers touched:** API · Application/Service · Domain/Entity · Repository · Persistence

**New files:**
- `Vettly.Entities/XxxEntity.cs`
- `Vettly.Dto/Requests/XxxRequestDto.cs`
- `Vettly.Dto/Response/XxxResponseDto.cs`
- `Vettly.Validations/XxxRequestDtoValidator.cs`
- `Vettly.Interface/Repositories/IXxxRepository.cs`
- `Vettly.Repository/XxxRepository.cs`
- `Vettly.Interface/Services/IXxxService.cs`
- `Vettly.Service/XxxService.cs`
- `vettly.backend/Vettly.Web/Controllers/XxxController.cs`

**New enums:** <!-- list or none -->
**New indexes:** <!-- list on which columns -->

---

## Data Changes

**Schema diff:**
```sql
-- describe columns added / changed / removed
```

**Migration file:** `Vettly.Data/Migrations/YYYYMMDD_XxxDescription.cs`
**Data migration requirements:** <!-- backfill steps or none -->
**Rollback plan:** <!-- how to revert the migration safely -->

---

## Request Flow

1. Client → `XxxController.XxxAsync([FromBody] XxxRequestDto)`
2. FluentValidation runs via `FluentValidationActionFilter`
3. Controller calls `IXxxService.XxxAsync(...)`
4. Service enforces business rules and ownership check
5. Service calls repository through `IUnitOfWork`
6. Repository persists changes via EF Core
7. Service maps entity → `XxxResponseDto` via Mapster
8. Controller returns `ActionResult<XxxResponseDto>`

---

## Frontend Impact (if applicable)

**New feature module:** `vettly-frontend/src/features/<feature>/`
**New page:** `vettly-frontend/src/pages/<area>/<feature>.tsx`
**RTK Query tag types added:** <!-- list or none -->
**Nav item:** `{ href: "...", label: "...", roles: [...] }`

---

## Testing Plan

| Test type | Scope |
|---|---|
| Unit | Service logic with mocked repositories |
| Integration | Endpoint-to-database flow |
| Authorization | Unauthenticated and wrong-role callers rejected |
| Frontend unit | Hook and schema logic |
| Frontend E2E | Critical path with Playwright |

---

## Observability

- Structured log fields: <!-- list key fields to log -->
- CorrelationId: propagated through all log entries
- Metrics / spans: <!-- any new telemetry -->

---

## Security

- Input validation: FluentValidation on all request fields
- Authorization: `[Authorize(Policy = AuthPolicyConstants.XxxPolicy)]`
- Ownership: resolved from JWT claim, not request body
- Sensitive data: <!-- anything to exclude from logs / responses -->

---

## Risks & Mitigations

| Risk | Likelihood | Mitigation |
|---|---|---|
| | | |

---

## Rollout

- Feature flag: <!-- name or N/A -->
- Phased rollout: <!-- strategy or N/A -->
- Backout plan: <!-- steps to disable or revert -->

---

## Owner

- Primary: <!-- name -->
- Reviewer(s): <!-- names -->
```

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
