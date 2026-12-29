import { Label } from "@/components/ui/label";
import { Select } from "@/components/ui/select";
import { Input } from "@/components/ui/input";
import type { OccupationSectionProps } from "@/features/employers/types/hireWorkflow.types";

export function TruckDriverRequirementsSection({
  register,
  watch,
  errors
}: OccupationSectionProps) {
  const truckAssignment = watch("truckAssignment") as string;

  return (
    <div className="space-y-5">
      <div className="grid gap-4 sm:grid-cols-2">
        <div className="space-y-2 sm:col-span-2">
          <Label htmlFor="truckAssignment">Truck assignment</Label>
          <Select
            id="truckAssignment"
            aria-invalid={Boolean(errors.truckAssignment)}
            {...register("truckAssignment")}
          >
            <option value="">Select truck assignment</option>
            <option value="fleet">Select truck from my fleet</option>
            <option value="employer">Employer provides truck (no fleet selection)</option>
            <option value="driverOnly">Driver only — no truck provided</option>
          </Select>
          {errors.truckAssignment?.message ? (
            <p className="text-sm text-destructive">{String(errors.truckAssignment.message)}</p>
          ) : null}
        </div>

        <div className="space-y-2">
          <Label htmlFor="truckType">Truck type</Label>
          <Select
            id="truckType"
            aria-invalid={Boolean(errors.truckType)}
            {...register("truckType")}
          >
            <option value="">Select truck type</option>
            <option value="rigid">Rigid</option>
            <option value="articulated">Articulated (semi)</option>
            <option value="refrigerated">Refrigerated</option>
            <option value="flatbed">Flatbed</option>
            <option value="tautliner">Tautliner</option>
          </Select>
          {errors.truckType?.message ? (
            <p className="text-sm text-destructive">{String(errors.truckType.message)}</p>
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
            <option value="code10">Code 10 (heavy motor vehicle)</option>
            <option value="code14">Code 14 (extra-heavy)</option>
          </Select>
          {errors.licenseCode?.message ? (
            <p className="text-sm text-destructive">{String(errors.licenseCode.message)}</p>
          ) : null}
        </div>

        <div className="space-y-2">
          <Label htmlFor="loadType">Load type (optional)</Label>
          <Input
            id="loadType"
            placeholder="e.g. Palletised goods, bulk liquid"
            {...register("loadType")}
          />
        </div>

        <div className="space-y-2">
          <Label htmlFor="routeRegion">Route region (optional)</Label>
          <Input
            id="routeRegion"
            placeholder="e.g. Gauteng, Cape Town–JHB corridor"
            {...register("routeRegion")}
          />
        </div>
      </div>

      <div className="space-y-3">
        <p className="text-sm font-medium text-muted-foreground">Additional requirements</p>
        <div className="grid gap-3 sm:grid-cols-2">
          {[
            { name: "pdpRequired", label: "PDP (Professional Driving Permit) required" },
            { name: "longDistance", label: "Long-distance routes" },
            { name: "crossBorder", label: "Cross-border travel" },
            { name: "nightDriving", label: "Night driving required" },
            { name: "hazardousMaterials", label: "Hazardous materials (ADR)" }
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

      {truckAssignment === "fleet" ? (
        <p className="rounded-md border border-teal-200 bg-teal-50 px-4 py-3 text-sm text-teal-800">
          You will select a truck from your fleet on the next step.
        </p>
      ) : null}
    </div>
  );
}
