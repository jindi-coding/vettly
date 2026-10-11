import * as React from "react";
import type { FieldError } from "react-hook-form";

import { Label } from "@/components/ui/label";
import { Textarea, type TextareaProps } from "@/components/ui/textarea";

type TextareaFieldProps = TextareaProps & {
  label: string;
  error?: FieldError;
};

export const TextareaField = React.forwardRef<HTMLTextAreaElement, TextareaFieldProps>(
  function TextareaField({ id, label, error, ...textareaProps }, ref) {
    return (
      <div className="space-y-2">
        <Label htmlFor={id}>{label}</Label>
        <Textarea ref={ref} aria-invalid={Boolean(error)} id={id} {...textareaProps} />
        {error?.message ? <p className="text-sm text-destructive">{error.message}</p> : null}
      </div>
    );
  }
);
TextareaField.displayName = "TextareaField";
