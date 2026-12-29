import type { Occupation } from './occupationsApi';

/** Ported from Vettly-fe/src/pages/worker/occupations.tsx: one category, up to three occupations. */

export const MAX_OCCUPATIONS = 3;

export const categoryOf = (occupation: Occupation) =>
  occupation.categoryName || occupation.categoryCode || 'General';

export function groupByCategory(occupations: Occupation[]) {
  const groups = new Map<string, Occupation[]>();
  for (const occupation of occupations) {
    const category = categoryOf(occupation);
    groups.set(category, [...(groups.get(category) ?? []), occupation]);
  }
  return Array.from(groups, ([category, items]) => ({ category, occupations: items }));
}

export type OccupationGroup = ReturnType<typeof groupByCategory>[number];

/**
 * Groups narrowed to occupations whose name, description or category matches the query;
 * a category match keeps the whole group. Empty groups are dropped.
 */
export function filterGroups(groups: OccupationGroup[], query: string): OccupationGroup[] {
  const needle = query.trim().toLowerCase();
  if (!needle) return groups;
  return groups.flatMap((group) => {
    if (group.category.toLowerCase().includes(needle)) return [group];
    const occupations = group.occupations.filter(
      (occupation) =>
        occupation.name.toLowerCase().includes(needle) ||
        !!occupation.description?.toLowerCase().includes(needle),
    );
    return occupations.length ? [{ ...group, occupations }] : [];
  });
}

export type ToggleResult = { ids: number[]; error: string | null };

/** Adds or removes an occupation, refusing a second category or a fourth occupation. */
export function toggleOccupation(
  occupations: Occupation[],
  selected: number[],
  occupationId: number,
): ToggleResult {
  if (selected.includes(occupationId)) {
    return { ids: selected.filter((id) => id !== occupationId), error: null };
  }

  const byId = new Map(occupations.map((occupation) => [occupation.id, occupation]));
  const target = byId.get(occupationId);
  const categories = new Set(
    selected
      .map((id) => byId.get(id))
      .flatMap((occupation) => (occupation ? [categoryOf(occupation)] : [])),
  );

  if (target && categories.size && !categories.has(categoryOf(target))) {
    return {
      ids: selected,
      error:
        'You can only select occupations from one category. Clear your selection to choose another category.',
    };
  }
  if (selected.length >= MAX_OCCUPATIONS) {
    return {
      ids: selected,
      error: 'You can select a maximum of three occupations in your chosen category.',
    };
  }
  return { ids: [...selected, occupationId], error: null };
}

/** Problems with a selection about to be saved; empty when it is valid. */
export function validateSelection(occupations: Occupation[], selected: number[]): string[] {
  const byId = new Map(occupations.map((occupation) => [occupation.id, occupation]));
  const categories = new Set(
    selected
      .map((id) => byId.get(id))
      .flatMap((occupation) => (occupation ? [categoryOf(occupation)] : [])),
  );
  const errors: string[] = [];
  if (!selected.length) errors.push('Select at least one occupation.');
  if (selected.length > MAX_OCCUPATIONS) errors.push('Select no more than three occupations.');
  if (new Set(selected).size !== selected.length) {
    errors.push('Occupation selections must be unique.');
  }
  if (categories.size > 1) errors.push('Select occupations from one category only.');
  return errors;
}

/**
 * The slug capability profiles and certifications are keyed by, e.g. "Hair Stylist/Barber" →
 * "hair-stylist-barber" (Vettly-fe generalCapabilityConfig.toOccupationSlug).
 */
export const toOccupationSlug = (name: string) => name.toLowerCase().replace(/[\s/]+/g, '-');
