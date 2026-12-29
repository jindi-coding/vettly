import * as yup from 'yup';

import {
  experienceLevels,
  technicalFields,
  workTypes,
  type TechnicalSlug,
} from './capabilityConfig';

// Vettly-fe/src/features/workers/schemas/technicalCapability.schema.ts. The enums are the
// config's choices, so the form and the schema can't drift apart.

const choiceValues = (slug: TechnicalSlug, key: string) =>
  technicalFields[slug].lists.find((list) => list.key === key)?.choices.map(({ value }) => value) ??
  [];

const choices = (values: string[], message: string) =>
  yup.array(yup.string().required().oneOf(values)).default([]).min(1, message);

const flag = () => yup.boolean().default(false);

export const commonCapabilitySchema = yup.object({
  // A string because it is bound to a text input; zod coerces, so blank counts as 0 there too.
  yearsExperience: yup
    .string()
    .trim()
    .default('')
    .matches(/^-?\d*$/, 'Enter valid years')
    .test('min', 'Cannot be negative', (value) => Number(value ?? 0) >= 0)
    .test('max', 'Maximum 60 years', (value) => Number(value ?? 0) <= 60),
  experienceLevel: yup
    .string()
    .required('Select an experience level')
    .oneOf(
      experienceLevels.map(({ value }) => value),
      'Select an experience level',
    ),
  workTypes: choices(
    workTypes.map(({ value }) => value),
    'Select at least one work type',
  ),
  emergencyCallout: flag(),
  ownTools: flag(),
});

export const electricianCapabilitySchema = commonCapabilitySchema.shape({
  electricalWorkTypes: choices(
    choiceValues('electrician', 'electricalWorkTypes'),
    'Select at least one electrical work type',
  ),
});

export const plumberCapabilitySchema = commonCapabilitySchema.shape({
  plumbingWorkTypes: choices(
    choiceValues('plumber', 'plumbingWorkTypes'),
    'Select at least one plumbing work type',
  ),
});

export const mechanicCapabilitySchema = commonCapabilitySchema.shape({
  vehicleTypes: choices(
    choiceValues('mechanic', 'vehicleTypes'),
    'Select at least one vehicle type',
  ),
  mechanicCapabilities: choices(
    choiceValues('mechanic', 'mechanicCapabilities'),
    'Select at least one capability',
  ),
  diagnosticToolsAvailable: flag(),
  onSiteRepairAvailable: flag(),
});

export const technicianCapabilitySchema = commonCapabilitySchema.shape({
  specializations: choices(
    choiceValues('technician', 'specializations'),
    'Select at least one specialization',
  ),
});

export const technicalCapabilitySchemas = {
  electrician: electricianCapabilitySchema,
  plumber: plumberCapabilitySchema,
  mechanic: mechanicCapabilitySchema,
  technician: technicianCapabilitySchema,
} satisfies Record<TechnicalSlug, yup.AnyObjectSchema>;

export type CommonCapabilityValues = yup.InferType<typeof commonCapabilitySchema>;

/** One technical form's values: the common fields plus that occupation's lists and flags. */
export type TechnicalCapabilityValues = CommonCapabilityValues &
  Record<string, string | string[] | boolean>;
