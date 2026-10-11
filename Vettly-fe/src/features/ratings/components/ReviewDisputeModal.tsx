import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { X } from "lucide-react";

import { Button } from "@/components/ui/button";
import { FormField } from "@/components/forms/FormField";
import { TextareaField } from "@/components/forms/TextareaField";
import { useToast } from "@/components/feedback/ToastProvider";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { useCreateDisputeMutation } from "@/features/ratings/api/disputesApi";

const schema = z.object({
  reason: z.string().min(1, "Reason is required").max(200),
  description: z.string().min(1, "Description is required").max(2000)
});

type FormValues = z.infer<typeof schema>;

interface ReviewDisputeModalProps {
  ratingId: number;
  onClose: () => void;
  onSuccess?: () => void;
}

export function ReviewDisputeModal({ ratingId, onClose, onSuccess }: ReviewDisputeModalProps) {
  const { showToast } = useToast();
  const [createDispute, { isLoading }] = useCreateDisputeMutation();
  const [apiErrors, setApiErrors] = useState<string[]>([]);

  const {
    register,
    handleSubmit,
    formState: { errors }
  } = useForm<FormValues>({ resolver: zodResolver(schema) });

  const onSubmit = handleSubmit(async (values) => {
    setApiErrors([]);
    try {
      await createDispute({ ratingId, ...values }).unwrap();
      showToast({
        title: "Dispute submitted",
        description: "Our team will review it and get back to you.",
        variant: "success"
      });
      onSuccess?.();
      onClose();
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  });

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4"
      role="dialog"
      aria-modal="true"
      aria-labelledby="dispute-modal-title"
    >
      <div className="w-full max-w-md space-y-5 rounded-lg border bg-card p-6 shadow-xl">
        <div className="flex items-center justify-between">
          <h2 id="dispute-modal-title" className="text-lg font-semibold">
            Dispute Review
          </h2>
          <Button variant="ghost" size="icon" onClick={onClose} type="button" aria-label="Close">
            <X className="h-4 w-4" aria-hidden="true" />
          </Button>
        </div>

        <p className="text-sm text-muted-foreground">
          If you believe this rating or review violates our guidelines, you can raise a dispute for
          admin review.
        </p>

        <form onSubmit={onSubmit} className="space-y-4">
          {apiErrors.length > 0 && (
            <ul className="space-y-1 rounded-md border border-destructive/30 bg-destructive/5 p-3 text-sm text-destructive">
              {apiErrors.map((err) => (
                <li key={err}>{err}</li>
              ))}
            </ul>
          )}

          <FormField
            id="reason"
            label="Reason"
            placeholder="e.g. Inaccurate, Defamatory, Not related to engagement"
            {...register("reason")}
            error={errors.reason}
          />

          <TextareaField
            id="description"
            label="Description"
            placeholder="Explain why you are disputing this review..."
            rows={4}
            {...register("description")}
            error={errors.description}
          />

          <div className="flex gap-3 pt-2">
            <Button type="button" variant="outline" onClick={onClose} className="flex-1">
              Cancel
            </Button>
            <Button type="submit" disabled={isLoading} className="flex-1">
              {isLoading ? "Submitting..." : "Submit Dispute"}
            </Button>
          </div>
        </form>
      </div>
    </div>
  );
}
