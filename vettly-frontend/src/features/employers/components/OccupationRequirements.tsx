import Link from "next/link";

import { EmptyState } from "@/components/states/EmptyState";
import { LoadingState } from "@/components/states/LoadingState";
import { Label } from "@/components/ui/label";
import { Input } from "@/components/ui/input";
import { Select } from "@/components/ui/select";
import { Button } from "@/components/ui/button";
import type { VehicleRegistration } from "@/features/employers/types/employer.types";

// ─── shared types ────────────────────────────────────────────────────────────

interface CardProps {
  requirementDetails: Record<string, unknown>;
  onRequirementChange: (patch: Record<string, unknown>) => void;
}

// ─── inline helpers ───────────────────────────────────────────────────────────

function FieldRow({ children }: { children: React.ReactNode }) {
  return <div className="space-y-2">{children}</div>;
}

function CheckRow({
  id,
  label,
  checked,
  onChange
}: {
  id: string;
  label: string;
  checked: boolean;
  onChange: (v: boolean) => void;
}) {
  return (
    <div className="flex items-center gap-2">
      <input
        type="checkbox"
        id={id}
        className="h-4 w-4 rounded border-gray-300 accent-teal-600"
        checked={checked}
        onChange={(e) => onChange(e.target.checked)}
      />
      <Label htmlFor={id} className="cursor-pointer font-normal">
        {label}
      </Label>
    </div>
  );
}

// ─── VehicleSelectorCard ─────────────────────────────────────────────────────

interface VehicleSelectorCardProps {
  vehicles: VehicleRegistration[];
  vehiclesLoading: boolean;
  selectedVehicleId: number | undefined;
  onVehicleSelect: (id: number | undefined) => void;
}

function VehicleSelectorCard({
  vehicles,
  vehiclesLoading,
  selectedVehicleId,
  onVehicleSelect
}: VehicleSelectorCardProps) {
  return (
    <div className="mt-5 border-t pt-5">
      <p className="mb-3 text-sm font-medium">Assign a vehicle (optional)</p>

      {vehiclesLoading ? (
        <LoadingState label="Loading vehicles" className="min-h-24" />
      ) : vehicles.length === 0 ? (
        <EmptyState
          title="No vehicles registered"
          description="Add a vehicle to assign one to this hire request."
          className="border-teal-200 bg-teal-50/40"
          action={
            <Button
              asChild
              variant="outline"
              size="sm"
              className="border-teal-600 text-teal-700 hover:bg-teal-50"
            >
              <Link href="/employer/vehicles">Add vehicle</Link>
            </Button>
          }
        />
      ) : (
        <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
          {vehicles
            .filter((v) => Boolean(v.id))
            .map((vehicle) => {
              const vid = vehicle.id!;
              const isSelected = selectedVehicleId === vid;
              return (
                <button
                  key={vid}
                  type="button"
                  onClick={() => onVehicleSelect(isSelected ? undefined : vid)}
                  className={[
                    "rounded-lg border p-4 text-left transition-all hover:border-teal-400",
                    isSelected
                      ? "border-teal-500 bg-teal-50/40 ring-2 ring-teal-500"
                      : "border-border"
                  ].join(" ")}
                >
                  <p className="text-sm font-medium">
                    {vehicle.manufacturerName ?? ""} {vehicle.modelName ?? ""}
                  </p>
                  <p className="mt-0.5 text-xs text-muted-foreground">
                    {vehicle.year} · {vehicle.licensePlate}
                  </p>
                  {vehicle.usageType ? (
                    <span className="mt-2 inline-block rounded bg-muted px-2 py-0.5 text-xs text-muted-foreground">
                      {vehicle.usageType}
                    </span>
                  ) : null}
                </button>
              );
            })}
        </div>
      )}
    </div>
  );
}

// ─── TransportRequirementsCard ────────────────────────────────────────────────

interface TransportCardProps extends CardProps {
  occupationId: number | undefined;
  vehicles: VehicleRegistration[];
  vehiclesLoading: boolean;
  selectedVehicleId: number | undefined;
  onVehicleSelect: (id: number | undefined) => void;
}

