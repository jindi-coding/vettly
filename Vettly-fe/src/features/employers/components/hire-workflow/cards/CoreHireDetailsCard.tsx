import { useCallback, useState, type ChangeEvent } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";

import { AddressAutocompleteInput } from "@/components/forms/AddressAutocompleteInput";
import { CheckboxGroupField } from "@/components/forms/CheckboxGroupField";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Select } from "@/components/ui/select";
import { FormField } from "@/components/forms/FormField";
import { TextareaField } from "@/components/forms/TextareaField";
import { env } from "@/config/env";
import {
  employerHireRequestSchema,
  type EmployerHireRequestFormValues
} from "@/features/employers/schemas/employer.schema";
import type { UseHireWorkflowReturn } from "@/features/employers/types/hireWorkflow.types";
import { useGetBudgetTypesQuery } from "@/services/api/lookupsApi";

interface Props {
  workflow: UseHireWorkflowReturn;
}

const WORKDAY_OPTIONS = [
  { value: "mon", label: "Mon" },
  { value: "tue", label: "Tue" },
  { value: "wed", label: "Wed" },
  { value: "thu", label: "Thu" },
  { value: "fri", label: "Fri" },
  { value: "sat", label: "Sat" },
  { value: "sun", label: "Sun" }
] as const;

type WorkdayValue = (typeof WORKDAY_OPTIONS)[number]["value"];

const DEFAULT_WORKDAYS: WorkdayValue[] = ["mon", "tue", "wed", "thu", "fri"];

function getInitialWorkdays(duration: string | undefined): WorkdayValue[] {
  if (!duration) {
    return DEFAULT_WORKDAYS;
  }

  const normalized = duration.toLowerCase();
  const explicitDays = WORKDAY_OPTIONS.filter((day) =>
    normalized.includes(day.label.toLowerCase())
  ).map((day) => day.value);

  if (explicitDays.length > 0) {
    return explicitDays;
  }

  const count = Number(normalized.match(/(\d+)\s*(?:days?|shifts?)\s*(?:per|a)?\s*week/)?.[1]);

  if (Number.isInteger(count) && count > 0) {
    return WORKDAY_OPTIONS.slice(0, Math.min(count, WORKDAY_OPTIONS.length)).map(
      (day) => day.value
    );
  }

  return DEFAULT_WORKDAYS;
}

function formatWorkdayDuration(workdays: WorkdayValue[]): string {
  if (workdays.length === 0) {
    return "";
  }

  const labels = WORKDAY_OPTIONS.filter((day) => workdays.includes(day.value)).map(
    (day) => day.label
  );
  const dayLabel = workdays.length === 1 ? "day" : "days";

  return `${workdays.length} ${dayLabel} per week (${labels.join(", ")})`;
}

