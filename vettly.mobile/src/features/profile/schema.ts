import * as yup from 'yup';

// Vettly-fe/src/features/workers/schemas/worker.schema.ts and WorkerProfileSetupRequestDtoValidator.

/** Lookups.countries id for South Africa, the web's fallback when the lookup hasn't loaded. */
export const SOUTH_AFRICA_COUNTRY_ID = 2195;
export const SOUTH_AFRICA_COUNTRY_CODE = 'ZA';

export const profileSchema = yup.object({
  firstName: yup
    .string()
    .trim()
    .required('First name is required')
    .max(100, 'First name must be 100 characters or fewer'),
  lastName: yup
    .string()
    .trim()
    .required('Last name is required')
    .max(100, 'Last name must be 100 characters or fewer'),
  phoneNumber: yup
    .string()
    .trim()
    .required('Phone number is required')
    .min(6, 'Phone number is required')
    .max(30, 'Phone number must be 30 characters or fewer'),
  // A string because it is bound to a text input; zod coerces, so the same rules apply to the number.
  yearsExperience: yup
    .string()
    .trim()
    .required('Years of experience is required')
    .matches(/^-?\d+$/, 'Enter a whole number')
    .test('min', 'Years must be 0 or more', (value) => Number(value) >= 0)
    .test('max', 'Years must be 60 or fewer', (value) => Number(value) <= 60),
  nationalityId: yup.number().required().integer().positive('Nationality is required'),
  currentCountryId: yup.number().required().integer().positive('Current country is required'),
  workCountryId: yup.number().required().integer().positive('Work country is required'),
  hasSouthAfricanId: yup.boolean().required(),
  // The identity check later on only accepts a 13-digit South African ID, so it is checked
  // here rather than after payment.
  identityNumber: yup
    .string()
    .trim()
    .default('')
    .max(50, 'Identity number must be 50 characters or fewer')
    .when('hasSouthAfricanId', {
      is: true,
      then: (schema) =>
        schema
          .required('South African ID number is required.')
          .matches(/^\d{13}$/, 'A South African ID number has 13 digits.'),
    }),
  passportNumber: yup
    .string()
    .trim()
    .default('')
    .max(50, 'Passport number must be 50 characters or fewer')
    .when('hasSouthAfricanId', {
      is: false,
      then: (schema) =>
        schema.required('Passport number is required when you do not have a South African ID.'),
    }),
  isAvailable: yup.boolean().required(),
});

export type ProfileValues = yup.InferType<typeof profileSchema>;