function TransportRequirementsCard({
  occupationId,
  vehicles,
  vehiclesLoading,
  selectedVehicleId,
  onVehicleSelect,
  requirementDetails,
  onRequirementChange
}: TransportCardProps) {
  const showVehicleSelector =
    occupationId === 1001 || occupationId === 1002 || occupationId === 1003;

  return (
    <div className="rounded-lg border bg-card p-6 shadow-sm">
      <h3 className="mb-4 text-base font-semibold">Transport Requirements</h3>
      <div className="grid gap-4 sm:grid-cols-2">
        <FieldRow>
          <Label htmlFor="licenseCodeRequired">License code required</Label>
          <Input
            id="licenseCodeRequired"
            placeholder="e.g. Code 8, C1, EC"
            value={String(requirementDetails.licenseCodeRequired ?? "")}
            onChange={(e) =>
              onRequirementChange({ licenseCodeRequired: e.target.value || undefined })
            }
          />
        </FieldRow>
        <FieldRow>
          <Label htmlFor="vehicleTypePreference">Vehicle type preference</Label>
          <Input
            id="vehicleTypePreference"
            placeholder="e.g. Sedan, SUV, Bakkie"
            value={String(requirementDetails.vehicleTypePreference ?? "")}
            onChange={(e) =>
              onRequirementChange({ vehicleTypePreference: e.target.value || undefined })
            }
          />
        </FieldRow>
        <FieldRow>
          <Label htmlFor="routeType">Route type</Label>
          <Select
            id="routeType"
            value={String(requirementDetails.routeType ?? "")}
            onChange={(e) => onRequirementChange({ routeType: e.target.value || undefined })}
          >
            <option value="">Select route type</option>
            <option value="City routes">City routes</option>
            <option value="Long distance">Long distance</option>
            <option value="Both">Both</option>
          </Select>
        </FieldRow>
        <div className="flex items-end pb-1">
          <CheckRow
            id="pdpRequired"
            label="PDP required"
            checked={Boolean(requirementDetails.pdpRequired)}
            onChange={(v) => onRequirementChange({ pdpRequired: v })}
          />
        </div>
      </div>

      {showVehicleSelector ? (
        <VehicleSelectorCard
          vehicles={vehicles}
          vehiclesLoading={vehiclesLoading}
          selectedVehicleId={selectedVehicleId}
          onVehicleSelect={onVehicleSelect}
        />
      ) : null}
    </div>
  );
}

// ─── TechnicalRequirementsCard ────────────────────────────────────────────────

function TechnicalRequirementsCard({ requirementDetails, onRequirementChange }: CardProps) {
  return (
    <div className="rounded-lg border bg-card p-6 shadow-sm">
      <h3 className="mb-4 text-base font-semibold">Technical Requirements</h3>
      <div className="grid gap-4 sm:grid-cols-2">
        <FieldRow>
          <Label htmlFor="certificationRequired">Certification / qualification</Label>
          <Input
            id="certificationRequired"
            placeholder="e.g. Wireman's licence, City & Guilds"
            value={String(requirementDetails.certificationRequired ?? "")}
            onChange={(e) =>
              onRequirementChange({ certificationRequired: e.target.value || undefined })
            }
          />
        </FieldRow>
        <FieldRow>
          <Label htmlFor="workSetting">Work setting</Label>
          <Select
            id="workSetting"
            value={String(requirementDetails.workSetting ?? "")}
            onChange={(e) => onRequirementChange({ workSetting: e.target.value || undefined })}
          >
            <option value="">Select work setting</option>
            <option value="Residential">Residential</option>
            <option value="Commercial">Commercial</option>
            <option value="Both">Both</option>
          </Select>
        </FieldRow>
        <CheckRow
          id="mustProvideOwnTools"
          label="Must provide own tools"
          checked={Boolean(requirementDetails.mustProvideOwnTools)}
          onChange={(v) => onRequirementChange({ mustProvideOwnTools: v })}
        />
        <CheckRow
          id="emergencyCallout"
          label="Available for emergency callouts"
          checked={Boolean(requirementDetails.emergencyCallout)}
          onChange={(v) => onRequirementChange({ emergencyCallout: v })}
        />
      </div>
    </div>
  );
}

