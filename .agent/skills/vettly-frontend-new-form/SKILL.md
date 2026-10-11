---
name: vettly-frontend-new-form
description: Use when creating a form in the Vettly frontend. Enforces Zod schema first, react-hook-form + zodResolver, form primitives, error handling, and useToast feedback.
---

# New Form

Create a form component for the Vettly frontend using react-hook-form, Zod, and Vettly form primitives.

## Arguments

`$ARGUMENTS` — A description of the form (e.g. "create vehicle document form").

## Schema file (always create first)

`src/features/<feature>/schemas/<feature>.schema.ts`

```ts
import { z } from "zod";

export const createMyItemSchema = z.object({
  name: z.string().min(1, "Name is required"),
  description: z.string().optional(),
  categoryId: z.number({ required_error: "Category is required" }),
});

export type CreateMyItemValues = z.infer<typeof createMyItemSchema>;
```

Naming convention: `<verb><Domain>Schema` → `createWorkerSchema`, `updateVehicleSchema`, `loginSchema`.

## Form component

```tsx
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useState, type FormEvent } from "react";

import { FormField } from "@/components/forms/FormField";
import { SelectField } from "@/components/forms/SelectField";
import { TextareaField } from "@/components/forms/TextareaField";
import { Button } from "@/components/ui/button";
import { useToast } from "@/components/feedback/ToastProvider";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { useCreateMyItemMutation } from "@/features/<feature>/api/<feature>Api";
import {
  createMyItemSchema,
  type CreateMyItemValues,
} from "@/features/<feature>/schemas/<feature>.schema";

interface MyFormProps {
  onSuccess?: () => void;
}

export function MyForm({ onSuccess }: MyFormProps) {
  const { showToast } = useToast();
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [createMyItem, { isLoading }] = useCreateMyItemMutation();

  const form = useForm<CreateMyItemValues>({
    resolver: zodResolver(createMyItemSchema),
    defaultValues: {
      name: "",
      description: "",
      categoryId: undefined,
    },
  });

  const onSubmit = form.handleSubmit(async (values) => {
    try {
      setApiErrors([]);
      await createMyItem(values).unwrap();
      showToast({ title: "Saved successfully", variant: "success" });
      form.reset();
      onSuccess?.();
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  });

  return (
    <form onSubmit={onSubmit} className="space-y-4">
      {apiErrors.length > 0 && (
        <ul className="rounded-md border border-destructive bg-destructive/10 p-3 text-sm text-destructive space-y-1">
          {apiErrors.map((e, i) => <li key={i}>{e}</li>)}
        </ul>
      )}

      <FormField
        label="Name"
        id="name"
        error={form.formState.errors.name?.message}
        {...form.register("name")}
      />

      <TextareaField
        label="Description"
        id="description"
        error={form.formState.errors.description?.message}
        {...form.register("description")}
      />

      <SelectField
        label="Category"
        id="categoryId"
        options={[{ value: "1", label: "Category A" }]}
        error={form.formState.errors.categoryId?.message}
        {...form.register("categoryId", { valueAsNumber: true })}
      />

      <div className="flex justify-end">
        <Button type="submit" disabled={isLoading}>
          {isLoading ? "Saving..." : "Save"}
        </Button>
      </div>
    </form>
  );
}
```

## Rules

1. **Always create a Zod schema first** — every submitted form must have one. No schema = no form.
2. **Use `zodResolver`** — pass it to `useForm` as `resolver`.
3. **Use form primitives from `src/components/forms/`** — `FormField`, `SelectField`, `TextareaField`. Do not build raw `<input>` elements.
4. **API errors at form level** — collect in `apiErrors` state and render above the fields.
5. **Success feedback via `useToast`** — call `showToast({ title: "...", variant: "success" })` after `unwrap()` resolves.
6. **Always call `.unwrap()`** — makes the `catch` block reliable.
7. **Reset after success** — call `form.reset()`.
8. **Disable submit while loading** — `disabled={isLoading}` on the submit button.
9. **`defaultValues` must cover every field** — prevents uncontrolled-to-controlled React warnings.

## Multi-step / onboarding forms

Use `WorkerOnboardingFormShell` for worker onboarding steps — it wraps card layout, error list, and footer buttons:

```tsx
import { WorkerOnboardingFormShell } from "@/features/workers/components/WorkerOnboardingFormShell";

<WorkerOnboardingFormShell
  title="Step Title"
  errors={apiErrors}
  onSubmit={onSubmit}
  isSubmitting={isLoading}
>
  {/* form fields */}
</WorkerOnboardingFormShell>
```

## Improve This Skill

After using this skill, reflect on the outcome. If you learned something worth improving — a missing rule, an outdated or incorrect instruction, a recurring mistake this skill failed to prevent, or a clearer example — update this SKILL.md immediately as part of the same task. Keep edits small and specific, preserve the existing structure, and never remove rules unless they are provably wrong.
