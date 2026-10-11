import Script from "next/script";
import * as React from "react";
import { Search } from "lucide-react";

import { env } from "@/config/env";
import { Input, type InputProps } from "@/components/ui/input";
import { cn } from "@/lib/utils";

type AddressAutocompleteInputProps = Omit<InputProps, "ref"> & {
  googlePlaceholder?: string;
  onMapsReadyChange?: (isReady: boolean) => void;
  onPlaceSelected: (place: GoogleMapsPlaceResult, fallbackValue: string) => void;
};

function setRef<T>(ref: React.ForwardedRef<T>, value: T | null) {
  if (typeof ref === "function") {
    ref(value);
    return;
  }

  if (ref) {
    ref.current = value;
  }
}

export const AddressAutocompleteInput = React.forwardRef<
  HTMLInputElement,
  AddressAutocompleteInputProps
>(
  (
    {
      googlePlaceholder = "Search for an address",
      onBlur,
      onChange,
      onMapsReadyChange,
      onPlaceSelected,
      placeholder,
      className,
      ...props
    },
    forwardedRef
  ) => {
    const attributionRef = React.useRef<HTMLDivElement | null>(null);
    const inputRef = React.useRef<HTMLInputElement | null>(null);
    const autocompleteServiceRef = React.useRef<GoogleMapsAutocompleteService | null>(null);
    const placesServiceRef = React.useRef<GoogleMapsPlacesService | null>(null);
    const googleMapsApiKey = env.NEXT_PUBLIC_GOOGLE_MAPS_API_KEY.trim();
    const isMapsConfigured = googleMapsApiKey.length > 0;
    const [mapsReady, setMapsReady] = React.useState(false);
    const [isOpen, setIsOpen] = React.useState(false);
    const [predictions, setPredictions] = React.useState<GoogleMapsAutocompletePrediction[]>([]);

    React.useEffect(() => {
      onMapsReadyChange?.(mapsReady);
    }, [mapsReady, onMapsReadyChange]);

    // Poll for google.maps.importLibrary, then load the places library and
    // attach services. This runs on every mount (first load, refresh, client-side
    // navigation) without depending on Script onLoad/onReady callbacks.
    React.useEffect(() => {
      if (!isMapsConfigured) return;

      let cancelled = false;

      const init = async () => {
        // Wait for the Maps bootstrap script to set up importLibrary
        while (typeof window.google?.maps?.importLibrary !== "function") {
          if (cancelled) return;
          await new Promise<void>((resolve) => setTimeout(resolve, 50));
        }

        if (cancelled) return;

        const lib = (await window.google.maps.importLibrary("places")) as {
          AutocompleteService?: GoogleMapsAutocompleteServiceConstructor;
          PlacesService?: GoogleMapsPlacesServiceConstructor;
        };

        if (cancelled || !attributionRef.current) return;

        autocompleteServiceRef.current = lib.AutocompleteService
          ? new lib.AutocompleteService()
          : null;
        placesServiceRef.current = lib.PlacesService
          ? new lib.PlacesService(attributionRef.current)
          : null;

        setMapsReady(true);
      };

      void init();

      return () => {
        cancelled = true;
        autocompleteServiceRef.current = null;
        placesServiceRef.current = null;
        setMapsReady(false);
      };
    }, [isMapsConfigured]);

    const fetchPredictions = React.useCallback((value: string) => {
      const service = autocompleteServiceRef.current;
      const input = value.trim();

      if (!service || input.length < 2) {
        setPredictions([]);
        setIsOpen(false);
        return;
      }

      service.getPlacePredictions({ input, types: ["geocode"] }, (results, status) => {
        if (status !== "OK" || !results?.length) {
          setPredictions([]);
          setIsOpen(false);
          return;
        }

        setPredictions(results);
        setIsOpen(true);
      });
    }, []);

    const handleSelectPrediction = React.useCallback(
      (prediction: GoogleMapsAutocompletePrediction) => {
        const fallbackValue = prediction.description;

        if (inputRef.current) {
          inputRef.current.value = fallbackValue;
        }

        setIsOpen(false);
        setPredictions([]);

        const placesService = placesServiceRef.current;

        if (!placesService) {
          onPlaceSelected(
            {
              formatted_address: fallbackValue,
              name: fallbackValue,
              place_id: prediction.place_id
            },
            fallbackValue
          );
          return;
        }

        placesService.getDetails(
          {
            placeId: prediction.place_id,
            fields: ["address_components", "formatted_address", "geometry", "name", "place_id"]
          },
          (place, status) => {
            if (status === "OK" && place) {
              onPlaceSelected(place, fallbackValue);
              return;
            }

            onPlaceSelected(
              {
                formatted_address: fallbackValue,
                name: fallbackValue,
                place_id: prediction.place_id
              },
              fallbackValue
            );
          }
        );
      },
      [onPlaceSelected]
    );

    return (
      <>
        {isMapsConfigured ? (
          <Script
            id="google-maps-places"
            src={`https://maps.googleapis.com/maps/api/js?key=${encodeURIComponent(googleMapsApiKey)}&libraries=places&loading=async`}
          />
        ) : null}
        <div className="relative">
          <Search
            className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground"
            aria-hidden="true"
          />
          <Input
            placeholder={isMapsConfigured ? (placeholder ?? googlePlaceholder) : placeholder}
            {...props}
            className={cn("pl-10", className)}
            onBlur={(event) => {
              onBlur?.(event);
              window.setTimeout(() => setIsOpen(false), 150);
            }}
            onChange={(event) => {
              onChange?.(event);
              fetchPredictions(event.currentTarget.value);
            }}
            onFocus={(event) => {
              props.onFocus?.(event);
              fetchPredictions(event.currentTarget.value);
            }}
            ref={(element) => {
              inputRef.current = element;
              setRef(forwardedRef, element);
            }}
          />
          {isOpen && predictions.length ? (
            <div className="absolute z-50 mt-1 max-h-72 w-full overflow-auto rounded-md border bg-background p-1 shadow-lg">
              {predictions.map((prediction) => (
                <button
                  className="flex min-h-12 w-full flex-col items-start rounded-md px-3 py-2 text-left text-sm hover:bg-muted"
                  key={prediction.place_id}
                  onMouseDown={(event) => event.preventDefault()}
                  onClick={() => handleSelectPrediction(prediction)}
                  type="button"
                >
                  <span className="font-medium">
                    {prediction.structured_formatting?.main_text ?? prediction.description}
                  </span>
                  {prediction.structured_formatting?.secondary_text ? (
                    <span className="text-xs text-muted-foreground">
                      {prediction.structured_formatting.secondary_text}
                    </span>
                  ) : null}
                </button>
              ))}
            </div>
          ) : null}
          <div className="hidden" ref={attributionRef} />
        </div>
      </>
    );
  }
);

AddressAutocompleteInput.displayName = "AddressAutocompleteInput";
