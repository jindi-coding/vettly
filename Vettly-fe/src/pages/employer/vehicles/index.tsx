import { zodResolver } from "@hookform/resolvers/zod";
import { Car, CreditCard, FileCheck2, Pencil, UploadCloud, X } from "lucide-react";
import Link from "next/link";
import { useMemo, useRef, useState } from "react";
import { useForm, useWatch } from "react-hook-form";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { FormField } from "@/components/forms/FormField";
import { SelectField } from "@/components/forms/SelectField";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { EmptyState } from "@/components/states/EmptyState";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useAddVehicleMutation,
  useGetEmployerAccessStatusQuery,
  useGetEmployerVehiclesQuery,
  useGetVehicleManufacturersQuery,
  useGetVehicleModelsQuery,
  useUpdateVehicleMutation
} from "@/features/employers/api/employersApi";
import { useGetVehicleReadinessQuery } from "@/features/employers/api/vehicleDocumentsApi";
import {
  deliveryBikePlatforms,
  driverLicenseCodes,
  eHailingPlatforms,
  employerVehicleSchema,
  formatSouthAfricanLicensePlate,
  truckTypes,
  vehicleUsageTypes,
  type EmployerVehicleFormValues
} from "@/features/employers/schemas/employer.schema";
import type { VehicleRegistration } from "@/features/employers/types/employer.types";
import {
  computeReadinessScore,
  getReadinessBadgeVariant
} from "@/features/employers/config/vehicleDocumentConfig";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

const usageTypeBadgeClass: Record<string, string> = {
  "E-Hailing": "border-blue-200 bg-blue-50 text-blue-700",
  "Delivery Bike": "border-orange-200 bg-orange-50 text-orange-700",
  "Food Delivery": "border-green-200 bg-green-50 text-green-700",
  Courier: "border-emerald-200 bg-emerald-50 text-emerald-700",
  "Courier Driver": "border-emerald-200 bg-emerald-50 text-emerald-700",
  "Taxi Driver": "border-cyan-200 bg-cyan-50 text-cyan-700",
  Trucking: "border-amber-200 bg-amber-50 text-amber-700",
  Fleet: "border-slate-200 bg-slate-50 text-slate-600",
  "General Rental": "border-violet-200 bg-violet-50 text-violet-700",
  Other: "border-muted bg-muted text-muted-foreground"
};

const defaultVehicleValues: EmployerVehicleFormValues = {
  manufacturerId: 0,
  modelId: 0,
  year: new Date().getFullYear(),
  licensePlate: "",
  usageType: "",
  eHailingPlatform: "",
  rentalAmount: 0,
  depositRequired: false,
  truckType: "",
  loadCapacity: "",
  requiredLicenseCode: "",
  pdpRequired: false,
  longDistance: false,
  hasInsuranceDoc: false,
  hasLicenseDisk: false,
  hasRoadworthyCert: false,
  hasVehiclePhotos: false
};

function isPaidSubscriptionStatus(status?: string | null) {
  const normalized = String(status ?? "")
    .replace(/\s+/g, "")
    .toLowerCase();
  return ["active", "paid", "completed", "current", "trialing"].includes(normalized);
}

function vehicleToFormValues(vehicle: VehicleRegistration): EmployerVehicleFormValues {
  return {
    manufacturerId: vehicle.manufacturerId,
    modelId: vehicle.modelId,
    year: vehicle.year,
    licensePlate: vehicle.licensePlate,
    usageType: vehicle.usageType ?? "",
    eHailingPlatform: vehicle.eHailingPlatform ?? "",
    rentalAmount: vehicle.rentalAmount ?? 0,
    depositRequired: vehicle.depositRequired ?? false,
    truckType: vehicle.truckType ?? "",
    loadCapacity: vehicle.loadCapacity ?? "",
    requiredLicenseCode: vehicle.requiredLicenseCode ?? "",
    pdpRequired: vehicle.pdpRequired ?? false,
    longDistance: vehicle.longDistance ?? false,
    hasInsuranceDoc: vehicle.hasInsuranceDoc ?? false,
    hasLicenseDisk: vehicle.hasLicenseDisk ?? false,
    hasRoadworthyCert: vehicle.hasRoadworthyCert ?? false,
    hasVehiclePhotos: vehicle.hasVehiclePhotos ?? false
  };
}

