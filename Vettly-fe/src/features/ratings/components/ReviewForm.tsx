import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";

import { Button } from "@/components/ui/button";
import { Label } from "@/components/ui/label";
import { FormField } from "@/components/forms/FormField";
import { TextareaField } from "@/components/forms/TextareaField";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { useToast } from "@/components/feedback/ToastProvider";
import { useSubmitRatingMutation } from "@/features/ratings/api/ratingsApi";
import { RatingStars } from "./RatingStars";
import {
  CriteriaRatingInput,
  EMPLOYER_TO_WORKER_CRITERIA,
  WORKER_TO_EMPLOYER_CRITERIA
} from "./CriteriaRatingInput";
import type { RatingEligibility } from "@/features/ratings/types/rating.types";

const schema = z.object({
  reviewTitle: z.string().max(200).optional(),
  reviewComment: z.string().min(1, "Review comment is required").max(2000),
  isPublic: z.boolean()
});

type FormValues = z.infer<typeof schema>;

interface ReviewFormProps {
  eligibility: RatingEligibility;
  hireRequestId: number;
  onSuccess?: () => void;
}

export function ReviewForm({ eligibility, hireRequestId, onSuccess }: ReviewFormProps) {
  const { showToast } = useToast();
  const [submitRating, { isLoading }] = useSubmitRatingMutation();
  const [overallScore, setOverallScore] = useState(0);
  const [criteriaValues, setCriteriaValues] = useState<Record<string, number>>({});
  const [apiErrors, setApiErrors] = useState<string[]>([]);

  const criteria =
    eligibility.direction === "EmployerToWorker"
      ? EMPLOYER_TO_WORKER_CRITERIA
      : WORKER_TO_EMPLOYER_CRITERIA;

  const {
    register,
    handleSubmit,
    formState: { errors }
  } = useForm<FormValues>({
    resolver: zodResolver(schema),
    defaultValues: { isPublic: true }
  });

  const handleCriteriaChange = (code: string, score: number) => {
    setCriteriaValues((prev) => ({ ...prev, [code]: score }));
  };

  const onSubmit = handleSubmit(async (values) => {
    if (overallScore === 0) {
      setApiErrors(["Please provide an overall star rating."]);
      return;
    }

    const missingCriteria = criteria.filter((c) => !criteriaValues[c.code]);
    if (missingCriteria.length > 0) {
      setApiErrors([`Please rate all criteria: ${missingCriteria.map((c) => c.label).join(", ")}`]);
      return;
    }

    setApiErrors([]);

    try {
      await submitRating({
        hireRequestId,
        reviewCycleId: eligibility.reviewCycleId,
        overallScore,
        criteriaScores: Object.entries(criteriaValues).map(([criteriaCode, score]) => ({
          criteriaCode,
          score
        })),
        reviewTitle: values.reviewTitle || undefined,
        reviewComment: values.reviewComment,
        isPublic: values.isPublic
      }).unwrap();

      showToast({ title: "Rating submitted", variant: "success" });
      onSuccess?.();
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  });

  return (
    <form onSubmit={onSubmit} className="space-y-6">
      {apiErrors.length > 0 && (
        <ul className="space-y-1 rounded-md border border-destructive/30 bg-destructive/5 p-3 text-sm text-destructive">
          {apiErrors.map((err) => (
            <li key={err}>{err}</li>
          ))}
        </ul>
      )}

      <div className="space-y-2">
        <Label>Overall Rating</Label>
        <RatingStars value={overallScore} interactive size="lg" onChange={setOverallScore} />
        <p className="text-xs text-muted-foreground">
          {overallScore > 0 ? `${overallScore} out of 5 stars` : "Click to select a rating"}
        </p>
      </div>

      <div className="space-y-2">
        <Label>Criteria Ratings</Label>
        <CriteriaRatingInput
          criteria={criteria}
          values={criteriaValues}
          onChange={handleCriteriaChange}
        />
      </div>

      <FormField
        id="reviewTitle"
        label="Review Title (optional)"
        placeholder="Summarise your experience"
        {...register("reviewTitle")}
        error={errors.reviewTitle}
      />

      <TextareaField
        id="reviewComment"
        label="Review"
        placeholder="Describe your experience working with this person..."
        rows={4}
        {...register("reviewComment")}
        error={errors.reviewComment}
      />

      <div className="flex items-center gap-2">
        <input
          type="checkbox"
          id="isPublic"
          className="h-4 w-4 rounded border-input"
          {...register("isPublic")}
        />
        <Label htmlFor="isPublic" className="cursor-pointer text-sm font-normal">
          Make this review public
        </Label>
      </div>

      <Button type="submit" disabled={isLoading} className="w-full">
        {isLoading ? "Submitting..." : "Submit Rating"}
      </Button>
    </form>
  );
}
