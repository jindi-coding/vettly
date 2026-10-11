import type { Control, FieldError, FieldErrors, UseFormRegister } from "react-hook-form";
import { Controller } from "react-hook-form";

import { FormField } from "@/components/forms/FormField";
import { SelectField } from "@/components/forms/SelectField";
import { CheckboxGroupField } from "@/components/forms/CheckboxGroupField";
import { Label } from "@/components/ui/label";
import { EXPERIENCE_LEVEL_LABELS } from "@/features/workers/config/certificationConfig";
import type { TechnicalWorkType } from "@/features/workers/types/technicalCapability.types";

const WORK_TYPE_OPTIONS: Array<{ value: TechnicalWorkType; label: string }> = [
  { value: "residential", label: "Residential" },
  { value: "commercial", label: "Commercial" },
  { value: "industrial", label: "Industrial" }
];

interface Props {
  register: UseFormRegister<Record<string, unknown>>;
  control: Control<Record<string, unknown>>;
  errors: FieldErrors<Record<string, unknown>>;
  getError?: (field: string) => FieldError | undefined;
}

export function CommonCapabilitySection({ register, control, errors, getError }: Props) {
  return (
    <div className="space-y-5">
      <div className="grid gap-4 sm:grid-cols-2">
        <FormField
          id="yearsExperience"
          label="Years of experience"
          type="number"
          min={0}
          max={60}
          placeholder="0"
          error={
            getError?.("yearsExperience") ?? (errors.yearsExperience as FieldError | undefined)
          }
          {...register("yearsExperience")}
        />

        <SelectField
          id="experienceLevel"
          label="Experience level"
          error={
            getError?.("experienceLevel") ?? (errors.experienceLevel as FieldError | undefined)
          }
          {...register("experienceLevel")}
        >
          <option value="">Select level</option>
          {Object.entries(EXPERIENCE_LEVEL_LABELS).map(([value, label]) => (
            <option key={value} value={value}>
              {label}
            </option>
          ))}
        </SelectField>
      </div>

      <Controller
        control={control}
        name="workTypes"
        render={({ field, fieldState }) => (
          <CheckboxGroupField<TechnicalWorkType>
            label="Work settings"
            options={WORK_TYPE_OPTIONS}
            value={(field.value as TechnicalWorkType[]) ?? []}
            onChange={field.onChange}
            error={getError?.("workTypes") ?? fieldState.error}
          />
        )}
      />

      <div className="space-y-2">
        <Label>Availability & tools</Label>
        <div className="grid gap-2 sm:grid-cols-2">
          {[
            { name: "emergencyCallout", label: "Available for emergency callouts" },
            { name: "ownTools", label: "I have my own tools" }
          ].map(({ name, label }) => (
            <label
              key={name}
              className="flex cursor-pointer items-center gap-2.5 rounded-md border p-2.5 text-sm hover:bg-muted/30"
            >
              <input
                type="checkbox"
                className="h-4 w-4 shrink-0 accent-teal-600"
                {...register(name)}
              />
              {label}
            </label>
          ))}
        </div>
      </div>
    </div>
  );
}
