import Link from "next/link";
import { ArrowRight, CheckCircle2, LockKeyhole } from "lucide-react";

import { Button } from "@/components/ui/button";
import type { WorkerOnboardingStepProgress } from "@/features/workers/types/worker.types";
import { cn } from "@/lib/utils";

type OnboardingStepCardsProps = {
  steps: WorkerOnboardingStepProgress[];
};

export function OnboardingStepCards({ steps }: OnboardingStepCardsProps) {
  return (
    <section className="grid gap-3 lg:grid-cols-2">
      {steps.map((step) => (
        <article
          id={step.step}
          key={step.step}
          className={cn(
            "scroll-mt-24 rounded-md border bg-card p-4",
            step.isLocked && "bg-muted/30 opacity-75"
          )}
        >
          <div className="flex items-start justify-between gap-3">
            <div className="min-w-0">
              <h3 className="text-sm font-semibold">{step.label}</h3>
              <p
                className={cn(
                  "mt-1 text-sm",
                  step.isCompleted ? "text-muted-foreground" : "text-foreground"
                )}
              >
                {step.isCompleted
                  ? (step.statusLabel ?? "Complete")
                  : step.isLocked
                    ? step.lockReason
                    : step.missingReason}
              </p>
            </div>
            <span
              className={cn(
                "inline-flex shrink-0 items-center gap-1 rounded-md px-2 py-1 text-xs",
                step.isCompleted ? "bg-primary/10 text-primary" : "bg-muted text-muted-foreground"
              )}
            >
              {step.isCompleted ? (
                <CheckCircle2 className="h-3.5 w-3.5" aria-hidden="true" />
              ) : null}
              {step.isLocked ? <LockKeyhole className="h-3.5 w-3.5" aria-hidden="true" /> : null}
              {step.isCompleted
                ? "Complete"
                : step.isLocked
                  ? "Locked"
                  : step.isRequired
                    ? "Current"
                    : "Optional"}
            </span>
          </div>
          {!step.isCompleted && step.isLocked ? (
            <Button className="mt-4" disabled size="sm" type="button" variant="outline">
              <LockKeyhole className="h-4 w-4" aria-hidden="true" />
              Locked
            </Button>
          ) : null}
          {!step.isCompleted && !step.isLocked && step.actionHref ? (
            <Button asChild className="mt-4" size="sm" variant="outline">
              <Link href={step.actionHref}>
                {step.actionLabel ?? "Continue"}
                <ArrowRight className="h-4 w-4" aria-hidden="true" />
              </Link>
            </Button>
          ) : null}
        </article>
      ))}
    </section>
  );
}
