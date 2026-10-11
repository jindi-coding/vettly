import { Label } from "@/components/ui/label";
import { Input } from "@/components/ui/input";
import { Select } from "@/components/ui/select";
import type { OccupationSectionProps } from "@/features/employers/types/hireWorkflow.types";

export function DomesticRequirementsSection({ register, occupationId }: OccupationSectionProps) {
  if (occupationId === 1202) {
    return (
      <div className="space-y-5">
        <div className="grid gap-4 sm:grid-cols-2">
          <div className="space-y-2">
            <Label htmlFor="yardSize">Yard / garden size</Label>
            <Select id="yardSize" {...register("yardSize")}>
              <option value="">Select size</option>
              <option value="Small">Small</option>
              <option value="Medium">Medium</option>
              <option value="Large">Large</option>
            </Select>
          </div>
          <div className="space-y-2">
            <Label htmlFor="servicesRequired">Services required (optional)</Label>
            <Input
              id="servicesRequired"
              placeholder="e.g. Lawn mowing, pruning, weeding"
              {...register("servicesRequired")}
            />
          </div>
        </div>
        <div className="flex items-center gap-2">
          <input
            type="checkbox"
            id="equipmentProvided"
            className="h-4 w-4 rounded border-gray-300 accent-teal-600"
            {...register("equipmentProvided")}
          />
          <Label htmlFor="equipmentProvided" className="cursor-pointer font-normal">
            Equipment provided by employer
          </Label>
        </div>
      </div>
    );
  }

  if (occupationId === 1203) {
    return (
      <div className="space-y-5">
        <div className="max-w-xs space-y-2">
          <Label htmlFor="propertyType">Property type</Label>
          <Select id="propertyType" {...register("propertyType")}>
            <option value="">Select property type</option>
            <option value="Residential">Residential</option>
            <option value="Commercial">Commercial</option>
            <option value="Estate">Estate</option>
          </Select>
        </div>
        <div className="flex flex-col gap-3 sm:flex-row">
          {[
            { name: "securityRequired", label: "Security duties required" },
            { name: "maintenanceDuties", label: "Maintenance duties required" }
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

  // Default: domestic cleaner (occupationId 1201 or unknown)
  return (
    <div className="space-y-5">
      <div className="grid gap-4 sm:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="propertyType">Property type</Label>
          <Select id="propertyType" {...register("propertyType")}>
            <option value="">Select property type</option>
            <option value="House">House</option>
            <option value="Apartment">Apartment</option>
            <option value="Office">Office</option>
            <option value="Other">Other</option>
          </Select>
        </div>
        <div className="space-y-2">
          <Label htmlFor="numberOfRooms">Number of rooms (optional)</Label>
          <Input
            id="numberOfRooms"
            type="number"
            min={0}
            placeholder="e.g. 3"
            {...register("numberOfRooms")}
          />
        </div>
        <div className="space-y-2">
          <Label htmlFor="numberOfBathrooms">Number of bathrooms (optional)</Label>
          <Input
            id="numberOfBathrooms"
            type="number"
            min={0}
            placeholder="e.g. 2"
            {...register("numberOfBathrooms")}
          />
        </div>
        <div className="space-y-2">
          <Label htmlFor="recurringSchedule">Recurring schedule (optional)</Label>
          <Input
            id="recurringSchedule"
            placeholder="e.g. Mon–Wed, weekly"
            {...register("recurringSchedule")}
          />
        </div>
      </div>
      <div className="grid gap-3 sm:grid-cols-2">
        {[
          { name: "suppliesProvided", label: "Cleaning supplies provided" },
          { name: "laundryRequired", label: "Laundry required" },
          { name: "ironingRequired", label: "Ironing required" }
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
