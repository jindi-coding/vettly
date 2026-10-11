import { useForm, Controller } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";

import { CheckboxGroupField } from "@/components/forms/CheckboxGroupField";
import { getVisibleFieldError } from "@/lib/formErrors";
import type { ElectricalWorkType } from "@/features/workers/types/technicalCapability.types";
import {
  electricianCapabilitySchema,
  type ElectricianCapabilityFormValues
} from "@/features/workers/schemas/technicalCapability.schema";
import { CommonCapabilitySection } from "./CommonCapabilitySection";

const ELECTRICAL_WORK_TYPES: Array<{ value: ElectricalWorkType; label: string }> = [
  { value: "wiring", label: "Wiring" },
  { value: "dbBoard", label: "DB Board" },
  { value: "faultFinding", label: "Fault finding" },
  { value: "installation", label: "Installation" },
  { value: "maintenance", label: "Maintenance" },
  { value: "solarInstallation", label: "Solar installation" },
  { value: "generatorSystems", label: "Generator systems" },
  { value: "industrialElectrical", label: "Industrial electrical" }
];

interface Props {
  defaultValues?: Partial<ElectricianCapabilityFormValues>;
  onSave: (values: ElectricianCapabilityFormValues) => Promise<void>;
  isSaving: boolean;
}

export function ElectricianProfileSection({ defaultValues, onSave, isSaving }: Props) {
  const {
    register,
    control,
    handleSubmit,
    formState: { errors, submitCount, touchedFields }
  } = useForm<ElectricianCapabilityFormValues>({
    resolver: zodResolver(electricianCapabilitySchema),
    mode: "onBlur",
    reValidateMode: "onChange",
    defaultValues: {
      yearsExperience: 0,
      experienceLevel: "junior",
      workTypes: [],
      emergencyCallout: false,
      ownTools: false,
      electricalWorkTypes: [],
      ...defaultValues
    }
  });
  const fieldError = (field: keyof ElectricianCapabilityFormValues) =>
    getVisibleFieldError(errors, touchedFields, submitCount, field);

  return (
    <form onSubmit={handleSubmit(onSave)} className="space-y-6">
      <CommonCapabilitySection
        register={register as unknown as Parameters<typeof CommonCapabilitySection>[0]["register"]}
        control={control as unknown as Parameters<typeof CommonCapabilitySection>[0]["control"]}
        errors={errors as unknown as Parameters<typeof CommonCapabilitySection>[0]["errors"]}
        getError={(field) => fieldError(field as keyof ElectricianCapabilityFormValues)}
      />

      <div className="border-t pt-5">
        <Controller
          control={control}
          name="electricalWorkTypes"
          render={({ field, fieldState }) => (
            <CheckboxGroupField<ElectricalWorkType>
              label="Electrical work types"
              options={ELECTRICAL_WORK_TYPES}
              value={field.value ?? []}
              onChange={field.onChange}
              error={fieldError("electricalWorkTypes") ?? fieldState.error}
              columns={3}
            />
          )}
        />
      </div>

      <div className="flex justify-end border-t pt-4">
        <button
          type="submit"
          disabled={isSaving}
          className="rounded-md bg-primary px-5 py-2 text-sm font-medium text-primary-foreground hover:bg-primary/90 disabled:opacity-50"
        >
          {isSaving ? "Saving…" : "Save electrician profile"}
        </button>
      </div>
    </form>
  );
}
