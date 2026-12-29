import { Label } from "@/components/ui/label";
import { Select } from "@/components/ui/select";
import { Input } from "@/components/ui/input";
import type { OccupationSectionProps } from "@/features/employers/types/hireWorkflow.types";

export function CourierRequirementsSection({ register, watch, errors }: OccupationSectionProps) {
  const vehicleProvision = watch("vehicleProvision") as string;

  return (
    <div className="space-y-5">
      <div className="grid gap-4 sm:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="deliveryType">Delivery type</Label>
          <Select
            id="deliveryType"
            aria-invalid={Boolean(errors.deliveryType)}
            {...register("deliveryType")}
          >
            <option value="">Select delivery type</option>
            <option value="food">Food delivery</option>
            <option value="parcel">Parcel delivery</option>
            <option value="documents">Documents</option>
            <option value="retail">Retail delivery</option>
          </Select>
          {errors.deliveryType?.message ? (
            <p className="text-sm text-destructive">{String(errors.deliveryType.message)}</p>
          ) : null}
        </div>

        <div className="space-y-2">
          <Label htmlFor="vehicleProvision">Vehicle provision</Label>
          <Select
            id="vehicleProvision"
            aria-invalid={Boolean(errors.vehicleProvision)}
            {...register("vehicleProvision")}
          >
            <option value="">Select vehicle provision</option>
            <option value="employer">Employer provides vehicle</option>
            <option value="worker">Worker provides vehicle</option>
            <option value="motorcycle">Motorcycle / bike required</option>
            <option value="car">Car required</option>
          </Select>
          {errors.vehicleProvision?.message ? (
            <p className="text-sm text-destructive">{String(errors.vehicleProvision.message)}</p>
          ) : null}
        </div>

        <div className="space-y-2">
          <Label htmlFor="platform">Platform (optional)</Label>
          <Select id="platform" {...register("platform")}>
            <option value="">Select platform</option>
            <option value="ubereats">Uber Eats</option>
            <option value="mrd">Mr D</option>
            <option value="takealot">Takealot</option>
            <option value="courierguy">The Courier Guy</option>
            <option value="other">Other</option>
          </Select>
        </div>

        <div className="space-y-2">
          <Label htmlFor="deliveryArea">Delivery area (optional)</Label>
          <Input
            id="deliveryArea"
            placeholder="e.g. Cape Town CBD, Sandton"
            {...register("deliveryArea")}
          />
        </div>

        <div className="space-y-2">
          <Label htmlFor="expectedHoursPerWeek">Expected hours per week (optional)</Label>
          <Input
            id="expectedHoursPerWeek"
            type="number"
            min={0}
            placeholder="e.g. 40"
            {...register("expectedHoursPerWeek")}
          />
        </div>
      </div>

      <div className="space-y-3">
        <p className="text-sm font-medium text-muted-foreground">Schedule</p>
        <div className="flex flex-col gap-3 sm:flex-row">
          {[
            { name: "weekendWork", label: "Weekend work required" },
            { name: "shiftWork", label: "Shift work involved" }
          ].map(({ name, label }) => (
            <div key={name} className="flex items-center gap-2">
              <input
                type="checkbox"
                id={name}
                className="h-4 w-4 rounded border-gray-300 accent-teal-600"
                {...register(name)}
              />
              <Label htmlFor={name} className="cursor-pointer font-normal">
                {label}
              </Label>
            </div>
          ))}
        </div>
      </div>

      {vehicleProvision === "employer" ? (
        <p className="rounded-md border border-teal-200 bg-teal-50 px-4 py-3 text-sm text-teal-800">
          You will select a vehicle from your fleet on the next step.
        </p>
      ) : null}
    </div>
  );
}