// ─── DomesticRequirementsCard ─────────────────────────────────────────────────

interface DomesticCardProps extends CardProps {
  occupationId: number | undefined;
}

function DomesticRequirementsCard({
  occupationId,
  requirementDetails,
  onRequirementChange
}: DomesticCardProps) {
  if (occupationId === 1201) {
    return (
      <div className="rounded-lg border bg-card p-6 shadow-sm">
        <h3 className="mb-4 text-base font-semibold">Domestic Cleaning Requirements</h3>
        <div className="grid gap-4 sm:grid-cols-2">
          <FieldRow>
            <Label htmlFor="propertyType">Property type</Label>
            <Select
              id="propertyType"
              value={String(requirementDetails.propertyType ?? "")}
              onChange={(e) => onRequirementChange({ propertyType: e.target.value || undefined })}
            >
              <option value="">Select property type</option>
              <option value="House">House</option>
              <option value="Apartment">Apartment</option>
              <option value="Office">Office</option>
              <option value="Other">Other</option>
            </Select>
          </FieldRow>
          <FieldRow>
            <Label htmlFor="numberOfRooms">Number of rooms</Label>
            <Input
              id="numberOfRooms"
              type="number"
              min={0}
              placeholder="e.g. 3"
              value={String(requirementDetails.numberOfRooms ?? "")}
              onChange={(e) =>
                onRequirementChange({
                  numberOfRooms: e.target.value ? Number(e.target.value) : undefined
                })
              }
            />
          </FieldRow>
          <FieldRow>
            <Label htmlFor="numberOfBathrooms">Number of bathrooms</Label>
            <Input
              id="numberOfBathrooms"
              type="number"
              min={0}
              placeholder="e.g. 2"
              value={String(requirementDetails.numberOfBathrooms ?? "")}
              onChange={(e) =>
                onRequirementChange({
                  numberOfBathrooms: e.target.value ? Number(e.target.value) : undefined
                })
              }
            />
          </FieldRow>
          <FieldRow>
            <Label htmlFor="recurringSchedule">Recurring schedule</Label>
            <Input
              id="recurringSchedule"
              placeholder="e.g. Mon–Wed, weekly"
              value={String(requirementDetails.recurringSchedule ?? "")}
              onChange={(e) =>
                onRequirementChange({ recurringSchedule: e.target.value || undefined })
              }
            />
          </FieldRow>
          <CheckRow
            id="suppliesProvided"
            label="Cleaning supplies provided by employer"
            checked={Boolean(requirementDetails.suppliesProvided)}
            onChange={(v) => onRequirementChange({ suppliesProvided: v })}
          />
          <CheckRow
            id="laundryRequired"
            label="Laundry required"
            checked={Boolean(requirementDetails.laundryRequired)}
            onChange={(v) => onRequirementChange({ laundryRequired: v })}
          />
          <CheckRow
            id="ironingRequired"
            label="Ironing required"
            checked={Boolean(requirementDetails.ironingRequired)}
            onChange={(v) => onRequirementChange({ ironingRequired: v })}
          />
        </div>
      </div>
    );
  }

  if (occupationId === 1202) {
    return (
      <div className="rounded-lg border bg-card p-6 shadow-sm">
        <h3 className="mb-4 text-base font-semibold">Garden Requirements</h3>
        <div className="grid gap-4 sm:grid-cols-2">
          <FieldRow>
            <Label htmlFor="yardSize">Yard / garden size</Label>
            <Select
              id="yardSize"
              value={String(requirementDetails.yardSize ?? "")}
              onChange={(e) => onRequirementChange({ yardSize: e.target.value || undefined })}
            >
              <option value="">Select size</option>
              <option value="Small">Small</option>
              <option value="Medium">Medium</option>
              <option value="Large">Large</option>
            </Select>
          </FieldRow>
          <FieldRow>
            <Label htmlFor="servicesRequired">Services required</Label>
            <Input
              id="servicesRequired"
              placeholder="e.g. Lawn mowing, pruning, weeding"
              value={String(requirementDetails.servicesRequired ?? "")}
              onChange={(e) =>
                onRequirementChange({ servicesRequired: e.target.value || undefined })
              }
            />
          </FieldRow>
          <CheckRow
            id="equipmentProvided"
            label="Equipment provided by employer"
            checked={Boolean(requirementDetails.equipmentProvided)}
            onChange={(v) => onRequirementChange({ equipmentProvided: v })}
          />
        </div>
      </div>
    );
  }

  if (occupationId === 1203) {
    return (
      <div className="rounded-lg border bg-card p-6 shadow-sm">
        <h3 className="mb-4 text-base font-semibold">Caretaker Requirements</h3>
        <div className="grid gap-4 sm:grid-cols-2">
          <FieldRow>
            <Label htmlFor="propertyType">Property type</Label>
            <Select
              id="propertyType"
              value={String(requirementDetails.propertyType ?? "")}
              onChange={(e) => onRequirementChange({ propertyType: e.target.value || undefined })}
            >
              <option value="">Select property type</option>
              <option value="Residential">Residential</option>
              <option value="Commercial">Commercial</option>
              <option value="Estate">Estate</option>
            </Select>
          </FieldRow>
          <div className="flex flex-col gap-3">
            <CheckRow
              id="securityRequired"
              label="Security duties required"
              checked={Boolean(requirementDetails.securityRequired)}
              onChange={(v) => onRequirementChange({ securityRequired: v })}
            />
            <CheckRow
              id="maintenanceDuties"
              label="Maintenance duties required"
              checked={Boolean(requirementDetails.maintenanceDuties)}
              onChange={(v) => onRequirementChange({ maintenanceDuties: v })}
            />
          </div>
        </div>
      </div>
    );
  }

  return null;
}

