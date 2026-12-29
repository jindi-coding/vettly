export {};

declare global {
  interface Window {
    google?: {
      accounts: {
        id: {
          initialize: (config: GoogleIdentityInitializeConfig) => void;
          renderButton: (parent: HTMLElement, options: GoogleIdentityButtonOptions) => void;
          cancel: () => void;
        };
      };
      maps?: {
        Geocoder: GoogleMapsGeocoderConstructor;
        Map: GoogleMapsMapConstructor;
        Marker: GoogleMapsMarkerConstructor;
        importLibrary?: (libraryName: string) => Promise<Record<string, unknown>>;
        places?: {
          Autocomplete: GoogleMapsAutocompleteConstructor;
          AutocompleteService?: GoogleMapsAutocompleteServiceConstructor;
          PlacesService?: GoogleMapsPlacesServiceConstructor;
          PlaceAutocompleteElement?: GoogleMapsPlaceAutocompleteElementConstructor;
        };
      };
    };
  }

  type GoogleCredentialResponse = {
    credential?: string;
    select_by?: string;
  };

  type GoogleIdentityInitializeConfig = {
    client_id: string;
    callback: (response: GoogleCredentialResponse) => void;
    auto_select?: boolean;
    cancel_on_tap_outside?: boolean;
  };

  type GoogleIdentityButtonOptions = {
    theme?: "outline" | "filled_blue" | "filled_black";
    size?: "large" | "medium" | "small";
    type?: "standard" | "icon";
    shape?: "rectangular" | "pill" | "circle" | "square";
    text?: "signin_with" | "signup_with" | "continue_with" | "signin";
    width?: string | number;
  };
}
