import { z } from "zod";

export const truckDriverSchema = z.object({
  truckAssignment: z.enum(["fleet", "employer", "driverOnly"], {
    required_error: "Truck assignment is required"
  }),
  truckType: z.enum(["rigid", "articulated", "refrigerated", "flatbed", "tautliner"], {
    required_error: "Truck type is required"
  }),
  licenseCode: z.enum(["code10", "code14"], {
    required_error: "License code is required"
  }),
  pdpRequired: z.boolean().default(false),
  longDistance: z.boolean().default(false),
  crossBorder: z.boolean().default(false),
  nightDriving: z.boolean().default(false),
  hazardousMaterials: z.boolean().default(false),
  loadType: z.string().max(100).optional(),
  routeRegion: z.string().max(100).optional()
});

export type TruckDriverFormValues = z.infer<typeof truckDriverSchema>;