// ─── WarehouseRequirementsCard ────────────────────────────────────────────────

interface WarehouseCardProps extends CardProps {
  occupationId: number | undefined;
}

function WarehouseRequirementsCard({
  occupationId,
  requirementDetails,
  onRequirementChange
}: WarehouseCardProps) {
  const forkliftChecked = Boolean(
    requirementDetails.forkliftLicenseRequired ?? occupationId === 1302
  );

  return (
    <div className="rounded-lg border bg-card p-6 shadow-sm">
      <h3 className="mb-4 text-base font-semibold">Warehouse &amp; Logistics Requirements</h3>
      <div className="grid gap-4 sm:grid-cols-2">
        <FieldRow>
          <Label htmlFor="warehouseType">Warehouse type</Label>
          <Input
            id="warehouseType"
            placeholder="e.g. Cold storage, general, bonded"
            value={String(requirementDetails.warehouseType ?? "")}
            onChange={(e) => onRequirementChange({ warehouseType: e.target.value || undefined })}
          />
        </FieldRow>
        <FieldRow>
          <Label htmlFor="shiftPattern">Shift pattern</Label>
          <Select
            id="shiftPattern"
            value={String(requirementDetails.shiftPattern ?? "")}
            onChange={(e) => onRequirementChange({ shiftPattern: e.target.value || undefined })}
          >
            <option value="">Select shift pattern</option>
            <option value="Day shift">Day shift</option>
            <option value="Night shift">Night shift</option>
            <option value="Rotating">Rotating</option>
          </Select>
        </FieldRow>
        <CheckRow
          id="heavyLiftingRequired"
          label="Heavy lifting required"
          checked={Boolean(requirementDetails.heavyLiftingRequired)}
          onChange={(v) => onRequirementChange({ heavyLiftingRequired: v })}
        />
        <CheckRow
          id="forkliftLicenseRequired"
          label="Forklift license required"
          checked={forkliftChecked}
          onChange={(v) => onRequirementChange({ forkliftLicenseRequired: v })}
        />
        {forkliftChecked ? (
          <div className="sm:col-span-2">
            <FieldRow>
              <Label htmlFor="forkliftEquipmentType">Forklift / equipment type</Label>
              <Input
                id="forkliftEquipmentType"
                placeholder="e.g. Counterbalance, reach truck, pallet jack"
                value={String(requirementDetails.forkliftEquipmentType ?? "")}
                onChange={(e) =>
                  onRequirementChange({ forkliftEquipmentType: e.target.value || undefined })
                }
              />
            </FieldRow>
          </div>
        ) : null}
      </div>
    </div>
  );
}

