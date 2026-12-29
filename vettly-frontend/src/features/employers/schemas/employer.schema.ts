import { z } from "zod";

export const employerCompanyProfileSchema = z.object({
  companyName: z
    .string()
    .trim()
    .min(2, "Company name is required")
    .max(150, "Company name must be 150 characters or fewer"),
  registrationNumber: z
    .string()
    .trim()
    .min(2, "Registration number is required")
    .max(80, "Registration number must be 80 characters or fewer"),
  taxNumber: z.string().trim().max(80, "Tax number must be 80 characters or fewer").default(""),
  industry: z
    .string()
    .trim()
    .min(2, "Industry is required")
    .max(100, "Industry must be 100 characters or fewer"),
  website: z
    .string()
    .trim()
    .refine(
      (value) => !value || /^https?:\/\/.+\..+/.test(value),
      "Enter a valid website URL starting with http:// or https://"
    )
    .default(""),
  companyEmail: z.string().trim().email("Enter a valid company email"),
  companyPhone: z
    .string()
    .trim()
    .min(6, "Company phone is required")
    .max(30, "Company phone must be 30 characters or fewer"),
  addressLine1: z
    .string()
    .trim()
    .min(2, "Address line 1 is required")
    .max(200, "Address line 1 must be 200 characters or fewer"),
  addressLine2: z
    .string()
    .trim()
    .max(200, "Address line 2 must be 200 characters or fewer")
    .default(""),
  city: z
    .string()
    .trim()
    .min(2, "City is required")
    .max(100, "City must be 100 characters or fewer"),
  province: z
    .string()
    .trim()
    .min(2, "Province is required")
    .max(100, "Province must be 100 characters or fewer"),
  postalCode: z
    .string()
    .trim()
    .min(2, "Postal code is required")
    .max(20, "Postal code must be 20 characters or fewer"),
  countryId: z.coerce.number().int().positive("Country is required"),
  description: z.string().trim().max(500, "Description must be 500 characters or fewer").default("")
});

export type EmployerCompanyProfileFormValues = z.infer<typeof employerCompanyProfileSchema>;

