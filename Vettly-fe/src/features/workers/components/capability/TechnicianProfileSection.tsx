import { useForm, Controller } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";

import { CheckboxGroupField } from "@/components/forms/CheckboxGroupField";
import { getVisibleFieldError } from "@/lib/formErrors";
import type { TechnicianSpecialization } from "@/features/workers/types/technicalCapability.types";
import {
  technicianCapabilitySchema,
  type TechnicianCapabilityFormValues
} from "@/features/workers/schemas/technicalCapability.schema";
import { CommonCapabilitySection } from "./CommonCapabilitySection";

const SPECIALIZATION_OPTIONS: Array<{ value: TechnicianSpecialization; label: string }> = [
  { value: "hvac", label: "HVAC" },
  { value: "applianceRepair", label: "Appliance repair" },
  { value: "telecoms", label: "Telecoms" },
  { value: "networking", label: "Networking" },
  { value: "cctv", label: "CCTV" },
  { value: "fibre", label: "Fibre" },
  { value: "electronics", label: "Electronics" },
  { value: "itSupport", label: "IT support" }
];

interface Props {
  defaultValues?: Partial<TechnicianCapabilityFormValues>;
  onSave: (values: TechnicianCapabilityFormValues) => Promise<void>;
  isSaving: boolean;
}

export function TechnicianProfileSection({ defaultValues, onSave, isSaving }: Props) {
  const {
    register,
    control,
    handleSubmit,
    formState: { errors, submitCount, touchedFields }
  } = useForm<TechnicianCapabilityFormValues>({
    resolver: zodResolver(technicianCapabilitySchema),
    mode: "onBlur",
    reValidateMode: "onChange",
    defaultValues: {
      yearsExperience: 0,
      experienceLevel: "junior",
      workTypes: [],
      emergencyCallout: false,
      ownTools: false,
      specializations: [],
      ...defaultValues
    }
  });
  const fieldError = (field: keyof TechnicianCapabilityFormValues) =>
    getVisibleFieldError(errors, touchedFields, submitCount, field);

  return (
    <form onSubmit={handleSubmit(onSave)} className="space-y-6">
      <CommonCapabilitySection
        register={register as unknown as Parameters<typeof CommonCapabilitySection>[0]["register"]}
        control={control as unknown as Parameters<typeof CommonCapabilitySection>[0]["control"]}
        errors={errors as unknown as Parameters<typeof CommonCapabilitySection>[0]["errors"]}
        getError={(field) => fieldError(field as keyof TechnicianCapabilityFormValues)}
      />

      <div className="border-t pt-5">
        <Controller
          control={control}
          name="specializations"
          render={({ field, fieldState }) => (
            <CheckboxGroupField<TechnicianSpecialization>
              label="Specializations"
              options={SPECIALIZATION_OPTIONS}
              value={field.value ?? []}
              onChange={field.onChange}
              error={fieldError("specializations") ?? fieldState.error}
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
          {isSaving ? "Saving…" : "Save technician profile"}
        </button>
      </div>
    </form>
  );
}