// ─── CareRequirementsCard ─────────────────────────────────────────────────────

function CareRequirementsCard({ requirementDetails, onRequirementChange }: CardProps) {
  return (
    <div className="rounded-lg border bg-card p-6 shadow-sm">
      <h3 className="mb-4 text-base font-semibold">Care &amp; Support Requirements</h3>
      <div className="grid gap-4 sm:grid-cols-2">
        <FieldRow>
          <Label htmlFor="careType">Care type</Label>
          <Select
            id="careType"
            value={String(requirementDetails.careType ?? "")}
            onChange={(e) => onRequirementChange({ careType: e.target.value || undefined })}
          >
            <option value="">Select care type</option>
            <option value="Elderly care">Elderly care</option>
            <option value="Disability support">Disability support</option>
            <option value="Post-operative">Post-operative</option>
            <option value="General care">General care</option>
          </Select>
        </FieldRow>
        <FieldRow>
          <Label htmlFor="liveIn">Live-in arrangement</Label>
          <Select
            id="liveIn"
            value={String(requirementDetails.liveIn ?? "")}
            onChange={(e) => onRequirementChange({ liveIn: e.target.value || undefined })}
          >
            <option value="">Select arrangement</option>
            <option value="Live-in">Live-in</option>
            <option value="Live-out">Live-out</option>
            <option value="Flexible">Flexible</option>
          </Select>
        </FieldRow>
        <CheckRow
          id="firstAidRequired"
          label="First aid certificate required"
          checked={Boolean(requirementDetails.firstAidRequired)}
          onChange={(v) => onRequirementChange({ firstAidRequired: v })}
        />
        <CheckRow
          id="backgroundCheckRequired"
          label="Background check required"
          checked={Boolean(requirementDetails.backgroundCheckRequired)}
          onChange={(v) => onRequirementChange({ backgroundCheckRequired: v })}
        />
        <CheckRow
          id="referencesRequired"
          label="References required"
          checked={Boolean(requirementDetails.referencesRequired)}
          onChange={(v) => onRequirementChange({ referencesRequired: v })}
        />
      </div>
    </div>
  );
}

// ─── HospitalityRequirementsCard ──────────────────────────────────────────────

