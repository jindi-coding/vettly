import { z } from "zod";

const technicalWorkTypeEnum = z.enum(["residential", "commercial", "industrial"]);
const experienceLevelEnum = z.enum(["junior", "intermediate", "senior", "masterArtisan"]);

export const commonCapabilitySchema = z.object({
  yearsExperience: z.coerce
    .number({ invalid_type_error: "Enter valid years" })
    .min(0, "Cannot be negative")
    .max(60, "Maximum 60 years"),
  experienceLevel: experienceLevelEnum,
  workTypes: z.array(technicalWorkTypeEnum).min(1, "Select at least one work type"),
  emergencyCallout: z.boolean().default(false),
  ownTools: z.boolean().default(false)
});

export const electricianCapabilitySchema = commonCapabilitySchema.extend({
  electricalWorkTypes: z
    .array(
      z.enum([
        "wiring",
        "dbBoard",
        "faultFinding",
        "installation",
        "maintenance",
        "solarInstallation",
        "generatorSystems",
        "industrialElectrical"
      ])
    )
    .min(1, "Select at least one electrical work type")
});

export const plumberCapabilitySchema = commonCapabilitySchema.extend({
  plumbingWorkTypes: z
    .array(
      z.enum([
        "leakRepair",
        "installation",
        "drainage",
        "geyser",
        "maintenance",
        "industrialPlumbing"
      ])
    )
    .min(1, "Select at least one plumbing work type")
});

export const mechanicCapabilitySchema = commonCapabilitySchema.extend({
  vehicleTypes: z
    .array(
      z.enum([
        "passengerVehicles",
        "trucks",
        "heavyMachinery",
        "dieselEngines",
        "agriculturalEquipment"
      ])
    )
    .min(1, "Select at least one vehicle type"),
  mechanicCapabilities: z
    .array(
      z.enum([
        "diagnostics",
        "engineRebuilds",
        "mobileRepair",
        "fleetMaintenance",
        "suspension",
        "electricalDiagnostics"
      ])
    )
    .min(1, "Select at least one capability"),
  diagnosticToolsAvailable: z.boolean().default(false),
  onSiteRepairAvailable: z.boolean().default(false)
});

export const technicianCapabilitySchema = commonCapabilitySchema.extend({
  specializations: z
    .array(
      z.enum([
        "hvac",
        "applianceRepair",
        "telecoms",
        "networking",
        "cctv",
        "fibre",
        "electronics",
        "itSupport"
      ])
    )
    .min(1, "Select at least one specialization")
});

export type ElectricianCapabilityFormValues = z.infer<typeof electricianCapabilitySchema>;
export type PlumberCapabilityFormValues = z.infer<typeof plumberCapabilitySchema>;
export type MechanicCapabilityFormValues = z.infer<typeof mechanicCapabilitySchema>;
export type TechnicianCapabilityFormValues = z.infer<typeof technicianCapabilitySchema>;