function vehicleReadinessScore(vehicle: VehicleRegistration): number {
  const uploaded: string[] = [];
  if (vehicle.hasInsuranceDoc) uploaded.push("Insurance");
  if (vehicle.hasLicenseDisk) uploaded.push("LicenseDisk");
  if (vehicle.hasRoadworthyCert) uploaded.push("Roadworthy");
  if (vehicle.hasVehiclePhotos) uploaded.push("VehiclePhotos");
  return computeReadinessScore(uploaded);
}

function VehicleCard({
  vehicle,
  onEdit
}: {
  vehicle: VehicleRegistration;
  onEdit: (vehicle: VehicleRegistration) => void;
}) {
  const { data: readiness } = useGetVehicleReadinessQuery(vehicle.id ?? 0, {
    skip: !vehicle.id
  });
  const readinessScore = readiness?.readinessScore ?? vehicleReadinessScore(vehicle);
  const badgeVariant = getReadinessBadgeVariant(readinessScore);
  const badgeClass = vehicle.usageType
    ? (usageTypeBadgeClass[vehicle.usageType] ?? usageTypeBadgeClass["Other"])
    : null;
  const meta = [vehicle.eHailingPlatform, vehicle.longDistance ? "Long distance" : null]
    .filter(Boolean)
    .join(" · ");

  return (
    <article className="flex items-center gap-3 rounded-md border bg-card px-4 py-3 shadow-sm">
      <Car className="h-4 w-4 shrink-0 text-primary" aria-hidden="true" />

      <div className="min-w-0 flex-1">
        <div className="flex flex-wrap items-baseline gap-x-1.5 gap-y-0.5">
          <span className="text-sm font-semibold">
            {vehicle.manufacturerName ?? "Vehicle"} {vehicle.modelName ?? ""}
          </span>
          <span className="text-xs text-muted-foreground">{vehicle.year}</span>
          <span className="text-xs text-muted-foreground">·</span>
          <span className="text-xs text-muted-foreground">
            {vehicle.licensePlate || "No plate"}
          </span>
          {meta ? <span className="text-xs text-muted-foreground">· {meta}</span> : null}
        </div>
      </div>

      <div className="flex shrink-0 items-center gap-2">
        {badgeClass ? (
          <span className={cn("rounded border px-1.5 py-0.5 text-xs font-medium", badgeClass)}>
            {vehicle.usageType}
          </span>
        ) : null}
        {badgeVariant === "fleet-ready" ? (
          <span className="inline-flex items-center gap-1 rounded border border-teal-200 bg-teal-50 px-1.5 py-0.5 text-xs font-medium text-teal-700">
            <FileCheck2 className="h-3 w-3" aria-hidden="true" />
            Fleet Ready
          </span>
        ) : (
          <span className="inline-flex items-center gap-1 text-xs text-muted-foreground">
            <FileCheck2 className="h-3 w-3" aria-hidden="true" />
            {readinessScore}% docs
          </span>
        )}
      </div>

      <div className="flex shrink-0 gap-1.5">
        {vehicle.id ? (
          <Button asChild size="sm" type="button" variant="outline" className="h-7 px-2.5 text-xs">
            <Link href={`/employer/vehicles/${vehicle.id}/documents`}>
              <UploadCloud className="h-3 w-3" aria-hidden="true" />
              Docs
            </Link>
          </Button>
        ) : null}
        <Button
          onClick={() => onEdit(vehicle)}
          size="sm"
          type="button"
          variant="outline"
          className="h-7 px-2.5 text-xs"
        >
          <Pencil className="h-3 w-3" aria-hidden="true" />
          Edit
        </Button>
      </div>
    </article>
  );
}

function CheckboxRow({
  id,
  label,
  ...props
}: React.InputHTMLAttributes<HTMLInputElement> & { id: string; label: string }) {
  return (
    <label
      className="flex cursor-pointer items-center gap-3 rounded-md border p-3 text-sm hover:bg-muted/30"
      htmlFor={id}
    >
      <input className="h-5 w-5 shrink-0" id={id} type="checkbox" {...props} />
      {label}
    </label>
  );
}

