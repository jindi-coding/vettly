import { useState } from "react";
import { AlertCircle, CheckCircle2, ChevronDown, ChevronUp } from "lucide-react";

import { useToast } from "@/components/feedback/ToastProvider";
import { Button } from "@/components/ui/button";
import { useSaveGeneralCapabilityProfileMutation } from "@/features/workers/api/technicalCapabilityApi";
import {
  getGeneralCapabilityFields,
  toOccupationSlug,
  type CapabilityField
} from "@/features/workers/config/generalCapabilityConfig";
import type { OccupationCapabilityField } from "@/features/workers/types/worker.types";

type FieldGroup = {
  title: string;
  description: string;
  fields: RenderCapabilityField[];
};

type RenderCapabilityField = CapabilityField & {
  groupName?: string | null;
  displayOrder?: number;
};

const AVAILABILITY_TERMS = [
  "availability",
  "available",
  "shift",
  "weekend",
  "holiday",
  "overnight",
  "night",
  "live-in",
  "live-out",
  "full-time",
  "part-time",
  "flexible"
];

const COMPLIANCE_TERMS = [
  "certified",
  "license",
  "licence",
  "permit",
  "pdp",
  "safety",
  "compliance",
  "trained",
  "first aid",
  "own transport",
  "own vehicle",
  "own equipment",
  "own tools"
];

function apiFieldToCapabilityField(f: OccupationCapabilityField): RenderCapabilityField {
  return {
    key: f.fieldKey,
    label: f.label,
    type: f.fieldType as CapabilityField["type"],
    options: f.options ?? undefined,
    groupName: f.groupName,
    displayOrder: f.displayOrder
  };
}

function fieldMatches(field: CapabilityField, terms: string[]) {
  const text = `${field.key} ${field.label}`.toLowerCase();
  return terms.some((term) => text.includes(term));
}

function groupCapabilityFields(fields: RenderCapabilityField[]): FieldGroup[] {
  const apiGroups = fields.filter((field) => field.groupName);

  if (apiGroups.length > 0) {
    const groups = new Map<string, RenderCapabilityField[]>();
    for (const field of fields) {
      const title = field.groupName ?? "Other details";
      groups.set(title, [...(groups.get(title) ?? []), field]);
    }

    return Array.from(groups.entries()).map(([title, groupFields]) => ({
      title,
      description: "Complete the details that match your experience.",
      fields: groupFields
    }));
  }

  const keyDetails: RenderCapabilityField[] = [];
  const specialisations: RenderCapabilityField[] = [];
  const skills: RenderCapabilityField[] = [];
  const availability: RenderCapabilityField[] = [];
  const compliance: RenderCapabilityField[] = [];

  for (const field of fields) {
    if (field.type === "number" || field.type === "select") {
      keyDetails.push(field);
    } else if (field.type === "multiselect") {
      specialisations.push(field);
    } else if (fieldMatches(field, AVAILABILITY_TERMS)) {
      availability.push(field);
    } else if (fieldMatches(field, COMPLIANCE_TERMS)) {
      compliance.push(field);
    } else {
      skills.push(field);
    }
  }

  return [
    {
      title: "Key details",
      description: "Experience, licences, and required profile details.",
      fields: keyDetails
    },
    {
      title: "Specialisations",
      description: "Choose the areas, environments, or service types you cover.",
      fields: specialisations
    },
    {
      title: "Skills and experience",
      description: "Select the practical work you can confidently do.",
      fields: skills
    },
    {
      title: "Availability",
      description: "Let employers know when and how you can work.",
      fields: availability
    },
    {
      title: "Equipment and compliance",
      description: "Tools, transport, training, and safety-related details.",
      fields: compliance
    }
  ].filter((group) => group.fields.length > 0);
}

function isFieldComplete(field: CapabilityField, value: unknown) {
  if (field.type === "checkbox") return value === true;
  if (field.type === "multiselect") return Array.isArray(value) && value.length > 0;
  if (field.type === "number") return Number(value) > 0;
  return Boolean(String(value ?? ""));
}

interface Props {
  occupationName: string;
  savedData?: Record<string, unknown>;
  selectedLicenseType?: string;
  selectedPdpValid?: boolean;
  onLicenseTypeSaved?: (licenseType: string) => void;
  onPdpValidSaved?: () => void;
  /** API-driven fields. When provided, the static generalCapabilityConfig is not used. */
  apiFields?: OccupationCapabilityField[];
}

