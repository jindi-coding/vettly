import { zodResolver } from "@hookform/resolvers/zod";
import { useRouter } from "next/router";
import { type FormEventHandler, useCallback, useEffect, useMemo, useRef, useState } from "react";
import { useForm, useWatch } from "react-hook-form";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { AddressAutocompleteInput } from "@/components/forms/AddressAutocompleteInput";
import { FormField } from "@/components/forms/FormField";
import { SelectField } from "@/components/forms/SelectField";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { Label } from "@/components/ui/label";
import { useToast } from "@/components/feedback/ToastProvider";
import { env } from "@/config/env";
import {
  useGetWorkerAddressQuery,
  useSaveWorkerAddressMutation
} from "@/features/workers/api/workersApi";
import { WorkerOnboardingFormShell } from "@/features/workers/components/WorkerOnboardingFormShell";
import {
  workerAddressSchema,
  type WorkerAddressFormValues
} from "@/features/workers/schemas/worker.schema";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { getVisibleFieldError } from "@/lib/formErrors";
import { cn } from "@/lib/utils";

const addressTypes = [
  { value: 0, label: "Home" },
  { value: 1, label: "Work" },
  { value: 2, label: "Business" },
  { value: 3, label: "Service area" }
];

function getAddressPart(place: GoogleMapsPlaceResult, types: string[]) {
  return (
    place.address_components?.find((component) =>
      types.some((type) => component.types.includes(type))
    )?.long_name ?? ""
  );
}

type AddressMapProps = {
  disabled?: boolean;
  isConfigured: boolean;
  isReady: boolean;
  latitude: number;
  longitude: number;
  onPinChange: (position: GoogleMapsLatLngLiteral) => void;
};

function hasUsableCoordinates(latitude: number, longitude: number) {
  return (
    Number.isFinite(latitude) && Number.isFinite(longitude) && !(latitude === 0 && longitude === 0)
  );
}

function AddressMap({
  disabled,
  isConfigured,
  isReady,
  latitude,
  longitude,
  onPinChange
}: AddressMapProps) {
  const mapElementRef = useRef<HTMLDivElement | null>(null);
  const mapRef = useRef<GoogleMapsMap | null>(null);
  const markerRef = useRef<GoogleMapsMarker | null>(null);
  const dragListenerRef = useRef<GoogleMapsEventListener | null>(null);
  const position = useMemo<GoogleMapsLatLngLiteral | null>(() => {
    if (!hasUsableCoordinates(latitude, longitude)) {
      return null;
    }

    return { lat: latitude, lng: longitude };
  }, [latitude, longitude]);

  useEffect(() => {
    if (
      !isConfigured ||
      !isReady ||
      !position ||
      !mapElementRef.current ||
      !window.google?.maps?.Map ||
      !window.google.maps.Marker
    ) {
      return;
    }

    if (!mapRef.current) {
      mapRef.current = new window.google.maps.Map(mapElementRef.current, {
        center: position,
        clickableIcons: false,
        fullscreenControl: false,
        mapTypeControl: false,
        streetViewControl: false,
        zoom: 16
      });
    } else {
      mapRef.current.setCenter(position);
    }

    if (!markerRef.current) {
      markerRef.current = new window.google.maps.Marker({
        draggable: !disabled,
        map: mapRef.current,
        position,
        title: "Selected worker address"
      });
      dragListenerRef.current = markerRef.current.addListener("dragend", (event) => {
        const nextLatitude = event.latLng?.lat();
        const nextLongitude = event.latLng?.lng();

        if (typeof nextLatitude === "number" && typeof nextLongitude === "number") {
          onPinChange({ lat: nextLatitude, lng: nextLongitude });
        }
      });
    } else {
      markerRef.current.setPosition(position);
    }
  }, [disabled, isConfigured, isReady, onPinChange, position]);

  useEffect(() => {
    return () => {
      dragListenerRef.current?.remove();
      markerRef.current?.setMap(null);
      markerRef.current = null;
      mapRef.current = null;
    };
  }, []);

  if (!isConfigured) {
    return null;
  }

  return (
    <div className="space-y-2 sm:col-span-2">
      <Label>Pin location</Label>
      <div
        className={cn(
          "relative h-72 overflow-hidden rounded-md border bg-muted",
          !position || !isReady
            ? "flex items-center justify-center p-4 text-center text-sm text-muted-foreground"
            : ""
        )}
      >
        {position && isReady ? (
          <div
            aria-label="Adjust worker address pin"
            className="h-full w-full"
            ref={mapElementRef}
          />
        ) : (
          <p>{isReady ? "Choose an address to place the map pin." : "Loading map."}</p>
        )}
      </div>
      {position && isReady ? (
        <p className="text-xs text-muted-foreground">Drag the pin to adjust the saved location.</p>
      ) : null}
    </div>
  );
}

