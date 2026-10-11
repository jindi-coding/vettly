import { Check } from "lucide-react";

import type { WorkflowStep } from "@/features/employers/types/hireWorkflow.types";

const STEP_LABELS: Record<WorkflowStep, string> = {
  core: "Hire Details",
  "occupation-requirements": "Requirements",
  "vehicle-selector": "Vehicle",
  review: "Review & Send"
};

interface Props {
  steps: WorkflowStep[];
  currentStep: WorkflowStep;
}

export function HireWorkflowProgress({ steps, currentStep }: Props) {
  if (steps.length <= 1) return null;

  const currentIndex = steps.indexOf(currentStep);

  return (
    <nav aria-label="Hire request progress" className="px-1">
      <ol className="flex items-center gap-0">
        {steps.map((step, idx) => {
          const isComplete = idx < currentIndex;
          const isCurrent = idx === currentIndex;

          return (
            <li key={step} className="flex flex-1 items-center">
              <div className="flex items-center gap-2">
                <div
                  aria-current={isCurrent ? "step" : undefined}
                  className={[
                    "flex h-7 w-7 flex-shrink-0 items-center justify-center rounded-full text-xs font-semibold transition-colors",
                    isComplete
                      ? "bg-teal-600 text-white"
                      : isCurrent
                        ? "border-2 border-teal-600 text-teal-600"
                        : "border-2 border-muted-foreground/30 text-muted-foreground/50"
                  ].join(" ")}
                >
                  {isComplete ? (
                    <Check className="h-3.5 w-3.5" aria-hidden="true" />
                  ) : (
                    <span>{idx + 1}</span>
                  )}
                </div>
                <span
                  className={[
                    "hidden text-xs sm:inline",
                    isCurrent ? "font-medium text-foreground" : "text-muted-foreground"
                  ].join(" ")}
                >
                  {STEP_LABELS[step]}
                </span>
              </div>
              {idx < steps.length - 1 ? (
                <div
                  className={[
                    "mx-2 h-px flex-1",
                    isComplete ? "bg-teal-600" : "bg-muted-foreground/20"
                  ].join(" ")}
                  aria-hidden="true"
                />
              ) : null}
            </li>
          );
        })}
      </ol>
    </nav>
  );
}
