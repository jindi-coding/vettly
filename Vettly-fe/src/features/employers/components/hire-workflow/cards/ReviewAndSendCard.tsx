import { AlertTriangle, Send } from "lucide-react";
import Link from "next/link";
import { useRouter } from "next/router";
import { useState } from "react";

import { Button } from "@/components/ui/button";
import { useToast } from "@/components/feedback/ToastProvider";
import { useCreateHireRequestMutation } from "@/features/employers/api/employersApi";
import type { EmployerWorkerProfilePreview } from "@/features/employers/types/employer.types";
import type { UseHireWorkflowReturn } from "@/features/employers/types/hireWorkflow.types";
import { clearDraft } from "@/features/employers/store/hireWorkflowSlice";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { useAppDispatch } from "@/store/hooks";
import { useGetBudgetTypesQuery } from "@/services/api/lookupsApi";

interface Props {
  workflow: UseHireWorkflowReturn;
  workerProfile: EmployerWorkerProfilePreview;
}

function humanizeKey(key: string): string {
  return key
    .replace(/([A-Z])/g, " $1")
    .replace(/^./, (c) => c.toUpperCase())
    .trim();
}

function formatValue(value: unknown): string {
  if (typeof value === "boolean") return value ? "Yes" : "No";
  if (value === undefined || value === null || value === "") return "—";
  if (typeof value === "number") return String(value);
  const str = String(value);
  // Humanize enum slugs like "ehailing" → "E hailing"
  return str.replace(/([A-Z])/g, " $1").replace(/^./, (c) => c.toUpperCase());
}

const SKIP_KEYS = new Set(["employerVehicleId"]);

function RequirementsSummary({ requirements }: { requirements: Record<string, unknown> }) {
  const entries = Object.entries(requirements).filter(
    ([k, v]) => !SKIP_KEYS.has(k) && v !== undefined && v !== "" && v !== null
  );
  if (!entries.length) return null;

  return (
    <div>
      <p className="mb-2 text-xs font-medium uppercase tracking-wide text-muted-foreground">
        Occupation requirements
      </p>
      <div className="grid gap-y-1 sm:grid-cols-2">
        {entries.map(([key, value]) => (
          <div key={key} className="flex gap-2 text-sm">
            <span className="text-muted-foreground">{humanizeKey(key)}:</span>
            <span className="font-medium">{formatValue(value)}</span>
          </div>
        ))}
      </div>
    </div>
  );
}

