import { Label } from "@/components/ui/label";
import { Input } from "@/components/ui/input";
import { Select } from "@/components/ui/select";
import type { OccupationSectionProps } from "@/features/employers/types/hireWorkflow.types";

export function HospitalityRequirementsSection({ register }: OccupationSectionProps) {
  return (
    <div className="space-y-5">
      <div className="grid gap-4 sm:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="engagementType">Engagement type</Label>
          <Select id="engagementType" {...register("engagementType")}>
            <option value="">Select engagement type</option>
            <option value="Event">Event</option>
            <option value="Permanent">Permanent</option>
            <option value="Contract">Contract</option>
          </Select>
        </div>
        <div className="space-y-2">
          <Label htmlFor="venueName">Venue / establishment (optional)</Label>
          <Input id="venueName" placeholder="e.g. The Grand Hotel" {...register("venueName")} />
        </div>
        <div className="space-y-2">
          <Label htmlFor="shiftPattern">Shift pattern</Label>
          <Select id="shiftPattern" {...register("shiftPattern")}>
            <option value="">Select shift pattern</option>
            <option value="Day">Day</option>
            <option value="Evening">Evening</option>
            <option value="Split">Split</option>
            <option value="Rotating">Rotating</option>
          </Select>
        </div>
        <div className="space-y-2">
          <Label htmlFor="expectedGuestsOrCovers">Expected guests / covers (optional)</Label>
          <Input
            id="expectedGuestsOrCovers"
            type="number"
            min={0}
            placeholder="e.g. 80"
            {...register("expectedGuestsOrCovers")}
          />
        </div>
      </div>
      <div className="flex flex-col gap-3 sm:flex-row">
        {[
          { name: "uniformProvided", label: "Uniform provided by employer" },
          { name: "foodSafetyCertRequired", label: "Food safety certificate required" }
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