function EmployerVehiclesContent() {
  const { showToast } = useToast();
  const formRef = useRef<HTMLDivElement>(null);
  const [editingVehicle, setEditingVehicle] = useState<VehicleRegistration | null>(null);
  const [selectedManufacturerId, setSelectedManufacturerId] = useState(0);
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const {
    data: accessStatus,
    isLoading: isLoadingAccess,
    isError: isAccessError,
    refetch: refetchAccess
  } = useGetEmployerAccessStatusQuery();

  const {
    data: manufacturers = [],
    isLoading: isLoadingManufacturers,
    isError: isManufacturerError,
    refetch: refetchManufacturers
  } = useGetVehicleManufacturersQuery();

  const {
    data: models = [],
    isLoading: isLoadingModels,
    isError: isModelError,
    refetch: refetchModels
  } = useGetVehicleModelsQuery();

  const {
    data: vehicles = [],
    isLoading: isLoadingVehicles,
    isError: isVehiclesError,
    refetch: refetchVehicles
  } = useGetEmployerVehiclesQuery();

  const [addVehicle, { isLoading: isAdding }] = useAddVehicleMutation();
  const [updateVehicle, { isLoading: isUpdating }] = useUpdateVehicleMutation();
  const isSaving = isAdding || isUpdating;

  const form = useForm<EmployerVehicleFormValues>({
    resolver: zodResolver(employerVehicleSchema),
    defaultValues: defaultVehicleValues,
    mode: "onChange"
  });

  const {
    register,
    reset,
    setValue,
    clearErrors,
    control,
    formState: { errors },
    handleSubmit
  } = form;

  const usageType = useWatch({ control, name: "usageType" });
  const isEHailing = usageType === "E-Hailing";
  const isDeliveryBike = usageType === "Delivery Bike";
  const isTrucking = usageType === "Trucking";

  const filteredModels = useMemo(
    () => models.filter((model) => model.manufacturerId === selectedManufacturerId),
    [models, selectedManufacturerId]
  );

  const isLoadingLookups = isLoadingManufacturers || isLoadingModels;
  const hasLookupError = isManufacturerError || isModelError;
  const hasPaidSubscription = isPaidSubscriptionStatus(accessStatus?.subscriptionStatus);

  const startEdit = (vehicle: VehicleRegistration) => {
    setEditingVehicle(vehicle);
    setSelectedManufacturerId(vehicle.manufacturerId);
    reset(vehicleToFormValues(vehicle));
    formRef.current?.scrollIntoView({ behavior: "smooth", block: "start" });
  };

  const cancelEdit = () => {
    setEditingVehicle(null);
    setSelectedManufacturerId(0);
    setApiErrors([]);
    reset(defaultVehicleValues);
  };

  const onSubmit = async (values: EmployerVehicleFormValues) => {
    setApiErrors([]);
    try {
      if (editingVehicle?.id) {
        await updateVehicle({ id: editingVehicle.id, ...values }).unwrap();
        showToast({
          title: "Vehicle updated",
          description: "Changes saved successfully.",
          variant: "success"
        });
      } else {
        const added = await addVehicle(values).unwrap();
        showToast({
          title: "Vehicle registered",
          description: added.id
            ? "Vehicle added. Upload documents to improve its readiness score."
            : "Vehicle added to your account.",
          variant: "success"
        });
      }
      cancelEdit();
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  if (isLoadingAccess || isLoadingLookups) {
    return (
      <DashboardLayout
        title="Vehicles"
        description="Register and manage vehicles for your hiring operations."
      >
        <LoadingState label="Loading vehicle data" />
      </DashboardLayout>
    );
  }

  if (isAccessError) {
    return (
      <DashboardLayout
        title="Vehicles"
        description="Register and manage vehicles for your hiring operations."
      >
        <ErrorState
          description="Unable to load employer access status."
          onRetry={() => void refetchAccess()}
        />
      </DashboardLayout>
    );
  }

  if (!hasPaidSubscription) {
    return (
      <DashboardLayout
        title="Vehicles"
        description="Register and manage vehicles for your hiring operations."
      >
        <div className="rounded-md border bg-card p-6">
          <div className="flex items-start gap-3">
            <CreditCard className="mt-0.5 h-5 w-5 shrink-0 text-primary" aria-hidden="true" />
            <div>
              <h1 className="text-base font-semibold">
                Activate your subscription to manage vehicles
              </h1>
              <p className="mt-2 text-sm text-muted-foreground">
                Vehicle registration and document management are available after your employer
                subscription is active.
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

  if (hasLookupError) {
    return (
      <DashboardLayout
        title="Vehicles"
        description="Register and manage vehicles for your hiring operations."
      >
        <ErrorState
          description="Unable to load vehicle manufacturers or models."
          onRetry={() => {
            void refetchManufacturers();
            void refetchModels();
          }}
        />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Vehicles"
      description="Register and manage vehicles for your hiring operations."
    >
      <div className="space-y-6">
        {/* Vehicle list */}
        <section>
          <div className="mb-4 flex items-center justify-between">
            <h2 className="text-base font-semibold">Your vehicles</h2>
            {vehicles.length > 0 ? (
              <Button
                onClick={() => {
                  cancelEdit();
                  formRef.current?.scrollIntoView({ behavior: "smooth", block: "start" });
                }}
                size="sm"
                type="button"
                variant="outline"
              >
                Add vehicle
              </Button>
            ) : null}
          </div>

          {isLoadingVehicles ? <LoadingState label="Loading vehicles" /> : null}

          {!isLoadingVehicles && isVehiclesError ? (
            <ErrorState
              description="Unable to load your vehicles."
              onRetry={() => void refetchVehicles()}
            />
          ) : null}

          {!isLoadingVehicles && !isVehiclesError && vehicles.length === 0 ? (
            <EmptyState
              title="No vehicles registered yet"
              description="Add vehicles to your account to support transport, e-hailing, courier, or fleet hire requests."
            />
          ) : null}

          {!isLoadingVehicles && !isVehiclesError && vehicles.length > 0 ? (
            <div className="space-y-3">
              {vehicles.map((vehicle) => (
                <VehicleCard
                  key={vehicle.id ?? vehicle.licensePlate}
                  onEdit={startEdit}
                  vehicle={vehicle}
                />
              ))}
            </div>
          ) : null}
        </section>

        {/* Add / Edit form */}
        <div ref={formRef}>
          <form
            className="rounded-md border bg-card p-6 shadow-sm"
            onSubmit={handleSubmit(onSubmit)}
          >
            <div className="flex items-start justify-between gap-4">
              <div className="flex items-start gap-3">
                <Car className="mt-0.5 h-6 w-6 shrink-0 text-primary" aria-hidden="true" />
                <div>
                  <h2 className="text-base font-semibold">
                    {editingVehicle
                      ? `Edit — ${editingVehicle.licensePlate || "vehicle"}`
                      : "Add vehicle"}
                  </h2>
                  <p className="mt-0.5 text-sm text-muted-foreground">
                    {editingVehicle
                      ? "Update the vehicle details and document readiness below."
                      : "Registered vehicles can be referenced when sending hire requests to workers."}
                  </p>
                </div>
              </div>
              {editingVehicle ? (
                <Button onClick={cancelEdit} size="sm" type="button" variant="ghost">
                  <X className="h-4 w-4" aria-hidden="true" />
                  Cancel
                </Button>
              ) : null}
            </div>

            {apiErrors.length ? (
              <div className="mt-5 rounded-md border border-destructive/30 bg-destructive/10 p-4 text-sm text-destructive">
                <p className="font-medium">Unable to save vehicle</p>
                <ul className="mt-2 list-disc space-y-1 pl-5">
                  {apiErrors.map((message) => (
                    <li key={message}>{message}</li>
                  ))}
                </ul>
              </div>
            ) : null}

            {/* Core fields */}
            <div className="mt-6 grid gap-4 sm:grid-cols-2">
              <SelectField
                id="manufacturerId"
                label="Manufacturer"
                error={errors.manufacturerId}
                {...register("manufacturerId", { valueAsNumber: true })}
                onChange={(event) => {
                  const id = Number(event.currentTarget.value);
                  setSelectedManufacturerId(Number.isFinite(id) ? id : 0);
                  clearErrors("manufacturerId");
                  clearErrors("modelId");
                  setApiErrors([]);
                  setValue("manufacturerId", id, { shouldDirty: true, shouldValidate: true });
                  setValue("modelId", 0, { shouldDirty: true, shouldValidate: true });
                }}
              >
                <option value={0}>Select manufacturer</option>
                {manufacturers.map((m) => (
                  <option key={m.id} value={m.id}>
                    {m.name}
                  </option>
                ))}
              </SelectField>

              <SelectField
                id="modelId"
                label="Model"
                error={errors.modelId}
                disabled={!selectedManufacturerId}
                {...register("modelId", { valueAsNumber: true })}
                onChange={(event) => {
                  clearErrors("modelId");
                  setApiErrors([]);
                  void register("modelId", { valueAsNumber: true }).onChange(event);
                }}
              >
                <option value={0}>
                  {selectedManufacturerId ? "Select model" : "Choose manufacturer first"}
                </option>
                {filteredModels.map((m) => (
                  <option key={m.id} value={m.id}>
                    {m.name}
                  </option>
                ))}
              </SelectField>

              <FormField
                id="year"
                label="Year"
                min={1950}
                max={new Date().getFullYear() + 1}
                type="number"
                error={errors.year}
                {...register("year", { valueAsNumber: true })}
                onChange={(event) => {
                  clearErrors("year");
                  setApiErrors([]);
                  void register("year", { valueAsNumber: true }).onChange(event);
                }}
              />
              <FormField
                id="licensePlate"
                label="License plate"
                placeholder="ABC 123 GP"
                error={errors.licensePlate}
                {...register("licensePlate")}
                onChange={(event) => {
                  const formattedPlate = formatSouthAfricanLicensePlate(event.currentTarget.value);
                  event.currentTarget.value = formattedPlate;
                  clearErrors("licensePlate");
                  setApiErrors([]);
                  setValue("licensePlate", formattedPlate, {
                    shouldDirty: true,
                    shouldValidate: true
                  });
                }}
              />

              <SelectField
                id="usageType"
                label="Usage type"
                error={errors.usageType}
                {...register("usageType")}
                onChange={(event) => {
                  clearErrors("usageType");
                  setApiErrors([]);
                  void register("usageType").onChange(event);
                }}
              >
                <option value="">Select usage type</option>
                {vehicleUsageTypes.map((type) => (
                  <option key={type} value={type}>
                    {type}
                  </option>
                ))}
              </SelectField>
            </div>

            {/* E-Hailing fields */}
            {isEHailing ? (
              <div className="mt-5 rounded-md border bg-muted/20 p-4">
                <p className="mb-4 text-sm font-semibold">E-Hailing details</p>
                <div className="grid gap-4 sm:grid-cols-2">
                  <SelectField
                    id="eHailingPlatform"
                    label="Platform"
                    error={errors.eHailingPlatform}
                    {...register("eHailingPlatform")}
                  >
                    <option value="">Any / Not specified</option>
                    {eHailingPlatforms.map((platform) => (
                      <option key={platform} value={platform}>
                        {platform}
                      </option>
                    ))}
                  </SelectField>
                  <FormField
                    id="rentalAmount"
                    label="Rental amount (ZAR, optional)"
                    min={0}
                    type="number"
                    error={errors.rentalAmount}
                    {...register("rentalAmount", { valueAsNumber: true })}
                  />
                  <div className="sm:col-span-2">
                    <CheckboxRow
                      id="depositRequired"
                      label="Deposit required from worker"
                      {...register("depositRequired")}
                    />
                  </div>
                </div>
              </div>
            ) : null}

            {/* Delivery Bike fields */}
            {isDeliveryBike ? (
              <div className="mt-5 rounded-md border bg-muted/20 p-4">
                <p className="mb-4 text-sm font-semibold">Delivery bike details</p>
                <div className="grid gap-4 sm:grid-cols-2">
                  <SelectField
                    id="eHailingPlatform"
                    label="Platform (optional)"
                    error={errors.eHailingPlatform}
                    {...register("eHailingPlatform")}
                  >
                    <option value="">Any / Not specified</option>
                    {deliveryBikePlatforms.map((platform) => (
                      <option key={platform} value={platform}>
                        {platform}
                      </option>
                    ))}
                  </SelectField>
                  <SelectField
                    id="requiredLicenseCode"
                    label="Required license code"
                    error={errors.requiredLicenseCode}
                    {...register("requiredLicenseCode")}
                  >
                    <option value="">Not specified</option>
                    <option value="A1">A1 — Motorcycle up to 125cc</option>
                    <option value="A">A — Motorcycle (unrestricted)</option>
                  </SelectField>
                  <div className="sm:col-span-2">
                    <CheckboxRow
                      id="pdpRequired"
                      label="PDP (Professional Driving Permit) required"
                      {...register("pdpRequired")}
                    />
                  </div>
                </div>
              </div>
            ) : null}

            {/* Trucking fields */}
            {isTrucking ? (
              <div className="mt-5 rounded-md border bg-muted/20 p-4">
                <p className="mb-4 text-sm font-semibold">Trucking details</p>
                <div className="grid gap-4 sm:grid-cols-2">
                  <SelectField
                    id="truckType"
                    label="Truck type"
                    error={errors.truckType}
                    {...register("truckType")}
                  >
                    <option value="">Select type</option>
                    {truckTypes.map((type) => (
                      <option key={type} value={type}>
                        {type}
                      </option>
                    ))}
                  </SelectField>
                  <FormField
                    id="loadCapacity"
                    label="Load capacity (e.g. 5 ton)"
                    placeholder="1 ton"
                    error={errors.loadCapacity}
                    {...register("loadCapacity")}
                  />
                  <SelectField
                    id="requiredLicenseCode"
                    label="Required driver license"
                    error={errors.requiredLicenseCode}
                    {...register("requiredLicenseCode")}
                  >
                    <option value="">Not specified</option>
                    {driverLicenseCodes.map((code) => (
                      <option key={code} value={code}>
                        {code}
                      </option>
                    ))}
                  </SelectField>
                  <div className="space-y-2 sm:col-span-2">
                    <CheckboxRow
                      id="pdpRequired"
                      label="PDP (Professional Driving Permit) required"
                      {...register("pdpRequired")}
                    />
                    <CheckboxRow
                      id="longDistance"
                      label="Long-distance trips"
                      {...register("longDistance")}
                    />
                  </div>
                </div>
              </div>
            ) : null}

            {/* Document readiness — shown once usage type is selected */}
            {usageType ? (
              <div className="mt-5 rounded-md border bg-muted/20 p-4">
                <p className="mb-1 text-sm font-semibold">Document readiness</p>
                <p className="mb-4 text-xs text-muted-foreground">
                  Tick documents you have ready. This helps workers understand what to expect.
                </p>
                <div className="grid gap-2 sm:grid-cols-2">
                  <CheckboxRow
                    id="hasInsuranceDoc"
                    label="Insurance document"
                    {...register("hasInsuranceDoc")}
                  />
                  <CheckboxRow
                    id="hasLicenseDisk"
                    label="License disk"
                    {...register("hasLicenseDisk")}
                  />
                  <CheckboxRow
                    id="hasRoadworthyCert"
                    label="Roadworthy certificate"
                    {...register("hasRoadworthyCert")}
                  />
                  <CheckboxRow
                    id="hasVehiclePhotos"
                    label="Vehicle photos"
                    {...register("hasVehiclePhotos")}
                  />
                </div>
              </div>
            ) : null}

            <div className="mt-6 flex flex-col-reverse gap-3 border-t pt-5 sm:flex-row sm:justify-end">
              {editingVehicle ? (
                <Button disabled={isSaving} onClick={cancelEdit} type="button" variant="outline">
                  Cancel
                </Button>
              ) : null}
              <Button disabled={isSaving} type="submit">
                {isSaving ? "Saving" : editingVehicle ? "Save changes" : "Register vehicle"}
              </Button>
            </div>
          </form>
        </div>
      </div>
    </DashboardLayout>
  );
}

export default function EmployerVehiclesPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerVehiclesContent />
    </RequireAuth>
  );
}
