import { ValidationError } from 'yup';

import { technicalCapabilitySchemas, type TechnicalCapabilityValues } from '../schema';

const common = {
  yearsExperience: '4',
  experienceLevel: 'intermediate',
  workTypes: ['residential'],
  emergencyCallout: false,
  ownTools: true,
};

/** Every error message, keyed by field, or {} when the values are valid. */
const errorsFor = (
  slug: keyof typeof technicalCapabilitySchemas,
  values: Partial<TechnicalCapabilityValues>,
) => {
  try {
    technicalCapabilitySchemas[slug].validateSync(values, { abortEarly: false });
    return {};
  } catch (error) {
    if (!(error instanceof ValidationError)) throw error;
    const errors: Record<string, string[]> = {};
    for (const inner of error.inner) {
      (errors[inner.path ?? ''] ??= []).push(inner.message);
    }
    return errors;
  }
};

describe('technical capability schemas', () => {
  it('accepts a complete profile for each occupation', () => {
    expect(errorsFor('electrician', { ...common, electricalWorkTypes: ['wiring'] })).toEqual({});
    expect(errorsFor('plumber', { ...common, plumbingWorkTypes: ['geyser'] })).toEqual({});
    expect(
      errorsFor('mechanic', {
        ...common,
        vehicleTypes: ['trucks'],
        mechanicCapabilities: ['diagnostics'],
        onSiteRepairAvailable: true,
      }),
    ).toEqual({});
    expect(errorsFor('technician', { ...common, specializations: ['hvac'] })).toEqual({});
  });

  it('requires a choice in every list, with the web messages', () => {
    expect(errorsFor('mechanic', { ...common, workTypes: [] })).toEqual({
      workTypes: ['Select at least one work type'],
      vehicleTypes: ['Select at least one vehicle type'],
      mechanicCapabilities: ['Select at least one capability'],
    });
    expect(errorsFor('electrician', common)).toEqual({
      electricalWorkTypes: ['Select at least one electrical work type'],
    });
  });

  it('rejects choices that belong to another occupation', () => {
    expect(Object.keys(errorsFor('plumber', { ...common, plumbingWorkTypes: ['wiring'] }))).toEqual(
      ['plumbingWorkTypes[0]'],
    );
  });

  it('checks years of experience like the web', () => {
    const years = (yearsExperience: string) =>
      errorsFor('technician', { ...common, yearsExperience, specializations: ['cctv'] })
        .yearsExperience;
    expect(years('')).toBeUndefined();
    expect(years('60')).toBeUndefined();
    expect(years('61')).toEqual(['Maximum 60 years']);
    expect(years('-1')).toEqual(['Cannot be negative']);
    expect(years('two')).toContain('Enter valid years');
  });

  it('rejects an unknown experience level', () => {
    expect(
      errorsFor('technician', { ...common, experienceLevel: 'expert', specializations: ['cctv'] }),
    ).toEqual({ experienceLevel: ['Select an experience level'] });
  });
});
