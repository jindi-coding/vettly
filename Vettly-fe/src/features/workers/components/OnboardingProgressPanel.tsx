import Link from "next/link";

import { Button } from "@/components/ui/button";
import { OnboardingStepper } from "@/features/workers/components/OnboardingStepper";
import type {
  WorkerOnboardingProgress,
  WorkerOnboardingStepProgress
} from "@/features/workers/types/worker.types";
import {
  calculateOnboardingCompletionPercentage,
  formatStatus,
  hasSubmittedForVerification,
  isVerificationPaymentPending,
  normalizeOnboardingState
} from "@/features/workers/utils/onboardingProgress";

type OnboardingProgressPanelProps = {
  progress: WorkerOnboardingProgress;
  steps: WorkerOnboardingStepProgress[];
  nextStep: WorkerOnboardingStepProgress | null;
};

export function OnboardingProgressPanel({
  progress,
  steps,
  nextStep
}: OnboardingProgressPanelProps) {
  const completedCount = steps.filter((step) => step.isCompleted).length;
  const completionPercentage = calculateOnboardingCompletionPercentage(steps);
  const state = normalizeOnboardingState(progress.state);
  const progressStatusLabel = isVerificationPaymentPending(progress)
    ? "Payment pending"
    : progress.isDraft && !hasSubmittedForVerification(progress)
      ? "Draft"
      : "Submitted";

  return (
    <section className="space-y-4">
      <div className="grid gap-4 lg:grid-cols-[minmax(0,1fr)_280px]">
        <div className="rounded-md border bg-card p-5">
          <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
            <div>
              <h2 className="text-base font-semibold">Onboarding progress</h2>
              <p className="mt-1 text-sm text-muted-foreground">
                {completedCount} of {steps.length} steps complete
              </p>
            </div>
            <span className="w-fit rounded-md bg-muted px-3 py-1 text-sm capitalize">
              {formatStatus(state)}
            </span>
          </div>
          <div className="mt-5">
            <div className="flex items-center justify-between text-sm">
              <span className="font-medium">{completionPercentage}% complete</span>
              <span className="text-muted-foreground">{progressStatusLabel}</span>
            </div>
            <div className="mt-2 h-2 overflow-hidden rounded-full bg-muted">
              <div
                className="h-full bg-primary transition-all"
                style={{ width: `${completionPercentage}%` }}
              />
            </div>
          </div>
        </div>

        <div className="rounded-md border bg-card p-5">
          <h2 className="text-base font-semibold">Next action</h2>
          {nextStep ? (
            <>
              <p className="mt-1 text-sm text-muted-foreground">{nextStep.missingReason}</p>
              <Button asChild className="mt-4 w-full" size="sm">
                <Link href={nextStep.actionHref ?? "#"}>
                  {nextStep.actionLabel ?? `Continue ${nextStep.label}`}
                </Link>
              </Button>
            </>
          ) : (
            <p className="mt-1 text-sm text-muted-foreground">
              Your onboarding checklist is complete.
            </p>
          )}
        </div>
      </div>

      <OnboardingStepper steps={steps} activeStep={nextStep} />
    </section>
  );
}
