import Link from "next/link";

import { Button } from "@/components/ui/button";
import { EmptyState } from "@/components/states/EmptyState";
import { LoadingState } from "@/components/states/LoadingState";
import { useGetEmployerVehiclesQuery } from "@/features/employers/api/employersApi";
import type { VehicleRegistration } from "@/features/employers/types/employer.types";
import type { UseHireWorkflowReturn } from "@/features/employers/types/hireWorkflow.types";

interface Props {
  workflow: UseHireWorkflowReturn;
}

function VehicleFleetCard({
  vehicle,
  selected,
  onSelect
}: {
  vehicle: VehicleRegistration;
  selected: boolean;
  onSelect: (id: number) => void;
}) {
  return (
    <button
      type="button"
      onClick={() => vehicle.id !== undefined && onSelect(vehicle.id)}
      className={[
        "rounded-lg border p-4 text-left transition-all hover:border-teal-400",
        selected ? "border-teal-500 bg-teal-50/40 ring-2 ring-teal-500" : "border-border"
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
      {vehicle.truckType ? (
        <span className="ml-1 mt-1 inline-block rounded bg-muted px-2 py-0.5 text-xs text-muted-foreground">
          {vehicle.truckType}
        </span>
      ) : null}
    </button>
  );
}

export function VehicleSelectorCard({ workflow }: Props) {
  const { draft, saveReqs, goNext, goBack } = workflow;
  const { data: vehicles, isLoading } = useGetEmployerVehiclesQuery();

  const selectedVehicleId = (draft?.requirements?.employerVehicleId as number) ?? undefined;

  const handleSelect = (vehicleId: number) => {
    const next = selectedVehicleId === vehicleId ? undefined : vehicleId;
    saveReqs({ employerVehicleId: next });
  };

  return (
    <div className="rounded-lg border bg-card shadow-sm">
      <div className="border-b px-6 py-4">
        <h2 className="font-semibold">Assign a Vehicle</h2>
        <p className="mt-0.5 text-sm text-muted-foreground">
          Select a vehicle from your fleet to assign to this hire request.
        </p>
      </div>

      <div className="px-6 py-5">
        {isLoading ? (
          <LoadingState label="Loading your fleet" className="min-h-36" />
        ) : !vehicles?.length ? (
          <EmptyState
            title="No vehicles registered"
            description="Add a vehicle to your fleet to assign one to this hire request."
            className="border-teal-200 bg-teal-50/40"
            action={
              <Button
                asChild
                variant="outline"
                size="sm"
                className="border-teal-600 text-teal-700 hover:bg-teal-50"
              >
                <Link href="/employer/vehicles">Manage vehicles</Link>
              </Button>
            }
          />
        ) : (
          <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
            {vehicles
              .filter((v) => v.id !== undefined)
              .map((vehicle) => (
                <VehicleFleetCard
                  key={vehicle.id}
                  vehicle={vehicle}
                  selected={selectedVehicleId === vehicle.id}
                  onSelect={handleSelect}
                />
              ))}
          </div>
        )}
      </div>

      <div className="flex gap-3 border-t px-6 py-4">
        <Button type="button" variant="outline" onClick={goBack}>
          Back
        </Button>
        <Button type="button" className="flex-1" onClick={() => goNext()}>
          Continue
        </Button>
      </div>
    </div>
  );
}
