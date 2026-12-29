import { CheckCircle2, Circle, CircleDashed, LockKeyhole } from "lucide-react";

import type { WorkerOnboardingStepProgress } from "@/features/workers/types/worker.types";
import { cn } from "@/lib/utils";

type OnboardingStepperProps = {
  steps: WorkerOnboardingStepProgress[];
  activeStep?: WorkerOnboardingStepProgress | null;
};

export function OnboardingStepper({ steps, activeStep }: OnboardingStepperProps) {
  return (
    <ol className="grid gap-2 md:grid-cols-9">
      {steps.map((step) => {
        const isActive = activeStep?.step === step.step;
        const Icon = step.isCompleted
          ? CheckCircle2
          : step.isLocked
            ? LockKeyhole
            : isActive
              ? CircleDashed
              : Circle;
        const content = (
          <>
            <div className="flex items-center justify-between gap-2">
              <Icon
                className={cn(
                  "h-4 w-4 shrink-0",
                  step.isCompleted
                    ? "text-primary"
                    : step.isLocked
                      ? "text-muted-foreground"
                      : "text-muted-foreground"
                )}
              />
              <span className="text-xs text-muted-foreground">
                {step.isCompleted
                  ? "Done"
                  : step.isLocked
                    ? "Locked"
                    : step.isRequired
                      ? "Open"
                      : "Optional"}
              </span>
            </div>
            <span className="mt-3 text-sm font-medium leading-tight">{step.label}</span>
          </>
        );

        return (
          <li key={step.step}>
            {step.isLocked ? (
              <div
                className={cn(
                  "flex h-full min-h-20 flex-col justify-between rounded-md border bg-muted/30 p-3 opacity-75",
                  isActive && "border-primary"
                )}
                title={step.lockReason}
              >
                {content}
              </div>
            ) : (
              <a
                href={step.actionHref}
                className={cn(
                  "flex h-full min-h-20 flex-col justify-between rounded-md border bg-card p-3 transition-colors hover:bg-muted",
                  step.isCompleted && "border-primary/30 bg-primary/5",
                  isActive && "border-primary"
                )}
              >
                {content}
              </a>
            )}
          </li>
        );
      })}
    </ol>
  );
}
