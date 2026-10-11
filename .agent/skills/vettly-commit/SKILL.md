---
name: vettly-commit
description: Use before generating or reviewing a commit message. Enforces Gitmoji + Conventional Commits per https://gitmoji.dev/ and https://www.conventionalcommits.org/. Must complete before any git commit.
---

# Vettly Commit Standard

Every commit must follow Gitmoji + Conventional Commits. This skill runs before any commit message is generated or reviewed.

## Message Format

```
<emoji> <type>(<scope>): <subject>

<body>
```

### Structure

| Part | Rules |
|---|---|
| **Emoji** | One Unicode emoji at the start of the subject line from [gitmoji.dev](https://gitmoji.dev/) — never `:shortcode:`, use the real character |
| **Type** | `feat`, `fix`, `chore`, `docs`, `refactor`, `test`, `perf`, `build`, `ci`, `style`, `revert` |
| **Scope** | Optional — the module or area: `backend`, `frontend`, `auth`, `billing`, `hiring`, `worker`, `employer` |
| **Subject** | Imperative mood, lowercase, ≤72 chars, no trailing period, **specific** |
| **Body** | Wrap ~72 chars. Explain *why* when non-obvious; omit for trivial changes |
| **BREAKING CHANGE** | Write `BREAKING CHANGE:` in body when applicable |

## Emoji Quick Reference

| Emoji | Type | When to use |
|---|---|---|
| ✨ | feat | New user-visible capability |
| 🐛 | fix | Bug fix |
| ♻️ | refactor | Refactor without behavior change |
| 🎨 | style | Code formatting, whitespace, lint fixes (no logic change) |
| ⚡️ | perf | Performance improvements |
| ✅ | test | Add or update tests |
| 📝 | docs | Documentation only |
| 🔧 | chore | Configuration, tooling, dev setup |
| 👷 | ci | CI pipeline changes |
| 💚 | ci | Fix CI failures |
| ➕ | build | Add dependency |
| ➖ | build | Remove dependency |
| ⬆️ | build | Upgrade dependency |
| 🗃️ | chore | Database migrations, schema changes |
| 🔒️ | fix | Security or privacy fix |
| 🚨 | fix | Compiler or linter warning fix |
| 💥 | feat | Breaking change |
| 🔀 | chore | Merge branch |
| 🗑️ | chore | Delete code or files |
| 🎡 | chore | Rename or move files |
| 🚀 | feat | Deployment-related change |

## Valid Types

`feat` · `fix` · `chore` · `docs` · `refactor` · `test` · `perf` · `build` · `ci` · `style` · `revert`

## Good Examples

```
✨ feat(billing): add Stripe payment intent creation endpoint

Wraps Stripe's Payment Intents API to support card and EFT payments.
Uses the existing billing service to enforce subscription tier limits.
```

```
🐛 fix(worker): prevent duplicate occupation entries on profile

Duplicate key exception was thrown when a worker saved the same
occupation twice. Added unique constraint check before insert.
```

```
♻️ refactor(auth): extract JWT claim extraction into extension method

Eliminates the repeated `GetClaimValueOrDefault` pattern across
controllers. Now uses `User.GetWorkerId()` extension method.
```

```
📝 docs: add billing API documentation

Documents payment intent creation, webhook handling, and
refund workflows for the billing team.
```

## Bad Examples (and why)

```
✨ feat: new thing              ← no scope, vague subject
🐛 fix: bug                     ← no scope, vague subject
🎨 style: reformatting          ← no scope, vague subject
chore: stuff                    ← missing emoji
feat(backend): Update things    ← sentence case, trailing period
fix: Fixed bug #1234            ← not imperative mood
```

## Before Committing

1. Run `git status` and confirm only related files are staged — avoid unrelated changes in one commit
2. Confirm the emoji matches the **primary** intent of the change
3. Confirm the subject is **specific** — name the behavior or module changed
4. For large refactors, split into multiple commits with scoped subjects

## Scope Reference for Vettly

Use one of these scopes (or add a new one if it doesn't fit):

`backend` · `frontend` · `auth` · `billing` · `hiring` · `worker` · `employer` · `vehicle` · `subscription` · `payment` · `verification` · `admin` · `api` · `db` · `infra` · `tests` · `ci`

## What "done" looks like

- One leading Unicode emoji from gitmoji.dev
- Valid Conventional Commit type
- Specific, imperative lowercase subject ≤72 chars
- No trailing period
- Scope included when the change touches a specific module

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
