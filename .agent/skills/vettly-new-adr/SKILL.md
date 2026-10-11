---
name: vettly-new-adr
description: Use when creating a new Architecture Decision Record in the Vettly project. Documents significant architecture or governance decisions with long-term impact.
---

# New ADR

Create a new Architecture Decision Record (ADR) for Vettly.

## When to write an ADR

Write an ADR when the decision:
- Introduces or changes a cross-cutting pattern used by multiple layers or teams.
- Adopts or rejects a framework, library, or infrastructure component.
- Establishes a governance rule (security, observability, CI, branching).
- Changes a previously documented architecture decision.

Do NOT write an ADR for routine feature implementations, bug fixes, or decisions already captured in skills.

## Steps

1. Determine the next ADR number: list files in `docs/adr/` and increment the highest four-digit prefix.
2. Create the file at `docs/adr/{NNNN}-{kebab-case-title}.md`.
3. Fill in every section using the template below.

## Template

```markdown
# ADR {NNNN} — {Title}

## Status
Proposed

## Context
<!-- What is the situation that forces this decision? What constraints, requirements, or problems led here? -->

## Decision
<!-- What are we doing? Be concrete and specific — list rules, patterns, and constraints adopted. -->

## Consequences
<!-- What changes as a result? What becomes easier? What becomes harder or more constrained? -->

## Rationale
<!-- Why this option over alternatives? What trade-offs were accepted? -->

## Alternatives Considered
<!-- What other options were evaluated and why they were rejected. -->

--
Created: {YYYY-MM-DD}
```

## Rules

- `Status` must be one of: Proposed · Accepted · Superseded · Deprecated.
- When superseding an existing ADR, update the old ADR's `Status` to `Superseded by ADR {NNNN}`.
- ADRs are append-only — do not edit the `Decision` section after status moves to `Accepted`. Add a new ADR instead.
- After creating the ADR, update `docs/architecture.md` if the decision changes a high-level architecture rule.

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