function HospitalityRequirementsCard({ requirementDetails, onRequirementChange }: CardProps) {
  return (
    <div className="rounded-lg border bg-card p-6 shadow-sm">
      <h3 className="mb-4 text-base font-semibold">Hospitality Requirements</h3>
      <div className="grid gap-4 sm:grid-cols-2">
        <FieldRow>
          <Label htmlFor="engagementType">Engagement type</Label>
          <Select
            id="engagementType"
            value={String(requirementDetails.engagementType ?? "")}
            onChange={(e) => onRequirementChange({ engagementType: e.target.value || undefined })}
          >
            <option value="">Select engagement type</option>
            <option value="Event">Event</option>
            <option value="Permanent">Permanent</option>
            <option value="Contract">Contract</option>
          </Select>
        </FieldRow>
        <FieldRow>
          <Label htmlFor="venueName">Venue / establishment name</Label>
          <Input
            id="venueName"
            placeholder="e.g. The Grand Hotel"
            value={String(requirementDetails.venueName ?? "")}
            onChange={(e) => onRequirementChange({ venueName: e.target.value || undefined })}
          />
        </FieldRow>
        <FieldRow>
          <Label htmlFor="shiftPatternHospitality">Shift pattern</Label>
          <Select
            id="shiftPatternHospitality"
            value={String(requirementDetails.shiftPattern ?? "")}
            onChange={(e) => onRequirementChange({ shiftPattern: e.target.value || undefined })}
          >
            <option value="">Select shift pattern</option>
            <option value="Day">Day</option>
            <option value="Evening">Evening</option>
            <option value="Split">Split</option>
            <option value="Rotating">Rotating</option>
          </Select>
        </FieldRow>
        <FieldRow>
          <Label htmlFor="expectedGuestsOrCovers">Expected guests / covers</Label>
          <Input
            id="expectedGuestsOrCovers"
            type="number"
            min={0}
            placeholder="e.g. 80"
            value={String(requirementDetails.expectedGuestsOrCovers ?? "")}
            onChange={(e) =>
              onRequirementChange({
                expectedGuestsOrCovers: e.target.value ? Number(e.target.value) : undefined
              })
            }
          />
        </FieldRow>
        <CheckRow
          id="uniformProvided"
          label="Uniform provided"
          checked={Boolean(requirementDetails.uniformProvided)}
          onChange={(v) => onRequirementChange({ uniformProvided: v })}
        />
        <CheckRow
          id="foodSafetyCertRequired"
          label="Food safety certificate required"
          checked={Boolean(requirementDetails.foodSafetyCertRequired)}
          onChange={(v) => onRequirementChange({ foodSafetyCertRequired: v })}
        />
      </div>
    </div>
  );
}

// ─── OccupationSpecificRequirements (main export) ─────────────────────────────

export interface OccupationSpecificRequirementsProps {
  occupationCategoryId: number | undefined;
  occupationId: number | undefined;
  vehicles: VehicleRegistration[];
  vehiclesLoading: boolean;
  selectedVehicleId: number | undefined;
  onVehicleSelect: (id: number | undefined) => void;
  requirementDetails: Record<string, unknown>;
  onRequirementChange: (patch: Record<string, unknown>) => void;
}

export function OccupationSpecificRequirements({
  occupationCategoryId,
  occupationId,
  vehicles,
  vehiclesLoading,
  selectedVehicleId,
  onVehicleSelect,
  requirementDetails,
  onRequirementChange
}: OccupationSpecificRequirementsProps) {
  if (!occupationCategoryId || occupationCategoryId < 1 || occupationCategoryId > 6) {
    return null;
  }

  if (occupationCategoryId === 1) {
    return (
      <TransportRequirementsCard
        occupationId={occupationId}
        vehicles={vehicles}
        vehiclesLoading={vehiclesLoading}
        selectedVehicleId={selectedVehicleId}
        onVehicleSelect={onVehicleSelect}
        requirementDetails={requirementDetails}
        onRequirementChange={onRequirementChange}
      />
    );
  }

  if (occupationCategoryId === 2) {
    return (
      <TechnicalRequirementsCard
        requirementDetails={requirementDetails}
        onRequirementChange={onRequirementChange}
      />
    );
  }

  if (occupationCategoryId === 3) {
    return (
      <DomesticRequirementsCard
        occupationId={occupationId}
        requirementDetails={requirementDetails}
        onRequirementChange={onRequirementChange}
      />
    );
  }

  if (occupationCategoryId === 4) {
    return (
      <WarehouseRequirementsCard
        occupationId={occupationId}
        requirementDetails={requirementDetails}
        onRequirementChange={onRequirementChange}
      />
    );
  }

  if (occupationCategoryId === 5) {
    return (
      <CareRequirementsCard
        requirementDetails={requirementDetails}
        onRequirementChange={onRequirementChange}
      />
    );
  }

  return (
    <HospitalityRequirementsCard
      requirementDetails={requirementDetails}
      onRequirementChange={onRequirementChange}
    />
  );
}
