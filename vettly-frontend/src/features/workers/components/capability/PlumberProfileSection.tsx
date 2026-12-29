import { useForm, Controller } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";

import { CheckboxGroupField } from "@/components/forms/CheckboxGroupField";
import { getVisibleFieldError } from "@/lib/formErrors";
import type { PlumbingWorkType } from "@/features/workers/types/technicalCapability.types";
import {
  plumberCapabilitySchema,
  type PlumberCapabilityFormValues
} from "@/features/workers/schemas/technicalCapability.schema";
import { CommonCapabilitySection } from "./CommonCapabilitySection";

const PLUMBING_WORK_TYPES: Array<{ value: PlumbingWorkType; label: string }> = [
  { value: "leakRepair", label: "Leak repair" },
  { value: "installation", label: "Installation" },
  { value: "drainage", label: "Drainage" },
  { value: "geyser", label: "Geyser" },
  { value: "maintenance", label: "Maintenance" },
  { value: "industrialPlumbing", label: "Industrial plumbing" }
];

interface Props {
  defaultValues?: Partial<PlumberCapabilityFormValues>;
  onSave: (values: PlumberCapabilityFormValues) => Promise<void>;
  isSaving: boolean;
}

export function PlumberProfileSection({ defaultValues, onSave, isSaving }: Props) {
  const {
    register,
    control,
    handleSubmit,
    formState: { errors, submitCount, touchedFields }
  } = useForm<PlumberCapabilityFormValues>({
    resolver: zodResolver(plumberCapabilitySchema),
    mode: "onBlur",
    reValidateMode: "onChange",
    defaultValues: {
      yearsExperience: 0,
      experienceLevel: "junior",
      workTypes: [],
      emergencyCallout: false,
      ownTools: false,
      plumbingWorkTypes: [],
      ...defaultValues
    }
  });
  const fieldError = (field: keyof PlumberCapabilityFormValues) =>
    getVisibleFieldError(errors, touchedFields, submitCount, field);

  return (
    <form onSubmit={handleSubmit(onSave)} className="space-y-6">
      <CommonCapabilitySection
        register={register as unknown as Parameters<typeof CommonCapabilitySection>[0]["register"]}
        control={control as unknown as Parameters<typeof CommonCapabilitySection>[0]["control"]}
        errors={errors as unknown as Parameters<typeof CommonCapabilitySection>[0]["errors"]}
        getError={(field) => fieldError(field as keyof PlumberCapabilityFormValues)}
      />

      <div className="border-t pt-5">
        <Controller
          control={control}
          name="plumbingWorkTypes"
          render={({ field, fieldState }) => (
            <CheckboxGroupField<PlumbingWorkType>
              label="Plumbing work types"
              options={PLUMBING_WORK_TYPES}
              value={field.value ?? []}
              onChange={field.onChange}
              error={fieldError("plumbingWorkTypes") ?? fieldState.error}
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
          {isSaving ? "Saving…" : "Save plumber profile"}
        </button>
      </div>
    </form>
  );
}