export const employerProfileSchema = z
  .object({
    employerType: z.enum(["Individual", "Company"]),
    firstName: z.string().trim().max(100, "First name must be 100 characters or fewer").default(""),
    lastName: z.string().trim().max(100, "Last name must be 100 characters or fewer").default(""),
    phoneNumber: z
      .string()
      .trim()
      .max(30, "Phone number must be 30 characters or fewer")
      .default(""),
    email: z.string().trim().max(120, "Email must be 120 characters or fewer").default(""),
    address: z.string().trim().max(200, "Address must be 200 characters or fewer").default(""),
    hasSouthAfricanId: z.boolean().default(true),
    identityNumber: z.string().trim().max(13, "ID number must be 13 digits").default(""),
    passportNumber: z
      .string()
      .trim()
      .max(80, "Passport number must be 80 characters or fewer")
      .default(""),
    companyName: z
      .string()
      .trim()
      .max(150, "Company name must be 150 characters or fewer")
      .default(""),
    registrationNumber: z
      .string()
      .trim()
      .max(80, "Registration number must be 80 characters or fewer")
      .default(""),
    taxNumber: z.string().trim().max(80, "Tax number must be 80 characters or fewer").default(""),
    contactPersonName: z
      .string()
      .trim()
      .max(150, "Contact person name must be 150 characters or fewer")
      .default(""),
    companyPhone: z
      .string()
      .trim()
      .max(30, "Company phone must be 30 characters or fewer")
      .default(""),
    companyEmail: z
      .string()
      .trim()
      .max(120, "Company email must be 120 characters or fewer")
      .default(""),
    companyAddress: z
      .string()
      .trim()
      .max(200, "Company address must be 200 characters or fewer")
      .default(""),
    directorFirstName: z
      .string()
      .trim()
      .max(100, "Director first name must be 100 characters or fewer")
      .default(""),
    directorLastName: z
      .string()
      .trim()
      .max(100, "Director last name must be 100 characters or fewer")
      .default(""),
    directorHasSouthAfricanId: z.boolean().default(true),
    directorIdentityNumber: z
      .string()
      .trim()
      .max(13, "Director ID number must be 13 digits")
      .default(""),
    directorPassportNumber: z
      .string()
      .trim()
      .max(80, "Director passport number must be 80 characters or fewer")
      .default("")
  })
  .superRefine((values, ctx) => {
    const normalizedEmail = (value: string) => value.trim();
    const isValidEmail = (value: string) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value);

    if (values.employerType === "Individual") {
      if (!values.firstName.trim().length) {
        ctx.addIssue({ path: ["firstName"], code: "custom", message: "First name is required" });
      } else if (values.firstName.trim().length < 2) {
        ctx.addIssue({
          path: ["firstName"],
          code: "custom",
          message: "First name must be at least 2 characters"
        });
      }

      if (!values.lastName.trim().length) {
        ctx.addIssue({ path: ["lastName"], code: "custom", message: "Last name is required" });
      } else if (values.lastName.trim().length < 2) {
        ctx.addIssue({
          path: ["lastName"],
          code: "custom",
          message: "Last name must be at least 2 characters"
        });
      }

      if (!values.phoneNumber.trim().length) {
        ctx.addIssue({
          path: ["phoneNumber"],
          code: "custom",
          message: "Phone number is required"
        });
      } else if (values.phoneNumber.trim().length < 6) {
        ctx.addIssue({
          path: ["phoneNumber"],
          code: "custom",
          message: "Phone number must be at least 6 characters"
        });
      }

      if (!normalizedEmail(values.email).length) {
        ctx.addIssue({ path: ["email"], code: "custom", message: "Email is required" });
      } else if (!isValidEmail(normalizedEmail(values.email))) {
        ctx.addIssue({ path: ["email"], code: "custom", message: "Enter a valid email" });
      }

      if (!values.address.trim().length) {
        ctx.addIssue({ path: ["address"], code: "custom", message: "Address is required" });
      } else if (values.address.trim().length < 5) {
        ctx.addIssue({
          path: ["address"],
          code: "custom",
          message: "Address must be at least 5 characters"
        });
      }

      if (values.hasSouthAfricanId) {
        if (!values.identityNumber.trim().length) {
          ctx.addIssue({
            path: ["identityNumber"],
            code: "custom",
            message: "South African ID number is required"
          });
        } else if (!/^\d{13}$/.test(values.identityNumber.trim())) {
          ctx.addIssue({
            path: ["identityNumber"],
            code: "custom",
            message: "ID number must be exactly 13 digits"
          });
        }
      } else if (!values.passportNumber.trim().length) {
        ctx.addIssue({
          path: ["passportNumber"],
          code: "custom",
          message: "Passport number is required"
        });
      }
    }

    if (values.employerType === "Company") {
      if (!values.companyName.trim().length) {
        ctx.addIssue({
          path: ["companyName"],
          code: "custom",
          message: "Company name is required"
        });
      } else if (values.companyName.trim().length < 2) {
        ctx.addIssue({
          path: ["companyName"],
          code: "custom",
          message: "Company name must be at least 2 characters"
        });
      }

      if (!values.registrationNumber.trim().length) {
        ctx.addIssue({
          path: ["registrationNumber"],
          code: "custom",
          message: "Registration number is required"
        });
      }

      if (!values.contactPersonName.trim().length) {
        ctx.addIssue({
          path: ["contactPersonName"],
          code: "custom",
          message: "Contact person name is required"
        });
      }

      if (!values.companyPhone.trim().length) {
        ctx.addIssue({
          path: ["companyPhone"],
          code: "custom",
          message: "Company phone number is required"
        });
      } else if (values.companyPhone.trim().length < 6) {
        ctx.addIssue({
          path: ["companyPhone"],
          code: "custom",
          message: "Company phone must be at least 6 characters"
        });
      }

      if (!normalizedEmail(values.companyEmail).length) {
        ctx.addIssue({
          path: ["companyEmail"],
          code: "custom",
          message: "Company email is required"
        });
      } else if (!isValidEmail(normalizedEmail(values.companyEmail))) {
        ctx.addIssue({
          path: ["companyEmail"],
          code: "custom",
          message: "Enter a valid company email"
        });
      }

      if (!values.companyAddress.trim().length) {
        ctx.addIssue({
          path: ["companyAddress"],
          code: "custom",
          message: "Company address is required"
        });
      } else if (values.companyAddress.trim().length < 5) {
        ctx.addIssue({
          path: ["companyAddress"],
          code: "custom",
          message: "Company address must be at least 5 characters"
        });
      }

      if (!values.directorFirstName.trim().length) {
        ctx.addIssue({
          path: ["directorFirstName"],
          code: "custom",
          message: "Director first name is required"
        });
      }

      if (!values.directorLastName.trim().length) {
        ctx.addIssue({
          path: ["directorLastName"],
          code: "custom",
          message: "Director last name is required"
        });
      }

      if (values.directorHasSouthAfricanId) {
        if (!values.directorIdentityNumber.trim().length) {
          ctx.addIssue({
            path: ["directorIdentityNumber"],
            code: "custom",
            message: "Director South African ID number is required"
          });
        } else if (!/^\d{13}$/.test(values.directorIdentityNumber.trim())) {
          ctx.addIssue({
            path: ["directorIdentityNumber"],
            code: "custom",
            message: "Director ID number must be exactly 13 digits"
          });
        }
      } else if (!values.directorPassportNumber.trim().length) {
        ctx.addIssue({
          path: ["directorPassportNumber"],
          code: "custom",
          message: "Director passport number is required"
        });
      }
    }
  });

export type EmployerProfileFormValues = z.infer<typeof employerProfileSchema>;

const currentYear = new Date().getFullYear();
const requiredSelectNumber = (message: string) =>
  z.preprocess((value) => {
    const numberValue = Number(value);
    return Number.isNaN(numberValue) ? 0 : numberValue;
  }, z.number().int().positive(message));

