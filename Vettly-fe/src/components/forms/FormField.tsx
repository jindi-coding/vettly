import * as React from "react";
import type { FieldError } from "react-hook-form";

import { Input, type InputProps } from "@/components/ui/input";
import { Label } from "@/components/ui/label";

type FormFieldProps = InputProps & {
  label: string;
  error?: FieldError;
};

export const FormField = React.forwardRef<HTMLInputElement, FormFieldProps>(function FormField(
  { id, label, error, ...inputProps },
  ref
) {
  return (
    <div className="space-y-2">
      <Label htmlFor={id}>{label}</Label>
      <Input ref={ref} aria-invalid={Boolean(error)} id={id} {...inputProps} />
      {error?.message ? <p className="text-sm text-destructive">{error.message}</p> : null}
    </div>
  );
});
FormField.displayName = "FormField";
