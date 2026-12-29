import { Label } from "@/components/ui/label";
import { Input } from "@/components/ui/input";
import { Select } from "@/components/ui/select";
import type { OccupationSectionProps } from "@/features/employers/types/hireWorkflow.types";

export function WarehouseRequirementsSection({ register, watch }: OccupationSectionProps) {
  const forkliftRequired = watch("forkliftLicenseRequired") as boolean;

  return (
    <div className="space-y-5">
      <div className="grid gap-4 sm:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="warehouseType">Warehouse type (optional)</Label>
          <Input
            id="warehouseType"
            placeholder="e.g. Cold storage, general, bonded"
            {...register("warehouseType")}
          />
        </div>
        <div className="space-y-2">
          <Label htmlFor="shiftPattern">Shift pattern</Label>
          <Select id="shiftPattern" {...register("shiftPattern")}>
            <option value="">Select shift pattern</option>
            <option value="Day shift">Day shift</option>
            <option value="Night shift">Night shift</option>
            <option value="Rotating">Rotating</option>
          </Select>
        </div>
        {forkliftRequired ? (
          <div className="space-y-2 sm:col-span-2">
            <Label htmlFor="forkliftEquipmentType">Forklift / equipment type (optional)</Label>
            <Input
              id="forkliftEquipmentType"
              placeholder="e.g. Counterbalance, reach truck, pallet jack"
              {...register("forkliftEquipmentType")}
            />
          </div>
        ) : null}
      </div>
      <div className="flex flex-col gap-3 sm:flex-row">
        {[
          { name: "heavyLiftingRequired", label: "Heavy lifting required" },
          { name: "forkliftLicenseRequired", label: "Forklift license required" }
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
  );
}
