import { z } from "zod";

export const technicalSchema = z.object({
  certificationRequired: z.string().optional(),
  workSetting: z.string().optional(),
  mustProvideOwnTools: z.boolean().default(false),
  emergencyCallout: z.boolean().default(false)
});

export const domesticSchema = z.object({
  propertyType: z.string().optional(),
  numberOfRooms: z.coerce.number().nonnegative().optional(),
  numberOfBathrooms: z.coerce.number().nonnegative().optional(),
  recurringSchedule: z.string().optional(),
  suppliesProvided: z.boolean().default(false),
  laundryRequired: z.boolean().default(false),
  ironingRequired: z.boolean().default(false),
  yardSize: z.string().optional(),
  servicesRequired: z.string().optional(),
  equipmentProvided: z.boolean().default(false),
  securityRequired: z.boolean().default(false),
  maintenanceDuties: z.boolean().default(false)
});

export const warehouseSchema = z.object({
  warehouseType: z.string().optional(),
  shiftPattern: z.string().optional(),
  heavyLiftingRequired: z.boolean().default(false),
  forkliftLicenseRequired: z.boolean().default(false),
  forkliftEquipmentType: z.string().optional()
});

export const careSchema = z.object({
  careType: z.string().optional(),
  liveIn: z.string().optional(),
  firstAidRequired: z.boolean().default(false),
  backgroundCheckRequired: z.boolean().default(false),
  referencesRequired: z.boolean().default(false)
});

export const hospitalitySchema = z.object({
  engagementType: z.string().optional(),
  venueName: z.string().optional(),
  shiftPattern: z.string().optional(),
  expectedGuestsOrCovers: z.coerce.number().nonnegative().optional(),
  uniformProvided: z.boolean().default(false),
  foodSafetyCertRequired: z.boolean().default(false)
});
