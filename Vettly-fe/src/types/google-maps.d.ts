export {};

declare global {
  type GoogleMapsLatLng = {
    lat: () => number;
    lng: () => number;
  };

  type GoogleMapsLatLngLiteral = {
    lat: number;
    lng: number;
  };

  type GoogleMapsAddressComponent = {
    long_name: string;
    short_name: string;
    types: string[];
  };

  type GoogleMapsEventListener = {
    remove: () => void;
  };

  type GoogleMapsPlaceResult = {
    address_components?: GoogleMapsAddressComponent[];
    formatted_address?: string;
    name?: string;
    place_id?: string;
    geometry?: {
      location?: GoogleMapsLatLng;
    };
  };

  type GoogleMapsAutocomplete = {
    addListener: (eventName: "place_changed", handler: () => void) => GoogleMapsEventListener;
    getPlace: () => GoogleMapsPlaceResult;
  };

  type GoogleMapsAutocompletePrediction = {
    description: string;
    place_id: string;
    structured_formatting?: {
      main_text?: string;
      secondary_text?: string;
    };
  };

  type GoogleMapsPlacesServiceStatus =
    | "OK"
    | "ZERO_RESULTS"
    | "OVER_QUERY_LIMIT"
    | "REQUEST_DENIED"
    | "INVALID_REQUEST"
    | "UNKNOWN_ERROR"
    | "NOT_FOUND";

  type GoogleMapsAutocompleteService = {
    getPlacePredictions: (
      request: { input: string; types?: string[] },
      callback: (
        predictions: GoogleMapsAutocompletePrediction[] | null,
        status: GoogleMapsPlacesServiceStatus
      ) => void
    ) => void;
  };

  type GoogleMapsAutocompleteServiceConstructor = new () => GoogleMapsAutocompleteService;

  type GoogleMapsPlacesService = {
    getDetails: (
      request: { placeId: string; fields?: string[] },
      callback: (place: GoogleMapsPlaceResult | null, status: GoogleMapsPlacesServiceStatus) => void
    ) => void;
  };

  type GoogleMapsPlacesServiceConstructor = new (
    attrContainer: HTMLDivElement
  ) => GoogleMapsPlacesService;

  type GoogleMapsPlace = {
    displayName?: string;
    formattedAddress?: string;
    location?: GoogleMapsLatLng;
    fetchFields: (request: { fields: string[] }) => Promise<void>;
  };

  type GoogleMapsPlacePrediction = {
    toPlace: () => GoogleMapsPlace;
  };

  type GoogleMapsPlaceAutocompleteSelectEvent = Event & {
    placePrediction?: GoogleMapsPlacePrediction;
  };

  type GoogleMapsPlaceAutocompleteElement = HTMLElement & {
    includedPrimaryTypes?: string[];
    placeholder?: string;
    value?: string;
    addEventListener: (
      eventName: "gmp-select",
      handler: (event: GoogleMapsPlaceAutocompleteSelectEvent) => void
    ) => void;
    removeEventListener: (
      eventName: "gmp-select",
      handler: (event: GoogleMapsPlaceAutocompleteSelectEvent) => void
    ) => void;
  };

  type GoogleMapsPlaceAutocompleteElementConstructor = new (options?: {
    includedPrimaryTypes?: string[];
  }) => GoogleMapsPlaceAutocompleteElement;

  type GoogleMapsAutocompleteConstructor = new (
    input: HTMLInputElement,
    options?: {
      fields?: string[];
      types?: string[];
      componentRestrictions?: {
        country: string | string[];
      };
    }
  ) => GoogleMapsAutocomplete;

  type GoogleMapsGeocoderResult = GoogleMapsPlaceResult;

  type GoogleMapsGeocoderStatus =
    | "OK"
    | "ZERO_RESULTS"
    | "OVER_QUERY_LIMIT"
    | "REQUEST_DENIED"
    | "INVALID_REQUEST"
    | "UNKNOWN_ERROR";

  type GoogleMapsGeocoder = {
    geocode: (
      request: { address?: string; location?: GoogleMapsLatLngLiteral; placeId?: string },
      callback: (
        results: GoogleMapsGeocoderResult[] | null,
        status: GoogleMapsGeocoderStatus
      ) => void
    ) => void;
  };

  type GoogleMapsGeocoderConstructor = new () => GoogleMapsGeocoder;

  type GoogleMapsMap = {
    setCenter: (latLng: GoogleMapsLatLngLiteral) => void;
  };

  type GoogleMapsMapConstructor = new (
    element: HTMLElement,
    options?: {
      center?: GoogleMapsLatLngLiteral;
      clickableIcons?: boolean;
      fullscreenControl?: boolean;
      mapTypeControl?: boolean;
      streetViewControl?: boolean;
      zoom?: number;
    }
  ) => GoogleMapsMap;

  type GoogleMapsMarkerMouseEvent = {
    latLng?: GoogleMapsLatLng;
  };

  type GoogleMapsMarker = {
    addListener: (
      eventName: "dragend",
      handler: (event: GoogleMapsMarkerMouseEvent) => void
    ) => GoogleMapsEventListener;
    setMap: (map: GoogleMapsMap | null) => void;
    setPosition: (latLng: GoogleMapsLatLngLiteral) => void;
  };

  type GoogleMapsMarkerConstructor = new (options?: {
    draggable?: boolean;
    map?: GoogleMapsMap;
    position?: GoogleMapsLatLngLiteral;
    title?: string;
  }) => GoogleMapsMarker;
}
