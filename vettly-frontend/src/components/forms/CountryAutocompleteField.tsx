import * as React from "react";
import { Search } from "lucide-react";
import type { FieldError } from "react-hook-form";

import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { cn } from "@/lib/utils";

type CountryOption = {
  id: number;
  code: string;
  name: string;
};

type CountryAutocompleteFieldProps = {
  error?: FieldError;
  id: string;
  label: string;
  name: string;
  onBlur: () => void;
  onChange: (value: number) => void;
  options: CountryOption[];
  placeholder?: string;
  value: number;
};

function getCountryLabel(options: CountryOption[], value: number) {
  return options.find((option) => option.id === value)?.name ?? "";
}

export function CountryAutocompleteField({
  error,
  id,
  label,
  name,
  onBlur,
  onChange,
  options,
  placeholder = "Search nationality",
  value
}: CountryAutocompleteFieldProps) {
  const containerRef = React.useRef<HTMLDivElement | null>(null);
  const [isOpen, setIsOpen] = React.useState(false);
  const [query, setQuery] = React.useState("");
  const selectedLabel = getCountryLabel(options, value);
  const inputValue = isOpen ? query : selectedLabel;

  const filteredOptions = React.useMemo(() => {
    const search = inputValue.trim().toLowerCase();

    if (!search) {
      return options.slice(0, 12);
    }

    return options
      .filter((option) => `${option.name} ${option.code}`.toLowerCase().includes(search))
      .slice(0, 12);
  }, [inputValue, options]);

  const selectCountry = (country: CountryOption) => {
    onChange(country.id);
    setQuery(country.name);
    setIsOpen(false);
  };

  return (
    <div className="space-y-2" ref={containerRef}>
      <Label htmlFor={id}>{label}</Label>
      <input name={name} type="hidden" value={Number.isFinite(value) ? value : 0} />
      <div className="relative">
        <Search
          className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground"
          aria-hidden="true"
        />
        <Input
          aria-autocomplete="list"
          aria-expanded={isOpen}
          aria-invalid={Boolean(error)}
          aria-controls={`${id}-options`}
          autoComplete="off"
          className="pl-10"
          id={id}
          onBlur={() => {
            window.setTimeout(() => {
              if (!containerRef.current?.contains(document.activeElement)) {
                setIsOpen(false);
                onBlur();
              }
            }, 0);
          }}
          onChange={(event) => {
            const nextQuery = event.target.value;
            setQuery(nextQuery);
            setIsOpen(true);

            if (selectedLabel && nextQuery !== selectedLabel) {
              onChange(0);
            }
          }}
          onFocus={() => {
            setQuery(selectedLabel);
            setIsOpen(true);
          }}
          placeholder={placeholder}
          role="combobox"
          value={inputValue}
        />

        {isOpen ? (
          <div
            className="absolute z-50 mt-1 max-h-64 w-full overflow-auto rounded-md border bg-background p-1 shadow-lg"
            id={`${id}-options`}
            role="listbox"
          >
            {filteredOptions.length ? (
              filteredOptions.map((option) => (
                <button
                  className={cn(
                    "flex min-h-10 w-full items-center justify-between rounded-md px-3 py-2 text-left text-sm hover:bg-muted",
                    option.id === value && "bg-primary/10 text-primary"
                  )}
                  key={option.id}
                  onMouseDown={(event) => event.preventDefault()}
                  onClick={() => selectCountry(option)}
                  role="option"
                  type="button"
                  aria-selected={option.id === value}
                >
                  <span>{option.name}</span>
                  {option.code ? (
                    <span className="text-xs text-muted-foreground">{option.code}</span>
                  ) : null}
                </button>
              ))
            ) : (
              <div className="px-3 py-2 text-sm text-muted-foreground">No countries found.</div>
            )}
          </div>
        ) : null}
      </div>
      {error?.message ? <p className="text-sm text-destructive">{error.message}</p> : null}
    </div>
  );
}
