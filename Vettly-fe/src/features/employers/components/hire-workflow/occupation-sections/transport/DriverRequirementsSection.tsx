import { Label } from "@/components/ui/label";
import { Select } from "@/components/ui/select";
import type { OccupationSectionProps } from "@/features/employers/types/hireWorkflow.types";

export function DriverRequirementsSection({ register, watch, errors }: OccupationSectionProps) {
  const vehicleProvision = watch("vehicleProvision") as string;

  return (
    <div className="space-y-5">
      <div className="grid gap-4 sm:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="vehicleProvision">Vehicle provision</Label>
          <Select
            id="vehicleProvision"
            aria-invalid={Boolean(errors.vehicleProvision)}
            {...register("vehicleProvision")}
          >
            <option value="">Select vehicle provision</option>
            <option value="employer">Employer provides vehicle</option>
            <option value="worker">Worker must provide vehicle</option>
            <option value="none">No vehicle required</option>
          </Select>
          {errors.vehicleProvision?.message ? (
            <p className="text-sm text-destructive">{String(errors.vehicleProvision.message)}</p>
          ) : null}
        </div>

        <div className="space-y-2">
          <Label htmlFor="drivingType">Driving type</Label>
          <Select
            id="drivingType"
            aria-invalid={Boolean(errors.drivingType)}
            {...register("drivingType")}
          >
            <option value="">Select driving type</option>
            <option value="ehailing">E-hailing (Uber / Bolt)</option>
            <option value="private">Private driver</option>
            <option value="company">Company driver</option>
            <option value="delivery">Delivery driver</option>
            <option value="general">General transport</option>
          </Select>
          {errors.drivingType?.message ? (
            <p className="text-sm text-destructive">{String(errors.drivingType.message)}</p>
          ) : null}
        </div>

        <div className="space-y-2">
          <Label htmlFor="licenseCode">License code required</Label>
          <Select
            id="licenseCode"
            aria-invalid={Boolean(errors.licenseCode)}
            {...register("licenseCode")}
          >
            <option value="">Select license code</option>
            <option value="code8">Code 8 (light motor vehicle)</option>
            <option value="code10">Code 10 (heavy motor vehicle)</option>
            <option value="code14">Code 14 (extra-heavy)</option>
          </Select>
          {errors.licenseCode?.message ? (
            <p className="text-sm text-destructive">{String(errors.licenseCode.message)}</p>
          ) : null}
        </div>

        <div className="space-y-2">
          <Label htmlFor="transmission">Transmission</Label>
          <Select
            id="transmission"
            aria-invalid={Boolean(errors.transmission)}
            {...register("transmission")}
          >
            <option value="">Select transmission</option>
            <option value="manual">Manual</option>
            <option value="automatic">Automatic</option>
            <option value="either">Either</option>
          </Select>
          {errors.transmission?.message ? (
            <p className="text-sm text-destructive">{String(errors.transmission.message)}</p>
          ) : null}
        </div>
      </div>

      <div className="space-y-3">
        <p className="text-sm font-medium text-muted-foreground">Additional requirements</p>
        <div className="grid gap-3 sm:grid-cols-2">
          {[
            { name: "pdpRequired", label: "PDP (Professional Driving Permit) required" },
            { name: "shiftWork", label: "Shift work involved" },
            { name: "nightDriving", label: "Night driving required" },
            { name: "crossBorder", label: "Cross-border travel required" }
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
