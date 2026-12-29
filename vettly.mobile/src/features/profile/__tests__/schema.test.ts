import { ValidationError } from 'yup';

import { profileSchema, SOUTH_AFRICA_COUNTRY_ID, type ProfileValues } from '../schema';

const valid: ProfileValues = {
  firstName: 'Thandi',
  lastName: 'Nkosi',
  phoneNumber: '0821234567',
  yearsExperience: '5',
  nationalityId: SOUTH_AFRICA_COUNTRY_ID,
  currentCountryId: SOUTH_AFRICA_COUNTRY_ID,
  workCountryId: SOUTH_AFRICA_COUNTRY_ID,
  hasSouthAfricanId: true,
  identityNumber: '9001015009087',
  passportNumber: '',
  isAvailable: true,
};

/** Every error message, keyed by field, or {} when the values are valid. */
const errorsFor = (overrides: Partial<ProfileValues>) => {
  try {
    profileSchema.validateSync({ ...valid, ...overrides }, { abortEarly: false });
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

describe('profileSchema', () => {
  it('accepts a complete profile with a South African ID', () => {
    expect(errorsFor({})).toEqual({});
  });

  it('accepts a passport instead of an ID', () => {
    expect(
      errorsFor({ hasSouthAfricanId: false, identityNumber: '', passportNumber: 'A1234567' }),
    ).toEqual({});
  });

  describe('names', () => {
    it.each(['firstName', 'lastName'] as const)('requires %s, ignoring whitespace', (field) => {
      expect(errorsFor({ [field]: '   ' })[field]).toBeDefined();
    });

    it('caps names at 100 characters', () => {
      expect(errorsFor({ firstName: 'a'.repeat(100), lastName: 'b'.repeat(100) })).toEqual({});
      expect(errorsFor({ firstName: 'a'.repeat(101) }).firstName).toEqual([
        'First name must be 100 characters or fewer',
      ]);
      expect(errorsFor({ lastName: 'b'.repeat(101) }).lastName).toEqual([
        'Last name must be 100 characters or fewer',
      ]);
    });
  });

  describe('phoneNumber', () => {
    it('needs 6 to 30 characters after trimming', () => {
      expect(errorsFor({ phoneNumber: '123456' })).toEqual({});
      expect(errorsFor({ phoneNumber: ' 12345 ' }).phoneNumber).toEqual([
        'Phone number is required',
      ]);
      expect(errorsFor({ phoneNumber: '1'.repeat(31) }).phoneNumber).toEqual([
        'Phone number must be 30 characters or fewer',
      ]);
    });
  });

  describe('yearsExperience', () => {
    it.each(['0', '60', ' 12 '])('accepts %j', (yearsExperience) => {
      expect(errorsFor({ yearsExperience })).toEqual({});
    });

    it('rejects values outside 0 to 60', () => {
      expect(errorsFor({ yearsExperience: '-1' }).yearsExperience).toEqual([
        'Years must be 0 or more',
      ]);
      expect(errorsFor({ yearsExperience: '61' }).yearsExperience).toEqual([
        'Years must be 60 or fewer',
      ]);
    });

    it.each(['2.5', 'abc'])('rejects the non-integer %j', (yearsExperience) => {
      expect(errorsFor({ yearsExperience }).yearsExperience).toContain('Enter a whole number');
    });

    it('is required', () => {
      expect(errorsFor({ yearsExperience: '' }).yearsExperience).toContain(
        'Years of experience is required',
      );
    });
  });

  describe('countries', () => {
    it.each([
      ['nationalityId', 'Nationality is required'],
      ['currentCountryId', 'Current country is required'],
      ['workCountryId', 'Work country is required'],
    ] as const)('requires a positive %s', (field, message) => {
      expect(errorsFor({ [field]: 0 })[field]).toEqual([message]);
    });

    it('rejects non-integer ids', () => {
      expect(errorsFor({ nationalityId: 1.5 }).nationalityId).toBeDefined();
    });
  });

  describe('identity', () => {
    it('requires an ID number when the worker has a South African ID', () => {
      // Formik shows the first message for a field.
      expect(errorsFor({ identityNumber: '' }).identityNumber?.[0]).toBe(
        'South African ID number is required.',
      );
    });

    it('requires 13 digits for a South African ID', () => {
      expect(errorsFor({ identityNumber: '900101500908' }).identityNumber).toEqual([
        'A South African ID number has 13 digits.',
      ]);
      expect(errorsFor({ identityNumber: '90010150090AB' }).identityNumber).toEqual([
        'A South African ID number has 13 digits.',
      ]);
    });

    it('requires a passport number without a South African ID', () => {
      expect(errorsFor({ hasSouthAfricanId: false, passportNumber: '  ' }).passportNumber).toEqual([
        'Passport number is required when you do not have a South African ID.',
      ]);
    });

    it('ignores the field that does not apply', () => {
      expect(errorsFor({ passportNumber: '' })).toEqual({});
      expect(
        errorsFor({ hasSouthAfricanId: false, identityNumber: '', passportNumber: 'A1' }),
      ).toEqual({});
    });

    it('caps a passport number at 50 characters', () => {
      expect(
        errorsFor({ hasSouthAfricanId: false, passportNumber: 'A'.repeat(51) }).passportNumber,
      ).toEqual(['Passport number must be 50 characters or fewer']);
    });
  });
});
