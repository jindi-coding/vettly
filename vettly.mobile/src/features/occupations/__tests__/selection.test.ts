import type { Occupation } from '../occupationsApi';
import {
  filterGroups,
  groupByCategory,
  toggleOccupation,
  toOccupationSlug,
  validateSelection,
} from '../selection';

const occupation = (id: number, name: string, categoryName: string): Occupation => ({
  id,
  code: `O${id}`,
  name,
  categoryId: null,
  categoryCode: '',
  categoryName,
  description: null,
});

const occupations = [
  occupation(1, 'Cleaner', 'Domestic'),
  occupation(2, 'Gardener', 'Domestic'),
  occupation(3, 'Caretaker', 'Domestic'),
  occupation(4, 'Au Pair', 'Domestic'),
  occupation(5, 'Electrician', 'Technical'),
];

describe('toggleOccupation', () => {
  it('adds and removes occupations', () => {
    expect(toggleOccupation(occupations, [1], 2)).toEqual({ ids: [1, 2], error: null });
    expect(toggleOccupation(occupations, [1, 2], 1)).toEqual({ ids: [2], error: null });
  });

  it('refuses a second category', () => {
    const result = toggleOccupation(occupations, [1], 5);
    expect(result.ids).toEqual([1]);
    expect(result.error).toMatch(/one category/);
  });

  it('refuses a fourth occupation', () => {
    const result = toggleOccupation(occupations, [1, 2, 3], 4);
    expect(result.ids).toEqual([1, 2, 3]);
    expect(result.error).toMatch(/maximum of three/);
  });
});

describe('validateSelection', () => {
  it('accepts one to three occupations from one category', () => {
    expect(validateSelection(occupations, [1, 2])).toEqual([]);
  });

  it('rejects empty, mixed-category and duplicate selections', () => {
    expect(validateSelection(occupations, [])).toEqual(['Select at least one occupation.']);
    expect(validateSelection(occupations, [1, 5])).toContain(
      'Select occupations from one category only.',
    );
    expect(validateSelection(occupations, [1, 1])).toContain(
      'Occupation selections must be unique.',
    );
  });
});

describe('helpers', () => {
  it('groups by category in lookup order', () => {
    expect(groupByCategory(occupations).map((group) => group.category)).toEqual([
      'Domestic',
      'Technical',
    ]);
  });

  it('slugs occupation names like the web', () => {
    expect(toOccupationSlug('Hair Stylist/Barber')).toBe('hair-stylist-barber');
    expect(toOccupationSlug('E-hailing Driver')).toBe('e-hailing-driver');
  });
});

describe('filterGroups', () => {
  const groups = groupByCategory([
    ...occupations,
    { ...occupation(6, 'Plumber', 'Technical'), description: 'Fixes pipes and geysers' },
  ]);
  const names = (query: string) =>
    filterGroups(groups, query).map((group) => [
      group.category,
      group.occupations.map((item) => item.name),
    ]);

  it('returns every group for a blank query', () => {
    expect(filterGroups(groups, '  ')).toBe(groups);
  });

  it('matches occupation names case-insensitively and drops empty groups', () => {
    expect(names('ELEC')).toEqual([['Technical', ['Electrician']]]);
    expect(names('er')).toEqual([
      ['Domestic', ['Cleaner', 'Gardener', 'Caretaker']],
      ['Technical', ['Plumber']],
    ]);
  });

  it('matches descriptions', () => {
    expect(names('geyser')).toEqual([['Technical', ['Plumber']]]);
  });

  it('keeps a whole group when its category matches', () => {
    expect(names('domestic')).toEqual([
      ['Domestic', ['Cleaner', 'Gardener', 'Caretaker', 'Au Pair']],
    ]);
  });

  it('returns nothing when nothing matches', () => {
    expect(filterGroups(groups, 'astronaut')).toEqual([]);
  });
});
