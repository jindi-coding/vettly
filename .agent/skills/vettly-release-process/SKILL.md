---
name: vettly-release-process
description: Use whenever creating a release, hotfix, or pull request in the Vettly project. Enforces branch strategy, PR policy, CI gating, and deployment workflow.
---

# Vettly Release Process

## Branch Strategy

| Branch | Purpose |
|---|---|
| `main` | Protected production branch |
| `develop` | Integration branch for the next release |
| `feature/*` | Individual features or bugfixes |
| `release/*` | Stabilization before production deployment |
| `hotfix/*` | Production emergency fixes |

## Pull Request Policy

- Every PR targets `develop` or `main` depending on the release process.
- Every PR requires **at least two reviewers**: one domain owner and one architect or senior engineer.
- The PR must pass CI, include tests, and update docs or ADRs when behavior changes.
- Use `.agent/skills/vettly-pr-checklist/SKILL.md` as a reference.
- **Do not merge a PR with failing CI checks.**

## CI Gating

CI must run on every push and pull request. Required checks:
- Build
- Unit tests
- Integration tests
- Formatting / analyzer validation

## Release Flow

1. Merge finished feature work into `develop`.
2. Create a `release/*` branch if stabilization is needed.
3. Test the branch in staging.
4. Merge to `main` once the release is validated.
5. Tag the `main` merge commit with a semantic release tag.
6. Deploy from `main` through the gated pipeline.

## Hotfix / Rollback Flow

1. Create a `hotfix/*` branch from `main`.
2. Fix and validate.
3. Merge the hotfix into `main`.
4. Merge back into `develop` to keep them in sync.
5. Maintain a rollback runbook for production deployments.

## Documentation Requirements

- Any behavior change, API change, or architectural decision must update the appropriate `docs/` file.
- Add an ADR in `docs/adr/` when design or governance decisions have long-term impact.
- Use `docs/templates/technical-spec-template.md` for feature specifications.

## What "done" looks like

- PR to `develop` or `main` has at least two approvals.
- All CI checks pass.
- Feature branch is up to date with target branch.
- Hotfixes are merged back to `develop`.
- Docs and ADRs updated where applicable.

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
