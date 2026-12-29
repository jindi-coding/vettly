import type { FetchBaseQueryError } from "@reduxjs/toolkit/query";
import { Car, CreditCard } from "lucide-react";
import Link from "next/link";
import { useRouter } from "next/router";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useGetEmployerAccessStatusQuery,
  useGetEmployerVehiclesQuery
} from "@/features/employers/api/employersApi";
import { VehicleDocumentManager } from "@/features/employers/components/vehicle-documents/VehicleDocumentManager";

function getErrorStatus(error: unknown) {
  return error && typeof error === "object" && "status" in error
    ? (error as FetchBaseQueryError).status
    : undefined;
}

function isPaidSubscriptionStatus(status?: string | null) {
  const normalized = String(status ?? "").replace(/\s+/g, "").toLowerCase();
  return ["active", "paid", "completed", "current", "trialing"].includes(normalized);
}

function VehicleDocumentsContent() {
  const router = useRouter();
  const vehicleId = typeof router.query.id === "string" ? Number(router.query.id) : NaN;
  const isValidId = Number.isFinite(vehicleId) && vehicleId > 0;

  const {
    data: accessStatus,
    isLoading: isLoadingAccess,
    isError: isAccessError,
    refetch: refetchAccess
  } = useGetEmployerAccessStatusQuery();
  const hasPaidSubscription = isPaidSubscriptionStatus(accessStatus?.subscriptionStatus);
  const { data: vehicles = [], isLoading, isError, error, refetch } = useGetEmployerVehiclesQuery(undefined, {
    skip: isLoadingAccess || !hasPaidSubscription
  });
  const vehicle = vehicles.find((v) => v.id === vehicleId);

  if (isLoadingAccess || isLoading || !isValidId) {
    return (
      <DashboardLayout title="Vehicle documents" description="Upload and manage documents for this vehicle.">
        <LoadingState label="Loading vehicle" />
      </DashboardLayout>
    );
  }

  if (isAccessError) {
    return (
      <DashboardLayout title="Vehicle documents" description="Upload and manage documents for this vehicle.">
        <ErrorState description="Unable to load employer access status." onRetry={() => void refetchAccess()} />
      </DashboardLayout>
    );
  }

  if (!hasPaidSubscription) {
    return (
      <DashboardLayout title="Vehicle documents" description="Upload and manage documents for this vehicle.">
        <div className="rounded-md border bg-card p-6">
          <div className="flex items-start gap-3">
            <CreditCard className="mt-0.5 h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
            <div>
              <h1 className="text-base font-semibold">Activate your subscription to manage vehicle documents</h1>
              <p className="mt-2 text-sm text-muted-foreground">
                Vehicle documents are available after your employer subscription is active.
              </p>
              <Button asChild className="mt-4" size="sm">
                <Link href="/employer/billing">Go to billing</Link>
              </Button>
            </div>
          </div>
        </div>
      </DashboardLayout>
    );
  }

  if (isError) {
    const status = getErrorStatus(error);
    return (
      <DashboardLayout title="Vehicle documents" description="Upload and manage documents for this vehicle.">
        <ErrorState
          title={status === 404 ? "Vehicle not found" : "Unable to load vehicle"}
          description={status === 404 ? "This vehicle could not be found." : "Unable to load vehicle details."}
          onRetry={status !== 404 ? () => void refetch() : undefined}
        />
      </DashboardLayout>
    );
  }

  if (!vehicle) {
    return (
      <DashboardLayout title="Vehicle documents" description="Upload and manage documents for this vehicle.">
        <ErrorState
          title="Vehicle not found"
          description="This vehicle does not belong to your account."
        />
      </DashboardLayout>
    );
  }

  const vehicleName = [vehicle.manufacturerName, vehicle.modelName].filter(Boolean).join(" ") || "Vehicle";

  return (
    <DashboardLayout
      title="Vehicle documents"
      description={`Upload documents for ${vehicleName} — ${vehicle.licensePlate || "no plate"}`}
    >
      <div className="mx-auto max-w-2xl space-y-5 py-4">
        {/* Back link + vehicle header */}
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div className="flex items-center gap-3">
            <Car className="h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
            <div>
              <h2 className="text-base font-semibold">{vehicleName}</h2>
              <p className="text-sm text-muted-foreground">
                {vehicle.licensePlate || "No plate"} · {vehicle.year}
                {vehicle.usageType ? ` · ${vehicle.usageType}` : ""}
              </p>
            </div>
          </div>
          <Button asChild size="sm" variant="outline">
            <Link href="/employer/vehicles">Back to vehicles</Link>
          </Button>
        </div>

        <VehicleDocumentManager vehicleId={vehicleId} />
      </div>
    </DashboardLayout>
  );
}

export default function VehicleDocumentsPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <VehicleDocumentsContent />
    </RequireAuth>
  );
}
