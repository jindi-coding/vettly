import { Label } from "@/components/ui/label";
import { Input } from "@/components/ui/input";
import { Select } from "@/components/ui/select";
import type { OccupationSectionProps } from "@/features/employers/types/hireWorkflow.types";

export function TechnicalRequirementsSection({ register }: OccupationSectionProps) {
  return (
    <div className="space-y-5">
      <div className="grid gap-4 sm:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="certificationRequired">Certification / qualification (optional)</Label>
          <Input
            id="certificationRequired"
            placeholder="e.g. Wireman's licence, City & Guilds"
            {...register("certificationRequired")}
          />
        </div>

        <div className="space-y-2">
          <Label htmlFor="workSetting">Work setting</Label>
          <Select id="workSetting" {...register("workSetting")}>
            <option value="">Select work setting</option>
            <option value="Residential">Residential</option>
            <option value="Commercial">Commercial</option>
            <option value="Both">Both</option>
          </Select>
        </div>
      </div>

      <div className="space-y-3">
        <p className="text-sm font-medium text-muted-foreground">Requirements</p>
        <div className="flex flex-col gap-3 sm:flex-row">
          {[
            { name: "mustProvideOwnTools", label: "Must provide own tools" },
            { name: "emergencyCallout", label: "Available for emergency callouts" }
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
    </div>
  );
}