export default function WorkerAddressPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerAddressContent />
    </RequireAuth>
  );
}

function WorkerAddressContent() {
  const router = useRouter();
  const { showToast } = useToast();
  const { data: savedAddress, isLoading: isLoadingSavedAddress } = useGetWorkerAddressQuery();
  const [saveWorkerAddress, { isLoading }] = useSaveWorkerAddressMutation();
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [mapsReady, setMapsReady] = useState(false);
  const submitActionRef = useRef<"save" | "continue">("save");
  const defaultValues = useMemo<WorkerAddressFormValues>(
    () => ({
      latitude: 0,
      longitude: 0,
      location: "",
      city: "",
      province: "",
      addressType: 0
    }),
    []
  );
  const form = useForm<WorkerAddressFormValues>({
    resolver: zodResolver(workerAddressSchema),
    defaultValues,
    mode: "onChange",
    reValidateMode: "onChange"
  });
  const {
    register,
    clearErrors,
    handleSubmit,
    setValue,
    control,
    formState: { errors, isValid, submitCount, touchedFields }
  } = form;
  const fieldError = (field: keyof WorkerAddressFormValues) =>
    getVisibleFieldError(errors, touchedFields, submitCount, field);
  const locationRegistration = register("location", {
    onChange: () => {
      clearErrors("location");
      setApiErrors([]);
    }
  });
  const googleMapsApiKey = env.NEXT_PUBLIC_GOOGLE_MAPS_API_KEY.trim();
  const isMapsConfigured = googleMapsApiKey.length > 0;
  const [selectedLatitude, selectedLongitude] = useWatch({
    control,
    name: ["latitude", "longitude"]
  });

  useEffect(() => {
    if (savedAddress) {
      form.reset(savedAddress);
      void form.trigger();
    }
  }, [form, savedAddress]);

  const applyGoogleAddress = useCallback(
    (place: GoogleMapsPlaceResult, fallbackLocation?: string) => {
      const latitude = place.geometry?.location?.lat();
      const longitude = place.geometry?.location?.lng();
      const location = place.formatted_address ?? place.name ?? fallbackLocation ?? "";
      const city =
        getAddressPart(place, ["locality", "postal_town"]) ||
        getAddressPart(place, ["sublocality", "sublocality_level_1", "neighborhood"]) ||
        getAddressPart(place, ["administrative_area_level_2"]);
      const province = getAddressPart(place, ["administrative_area_level_1"]);

      if (location) {
        setValue("location", location, {
          shouldDirty: true,
          shouldTouch: true,
          shouldValidate: true
        });
        clearErrors("location");
      }

      setValue("city", city, { shouldDirty: true, shouldTouch: true, shouldValidate: true });
      setValue("province", province, {
        shouldDirty: true,
        shouldTouch: true,
        shouldValidate: true
      });

      if (typeof latitude === "number" && Number.isFinite(latitude)) {
        setValue("latitude", latitude, {
          shouldDirty: true,
          shouldTouch: true,
          shouldValidate: true
        });
      }

      if (typeof longitude === "number" && Number.isFinite(longitude)) {
        setValue("longitude", longitude, {
          shouldDirty: true,
          shouldTouch: true,
          shouldValidate: true
        });
      }
    },
    [clearErrors, setValue]
  );

  const geocodeAddress = useCallback(
    (address: string) => {
      if (!address.trim() || !window.google?.maps?.Geocoder) {
        return;
      }

      const geocoder = new window.google.maps.Geocoder();

      geocoder.geocode({ address }, (results, status) => {
        if (status === "OK" && results?.[0]) {
          applyGoogleAddress(results[0], address);
        }
      });
    },
    [applyGoogleAddress]
  );

  const reverseGeocodeCoordinates = useCallback(
    (position: GoogleMapsLatLngLiteral) => {
      if (!window.google?.maps?.Geocoder) {
        return;
      }

      const geocoder = new window.google.maps.Geocoder();

      geocoder.geocode({ location: position }, (results, status) => {
        if (status === "OK" && results?.[0]) {
          applyGoogleAddress(results[0], results[0].formatted_address);
        }
      });
    },
    [applyGoogleAddress]
  );

  const handlePinChange = useCallback(
    (position: GoogleMapsLatLngLiteral) => {
      setValue("latitude", position.lat, {
        shouldDirty: true,
        shouldTouch: true,
        shouldValidate: true
      });
      setValue("longitude", position.lng, {
        shouldDirty: true,
        shouldTouch: true,
        shouldValidate: true
      });
      reverseGeocodeCoordinates(position);
    },
    [reverseGeocodeCoordinates, setValue]
  );

  const handlePlaceSelected = useCallback(
    (place: GoogleMapsPlaceResult, fallbackLocation: string) => {
      applyGoogleAddress(place, fallbackLocation);

      if (!place.geometry?.location || !place.address_components?.length) {
        geocodeAddress(place.formatted_address ?? place.name ?? fallbackLocation);
      }
    },
    [applyGoogleAddress, geocodeAddress]
  );

  const submitAddress = useCallback(
    async (values: WorkerAddressFormValues) => {
      try {
        setApiErrors([]);
        await saveWorkerAddress(values).unwrap();
        showToast({
          title: "Address saved",
          description: "Your worker address has been updated.",
          variant: "success"
        });

        if (submitActionRef.current === "continue") {
          await router.push("/worker/occupations");
        }
      } catch (error) {
        setApiErrors(getApiErrorMessages(error));
      } finally {
        submitActionRef.current = "save";
      }
    },
    [router, saveWorkerAddress, showToast]
  );

  const onSubmit = useCallback<FormEventHandler<HTMLFormElement>>(
    (event) => {
      void handleSubmit(submitAddress)(event);
    },
    [handleSubmit, submitAddress]
  );

  if (isLoadingSavedAddress) {
    return (
      <DashboardLayout
        title="Worker address"
        description="Add the address or service area connected to your worker profile."
      >
        <LoadingState label="Loading address" />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Worker address"
      description="Add the address or service area connected to your worker profile."
    >
      <WorkerOnboardingFormShell
        title="Address"
        description="Search for an address with Google, then confirm the location details before saving."
        errorMessages={apiErrors}
        onSubmit={onSubmit}
        footer={
          <>
            <Button disabled={isLoading} type="submit" variant="outline">
              {isLoading ? "Saving" : "Save"}
            </Button>
            <Button
              disabled={isLoading || !isValid}
              onClick={() => {
                submitActionRef.current = "continue";
              }}
              type="submit"
            >
              {isLoading ? "Saving" : "Save and continue"}
            </Button>
          </>
        }
      >
        <div className="grid gap-4 sm:grid-cols-2">
          <div className="space-y-2 sm:col-span-2">
            <Label htmlFor="location">Location</Label>
            <AddressAutocompleteInput
              aria-invalid={Boolean(errors.location)}
              autoComplete="street-address"
              id="location"
              placeholder={isMapsConfigured ? "Search for an address" : "Enter your address"}
              {...locationRegistration}
              onMapsReadyChange={setMapsReady}
              onPlaceSelected={handlePlaceSelected}
              onBlur={(event) => {
                locationRegistration.onBlur(event);

                if (mapsReady) {
                  geocodeAddress(event.currentTarget.value);
                }
              }}
              ref={(element) => {
                locationRegistration.ref(element);
              }}
            />
            {fieldError("location")?.message ? (
              <p className="text-sm text-destructive">{fieldError("location")?.message}</p>
            ) : null}
            {isMapsConfigured ? (
              <p className="text-xs text-muted-foreground">
                {mapsReady
                  ? "Choose a Google result to fill the location details."
                  : "Loading Google location search."}
              </p>
            ) : (
              <p className="text-xs text-muted-foreground">
                Google location search is not configured. You can still enter the address manually.
              </p>
            )}
          </div>
          <AddressMap
            disabled={isLoading}
            isConfigured={isMapsConfigured}
            isReady={mapsReady}
            latitude={selectedLatitude}
            longitude={selectedLongitude}
            onPinChange={handlePinChange}
          />
          <SelectField
            id="addressType"
            label="Address type"
            error={fieldError("addressType")}
            {...register("addressType")}
          >
            {addressTypes.map((addressType) => (
              <option key={addressType.value} value={addressType.value}>
                {addressType.label}
              </option>
            ))}
          </SelectField>
          <FormField id="city" label="City" error={fieldError("city")} {...register("city")} />
          <FormField
            id="province"
            label="Province"
            error={fieldError("province")}
            {...register("province")}
          />
          <input type="hidden" {...register("latitude", { valueAsNumber: true })} />
          <input type="hidden" {...register("longitude", { valueAsNumber: true })} />
        </div>
      </WorkerOnboardingFormShell>
    </DashboardLayout>
  );
}