export const vehicleUsageTypes = [
  "E-Hailing",
  "Delivery Bike",
  "Food Delivery",
  "Courier Driver",
  "Taxi Driver",
  "Trucking",
  "Fleet",
  "General Rental",
  "Other"
] as const;

export type VehicleUsageType = (typeof vehicleUsageTypes)[number];

export const eHailingPlatforms = ["Uber", "Bolt", "InDrive"] as const;

export const deliveryBikePlatforms = [
  "Mr D Food",
  "Uber Eats",
  "Bolt Food",
  "Checkers Sixty60",
  "Other"
] as const;

export const truckTypes = [
  "Flatbed",
  "Tipper",
  "Refrigerated",
  "Box Truck",
  "Tanker",
  "Other"
] as const;

export const driverLicenseCodes = ["A", "A1", "C", "C1", "EC", "EC1", "Other"] as const;

const southAfricanProvinceCodes = ["KZN", "EC", "FS", "GP", "L", "MP", "NC", "NW", "WC"] as const;

function formatLicensePlateBody(value: string) {
  return value
    .replace(/([A-Z])(\d)/g, "$1 $2")
    .replace(/(\d)([A-Z])/g, "$1 $2")
    .replace(/\s+/g, " ")
    .trim();
}

export function formatSouthAfricanLicensePlate(value: string) {
  const normalizedValue = value
    .toUpperCase()
    .replace(/[^A-Z0-9]+/g, " ")
    .replace(/\s+/g, " ")
    .trim();

  if (!normalizedValue) {
    return "";
  }

  const compactValue = normalizedValue.replace(/\s/g, "");
  const provinceCode = southAfricanProvinceCodes.find((code) => compactValue.endsWith(code));

  if (!provinceCode || compactValue.length === provinceCode.length) {
    return formatLicensePlateBody(normalizedValue);
  }

  const body = compactValue.slice(0, -provinceCode.length);

  return `${formatLicensePlateBody(body)} ${provinceCode}`.trim();
}

export const employerVehicleSchema = z.object({
  manufacturerId: requiredSelectNumber("Manufacturer is required"),
  modelId: requiredSelectNumber("Model is required"),
  year: z.coerce
    .number()
    .int("Year must be a whole number")
    .min(1950, "Year must be 1950 or later")
    .max(currentYear + 1, `Year must be ${currentYear + 1} or earlier`),
  licensePlate: z
    .string()
    .trim()
    .transform(formatSouthAfricanLicensePlate)
    .pipe(
      z
        .string()
        .min(2, "License plate is required")
        .max(20, "License plate must be 20 characters or fewer")
    ),
  usageType: z.string().min(1, "Usage type is required"),
  eHailingPlatform: z.string().trim().default(""),
  rentalAmount: z.coerce.number().nonnegative("Rental amount must be 0 or more").default(0),
  depositRequired: z.boolean().default(false),
  truckType: z.string().trim().default(""),
  loadCapacity: z
    .string()
    .trim()
    .max(50, "Load capacity must be 50 characters or fewer")
    .default(""),
  requiredLicenseCode: z.string().trim().default(""),
  pdpRequired: z.boolean().default(false),
  longDistance: z.boolean().default(false),
  hasInsuranceDoc: z.boolean().default(false),
  hasLicenseDisk: z.boolean().default(false),
  hasRoadworthyCert: z.boolean().default(false),
  hasVehiclePhotos: z.boolean().default(false)
});

export type EmployerVehicleFormValues = z.infer<typeof employerVehicleSchema>;

export const employerHireRequestSchema = z
  .object({
    role: z
      .string()
      .trim()
      .min(2, "Role or position is required")
      .max(120, "Role must be 120 characters or fewer"),
    startDate: z.string().trim().min(1, "Start date is required"),
    endDate: z.string().trim().default(""),
    isOpenEnded: z.boolean().default(false),
    duration: z
      .string()
      .trim()
      .min(1, "Select at least one work day")
      .max(80, "Work days must be 80 characters or fewer")
      .default(""),
    budgetRate: z.coerce.number().positive("Budget or rate is required"),
    budgetTypeId: z.coerce.number().int().positive("Budget type is required"),
    workLocation: z
      .string()
      .trim()
      .min(2, "Work location is required")
      .max(200, "Work location must be 200 characters or fewer"),
    message: z
      .string()
      .trim()
      .min(10, "Message must be at least 10 characters")
      .max(1000, "Message must be 1000 characters or fewer")
  })
  .refine((values) => values.isOpenEnded || values.endDate, {
    message: "End date is required.",
    path: ["endDate"]
  })
  .refine((values) => values.isOpenEnded || !values.endDate || values.endDate >= values.startDate, {
    message: "End date must be after the start date.",
    path: ["endDate"]
  });

export type EmployerHireRequestFormValues = z.infer<typeof employerHireRequestSchema>;
