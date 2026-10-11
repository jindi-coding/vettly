import { Label } from "@/components/ui/label";
import { Select } from "@/components/ui/select";
import type { OccupationSectionProps } from "@/features/employers/types/hireWorkflow.types";

export function CareRequirementsSection({ register }: OccupationSectionProps) {
  return (
    <div className="space-y-5">
      <div className="grid gap-4 sm:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="careType">Care type</Label>
          <Select id="careType" {...register("careType")}>
            <option value="">Select care type</option>
            <option value="Elderly care">Elderly care</option>
            <option value="Disability support">Disability support</option>
            <option value="Post-operative">Post-operative</option>
            <option value="General care">General care</option>
          </Select>
        </div>
        <div className="space-y-2">
          <Label htmlFor="liveIn">Live-in arrangement</Label>
          <Select id="liveIn" {...register("liveIn")}>
            <option value="">Select arrangement</option>
            <option value="Live-in">Live-in</option>
            <option value="Live-out">Live-out</option>
            <option value="Flexible">Flexible</option>
          </Select>
        </div>
      </div>
      <div className="space-y-3">
        <p className="text-sm font-medium text-muted-foreground">Requirements</p>
        <div className="grid gap-3 sm:grid-cols-2">
          {[
            { name: "firstAidRequired", label: "First aid certificate required" },
            { name: "backgroundCheckRequired", label: "Background check required" },
            { name: "referencesRequired", label: "References required" }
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
