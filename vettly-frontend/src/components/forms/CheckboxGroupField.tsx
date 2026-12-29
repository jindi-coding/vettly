import type { FieldError } from "react-hook-form";
import { Label } from "@/components/ui/label";

export interface CheckboxOption<T extends string = string> {
  value: T;
  label: string;
}

interface Props<T extends string = string> {
  label: string;
  options: CheckboxOption<T>[];
  value: T[];
  onChange: (next: T[]) => void;
  error?: FieldError;
  columns?: 2 | 3;
}

export function CheckboxGroupField<T extends string = string>({
  label,
  options,
  value,
  onChange,
  error,
  columns = 2
}: Props<T>) {
  const toggle = (v: T) => {
    if (value.includes(v)) {
      onChange(value.filter((x) => x !== v));
    } else {
      onChange([...value, v]);
    }
  };

  const gridClass = columns === 3 ? "grid-cols-2 sm:grid-cols-3" : "grid-cols-1 sm:grid-cols-2";

  return (
    <div className="space-y-2">
      <Label>{label}</Label>
      <div className={`grid gap-2 ${gridClass}`}>
        {options.map((opt) => {
          const checked = value.includes(opt.value);
          return (
            <label
              key={opt.value}
              className={[
                "flex cursor-pointer items-center gap-2.5 rounded-md border p-2.5 text-sm transition-colors",
                checked
                  ? "border-teal-400 bg-teal-50 text-teal-800"
                  : "border-border hover:bg-muted/30"
              ].join(" ")}
            >
              <input
                type="checkbox"
                className="h-4 w-4 shrink-0 accent-teal-600"
                checked={checked}
                onChange={() => toggle(opt.value)}
              />
              {opt.label}
            </label>
          );
        })}
      </div>
      {error?.message ? <p className="text-sm text-destructive">{error.message}</p> : null}
    </div>
  );
}
