import { z } from "zod";

export const driverSchema = z.object({
  vehicleProvision: z.enum(["employer", "worker", "none"], {
    required_error: "Vehicle provision is required"
  }),
  drivingType: z.enum(["ehailing", "private", "company", "delivery", "general"], {
    required_error: "Driving type is required"
  }),
  licenseCode: z.enum(["code8", "code10", "code14"], {
    required_error: "License code is required"
  }),
  pdpRequired: z.boolean().default(false),
  transmission: z.enum(["manual", "automatic", "either"], {
    required_error: "Transmission preference is required"
  }),
  shiftWork: z.boolean().default(false),
  nightDriving: z.boolean().default(false),
  crossBorder: z.boolean().default(false)
});

export type DriverFormValues = z.infer<typeof driverSchema>;
