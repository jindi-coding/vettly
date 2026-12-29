import { z } from "zod";

const workSettingEnum = z.enum(["residential", "commercial", "industrial", "any"]).optional();
const experienceLevelEnum = z.enum(["junior", "intermediate", "senior"]).optional();

const commonTechnicalFields = z.object({
  workSetting: workSettingEnum,
  minimumExperienceLevel: experienceLevelEnum,
  mustProvideOwnTools: z.boolean().default(false),
  emergencyCallout: z.boolean().default(false),
  certificationsRequired: z.boolean().default(false),
  problemDescription: z.string().max(1000).optional()
});

export const electricianRequirementsSchema = commonTechnicalFields.extend({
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
    .optional()
});

export const plumberRequirementsSchema = commonTechnicalFields.extend({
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
    .optional()
});

export const mechanicRequirementsSchema = commonTechnicalFields.extend({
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
    .optional(),
  onSiteRepairRequired: z.boolean().default(false),
  diagnosticToolsRequired: z.boolean().default(false),
  fleetMaintenanceRequired: z.boolean().default(false)
});

export const technicianRequirementsSchema = commonTechnicalFields.extend({
  technicianSpecializations: z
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
    .optional()
});
