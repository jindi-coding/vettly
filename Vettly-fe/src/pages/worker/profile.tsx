import { zodResolver } from "@hookform/resolvers/zod";
import { useRouter } from "next/router";
import { useEffect, useMemo, useRef, useState } from "react";
import type { FormEvent } from "react";
import { Controller, useForm, useWatch } from "react-hook-form";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { CountryAutocompleteField } from "@/components/forms/CountryAutocompleteField";
import { FormField } from "@/components/forms/FormField";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { Label } from "@/components/ui/label";
import { useToast } from "@/components/feedback/ToastProvider";
import {
  useGetCountryLookupsQuery,
  useGetWorkerProfileQuery,
  useSaveWorkerProfileMutation
} from "@/features/workers/api/workersApi";
import { WorkerOnboardingFormShell } from "@/features/workers/components/WorkerOnboardingFormShell";
import {
  createWorkerProfileSchema,
  SOUTH_AFRICA_COUNTRY_CODE,
  SOUTH_AFRICA_COUNTRY_ID,
  type WorkerProfileFormValues
} from "@/features/workers/schemas/worker.schema";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { getVisibleFieldError } from "@/lib/formErrors";

const fallbackCountries = [
  { id: SOUTH_AFRICA_COUNTRY_ID, code: SOUTH_AFRICA_COUNTRY_CODE, name: "South Africa" }
];

export default function WorkerProfilePage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerProfileContent />
    </RequireAuth>
  );
}

