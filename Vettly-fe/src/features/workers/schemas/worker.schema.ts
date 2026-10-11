import { z } from "zod";

export const SOUTH_AFRICA_COUNTRY_ID = 2195;
export const SOUTH_AFRICA_COUNTRY_CODE = "ZA";

export const createWorkerSchema = z.object({
  fullName: z.string().min(2, "Full name is required"),
  email: z.string().email("Enter a valid email address"),
  primarySkill: z.string().min(2, "Primary skill is required")
});

export type CreateWorkerFormValues = z.infer<typeof createWorkerSchema>;

const workerProfileBaseSchema = z.object({
  nationalityId: z.coerce.number().int().positive("Nationality is required"),
  currentCountryId: z.coerce.number().int().positive("Current country is required"),
  workCountryId: z.coerce.number().int().positive("Work country is required"),
  hasSouthAfricanId: z.boolean(),
  firstName: z
    .string()
    .trim()
    .min(1, "First name is required")
    .max(100, "First name must be 100 characters or fewer"),
  lastName: z
    .string()
    .trim()
    .min(1, "Last name is required")
    .max(100, "Last name must be 100 characters or fewer"),
  phoneNumber: z
    .string()
    .trim()
    .min(6, "Phone number is required")
    .max(30, "Phone number must be 30 characters or fewer"),
  identityNumber: z
    .string()
    .trim()
    .max(50, "Identity number must be 50 characters or fewer")
    .default(""),
  passportNumber: z
    .string()
    .trim()
    .max(50, "Passport number must be 50 characters or fewer")
    .default(""),
  yearsExperience: z.coerce
    .number()
    .int()
    .min(0, "Years must be 0 or more")
    .max(60, "Years must be 60 or fewer"),
  isAvailable: z.boolean()
});

export function createWorkerProfileSchema() {
  return workerProfileBaseSchema.superRefine((values, context) => {
    if (values.hasSouthAfricanId && !values.identityNumber.trim().length) {
      context.addIssue({
        code: z.ZodIssueCode.custom,
        message: "South African ID number is required.",
        path: ["identityNumber"]
      });
    }

    if (!values.hasSouthAfricanId && !values.passportNumber.trim().length) {
      context.addIssue({
        code: z.ZodIssueCode.custom,
        message: "Passport number is required when you do not have a South African ID.",
        path: ["passportNumber"]
      });
    }
  });
}

export const workerProfileSchema = createWorkerProfileSchema();

export const workerAddressSchema = z.object({
  latitude: z.coerce
    .number()
    .min(-90, "Latitude must be at least -90")
    .max(90, "Latitude must be 90 or less"),
  longitude: z.coerce
    .number()
    .min(-180, "Longitude must be at least -180")
    .max(180, "Longitude must be 180 or less"),
  location: z
    .string()
    .trim()
    .min(1, "Location is required")
    .max(250, "Location must be 250 characters or fewer"),
  city: z.string().trim().max(100, "City must be 100 characters or fewer").default(""),
  province: z.string().trim().max(100, "Province must be 100 characters or fewer").default(""),
  addressType: z.coerce.number().int().min(0).max(3)
});

const workerRequiredInformationBaseSchema = z.object({
  hasSouthAfricanId: z.boolean(),
  identityNumber: z
    .string()
    .trim()
    .max(50, "Identity number must be 50 characters or fewer")
    .default(""),
  passportNumber: z
    .string()
    .trim()
    .max(50, "Passport number must be 50 characters or fewer")
    .default("")
});

export function createWorkerRequiredInformationSchema() {
  return workerRequiredInformationBaseSchema.superRefine((values, context) => {
    if (values.hasSouthAfricanId && !values.identityNumber.trim().length) {
      context.addIssue({
        code: z.ZodIssueCode.custom,
        message: "South African ID number is required.",
        path: ["identityNumber"]
      });
    }

    if (!values.hasSouthAfricanId && !values.passportNumber.trim().length) {
      context.addIssue({
        code: z.ZodIssueCode.custom,
        message: "Passport number is required when you do not have a South African ID.",
        path: ["passportNumber"]
      });
    }
  });
}

export const workerRequiredInformationSchema = createWorkerRequiredInformationSchema();

export type WorkerProfileFormValues = z.infer<typeof workerProfileSchema>;
export type WorkerAddressFormValues = z.infer<typeof workerAddressSchema>;
export type WorkerRequiredInformationFormValues = z.infer<typeof workerRequiredInformationSchema>;

export const workerOccupationSelectionSchema = z.object({
  occupationIds: z
    .array(z.number().int().positive())
    .min(1, "Select at least one occupation.")
    .max(3, "Select no more than three occupations.")
    .refine((ids) => new Set(ids).size === ids.length, "Occupation selections must be unique.")
});

export type WorkerOccupationSelectionFormValues = z.infer<typeof workerOccupationSelectionSchema>;
