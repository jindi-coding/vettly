import { zodResolver } from "@hookform/resolvers/zod";
import { useForm, type FieldValues } from "react-hook-form";

import { Button } from "@/components/ui/button";
import type { UseHireWorkflowReturn } from "@/features/employers/types/hireWorkflow.types";

interface Props {
  workflow: UseHireWorkflowReturn;
}

export function OccupationRequirementsCard({ workflow }: Props) {
  const { config, draft, saveReqs, goNext, goBack } = workflow;

  const form = useForm<FieldValues>({
    resolver: config ? zodResolver(config.validationSchema) : undefined,
    defaultValues: (draft?.requirements ?? {}) as FieldValues
  });

  if (!config) return null;

  const RequirementsSection = config.requirementsSection;

  const onSubmit = form.handleSubmit((values) => {
    saveReqs(values);
    goNext(values);
  });

  return (
    <div className="rounded-lg border bg-card shadow-sm">
      <div className="border-b px-6 py-4">
        <h2 className="font-semibold">{config.categoryName} Requirements</h2>
        <p className="mt-0.5 text-sm text-muted-foreground">
          Specify requirements for this {config.occupationName.toLowerCase()} role.
        </p>
      </div>

      <form onSubmit={onSubmit} noValidate>
        <div className="px-6 py-5">
          <RequirementsSection
            register={form.register}
            control={form.control}
            watch={form.watch}
            setValue={form.setValue}
            errors={form.formState.errors}
            occupationId={draft?.profileOccupationId}
          />
        </div>

        <div className="flex gap-3 border-t px-6 py-4">
          <Button type="button" variant="outline" onClick={goBack}>
            Back
          </Button>
          <Button type="submit" className="flex-1">
            Continue
          </Button>
        </div>
      </form>
    </div>
  );
}