function WorkerProfileContent() {
  const router = useRouter();
  const { showToast } = useToast();
  const { data: countryOptions, isError: isCountryLookupError } = useGetCountryLookupsQuery();
  const { data: savedProfile, isLoading: isLoadingSavedProfile } = useGetWorkerProfileQuery();
  const [saveWorkerProfile, { isLoading }] = useSaveWorkerProfileMutation();
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const submitActionRef = useRef<"save" | "continue">("save");
  const countries = countryOptions?.length ? countryOptions : fallbackCountries;
  const southAfricaCountryId = useMemo(
    () =>
      countries.find((country) => country.code?.toUpperCase() === SOUTH_AFRICA_COUNTRY_CODE)?.id ??
      SOUTH_AFRICA_COUNTRY_ID,
    [countries]
  );
  const profileSchema = useMemo(() => createWorkerProfileSchema(), []);
  const defaultValues = useMemo<WorkerProfileFormValues>(
    () => ({
      nationalityId: SOUTH_AFRICA_COUNTRY_ID,
      currentCountryId: SOUTH_AFRICA_COUNTRY_ID,
      workCountryId: SOUTH_AFRICA_COUNTRY_ID,
      hasSouthAfricanId: true,
      firstName: "",
      lastName: "",
      phoneNumber: "",
      identityNumber: "",
      passportNumber: "",
      yearsExperience: 0,
      isAvailable: true
    }),
    []
  );
  const form = useForm<WorkerProfileFormValues>({
    resolver: zodResolver(profileSchema),
    defaultValues,
    mode: "onChange",
    reValidateMode: "onChange"
  });
  const {
    register,
    clearErrors,
    setError,
    setValue,
    formState: { errors, isValid, submitCount, touchedFields }
  } = form;
  const hasSouthAfricanId = useWatch({ control: form.control, name: "hasSouthAfricanId" });
  const fieldError = (field: keyof WorkerProfileFormValues) =>
    getVisibleFieldError(errors, touchedFields, submitCount, field);

  useEffect(() => {
    if (savedProfile) {
      form.reset({
        ...savedProfile,
        nationalityId: savedProfile.nationalityId || southAfricaCountryId,
        currentCountryId: savedProfile.currentCountryId || southAfricaCountryId,
        workCountryId: savedProfile.workCountryId || southAfricaCountryId,
        hasSouthAfricanId: savedProfile.passportNumber ? false : true
      });
      void form.trigger();
    }
  }, [form, savedProfile, southAfricaCountryId]);

  useEffect(() => {
    if (!savedProfile && southAfricaCountryId !== SOUTH_AFRICA_COUNTRY_ID) {
      setValue("nationalityId", southAfricaCountryId, { shouldDirty: false, shouldValidate: true });
      setValue("currentCountryId", southAfricaCountryId, {
        shouldDirty: false,
        shouldValidate: true
      });
      setValue("workCountryId", southAfricaCountryId, { shouldDirty: false, shouldValidate: true });
    }
  }, [savedProfile, setValue, southAfricaCountryId]);

  useEffect(() => {
    if (hasSouthAfricanId) {
      setValue("passportNumber", "", { shouldDirty: true, shouldValidate: true });
      clearErrors("passportNumber");
    } else {
      setValue("identityNumber", "", { shouldDirty: true, shouldValidate: true });
      clearErrors("identityNumber");
    }
  }, [clearErrors, hasSouthAfricanId, setValue]);

  const onSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const formData = new FormData(event.currentTarget);
    const parsedValues = profileSchema.safeParse({
      nationalityId: Number(formData.get("nationalityId")),
      currentCountryId: Number(formData.get("currentCountryId")),
      workCountryId: Number(formData.get("workCountryId")),
      hasSouthAfricanId: String(formData.get("hasSouthAfricanId")) === "true",
      firstName: String(formData.get("firstName") ?? ""),
      lastName: String(formData.get("lastName") ?? ""),
      phoneNumber: String(formData.get("phoneNumber") ?? ""),
      identityNumber: String(formData.get("identityNumber") ?? ""),
      passportNumber: String(formData.get("passportNumber") ?? ""),
      yearsExperience: Number(formData.get("yearsExperience")),
      isAvailable: formData.has("isAvailable")
    });

    clearErrors();

    if (!parsedValues.success) {
      parsedValues.error.errors.forEach((error) => {
        const field = error.path[0];

        if (typeof field === "string") {
          setError(field as keyof WorkerProfileFormValues, {
            type: "manual",
            message: error.message
          });
        }
      });
      return;
    }

    try {
      setApiErrors([]);
      await saveWorkerProfile(parsedValues.data).unwrap();
      showToast({
        title: "Profile saved",
        description: "Your worker profile information has been updated.",
        variant: "success"
      });

      if (submitActionRef.current === "continue") {
        await router.push("/worker/address");
      }
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    } finally {
      submitActionRef.current = "save";
    }
  };

  if (isLoadingSavedProfile) {
    return (
      <DashboardLayout
        title="Profile information"
        description="Save your core worker profile details."
      >
        <LoadingState label="Loading profile" />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Profile information"
      description="Save your core worker profile details."
    >
      <WorkerOnboardingFormShell
        title="Core profile"
        description="These details identify your worker profile and help employers understand your availability."
        errorMessages={apiErrors}
        onSubmit={onSubmit}
        footer={
          <>
            <Button disabled={isLoading} type="submit" variant="outline">
              {isLoading ? "Saving" : "Save"}
            </Button>
            <Button
              disabled={isLoading || !isValid}
              onClick={() => {
                submitActionRef.current = "continue";
              }}
              type="submit"
            >
              {isLoading ? "Saving" : "Save and continue"}
            </Button>
          </>
        }
      >
        <div className="grid gap-4 sm:grid-cols-6">
          <div className="sm:col-span-3">
            <FormField
              id="firstName"
              label="First name"
              error={fieldError("firstName")}
              {...register("firstName")}
            />
          </div>
          <div className="sm:col-span-3">
            <FormField
              id="lastName"
              label="Last name"
              error={fieldError("lastName")}
              {...register("lastName")}
            />
          </div>
          <div className="sm:col-span-3">
            <FormField
              id="phoneNumber"
              label="Phone number"
              error={fieldError("phoneNumber")}
              {...register("phoneNumber")}
            />
          </div>
          <div className="sm:col-span-3">
            <FormField
              id="yearsExperience"
              label="Years experience"
              min={0}
              max={60}
              type="number"
              error={fieldError("yearsExperience")}
              {...register("yearsExperience", { valueAsNumber: true })}
            />
          </div>
          <div className="sm:col-span-6">
            <Controller
              control={form.control}
              name="nationalityId"
              render={({ field }) => (
                <CountryAutocompleteField
                  error={fieldError("nationalityId")}
                  id="nationalityId"
                  label={isCountryLookupError ? "Nationality (fallback list)" : "Nationality"}
                  name={field.name}
                  onBlur={field.onBlur}
                  onChange={field.onChange}
                  options={countries}
                  value={field.value}
                />
              )}
            />
          </div>
          <div className="sm:col-span-3">
            <Controller
              control={form.control}
              name="currentCountryId"
              render={({ field }) => (
                <CountryAutocompleteField
                  error={fieldError("currentCountryId")}
                  id="currentCountryId"
                  label="Current country"
                  name={field.name}
                  onBlur={field.onBlur}
                  onChange={field.onChange}
                  options={countries}
                  value={field.value}
                />
              )}
            />
          </div>
          <div className="sm:col-span-3">
            <Controller
              control={form.control}
              name="workCountryId"
              render={({ field }) => (
                <CountryAutocompleteField
                  error={fieldError("workCountryId")}
                  id="workCountryId"
                  label="Preferred work country"
                  name={field.name}
                  onBlur={field.onBlur}
                  onChange={field.onChange}
                  options={countries}
                  value={field.value}
                />
              )}
            />
          </div>
          <div className="sm:col-span-6">
            <Controller
              control={form.control}
              name="hasSouthAfricanId"
              render={({ field }) => (
                <fieldset className="space-y-2">
                  <legend className="text-sm font-medium leading-none">
                    Do you have a South African ID number?
                  </legend>
                  <div className="grid gap-3 sm:grid-cols-2">
                    {[
                      { label: "Yes", value: true },
                      { label: "No", value: false }
                    ].map((option) => (
                      <Label
                        className="flex min-h-11 cursor-pointer items-center gap-3 rounded-md border border-input bg-background px-3 py-2 text-sm transition-colors focus-within:ring-2 focus-within:ring-ring has-[:checked]:border-primary has-[:checked]:bg-primary/10 has-[:checked]:text-primary"
                        key={option.label}
                      >
                        <input
                          checked={field.value === option.value}
                          className="h-4 w-4 accent-primary"
                          name={field.name}
                          onBlur={field.onBlur}
                          onChange={() => field.onChange(option.value)}
                          type="radio"
                          value={String(option.value)}
                        />
                        {option.label}
                      </Label>
                    ))}
                  </div>
                  {fieldError("hasSouthAfricanId")?.message ? (
                    <p className="text-sm text-destructive">
                      {fieldError("hasSouthAfricanId")?.message}
                    </p>
                  ) : null}
                </fieldset>
              )}
            />
          </div>
          <div className="sm:col-span-6">
            {hasSouthAfricanId ? (
              <FormField
                id="identityNumber"
                label="South African ID number"
                error={fieldError("identityNumber")}
                {...register("identityNumber")}
              />
            ) : (
              <FormField
                id="passportNumber"
                label="Passport number"
                error={fieldError("passportNumber")}
                {...register("passportNumber")}
              />
            )}
          </div>
          <label className="flex items-center gap-3 rounded-md border p-3 text-sm sm:col-span-6">
            <input className="h-4 w-4" type="checkbox" {...register("isAvailable")} />
            Available for work
          </label>
        </div>
      </WorkerOnboardingFormShell>
    </DashboardLayout>
  );
}
