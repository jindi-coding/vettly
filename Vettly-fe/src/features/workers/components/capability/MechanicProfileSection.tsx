import { useForm, Controller } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";

import { CheckboxGroupField } from "@/components/forms/CheckboxGroupField";
import { Label } from "@/components/ui/label";
import { getVisibleFieldError } from "@/lib/formErrors";
import type {
  MechanicVehicleType,
  MechanicCapabilityType
} from "@/features/workers/types/technicalCapability.types";
import {
  mechanicCapabilitySchema,
  type MechanicCapabilityFormValues
} from "@/features/workers/schemas/technicalCapability.schema";
import { CommonCapabilitySection } from "./CommonCapabilitySection";

const VEHICLE_TYPE_OPTIONS: Array<{ value: MechanicVehicleType; label: string }> = [
  { value: "passengerVehicles", label: "Passenger vehicles" },
  { value: "trucks", label: "Trucks" },
  { value: "heavyMachinery", label: "Heavy machinery" },
  { value: "dieselEngines", label: "Diesel engines" },
  { value: "agriculturalEquipment", label: "Agricultural equipment" }
];

const CAPABILITY_OPTIONS: Array<{ value: MechanicCapabilityType; label: string }> = [
  { value: "diagnostics", label: "Diagnostics" },
  { value: "engineRebuilds", label: "Engine rebuilds" },
  { value: "mobileRepair", label: "Mobile / on-site repair" },
  { value: "fleetMaintenance", label: "Fleet maintenance" },
  { value: "suspension", label: "Suspension" },
  { value: "electricalDiagnostics", label: "Electrical diagnostics" }
];

interface Props {
  defaultValues?: Partial<MechanicCapabilityFormValues>;
  onSave: (values: MechanicCapabilityFormValues) => Promise<void>;
  isSaving: boolean;
}

export function MechanicProfileSection({ defaultValues, onSave, isSaving }: Props) {
  const {
    register,
    control,
    handleSubmit,
    formState: { errors, submitCount, touchedFields }
  } = useForm<MechanicCapabilityFormValues>({
    resolver: zodResolver(mechanicCapabilitySchema),
    mode: "onBlur",
    reValidateMode: "onChange",
    defaultValues: {
      yearsExperience: 0,
      experienceLevel: "junior",
      workTypes: [],
      emergencyCallout: false,
      ownTools: false,
      vehicleTypes: [],
      mechanicCapabilities: [],
      diagnosticToolsAvailable: false,
      onSiteRepairAvailable: false,
      ...defaultValues
    }
  });
  const fieldError = (field: keyof MechanicCapabilityFormValues) =>
    getVisibleFieldError(errors, touchedFields, submitCount, field);

  return (
    <form onSubmit={handleSubmit(onSave)} className="space-y-6">
      <CommonCapabilitySection
        register={register as unknown as Parameters<typeof CommonCapabilitySection>[0]["register"]}
        control={control as unknown as Parameters<typeof CommonCapabilitySection>[0]["control"]}
        errors={errors as unknown as Parameters<typeof CommonCapabilitySection>[0]["errors"]}
        getError={(field) => fieldError(field as keyof MechanicCapabilityFormValues)}
      />

      <div className="space-y-5 border-t pt-5">
        <Controller
          control={control}
          name="vehicleTypes"
          render={({ field, fieldState }) => (
            <CheckboxGroupField<MechanicVehicleType>
              label="Vehicle / equipment types"
              options={VEHICLE_TYPE_OPTIONS}
              value={field.value ?? []}
              onChange={field.onChange}
              error={fieldError("vehicleTypes") ?? fieldState.error}
            />
          )}
        />

        <Controller
          control={control}
          name="mechanicCapabilities"
          render={({ field, fieldState }) => (
            <CheckboxGroupField<MechanicCapabilityType>
              label="Mechanic capabilities"
              options={CAPABILITY_OPTIONS}
              value={field.value ?? []}
              onChange={field.onChange}
              error={fieldError("mechanicCapabilities") ?? fieldState.error}
              columns={3}
            />
          )}
        />

        <div className="space-y-2">
          <Label>Equipment & availability</Label>
          <div className="grid gap-2 sm:grid-cols-2">
            {[
              { name: "diagnosticToolsAvailable", label: "Diagnostic tools available" },
              { name: "onSiteRepairAvailable", label: "On-site / mobile repair available" }
            ].map(({ name, label }) => (
              <label
                key={name}
                className="flex cursor-pointer items-center gap-2.5 rounded-md border p-2.5 text-sm hover:bg-muted/30"
              >
                <input
                  type="checkbox"
                  className="h-4 w-4 shrink-0 accent-teal-600"
                  {...register(name as keyof MechanicCapabilityFormValues)}
                />
                {label}
              </label>
            ))}
          </div>
        </div>
      </div>

      <div className="flex justify-end border-t pt-4">
        <button
          type="submit"
          disabled={isSaving}
          className="rounded-md bg-primary px-5 py-2 text-sm font-medium text-primary-foreground hover:bg-primary/90 disabled:opacity-50"
        >
          {isSaving ? "Saving…" : "Save mechanic profile"}
        </button>
      </div>
    </form>
  );
}
