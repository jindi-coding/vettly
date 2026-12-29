import { z } from "zod";

export const courierSchema = z.object({
  deliveryType: z.enum(["food", "parcel", "documents", "retail"], {
    required_error: "Delivery type is required"
  }),
  vehicleProvision: z.enum(["employer", "worker", "motorcycle", "car"], {
    required_error: "Vehicle provision is required"
  }),
  platform: z.enum(["ubereats", "mrd", "takealot", "courierguy", "other"]).optional(),
  deliveryArea: z.string().max(120).optional(),
  expectedHoursPerWeek: z.coerce.number().nonnegative().optional(),
  weekendWork: z.boolean().default(false),
  shiftWork: z.boolean().default(false)
});

export type CourierFormValues = z.infer<typeof courierSchema>;
