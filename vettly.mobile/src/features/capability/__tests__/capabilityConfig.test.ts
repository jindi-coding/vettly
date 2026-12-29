import type { CapabilityField } from '../capabilityApi';
import { computeCapabilityReadiness, getReadinessBadge, groupFields } from '../capabilityConfig';
import { getGeneralCapabilityFields } from '../generalCapabilityConfig';

const field = (
  fieldKey: string,
  fieldType: CapabilityField['fieldType'],
  extra: Partial<CapabilityField> = {},
): CapabilityField => ({
  id: 1,
  occupationCategoryId: null,
  occupationId: null,
  fieldKey,
  label: fieldKey,
  fieldType,
  options: null,
  groupName: null,
  displayOrder: 0,
  ...extra,
});

describe('getGeneralCapabilityFields', () => {
  it('uses the web config for a known occupation', () => {
    const fields = getGeneralCapabilityFields('Courier Driver');
    expect(fields.map((item) => item.fieldKey)).toContain('motorcycleDelivery');
    expect(fields.find((item) => item.fieldKey === 'licenseType')?.options).toEqual([
      'Code 8',
      'Code 10',
    ]);
  });

  it('falls back to the default fields', () => {
    expect(getGeneralCapabilityFields('Astronaut').map((item) => item.fieldKey)).toEqual([
      'yearsExperience',
      'fullTimeAvailable',
      'partTimeAvailable',
      'weekendAvailable',
      'ownEquipment',
      'clientFacingExperience',
    ]);
  });
});

describe('groupFields', () => {
  it('keeps seeded groups in display order', () => {
    const groups = groupFields([
      field('b', 'checkbox', { groupName: 'Skills', displayOrder: 2 }),
      field('a', 'number', { groupName: 'Experience', displayOrder: 1 }),
      field('c', 'checkbox', { displayOrder: 3 }),
    ]);
    expect(groups.map((group) => [group.title, group.fields.map((item) => item.fieldKey)])).toEqual(
      [
        ['Experience', ['a']],
        ['Skills', ['b']],
        ['Other details', ['c']],
      ],
    );
  });

  it('sorts unseeded fields into the web groups', () => {
    const groups = groupFields(getGeneralCapabilityFields('Truck Driver'));
    expect(
      Object.fromEntries(
        groups.map((group) => [group.title, group.fields.map((item) => item.fieldKey)]),
      ),
    ).toEqual({
      'Key details': ['licenseType', 'yearsDriverExperience'],
      'Skills and experience': [
        'longDistanceExperience',
        'crossBorderExperience',
        'hazmatExperience',
      ],
      'Equipment and compliance': ['pdpValid'],
    });
  });
});

describe('capability readiness', () => {
  it('scores like the web', () => {
    expect(computeCapabilityReadiness(false, 0, 0, 0, false, false, null)).toBe(0);
    expect(computeCapabilityReadiness(true, 1, 0, 5, true, false, 'junior')).toBe(65);
    expect(computeCapabilityReadiness(true, 1, 1, 10, true, true, 'senior')).toBe(100);
  });

  it('maps scores to badges', () => {
    expect(getReadinessBadge(29)).toBe('incomplete');
    expect(getReadinessBadge(30)).toBe('getting-started');
    expect(getReadinessBadge(60)).toBe('mostly-ready');
    expect(getReadinessBadge(85)).toBe('fully-ready');
  });
});
