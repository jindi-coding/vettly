import * as React from "react";
import type { FieldError } from "react-hook-form";

import { Label } from "@/components/ui/label";
import { Select, type SelectProps } from "@/components/ui/select";

type SelectFieldProps = SelectProps & {
  label: string;
  error?: FieldError;
};

export const SelectField = React.forwardRef<HTMLSelectElement, SelectFieldProps>(
  function SelectField({ id, label, error, children, ...selectProps }, ref) {
    return (
      <div className="space-y-2">
        <Label htmlFor={id}>{label}</Label>
        <Select ref={ref} aria-invalid={Boolean(error)} id={id} {...selectProps}>
          {children}
        </Select>
        {error?.message ? <p className="text-sm text-destructive">{error.message}</p> : null}
      </div>
    );
  }
);
SelectField.displayName = "SelectField";
