type AttachGooglePlacesAutocompleteOptions = {
  input: HTMLInputElement;
  types?: string[];
  onPlaceSelected: (place: GoogleMapsPlaceResult, fallbackValue: string) => void;
};

const cleanupByInput = new WeakMap<HTMLInputElement, () => void>();

export function attachGooglePlacesAutocomplete({
  input,
  types = ["geocode"],
  onPlaceSelected
}: AttachGooglePlacesAutocompleteOptions) {
  let disposed = false;
  let activeCleanup: (() => void) | undefined;

  cleanupByInput.get(input)?.();

  const dispose = () => {
    disposed = true;
    activeCleanup?.();
    activeCleanup = undefined;
    if (cleanupByInput.get(input) === dispose) {
      cleanupByInput.delete(input);
    }
  };

  cleanupByInput.set(input, dispose);

  const attach = async () => {
    if (window.google?.maps?.importLibrary) {
      await window.google.maps.importLibrary("places");
    }

    if (disposed || cleanupByInput.get(input) !== dispose) {
      return;
    }

    const LegacyAutocomplete = window.google?.maps?.places?.Autocomplete;
    if (!LegacyAutocomplete) {
      return;
    }

    const autocomplete = new LegacyAutocomplete(input, {
      fields: ["address_components", "formatted_address", "geometry", "name"],
      types
    });

    const listener = autocomplete.addListener("place_changed", () => {
      onPlaceSelected(autocomplete.getPlace(), input.value);
    });

    activeCleanup = () => {
      listener.remove();
    };
  };

  void attach();

  return dispose;
}
