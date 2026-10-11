import type { FormEventHandler, PropsWithChildren, ReactNode } from "react";

import { WorkerOnboardingBackLink } from "@/features/workers/components/WorkerOnboardingBackLink";

type WorkerOnboardingFormShellProps = PropsWithChildren<{
  title: string;
  description: string;
  errorMessages?: string[];
  footer: ReactNode;
  onSubmit: FormEventHandler<HTMLFormElement>;
}>;

export function WorkerOnboardingFormShell({
  title,
  description,
  errorMessages = [],
  footer,
  onSubmit,
  children
}: WorkerOnboardingFormShellProps) {
  return (
    <div className="mx-auto max-w-3xl space-y-4">
      <WorkerOnboardingBackLink />

      <form
        className="space-y-6 rounded-md border bg-card p-5 shadow-sm"
        noValidate
        onSubmit={onSubmit}
      >
        <div>
          <h2 className="text-lg font-semibold">{title}</h2>
          <p className="mt-1 text-sm text-muted-foreground">{description}</p>
        </div>

        {errorMessages.length ? (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-3 text-sm text-destructive">
            {errorMessages.map((message) => (
              <p key={message}>{message}</p>
            ))}
          </div>
        ) : null}

        {children}
        <div className="flex flex-col-reverse gap-3 border-t pt-5 sm:flex-row sm:justify-end">
          {footer}
        </div>
      </form>
    </div>
  );
}