export function ReviewAndSendCard({ workflow, workerProfile }: Props) {
  const router = useRouter();
  const dispatch = useAppDispatch();
  const { showToast } = useToast();
  const { draft, config, goBack } = workflow;
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [showBillingLink, setShowBillingLink] = useState(false);
  const [createHireRequest, createState] = useCreateHireRequestMutation();
  const { data: budgetTypes = [] } = useGetBudgetTypesQuery();

  const core = draft?.core;
  const budgetTypeName = core?.budgetTypeId
    ? (budgetTypes.find((bt) => bt.id === Number(core.budgetTypeId))?.name ?? null)
    : null;
  const requirements = draft?.requirements ?? {};
  const vehicleId = requirements.employerVehicleId as number | undefined;

  const canSubmit = Boolean(core?.role && core?.startDate && core?.workLocation && core?.message);

  const handleSend = async () => {
    if (!core) return;
    setApiErrors([]);
    setShowBillingLink(false);
    try {
      const result = await createHireRequest({
        workerProfileId: workerProfile.id,
        role: core.role!,
        startDate: core.startDate!,
        endDate: core.isOpenEnded ? null : (core.endDate ?? null),
        duration: core.duration ?? "",
        budgetRate: core.budgetRate!,
        budgetTypeId: core.budgetTypeId,
        workLocation: core.workLocation!,
        message: core.message!,
        profileOccupationId: draft?.profileOccupationId,
        employerVehicleId: vehicleId,
        requirementDetails: Object.keys(requirements).length > 0 ? requirements : undefined
      }).unwrap();

      dispatch(clearDraft(workerProfile.id));
      showToast({
        title: "Hire request sent",
        description:
          result.remainingHireCredits !== undefined
            ? `1 hire credit used. ${result.remainingHireCredits} remaining.`
            : "Your request has been sent to the worker for review.",
        variant: "success"
      });
      await router.push("/employer/hire-requests");
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
      const status =
        error && typeof error === "object" && "status" in error
          ? (error as { status: number }).status
          : undefined;
      if (status === 402) setShowBillingLink(true);
    }
  };

  return (
    <div className="rounded-lg border bg-card shadow-sm">
      <div className="border-b px-6 py-4">
        <h2 className="font-semibold">Review & Send</h2>
        <p className="mt-0.5 text-sm text-muted-foreground">
          Review your hire request before sending it to{" "}
          {workerProfile.displayName || workerProfile.maskedName}.
        </p>
      </div>

      <div className="divide-y px-6">
        {/* Core details */}
        <div className="space-y-3 py-5">
          <p className="text-xs font-medium uppercase tracking-wide text-muted-foreground">
            Hire details
          </p>
          <div className="grid gap-y-2 text-sm sm:grid-cols-2">
            {core?.role ? (
              <div className="flex gap-2">
                <span className="text-muted-foreground">Role:</span>
                <span className="font-medium">{core.role}</span>
              </div>
            ) : null}
            {core?.budgetRate ? (
              <div className="flex gap-2">
                <span className="text-muted-foreground">Budget / rate:</span>
                <span className="font-medium">
                  R{core.budgetRate}
                  {budgetTypeName ? ` ${budgetTypeName}` : ""}
                </span>
              </div>
            ) : null}
            {core?.startDate ? (
              <div className="flex gap-2">
                <span className="text-muted-foreground">Start date:</span>
                <span className="font-medium">{core.startDate}</span>
              </div>
            ) : null}
            {core?.isOpenEnded || core?.endDate ? (
              <div className="flex gap-2">
                <span className="text-muted-foreground">End date:</span>
                <span className="font-medium">
                  {core.isOpenEnded ? "Open-ended / permanent" : core.endDate}
                </span>
              </div>
            ) : null}
            {core?.duration ? (
              <div className="flex gap-2">
                <span className="text-muted-foreground">Work days:</span>
                <span className="font-medium">{core.duration}</span>
              </div>
            ) : null}
            {core?.workLocation ? (
              <div className="col-span-full flex gap-2">
                <span className="text-muted-foreground">Work location:</span>
                <span className="font-medium">{core.workLocation}</span>
              </div>
            ) : null}
          </div>
          {core?.message ? (
            <div className="rounded-md bg-muted/50 px-3 py-2 text-sm">
              <p className="mb-1 text-xs font-medium text-muted-foreground">Message</p>
              <p>{core.message}</p>
            </div>
          ) : null}
        </div>

        {/* Occupation requirements */}
        {config && Object.keys(requirements).length > 0 ? (
          <div className="py-5">
            <RequirementsSummary requirements={requirements} />
          </div>
        ) : null}

        {/* Vehicle */}
        {vehicleId ? (
          <div className="py-5 text-sm">
            <p className="mb-2 text-xs font-medium uppercase tracking-wide text-muted-foreground">
              Vehicle assigned
            </p>
            <p className="font-medium">Vehicle ID {vehicleId}</p>
          </div>
        ) : null}
      </div>

      {!workerProfile.hasHireCredits ? (
        <div className="mx-6 mb-4 flex items-start gap-2 rounded-md border border-amber-300 bg-amber-50 p-4 text-sm text-amber-800">
          <AlertTriangle className="mt-0.5 h-4 w-4 shrink-0" aria-hidden="true" />
          <div>
            <p className="font-medium">You have no hire credits.</p>
            <p className="mt-0.5">
              Purchase or upgrade your employer subscription to send hire requests.
            </p>
            <Link
              href="/employer/billing/hire-credits"
              className="mt-2 inline-block font-semibold underline underline-offset-2 hover:text-amber-900"
            >
              Buy hire credits &rarr;
            </Link>
          </div>
        </div>
      ) : null}

      {apiErrors.length > 0 ? (
        <div className="mx-6 mb-4 rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
          {apiErrors.map((msg) => (
            <p key={msg}>{msg}</p>
          ))}
          {showBillingLink ? (
            <Link
              href="/employer/billing/hire-credits"
              className="mt-2 inline-block font-semibold underline underline-offset-2 hover:opacity-80"
            >
              Buy hire credits &rarr;
            </Link>
          ) : null}
        </div>
      ) : null}

      <div className="flex gap-3 border-t px-6 py-4">
        <Button type="button" variant="outline" onClick={goBack}>
          Back
        </Button>
        <Button
          type="button"
          className="flex-1"
          disabled={
            !canSubmit ||
            createState.isLoading ||
            !workerProfile.canSendHireRequest ||
            !workerProfile.hasHireCredits
          }
          onClick={() => void handleSend()}
        >
          <Send className="h-4 w-4" aria-hidden="true" />
          {createState.isLoading ? "Sending…" : "Send hire request"}
        </Button>
      </div>
    </div>
  );
}
