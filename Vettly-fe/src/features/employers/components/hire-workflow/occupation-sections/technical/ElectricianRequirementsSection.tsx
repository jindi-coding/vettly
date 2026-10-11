import { Controller } from "react-hook-form";

import { Label } from "@/components/ui/label";
import { Select } from "@/components/ui/select";
import { CheckboxGroupField } from "@/components/forms/CheckboxGroupField";
import { TextareaField } from "@/components/forms/TextareaField";
import type { OccupationSectionProps } from "@/features/employers/types/hireWorkflow.types";

const ELECTRICAL_WORK_OPTIONS = [
  { value: "wiring", label: "Wiring" },
  { value: "dbBoard", label: "DB Board" },
  { value: "faultFinding", label: "Fault finding" },
  { value: "installation", label: "Installation" },
  { value: "maintenance", label: "Maintenance" },
  { value: "solarInstallation", label: "Solar installation" },
  { value: "generatorSystems", label: "Generator systems" },
  { value: "industrialElectrical", label: "Industrial electrical" }
];

export function ElectricianRequirementsSection({
  register,
  control,
  errors
}: OccupationSectionProps) {
  return (
    <div className="space-y-5">
      <div className="grid gap-4 sm:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="workSetting">Work setting</Label>
          <Select id="workSetting" {...register("workSetting")}>
            <option value="">Any / not specified</option>
            <option value="residential">Residential</option>
            <option value="commercial">Commercial</option>
            <option value="industrial">Industrial</option>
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
        name="electricalWorkTypes"
        render={({ field, fieldState }) => (
          <CheckboxGroupField
            label="Electrical work needed"
            options={ELECTRICAL_WORK_OPTIONS}
            value={(field.value as string[]) ?? []}
            onChange={field.onChange}
            error={fieldState.error}
            columns={3}
          />
        )}
      />

      <div className="space-y-2">
        <Label>Requirements</Label>
        <div className="grid gap-2 sm:grid-cols-3">
          {[
            { name: "mustProvideOwnTools", label: "Must provide own tools" },
            { name: "emergencyCallout", label: "Emergency callout" },
            { name: "certificationsRequired", label: "Certifications required" }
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
        placeholder="Describe the electrical work needed, any known fault, or specific requirements…"
        rows={3}
        error={errors.problemDescription as Parameters<typeof TextareaField>[0]["error"]}
        {...register("problemDescription")}
      />
    </div>
  );
}
