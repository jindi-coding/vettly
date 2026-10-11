import { zodResolver } from "@hookform/resolvers/zod";
import { useRouter } from "next/router";
import { useEffect, useMemo, useState } from "react";
import { Controller, useForm, useWatch } from "react-hook-form";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { FormField } from "@/components/forms/FormField";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { Label } from "@/components/ui/label";
import { useToast } from "@/components/feedback/ToastProvider";
import {
  useGetWorkerProfileQuery,
  useGetWorkerRequiredInformationQuery,
  useSaveWorkerRequiredInformationMutation
} from "@/features/workers/api/workersApi";
import { WorkerOnboardingFormShell } from "@/features/workers/components/WorkerOnboardingFormShell";
import {
  createWorkerRequiredInformationSchema,
  type WorkerRequiredInformationFormValues
} from "@/features/workers/schemas/worker.schema";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { getVisibleFieldError } from "@/lib/formErrors";

export default function WorkerRequiredInformationPage() {
  return (
    <RequireAuth roles={["worker"]}>
      <WorkerRequiredInformationContent />
    </RequireAuth>
  );
}

function WorkerRequiredInformationContent() {
  const router = useRouter();
  const { showToast } = useToast();
  const { data: savedProfile, isLoading: isLoadingSavedProfile } = useGetWorkerProfileQuery();
  const { data: savedRequiredInformation, isLoading: isLoadingSavedRequiredInformation } =
    useGetWorkerRequiredInformationQuery();
  const [saveWorkerRequiredInformation, { isLoading }] = useSaveWorkerRequiredInformationMutation();
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [submitAction, setSubmitAction] = useState<"save" | "continue">("save");
  const requiredInformationSchema = useMemo(() => createWorkerRequiredInformationSchema(), []);
  const defaultValues = useMemo<WorkerRequiredInformationFormValues>(
    () => ({
      hasSouthAfricanId: true,
      identityNumber: "",
      passportNumber: ""
    }),
    []
  );
  const form = useForm<WorkerRequiredInformationFormValues>({
    resolver: zodResolver(requiredInformationSchema),
    defaultValues,
    mode: "onChange",
    reValidateMode: "onChange"
  });
  const {
    control,
    register,
    handleSubmit,
    setValue,
    clearErrors,
    trigger,
    formState: { errors, isValid, submitCount, touchedFields }
  } = form;
  const hasSouthAfricanId = useWatch({ control, name: "hasSouthAfricanId" });
  const fieldError = (field: keyof WorkerRequiredInformationFormValues) =>
    getVisibleFieldError(errors, touchedFields, submitCount, field);

  useEffect(() => {
    if (savedRequiredInformation) {
      form.reset(savedRequiredInformation);
      void form.trigger();
    }
  }, [form, savedRequiredInformation]);

  useEffect(() => {
    if (savedProfile?.hasSouthAfricanId !== undefined) {
      setValue("hasSouthAfricanId", savedProfile.hasSouthAfricanId, {
        shouldDirty: false,
        shouldValidate: true
      });
    }
  }, [savedProfile?.hasSouthAfricanId, setValue]);

  useEffect(() => {
    if (hasSouthAfricanId) {
      setValue("passportNumber", "", { shouldDirty: true, shouldValidate: true });
      clearErrors("passportNumber");
    } else {
      setValue("identityNumber", "", { shouldDirty: true, shouldValidate: true });
      clearErrors("identityNumber");
    }
    void trigger();
  }, [clearErrors, hasSouthAfricanId, setValue, trigger]);

  //good code bro
  const onSubmit = handleSubmit(async (values) => {
    try {
      setApiErrors([]);
      await saveWorkerRequiredInformation(values).unwrap();
      showToast({
        title: "Required information saved",
        description: "Your identity information has been saved.",
        variant: "success"
      });

      if (submitAction === "continue") {
        await router.push("/worker/onboarding");
      }
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    } finally {
      setSubmitAction("save");
    }
  });

  if (isLoadingSavedRequiredInformation || isLoadingSavedProfile) {
    return (
      <DashboardLayout
        title="Required information"
        description="Provide the identity information needed before document verification."
      >
        <LoadingState label="Loading required information" />
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Required information"
      description="Provide the identity information needed before document verification."
    >
      <WorkerOnboardingFormShell
        title="Identity information"
        description={
          hasSouthAfricanId
            ? "Add your South African identity number so verification can continue."
            : "Add your passport number so verification can continue."
        }
        errorMessages={apiErrors}
        onSubmit={onSubmit}
        footer={
          <>
            <Button disabled={isLoading} type="submit" variant="outline">
              {isLoading ? "Saving" : "Save"}
            </Button>
            <Button
              disabled={isLoading || !isValid}
              onClick={() => setSubmitAction("continue")}
              type="submit"
            >
              {isLoading ? "Saving" : "Finish"}
            </Button>
          </>
        }
      >
        <div className="grid gap-4 sm:grid-cols-2">
          <div className="sm:col-span-2">
            <Controller
              control={control}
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
      </WorkerOnboardingFormShell>
    </DashboardLayout>
  );
}
