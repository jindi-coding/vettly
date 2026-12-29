import { type ChangeEvent, useCallback, useEffect, useMemo, useState } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm, useWatch } from "react-hook-form";
import { useRouter } from "next/router";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { AddressAutocompleteInput } from "@/components/forms/AddressAutocompleteInput";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { FormField } from "@/components/forms/FormField";
import { SelectField } from "@/components/forms/SelectField";
import { Label } from "@/components/ui/label";
import { Button } from "@/components/ui/button";
import { env } from "@/config/env";
import {
  useGetEmployerProfileQuery,
  useSaveEmployerProfileMutation
} from "@/features/employers/api/employersApi";
import {
  employerProfileSchema,
  type EmployerProfileFormValues
} from "@/features/employers/schemas/employer.schema";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";

function isNotFoundError(error: unknown) {
  return Boolean(
    error &&
    typeof error === "object" &&
    "status" in error &&
    (error as { status: unknown }).status === 404
  );
}

function EmployerProfileContent() {
  const router = useRouter();
  const { showToast } = useToast();
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  // Lazy-initialise so no useEffect is needed to detect Maps already loaded on mount.
  const [mapsReady, setMapsReady] = useState(
    () => typeof window !== "undefined" && Boolean(window.google?.maps?.places)
  );

  const googleMapsApiKey = env.NEXT_PUBLIC_GOOGLE_MAPS_API_KEY.trim();
  const isMapsConfigured = googleMapsApiKey.length > 0;

  const form = useForm<EmployerProfileFormValues>({
    resolver: zodResolver(employerProfileSchema),
    defaultValues: useMemo<EmployerProfileFormValues>(
      () => ({
        employerType: "Individual",
        firstName: "",
        lastName: "",
        phoneNumber: "",
        email: "",
        address: "",
        hasSouthAfricanId: true,
        identityNumber: "",
        passportNumber: "",
        companyName: "",
        registrationNumber: "",
        taxNumber: "",
        contactPersonName: "",
        companyPhone: "",
        companyEmail: "",
        companyAddress: "",
        directorFirstName: "",
        directorLastName: "",
        directorHasSouthAfricanId: true,
        directorIdentityNumber: "",
        directorPassportNumber: ""
      }),
      []
    ),
    mode: "onChange"
  });

  const {
    register,
    clearErrors,
    reset,
    setValue,
    handleSubmit,
    formState: { errors }
  } = form;

  const selectedType = useWatch({ control: form.control, name: "employerType" }) as
    | "Individual"
    | "Company";
  const hasSouthAfricanId = useWatch({ control: form.control, name: "hasSouthAfricanId" });
  const directorHasSouthAfricanId = useWatch({
    control: form.control,
    name: "directorHasSouthAfricanId"
  });

  const {
    data: profile,
    error,
    isLoading,
    isFetching,
    isError,
    refetch
  } = useGetEmployerProfileQuery();
  const [saveEmployerProfile, { isLoading: isSaving }] = useSaveEmployerProfileMutation();
  const isCreateMode = isNotFoundError(error);

  useEffect(() => {
    if (profile) {
      reset({
        employerType: profile.employerType === "Company" ? "Company" : "Individual",
        firstName: profile.firstName ?? "",
        lastName: profile.lastName ?? "",
        phoneNumber: profile.phoneNumber ?? "",
        email: profile.email ?? "",
        address: profile.address ?? "",
        hasSouthAfricanId: profile.hasSouthAfricanId ?? true,
        identityNumber: profile.identityNumber ?? "",
        passportNumber: profile.passportNumber ?? "",
        companyName: profile.companyName ?? "",
        registrationNumber: profile.registrationNumber ?? "",
        taxNumber: profile.taxNumber ?? "",
        contactPersonName: profile.contactPersonName ?? "",
        companyPhone: profile.companyPhone ?? "",
        companyEmail: profile.companyEmail ?? "",
        companyAddress: profile.companyAddress ?? "",
        directorFirstName: profile.directorFirstName ?? "",
        directorLastName: profile.directorLastName ?? "",
        directorHasSouthAfricanId: profile.directorHasSouthAfricanId ?? true,
        directorIdentityNumber: profile.directorIdentityNumber ?? "",
        directorPassportNumber: profile.directorPassportNumber ?? ""
      });
    }
  }, [profile, reset]);

  const applyAddress = useCallback(
    (place: GoogleMapsPlaceResult, field: "address" | "companyAddress", fallback?: string) => {
      const formatted = place.formatted_address ?? place.name ?? fallback ?? "";
      if (!formatted) return;
      setValue(field, formatted, { shouldDirty: true, shouldTouch: true, shouldValidate: true });
      clearErrors(field);
    },
    [setValue, clearErrors]
  );
  const handleIndividualAddressSelected = useCallback(
    (place: GoogleMapsPlaceResult, fallbackValue: string) => {
      applyAddress(place, "address", fallbackValue);
    },
    [applyAddress]
  );
  const handleCompanyAddressSelected = useCallback(
    (place: GoogleMapsPlaceResult, fallbackValue: string) => {
      applyAddress(place, "companyAddress", fallbackValue);
    },
    [applyAddress]
  );

  const registerField = (field: keyof EmployerProfileFormValues) =>
    register(field, {
      onChange: () => {
        clearErrors(field);
        setApiErrors([]);
      }
    });

  const onSubmit = async (values: EmployerProfileFormValues) => {
    setApiErrors([]);

    try {
      await saveEmployerProfile(values).unwrap();
      showToast({
        title: isCreateMode ? "Employer profile created" : "Employer profile saved",
        description: "Your employer profile has been updated.",
        variant: "success"
      });
      await router.push("/employer/access");
    } catch (error) {
      const messages = getApiErrorMessages(error);
      setApiErrors(messages);
    }
  };

  if (isLoading || isFetching) {
    return (
      <DashboardLayout title="Employer profile" description="Set up your employer hiring details.">
        <LoadingState label="Loading employer profile" />
      </DashboardLayout>
    );
  }

  if (isError && !isCreateMode) {
    return (
      <DashboardLayout title="Employer profile" description="Set up your employer hiring details.">
        <ErrorState
          description="Unable to load your employer profile."
          onRetry={() => void refetch()}
        />
      </DashboardLayout>
    );
  }

  const addressReg = register("address", {
    onChange: () => {
      clearErrors("address");
      setApiErrors([]);
    }
  });

  const companyAddressReg = register("companyAddress", {
    onChange: () => {
      clearErrors("companyAddress");
      setApiErrors([]);
    }
  });

  return (
    <DashboardLayout title="Employer profile" description="Set up your employer hiring details.">
      <form
        className="mx-auto max-w-3xl rounded-md border bg-card p-6 shadow-sm"
        onSubmit={handleSubmit(onSubmit)}
      >
        <div>
          <p className="text-xs font-semibold uppercase tracking-wide text-primary">
            Employer setup
          </p>
          <h1 className="mt-2 text-xl font-semibold">
            {isCreateMode ? "Create your employer profile" : "Edit your employer profile"}
          </h1>
          <p className="mt-1 text-sm text-muted-foreground">
            Tell us whether you are hiring as an individual or a company, then complete the profile
            fields.
          </p>
        </div>

        {apiErrors.length ? (
          <div className="mt-5 rounded-md border border-destructive/30 bg-destructive/10 p-4 text-sm text-destructive">
            <p className="font-medium">Unable to save employer profile</p>
            <ul className="mt-2 list-disc space-y-1 pl-5">
              {apiErrors.map((message) => (
                <li key={message}>{message}</li>
              ))}
            </ul>
          </div>
        ) : null}

        <div className="mt-6 grid gap-4 sm:grid-cols-2">
          <SelectField
            id="employerType"
            label="Employer type"
            error={errors.employerType}
            {...register("employerType", {
              onChange: (e: ChangeEvent<HTMLSelectElement>) => {
                const type = e.target.value as "Individual" | "Company";
                clearErrors();
                setApiErrors([]);
                if (type === "Individual") {
                  form.setValue("companyName", "", { shouldDirty: true });
                  form.setValue("registrationNumber", "", { shouldDirty: true });
                  form.setValue("taxNumber", "", { shouldDirty: true });
                  form.setValue("contactPersonName", "", { shouldDirty: true });
                  form.setValue("companyPhone", "", { shouldDirty: true });
                  form.setValue("companyEmail", "", { shouldDirty: true });
                  form.setValue("companyAddress", "", { shouldDirty: true });
                }
              }
            })}
          >
            <option value="Individual">Individual</option>
            <option value="Company">Company</option>
          </SelectField>
        </div>

        {selectedType === "Individual" ? (
          <section className="mt-6 space-y-4">
            <div className="rounded-md border bg-muted/10 p-4">
              <p className="text-sm font-semibold">Individual employer</p>
              <p className="mt-1 text-sm text-muted-foreground">
                Use this when you are hiring for personal or household needs like a cleaner, driver,
                nanny or helper.
              </p>
            </div>
            <div className="grid gap-4 sm:grid-cols-2">
              <FormField
                id="firstName"
                label="First name"
                error={errors.firstName}
                {...registerField("firstName")}
              />
              <FormField
                id="lastName"
                label="Last name"
                error={errors.lastName}
                {...registerField("lastName")}
              />
              <FormField
                id="phoneNumber"
                label="Phone number"
                error={errors.phoneNumber}
                {...registerField("phoneNumber")}
              />
              <FormField
                id="email"
                label="Email"
                type="email"
                error={errors.email}
                {...registerField("email")}
              />
              <label className="flex items-center gap-3 rounded-md border bg-muted/10 p-3 text-sm sm:col-span-2">
                <input
                  type="checkbox"
                  className="h-4 w-4"
                  {...register("hasSouthAfricanId", {
                    onChange: () => {
                      clearErrors(["identityNumber", "passportNumber"]);
                      setApiErrors([]);
                    }
                  })}
                />
                <span className="font-medium">Do you have a South African ID?</span>
              </label>
              {hasSouthAfricanId ? (
                <FormField
                  id="identityNumber"
                  label="South African ID number"
                  error={errors.identityNumber}
                  inputMode="numeric"
                  maxLength={13}
                  autoComplete="off"
                  {...registerField("identityNumber")}
                />
              ) : (
                <FormField
                  id="passportNumber"
                  label="Passport number"
                  error={errors.passportNumber}
                  autoComplete="off"
                  {...registerField("passportNumber")}
                />
              )}
              <div className="space-y-2 sm:col-span-2">
                <Label htmlFor="address">Address</Label>
                <AddressAutocompleteInput
                  aria-invalid={Boolean(errors.address)}
                  autoComplete="street-address"
                  id="address"
                  placeholder={isMapsConfigured ? "Search for an address" : "Enter your address"}
                  {...addressReg}
                  onMapsReadyChange={setMapsReady}
                  onPlaceSelected={handleIndividualAddressSelected}
                />
                {errors.address?.message ? (
                  <p className="text-sm text-destructive">{errors.address.message}</p>
                ) : null}
                {isMapsConfigured ? (
                  <p className="text-xs text-muted-foreground">
                    {mapsReady
                      ? "Choose a Google result to fill in your address."
                      : "Loading Google location search."}
                  </p>
                ) : null}
              </div>
            </div>
          </section>
        ) : (
          <section className="mt-6 space-y-4">
            <div className="rounded-md border bg-muted/10 p-4">
              <p className="text-sm font-semibold">Company employer</p>
              <p className="mt-1 text-sm text-muted-foreground">
                Use this when you are hiring for your business operations and require a company
                profile.
              </p>
            </div>
            <div className="grid gap-4 sm:grid-cols-2">
              <FormField
                id="companyName"
                label="Company name"
                error={errors.companyName}
                {...registerField("companyName")}
              />
              <FormField
                id="registrationNumber"
                label="Company registration number"
                error={errors.registrationNumber}
                {...registerField("registrationNumber")}
              />
              <FormField
                id="taxNumber"
                label="Tax number (optional)"
                error={errors.taxNumber}
                {...registerField("taxNumber")}
              />
              <FormField
                id="contactPersonName"
                label="Contact person name"
                error={errors.contactPersonName}
                {...registerField("contactPersonName")}
              />
              <FormField
                id="companyPhone"
                label="Company phone number"
                error={errors.companyPhone}
                {...registerField("companyPhone")}
              />
              <FormField
                id="companyEmail"
                label="Company email"
                type="email"
                error={errors.companyEmail}
                {...registerField("companyEmail")}
              />
              <div className="space-y-2 sm:col-span-2">
                <Label htmlFor="companyAddress">Company address</Label>
                <AddressAutocompleteInput
                  aria-invalid={Boolean(errors.companyAddress)}
                  autoComplete="street-address"
                  id="companyAddress"
                  placeholder={isMapsConfigured ? "Search for an address" : "Enter company address"}
                  {...companyAddressReg}
                  googlePlaceholder="Search for a company address"
                  onMapsReadyChange={setMapsReady}
                  onPlaceSelected={handleCompanyAddressSelected}
                />
                {errors.companyAddress?.message ? (
                  <p className="text-sm text-destructive">{errors.companyAddress.message}</p>
                ) : null}
                {isMapsConfigured ? (
                  <p className="text-xs text-muted-foreground">
                    {mapsReady
                      ? "Choose a Google result to fill in the company address."
                      : "Loading Google location search."}
                  </p>
                ) : null}
              </div>
              <div className="rounded-md border bg-muted/10 p-4 sm:col-span-2">
                <p className="text-sm font-semibold">Director / Authorised Representative</p>
                <p className="mt-1 text-sm text-muted-foreground">
                  Provide the person whose identity Vettly should verify for this company account.
                </p>
              </div>
              <FormField
                id="directorFirstName"
                label="Director first name"
                error={errors.directorFirstName}
                {...registerField("directorFirstName")}
              />
              <FormField
                id="directorLastName"
                label="Director last name"
                error={errors.directorLastName}
                {...registerField("directorLastName")}
              />
              <label className="flex items-center gap-3 rounded-md border bg-muted/10 p-3 text-sm sm:col-span-2">
                <input
                  type="checkbox"
                  className="h-4 w-4"
                  {...register("directorHasSouthAfricanId", {
                    onChange: () => {
                      clearErrors(["directorIdentityNumber", "directorPassportNumber"]);
                      setApiErrors([]);
                    }
                  })}
                />
                <span className="font-medium">Does the director have a South African ID?</span>
              </label>
              {directorHasSouthAfricanId ? (
                <FormField
                  id="directorIdentityNumber"
                  label="Director South African ID number"
                  error={errors.directorIdentityNumber}
                  inputMode="numeric"
                  maxLength={13}
                  autoComplete="off"
                  {...registerField("directorIdentityNumber")}
                />
              ) : (
                <FormField
                  id="directorPassportNumber"
                  label="Director passport number"
                  error={errors.directorPassportNumber}
                  autoComplete="off"
                  {...registerField("directorPassportNumber")}
                />
              )}
            </div>
          </section>
        )}

        <div className="mt-6 flex justify-end">
          <Button disabled={isSaving} type="submit">
            {isSaving ? "Saving…" : "Save and continue"}
          </Button>
        </div>
      </form>
    </DashboardLayout>
  );
}

export default function EmployerProfilePage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerProfileContent />
    </RequireAuth>
  );
}