export function CoreHireDetailsCard({ workflow }: Props) {
  const { draft, saveCore, goNext, isFirst } = workflow;

  const googleMapsApiKey = env.NEXT_PUBLIC_GOOGLE_MAPS_API_KEY.trim();
  const isMapsConfigured = googleMapsApiKey.length > 0;

  const [mapsReady, setMapsReady] = useState(
    () => typeof window !== "undefined" && Boolean(window.google?.maps?.places)
  );
  const [workLocationValue, setWorkLocationValue] = useState(draft?.core?.workLocation ?? "");
  const [selectedWorkdays, setSelectedWorkdays] = useState<WorkdayValue[]>(() =>
    getInitialWorkdays(draft?.core?.duration)
  );
  const [isOpenEnded, setIsOpenEnded] = useState(() => Boolean(draft?.core?.isOpenEnded));
  const [locationError, setLocationError] = useState<string | undefined>();
  const initialDuration = formatWorkdayDuration(selectedWorkdays);

  const { data: budgetTypes = [], isLoading: budgetTypesLoading } = useGetBudgetTypesQuery();

  const {
    register,
    handleSubmit,
    setValue,
    formState: { errors }
  } = useForm<EmployerHireRequestFormValues>({
    resolver: zodResolver(employerHireRequestSchema),
    defaultValues: {
      role: draft?.core?.role ?? "",
      startDate: draft?.core?.startDate ?? "",
      endDate: draft?.core?.endDate ?? "",
      isOpenEnded: draft?.core?.isOpenEnded ?? false,
      duration: initialDuration,
      budgetRate: draft?.core?.budgetRate ?? (undefined as unknown as number),
      budgetTypeId: draft?.core?.budgetTypeId ?? (undefined as unknown as number),
      workLocation: draft?.core?.workLocation ?? "",
      message: draft?.core?.message ?? ""
    }
  });
  const workLocationRegistration = register("workLocation");
  const durationRegistration = register("duration");
  const openEndedRegistration = register("isOpenEnded");

  const handleWorkdaysChange = useCallback(
    (nextWorkdays: WorkdayValue[]) => {
      setSelectedWorkdays(nextWorkdays);
      setValue("duration", formatWorkdayDuration(nextWorkdays), { shouldValidate: true });
    },
    [setValue]
  );

  const handleOpenEndedChange = useCallback(
    (event: ChangeEvent<HTMLInputElement>) => {
      const checked = event.target.checked;
      setIsOpenEnded(checked);
      void openEndedRegistration.onChange(event);
      setValue("isOpenEnded", checked, { shouldValidate: true });

      if (checked) {
        setValue("endDate", "", { shouldValidate: true });
      }
    },
    [openEndedRegistration, setValue]
  );

  const handleWorkLocationSelected = useCallback(
    (place: GoogleMapsPlaceResult, fallbackValue: string) => {
      const formatted = place.formatted_address ?? place.name ?? fallbackValue;

      if (formatted) {
        setWorkLocationValue(formatted);
        setValue("workLocation", formatted, { shouldValidate: true });
        setLocationError(undefined);
      }
    },
    [setValue]
  );

  const onSubmit = handleSubmit((values) => {
    if (!values.workLocation.trim()) {
      setLocationError("Work location is required");
      return;
    }
    saveCore({
      role: values.role,
      budgetRate: values.budgetRate,
      budgetTypeId: values.budgetTypeId,
      startDate: values.startDate,
      endDate: values.isOpenEnded ? undefined : values.endDate || undefined,
      isOpenEnded: values.isOpenEnded,
      duration: values.duration || undefined,
      workLocation: values.workLocation,
      message: values.message
    });
    goNext();
  });

  return (
    <>
      <div className="rounded-lg border bg-card shadow-sm">
        <div className="border-b px-6 py-4">
          <h2 className="font-semibold">Hire Details</h2>
          <p className="mt-0.5 text-sm text-muted-foreground">
            Describe the role, schedule, and budget.
          </p>
        </div>

        <form onSubmit={onSubmit} noValidate>
          <div className="px-6 py-5">
            <div className="grid gap-4 sm:grid-cols-2">
              <FormField
                id="role"
                label="Role / position"
                error={errors.role}
                {...register("role")}
              />

              {/* Budget rate + type as a pair */}
              <div className="space-y-2">
                <Label>Budget / rate (R)</Label>
                <div className="flex gap-2">
                  <Input
                    id="budgetRate"
                    type="number"
                    min={0}
                    step="any"
                    placeholder="e.g. 4000"
                    className="flex-1"
                    aria-invalid={Boolean(errors.budgetRate)}
                    {...register("budgetRate")}
                  />
                  <Select
                    id="budgetTypeId"
                    className="w-36"
                    aria-invalid={Boolean(errors.budgetTypeId)}
                    disabled={budgetTypesLoading}
                    {...register("budgetTypeId")}
                  >
                    <option value="">Type</option>
                    {budgetTypes.map((bt) => (
                      <option key={bt.id} value={bt.id}>
                        {bt.name}
                      </option>
                    ))}
                  </Select>
                </div>
                {errors.budgetRate?.message ? (
                  <p className="text-sm text-destructive">{errors.budgetRate.message}</p>
                ) : null}
                {errors.budgetTypeId?.message ? (
                  <p className="text-sm text-destructive">{errors.budgetTypeId.message}</p>
                ) : null}
              </div>

              <FormField
                id="startDate"
                label="Start date"
                type="date"
                error={errors.startDate}
                {...register("startDate")}
              />
              <div className="space-y-2">
                <FormField
                  id="endDate"
                  label="End date"
                  type="date"
                  disabled={isOpenEnded}
                  error={errors.endDate}
                  {...register("endDate")}
                />
                <label className="flex items-center gap-2 text-sm text-muted-foreground">
                  <input
                    type="checkbox"
                    className="h-4 w-4 shrink-0 accent-teal-600"
                    checked={isOpenEnded}
                    {...openEndedRegistration}
                    onChange={handleOpenEndedChange}
                  />
                  Ongoing or permanent role
                </label>
              </div>

              <div className="sm:col-span-2">
                <CheckboxGroupField<WorkdayValue>
                  label="Work days"
                  options={[...WORKDAY_OPTIONS]}
                  value={selectedWorkdays}
                  onChange={handleWorkdaysChange}
                  error={errors.duration}
                  columns={3}
                />
                <input type="hidden" {...durationRegistration} />
                <p className="mt-2 text-xs text-muted-foreground">
                  Schedule:{" "}
                  {formatWorkdayDuration(selectedWorkdays) || "Select at least one work day"}
                </p>
              </div>

              <div className="space-y-2 sm:col-span-2">
                <Label htmlFor="workLocation">Work location</Label>
                <AddressAutocompleteInput
                  id="workLocation"
                  aria-invalid={Boolean(errors.workLocation ?? locationError)}
                  autoComplete="street-address"
                  placeholder={isMapsConfigured ? "Search for an address" : "Enter work location"}
                  ref={(element) => {
                    workLocationRegistration.ref(element);
                  }}
                  value={workLocationValue}
                  onMapsReadyChange={setMapsReady}
                  onPlaceSelected={handleWorkLocationSelected}
                  onChange={(e) => {
                    setWorkLocationValue(e.target.value);
                    setValue("workLocation", e.target.value, { shouldValidate: false });
                    setLocationError(undefined);
                  }}
                />
                {errors.workLocation?.message || locationError ? (
                  <p className="text-sm text-destructive">
                    {errors.workLocation?.message ?? locationError}
                  </p>
                ) : isMapsConfigured ? (
                  <p className="text-xs text-muted-foreground">
                    {mapsReady
                      ? "Choose a Google result to fill in the location."
                      : "Loading location search."}
                  </p>
                ) : null}
              </div>

              <div className="sm:col-span-2">
                <TextareaField
                  id="message"
                  label="Notes / message"
                  error={errors.message}
                  placeholder="Share the work details, schedule expectations, and any requirements."
                  {...register("message")}
                />
              </div>
            </div>
          </div>

          <div className="flex gap-3 border-t px-6 py-4">
            {!isFirst ? (
              <Button type="button" variant="outline" onClick={workflow.goBack}>
                Back
              </Button>
            ) : null}
            <Button type="submit" className="flex-1">
              Continue
            </Button>
          </div>
        </form>
      </div>
    </>
  );
}
