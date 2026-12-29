import { Controller } from "react-hook-form";

import { Label } from "@/components/ui/label";
import { Select } from "@/components/ui/select";
import { CheckboxGroupField } from "@/components/forms/CheckboxGroupField";
import { TextareaField } from "@/components/forms/TextareaField";
import type { OccupationSectionProps } from "@/features/employers/types/hireWorkflow.types";

const VEHICLE_TYPE_OPTIONS = [
  { value: "passengerVehicles", label: "Passenger vehicles" },
  { value: "trucks", label: "Trucks" },
  { value: "heavyMachinery", label: "Heavy machinery" },
  { value: "dieselEngines", label: "Diesel engines" },
  { value: "agriculturalEquipment", label: "Agricultural equipment" }
];

export function MechanicRequirementsSection({ register, control, errors }: OccupationSectionProps) {
  return (
    <div className="space-y-5">
      <div className="grid gap-4 sm:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="workSetting">Work setting</Label>
          <Select id="workSetting" {...register("workSetting")}>
            <option value="">Any / not specified</option>
            <option value="residential">Residential</option>
            <option value="commercial">Commercial / workshop</option>
            <option value="industrial">Industrial / fleet</option>
          </Select>
        </div>

        <div className="space-y-2">
          <Label htmlFor="minimumExperienceLevel">Minimum experience level</Label>
          <Select id="minimumExperienceLevel" {...register("minimumExperienceLevel")}>
            <option value="">Any level</option>
            <option value="junior">Junior</option>
            <option value="intermediate">Intermediate</option>
            <option value="senior">Senior or above</option>
          </Select>
        </div>
      </div>

      <Controller
        control={control}
        name="vehicleTypes"
        render={({ field, fieldState }) => (
          <CheckboxGroupField
            label="Vehicle / equipment types"
            options={VEHICLE_TYPE_OPTIONS}
            value={(field.value as string[]) ?? []}
            onChange={field.onChange}
            error={fieldState.error}
          />
        )}
      />

      <div className="space-y-2">
        <Label>Specific requirements</Label>
        <div className="grid gap-2 sm:grid-cols-2">
          {[
            { name: "mustProvideOwnTools", label: "Must provide own tools" },
            { name: "emergencyCallout", label: "Emergency / breakdown response" },
            { name: "onSiteRepairRequired", label: "On-site / mobile repair required" },
            { name: "diagnosticToolsRequired", label: "Diagnostic tools required" },
            { name: "fleetMaintenanceRequired", label: "Fleet maintenance required" },
            { name: "certificationsRequired", label: "Trade certificate required" }
          ].map(({ name, label }) => (
            <label
              key={name}
              className="flex cursor-pointer items-center gap-2 rounded-md border p-2.5 text-sm hover:bg-muted/30"
            >
              <input type="checkbox" className="h-4 w-4 accent-teal-600" {...register(name)} />
              {label}
            </label>
          ))}
        </div>
      </div>

      <TextareaField
        id="problemDescription"
        label="Problem description"
        placeholder="Describe the vehicle, fault, required repairs, or maintenance tasks…"
        rows={3}
        error={errors.problemDescription as Parameters<typeof TextareaField>[0]["error"]}
        {...register("problemDescription")}
      />
    </div>
  );
}