function CheckboxField({
  field,
  value,
  onChange,
  disabled,
  helperText
}: {
  field: CapabilityField;
  value: boolean;
  onChange: (v: boolean) => void;
  disabled?: boolean;
  helperText?: string;
}) {
  return (
    <div className="space-y-1">
      <label className="flex min-h-11 cursor-pointer items-start gap-3 rounded-md border border-border/70 bg-background px-3 py-2.5 text-sm transition-colors hover:border-primary/40 hover:bg-muted/30">
        <input
          type="checkbox"
          checked={value}
          disabled={disabled}
          onChange={(e) => onChange(e.target.checked)}
          className="mt-0.5 h-4 w-4 shrink-0 rounded border-input accent-primary disabled:cursor-not-allowed disabled:opacity-70"
        />
        <span className="leading-5">{field.label}</span>
      </label>
      {helperText ? <p className="pl-8 text-xs text-muted-foreground">{helperText}</p> : null}
    </div>
  );
}

function SelectField({
  field,
  value,
  onChange,
  disabled,
  helperText,
  options
}: {
  field: CapabilityField;
  value: string;
  onChange: (v: string) => void;
  disabled?: boolean;
  helperText?: string;
  options?: string[];
}) {
  return (
    <div className="space-y-1">
      <label className="text-sm font-medium text-muted-foreground">{field.label}</label>
      <select
        value={value}
        onChange={(e) => onChange(e.target.value)}
        disabled={disabled}
        className="h-11 w-full rounded-md border border-input bg-background px-3 text-sm"
      >
        <option value="">Select...</option>
        {(options ?? field.options)?.map((opt) => (
          <option key={opt} value={opt}>
            {opt}
          </option>
        ))}
      </select>
      {helperText ? <p className="text-xs text-muted-foreground">{helperText}</p> : null}
    </div>
  );
}

function MultiSelectField({
  field,
  value,
  onChange
}: {
  field: CapabilityField;
  value: string[];
  onChange: (v: string[]) => void;
}) {
  const toggle = (opt: string) => {
    onChange(value.includes(opt) ? value.filter((v) => v !== opt) : [...value, opt]);
  };

  return (
    <div className="space-y-2">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <p className="text-sm font-medium text-muted-foreground">{field.label}</p>
        {value.length > 0 ? (
          <span className="text-xs font-medium text-primary">{value.length} selected</span>
        ) : null}
      </div>
      <div className="flex flex-wrap gap-2">
        {field.options?.map((opt) => (
          <button
            key={opt}
            type="button"
            onClick={() => toggle(opt)}
            className={[
              "min-h-10 rounded-full border px-3 py-2 text-xs transition-colors",
              value.includes(opt)
                ? "border-primary bg-primary/10 text-primary"
                : "border-muted bg-muted/30 text-muted-foreground hover:border-primary/40"
            ].join(" ")}
          >
            {opt}
          </button>
        ))}
      </div>
    </div>
  );
}

function NumberField({
  field,
  value,
  onChange
}: {
  field: CapabilityField;
  value: number;
  onChange: (v: number) => void;
}) {
  return (
    <div className="space-y-1">
      <label className="text-sm font-medium text-muted-foreground">{field.label}</label>
      <input
        type="number"
        min={0}
        max={60}
        value={value || ""}
        onChange={(e) => onChange(Number(e.target.value))}
        className="h-11 w-full rounded-md border border-input bg-background px-3 text-sm"
      />
    </div>
  );
}

