# AGENTS.md

Instructions for AI coding agents working in the Vettly repository.

## Skills

Project skills live in `.agent/skills/<name>/SKILL.md`. Before starting a task, check whether a skill applies and follow it exactly.

| Skill | When to use |
|---|---|
| [vettly-onboarding](.agent/skills/vettly-onboarding/SKILL.md) | Onboarding or exploring the codebase for the first time |
| [vettly-dotnet-standards](.agent/skills/vettly-dotnet-standards/SKILL.md) | Writing any C# code in the .NET backend |
| [vettly-feature-implementation](.agent/skills/vettly-feature-implementation/SKILL.md) | Adding or changing a backend feature (12-step order, Entities → Tests) |
| [vettly-architecture-review](.agent/skills/vettly-architecture-review/SKILL.md) | Reviewing a PR diff or backend code changes |
| [vettly-frontend-standards](.agent/skills/vettly-frontend-standards/SKILL.md) | Writing any TypeScript/React code in the frontend |
| [vettly-marketing-surface](.agent/skills/vettly-marketing-surface/SKILL.md) | Changing the public marketing pages (home, pricing, legal, auth chrome) or the WebGL, scroll and motion layers behind them |
| [vettly-frontend-new-feature](.agent/skills/vettly-frontend-new-feature/SKILL.md) | Adding a new frontend feature module |
| [vettly-frontend-new-page](.agent/skills/vettly-frontend-new-page/SKILL.md) | Creating a new protected Next.js page |
| [vettly-frontend-new-form](.agent/skills/vettly-frontend-new-form/SKILL.md) | Creating a frontend form (Zod + react-hook-form) |
| [vettly-frontend-api-slice](.agent/skills/vettly-frontend-api-slice/SKILL.md) | Adding RTK Query endpoints |
| [vettly-frontend-normalize-response](.agent/skills/vettly-frontend-normalize-response/SKILL.md) | Writing a transformResponse normalization function |
| [vettly-frontend-pr-checklist](.agent/skills/vettly-frontend-pr-checklist/SKILL.md) | Before opening a frontend pull request |
| [vettly-pr-checklist](.agent/skills/vettly-pr-checklist/SKILL.md) | Before opening any pull request (full-stack readiness check) |
| [vettly-commit](.agent/skills/vettly-commit/SKILL.md) | Before generating or reviewing any commit message |
| [vettly-release-process](.agent/skills/vettly-release-process/SKILL.md) | Creating a release, hotfix, or pull request |
| [vettly-new-adr](.agent/skills/vettly-new-adr/SKILL.md) | Creating an Architecture Decision Record |
| [vettly-technical-spec](.agent/skills/vettly-technical-spec/SKILL.md) | Generating a technical specification for a feature |

## Improve the Skills You Use

After using any skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake the skill failed to prevent, or a clearer example — update that skill's SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong. If a needed skill does not exist yet, propose creating one under `.agent/skills/`.

The same applies to this file: if the skill index above is stale or a repository-level instruction is missing or wrong, fix it here.
