import type { FieldError, FieldErrors, FieldValues, Path } from "react-hook-form";

export function getVisibleFieldError<TValues extends FieldValues>(
  errors: FieldErrors<TValues>,
  touchedFields: Partial<Record<keyof TValues, unknown>>,
  submitCount: number,
  field: Path<TValues>
): FieldError | undefined {
  const fieldKey = field as keyof TValues;
  const error = errors[fieldKey] as FieldError | undefined;

  if (!error) {
    return undefined;
  }

  return touchedFields[fieldKey] || submitCount > 0 ? error : undefined;
}