export function GeneralCapabilitySection({
  occupationName,
  savedData,
  selectedLicenseType,
  selectedPdpValid,
  onLicenseTypeSaved,
  onPdpValidSaved,
  apiFields
}: Props) {
  const { showToast } = useToast();
  const [isOpen, setIsOpen] = useState(!savedData || Object.keys(savedData).length === 0);
  const [saveProfile, { isLoading: isSaving }] = useSaveGeneralCapabilityProfileMutation();

  const fields: RenderCapabilityField[] =
    apiFields && apiFields.length > 0
      ? apiFields.map(apiFieldToCapabilityField)
      : getGeneralCapabilityFields(occupationName);
  const slug = toOccupationSlug(occupationName);
  const licenseField = fields.find((field) => field.key === "licenseType");

  const buildInitialState = (): Record<string, unknown> => {
    const state: Record<string, unknown> = {};
    for (const field of fields) {
      const savedValue =
        (savedData ?? {})[field.key] ??
        (field.key === "forkliftLicenseValid"
          ? (savedData ?? {}).forkifliftLicenseValid
          : undefined);
      if (field.type === "checkbox") state[field.key] = Boolean(savedValue);
      else if (field.type === "multiselect") {
        state[field.key] = Array.isArray(savedValue) ? savedValue : [];
      } else if (field.type === "number") {
        state[field.key] = Number(savedValue ?? 0);
      } else {
        state[field.key] = String(savedValue ?? "");
      }
    }
    return state;
  };

  const [formState, setFormState] = useState<Record<string, unknown>>(buildInitialState);

  const set = (key: string, value: unknown) => setFormState((prev) => ({ ...prev, [key]: value }));

  const fieldGroups = groupCapabilityFields(fields);
  const completedCount = fields.filter((field) =>
    isFieldComplete(field, formState[field.key])
  ).length;
  const totalCount = fields.length;
  const selectedCount = fields.filter((field) => {
    if (field.type === "checkbox") return formState[field.key] === true;
    if (field.type === "multiselect") {
      return Array.isArray(formState[field.key]) && (formState[field.key] as string[]).length > 0;
    }
    return false;
  }).length;

  const handleSave = async () => {
    try {
      const dataToSave = {
        ...formState,
        ...(selectedLicenseType && licenseField?.options?.includes(selectedLicenseType)
          ? { licenseType: selectedLicenseType }
          : {}),
        ...(selectedPdpValid ? { pdpValid: true } : {})
      };

      await saveProfile({ slug, data: dataToSave }).unwrap();
      const licenseType = String(dataToSave.licenseType ?? "");
      if (licenseType) {
        onLicenseTypeSaved?.(licenseType);
      }
      if (dataToSave.pdpValid === true) {
        onPdpValidSaved?.();
      }
      showToast({
        title: "Profile saved",
        description: `${occupationName} profile updated.`,
        variant: "success"
      });
      setIsOpen(false);
    } catch {
      showToast({ title: "Failed to save", description: "Please try again.", variant: "error" });
    }
  };

  const isSaved = savedData && Object.keys(savedData).length > 0;
  const completionLabel = `${completedCount}/${totalCount} fields`;

  const renderField = (field: CapabilityField) => {
    if (field.type === "checkbox") {
      const isSharedPdpField = field.key === "pdpValid" && selectedPdpValid;
      return (
        <CheckboxField
          key={field.key}
          field={field}
          value={isSharedPdpField ? true : Boolean(formState[field.key])}
          onChange={(v) => set(field.key, v)}
          disabled={isSharedPdpField}
          helperText={
            isSharedPdpField
              ? "PDP valid is already captured and shared across driving profiles."
              : undefined
          }
        />
      );
    }

    if (field.type === "select") {
      const currentValue = String(formState[field.key] ?? "");
      const isLicenseField = field.key === "licenseType";
      const isLicenseLocked = isLicenseField && Boolean(selectedLicenseType);
      const lockedLicenseType = selectedLicenseType ?? "";
      const lockedLicenseAvailable = Boolean(
        selectedLicenseType && field.options?.includes(selectedLicenseType)
      );
      const licenseLockedToDifferentCode = isLicenseLocked && !lockedLicenseAvailable;
      const selectOptions = isLicenseLocked ? [lockedLicenseType] : field.options;

      return (
        <SelectField
          key={field.key}
          field={field}
          value={isLicenseLocked ? lockedLicenseType : currentValue}
          onChange={(v) => set(field.key, v)}
          options={selectOptions}
          disabled={licenseLockedToDifferentCode}
          helperText={
            licenseLockedToDifferentCode
              ? `Your saved license type is ${selectedLicenseType}. This profile requires a different license type.`
              : isLicenseLocked
                ? `License type locked to ${selectedLicenseType}.`
                : undefined
          }
        />
      );
    }

    if (field.type === "multiselect") {
      return (
        <div key={field.key} className="sm:col-span-2">
          <MultiSelectField
            field={field}
            value={Array.isArray(formState[field.key]) ? (formState[field.key] as string[]) : []}
            onChange={(v) => set(field.key, v)}
          />
        </div>
      );
    }

    if (field.type === "number") {
      return (
        <NumberField
          key={field.key}
          field={field}
          value={Number(formState[field.key] ?? 0)}
          onChange={(v) => set(field.key, v)}
        />
      );
    }

    return null;
  };

  return (
    <div className="overflow-hidden rounded-lg border bg-card shadow-sm">
      <button
        type="button"
        className="flex min-h-16 w-full items-center justify-between gap-4 px-5 py-4 text-left transition-colors hover:bg-muted/30"
        onClick={() => setIsOpen((v) => !v)}
        aria-expanded={isOpen}
      >
        <div className="min-w-0">
          <div className="flex flex-wrap items-center gap-2">
            <h3 className="text-sm font-semibold">{occupationName}</h3>
            {isSaved ? (
              <span className="inline-flex items-center gap-1 rounded-md border border-teal-200 bg-teal-50 px-2 py-0.5 text-xs text-teal-700">
                <CheckCircle2 className="h-3.5 w-3.5" aria-hidden="true" />
                Saved
              </span>
            ) : (
              <span className="inline-flex items-center gap-1 rounded-md border border-amber-200 bg-amber-50 px-2 py-0.5 text-xs text-amber-700">
                <AlertCircle className="h-3.5 w-3.5" aria-hidden="true" />
                Incomplete
              </span>
            )}
          </div>
          <p className="mt-1 text-xs text-muted-foreground">
            {isSaved ? "Profile saved - expand to update" : "Profile not yet completed"}
          </p>
        </div>
        <div className="flex shrink-0 items-center gap-3">
          <span className="hidden rounded-md border bg-background px-2.5 py-1 text-xs text-muted-foreground sm:inline-flex">
            {completionLabel}
          </span>
          {isOpen ? (
            <ChevronUp className="h-4 w-4 text-muted-foreground" aria-hidden="true" />
          ) : (
            <ChevronDown className="h-4 w-4 text-muted-foreground" aria-hidden="true" />
          )}
        </div>
      </button>

      {isOpen ? (
        <div className="border-t bg-muted/10 px-5 py-5">
          <div className="mb-5 grid gap-3 rounded-md border bg-background p-3 text-sm sm:grid-cols-3">
            <div>
              <p className="text-xs text-muted-foreground">Progress</p>
              <p className="mt-0.5 font-semibold">{completionLabel}</p>
            </div>
            <div>
              <p className="text-xs text-muted-foreground">Selections</p>
              <p className="mt-0.5 font-semibold">{selectedCount} selected</p>
            </div>
            <div>
              <p className="text-xs text-muted-foreground">Status</p>
              <p className="mt-0.5 font-semibold">{isSaved ? "Saved" : "Needs saving"}</p>
            </div>
          </div>

          <div className="space-y-5">
            {fieldGroups.map((group) => (
              <section key={group.title} className="space-y-3">
                <div>
                  <div className="flex flex-wrap items-center justify-between gap-2">
                    <h4 className="text-sm font-semibold">{group.title}</h4>
                    <span className="text-xs text-muted-foreground">
                      {
                        group.fields.filter((field) => isFieldComplete(field, formState[field.key]))
                          .length
                      }
                      /{group.fields.length}
                    </span>
                  </div>
                  <p className="mt-0.5 text-xs text-muted-foreground">{group.description}</p>
                </div>

                <div
                  className={
                    group.fields.every((field) => field.type === "checkbox")
                      ? "grid gap-2 sm:grid-cols-2"
                      : "grid gap-4 sm:grid-cols-2"
                  }
                >
                  {group.fields.map((field) => {
                    const renderedField = renderField(field);
                    const shouldSpanFullRow =
                      field.type !== "checkbox" &&
                      group.fields.some((groupField) => groupField.type === "checkbox");

                    if (!renderedField) return null;

                    return shouldSpanFullRow ? (
                      <div key={field.key} className="sm:col-span-2">
                        {renderedField}
                      </div>
                    ) : (
                      renderedField
                    );
                  })}
                </div>
              </section>
            ))}
          </div>

          <div className="mt-6 flex justify-end">
            <Button type="button" onClick={() => void handleSave()} disabled={isSaving} size="sm">
              {isSaving ? "Saving..." : "Save profile"}
            </Button>
          </div>
        </div>
      ) : null}
    </div>
  );
}
