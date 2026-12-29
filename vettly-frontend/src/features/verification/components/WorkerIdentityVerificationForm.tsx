import { zodResolver } from "@hookform/resolvers/zod";
import { Camera, CheckCircle2, RefreshCw, ShieldCheck, UserRound } from "lucide-react";
import Image from "next/image";
import { useEffect, useMemo, useState } from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";

import { FormField } from "@/components/forms/FormField";
import { useToast } from "@/components/feedback/ToastProvider";
import { Button } from "@/components/ui/button";
import {
  getVerificationStatusMeta,
  LifeStatusBadge,
  TrustBadge
} from "@/features/verification/components/verificationUi";
import { SelfieCaptureModal } from "@/features/verification/components/SelfieCaptureModal";
import {
  useVerifyWorkerIdentityMutation,
  useVerifyWorkerSelfieMutation
} from "@/features/verification/api/verificationApi";
import type {
  VerificationSubjectType,
  VerifyWorkerIdentityResponse,
  VerifyWorkerSelfieResponse
} from "@/features/verification/types/verification.types";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { getVisibleFieldError } from "@/lib/formErrors";
import { cn } from "@/lib/utils";

const identityVerificationSchema = z.object({
  idNumber: z
    .string()
    .trim()
    .min(1, "ID number is required")
    .length(13, "ID number must be exactly 13 characters")
    .regex(/^\d+$/, "ID number must contain digits only")
});

type IdentityVerificationFormValues = z.infer<typeof identityVerificationSchema>;

type WorkerIdentityVerificationFormProps = {
  id?: string;
  profileId?: number;
  subjectId?: number;
  subjectType?: VerificationSubjectType;
  initialIdNumber?: string;
  existingStatus?: string | null;
  existingSaIdStatus?: string | null;
  existingAliveDeathStatus?: string | null;
  existingLifeStatus?: string | null;
  existingDeceasedDate?: string | null;
  existingFaceMatchStatus?: string | null;
  title?: string;
  description?: string;
  disabled?: boolean;
  disabledReason?: string;
  className?: string;
  onStatusChange?: (status: string | null) => void;
  onFaceMatchStatusChange?: (status: string | null) => void;
  onLifeStatusChange?: (status: string | null) => void;
  onRefreshStatus?: () => Promise<unknown> | unknown;
  isRefreshingStatus?: boolean;
};

export function WorkerIdentityVerificationForm({
  id,
  profileId,
  subjectId,
  subjectType = "Worker",
  initialIdNumber,
  existingStatus,
  existingSaIdStatus,
  existingAliveDeathStatus,
  existingLifeStatus,
  existingDeceasedDate,
  existingFaceMatchStatus,
  title = "South African ID check",
  description = "Verify the saved 13-digit South African ID number.",
  disabled,
  disabledReason,
  className,
  onStatusChange,
  onFaceMatchStatusChange,
  onLifeStatusChange,
  onRefreshStatus,
  isRefreshingStatus
}: WorkerIdentityVerificationFormProps) {
  const { showToast } = useToast();
  const [verifyIdentity, verifyIdentityState] = useVerifyWorkerIdentityMutation();
  const [verifySelfie, verifySelfieState] = useVerifyWorkerSelfieMutation();
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [result, setResult] = useState<VerifyWorkerIdentityResponse | null>(null);
  const [selfieResult, setSelfieResult] = useState<VerifyWorkerSelfieResponse | null>(null);
  const [submittedIdNumber, setSubmittedIdNumber] = useState<string | null>(null);
  const [selfieModalOpen, setSelfieModalOpen] = useState(false);
  const [selfiePreview, setSelfiePreview] = useState<string | null>(null);
  const form = useForm<IdentityVerificationFormValues>({
    resolver: zodResolver(identityVerificationSchema),
    defaultValues: { idNumber: initialIdNumber ?? "" },
    mode: "onChange",
    reValidateMode: "onChange"
  });
  const {
    register,
    handleSubmit,
    formState: { errors, isValid, submitCount, touchedFields }
  } = form;
  const idFieldError = getVisibleFieldError(errors, touchedFields, submitCount, "idNumber");
  const saIdStatus = pickDisplayStatus(
    result?.saIdStatus ?? result?.status,
    existingSaIdStatus ?? existingStatus
  );
  const aliveDeathStatus = pickDisplayStatus(result?.aliveDeathStatus, existingAliveDeathStatus);
  const lifeStatus = result?.lifeStatus ?? existingLifeStatus ?? null;
  const deceasedDate = result?.deceasedDate ?? existingDeceasedDate ?? null;
  const isDeceased = normalizeStatus(lifeStatus) === "deceased";
  const selfieStatus = pickDisplayStatus(selfieResult?.status, existingFaceMatchStatus);
  const idPassed = isIdentityVerificationAcceptableStatus(saIdStatus);
  const selfieVerified = isIdentityVerificationAcceptableStatus(selfieStatus);
  const isAliveDeathProcessing = isProcessingStatus(aliveDeathStatus);
  const isBlockingVerificationProcessing = [saIdStatus, selfieStatus].some(isProcessingStatus);
  const isWorking = verifyIdentityState.isLoading || verifySelfieState.isLoading;
  const isStatusRefreshBusy = Boolean(isRefreshingStatus);
  const canRetry = result?.retryAllowed === true;
  const canRetryAliveDeath =
    idPassed && result?.retryAllowed === true && isRetryableStatus(aliveDeathStatus);
  const canRetryIdentity = canRetry || canRetryAliveDeath;
  const resolvedSubjectId = Number(subjectId);
  const hasSubject =
    Boolean(subjectType) && Number.isFinite(resolvedSubjectId) && resolvedSubjectId > 0;
  const canSubmit = Boolean(profileId || hasSubject);

  const checks = useMemo(
    () => [
      {
        key: "sa-id",
        label: "ID verified",
        status: saIdStatus ?? "NotStarted",
        cached: result?.usedCachedSaIdResult
      },
      ...(idPassed
        ? [
            {
              key: "alive-death",
              label: "Alive/death status",
              status: aliveDeathStatus ?? "NotStarted",
              cached: result?.usedCachedAliveDeathResult
            },
            {
              key: "face-match",
              label: "Selfie matched",
              status: selfieStatus ?? "NotStarted",
              cached: selfieResult?.usedCachedResult
            }
          ]
        : [])
    ],
    [aliveDeathStatus, idPassed, result, saIdStatus, selfieResult, selfieStatus]
  );

  useEffect(() => {
    if (initialIdNumber) {
      form.reset({ idNumber: initialIdNumber });
      void form.trigger();
    }
  }, [form, initialIdNumber]);

  useEffect(() => {
    onStatusChange?.(saIdStatus);
  }, [onStatusChange, saIdStatus]);

  useEffect(() => {
    onFaceMatchStatusChange?.(selfieStatus);
  }, [selfieStatus, onFaceMatchStatusChange]);

  useEffect(() => {
    onLifeStatusChange?.(lifeStatus);
  }, [lifeStatus, onLifeStatusChange]);

  const buildIdentityRequest = (values: IdentityVerificationFormValues) => ({
    ...(profileId ? { profileId } : {}),
    ...(subjectId ? { subjectId, subjectType } : {}),
    idNumber: values.idNumber
  });

  const runVerification = async (values: IdentityVerificationFormValues) => {
    if (!canSubmit) {
      setApiErrors(["The profile is still loading. Please try again shortly."]);
      return;
    }

    try {
      setApiErrors([]);
      const nextResult = await verifyIdentity(buildIdentityRequest(values)).unwrap();
      setResult(nextResult);
      setSubmittedIdNumber(values.idNumber);
      void onRefreshStatus?.();
      const cached = nextResult.usedCachedSaIdResult || nextResult.usedCachedAliveDeathResult;
      showToast({
        title: cached ? "Verified recently" : "Verification updated",
        description: getSafeIdentityVerificationMessage(nextResult),
        variant: isFailedStatus(nextResult.status) ? "error" : "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
      void onRefreshStatus?.();
    }
  };

  const onSubmitId = handleSubmit((values) => runVerification(values));

  const submitSelfie = async () => {
    if (!selfiePreview) return;
    if (!canSubmit) {
      setApiErrors(["The profile is still loading. Please try again shortly."]);
      return;
    }

    try {
      setApiErrors([]);
      const nextSelfieResult = await verifySelfie({
        ...(profileId ? { profileId } : {}),
        ...(subjectId ? { subjectId, subjectType } : {}),
        selfieBase64: selfiePreview
      }).unwrap();
      setSelfieResult(nextSelfieResult);
      void onRefreshStatus?.();
      showToast({
        title: nextSelfieResult.usedCachedResult ? "Verified recently" : "Selfie updated",
        description: getSafeSelfieVerificationMessage(nextSelfieResult),
        variant: isFailedStatus(nextSelfieResult.status) ? "error" : "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
      void onRefreshStatus?.();
    }
  };

  return (
    <section className={cn("rounded-md border bg-background p-5", className)} id={id}>
      <form className="space-y-4" onSubmit={(event) => void onSubmitId(event)}>
        <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
          <div>
            <h3 className="font-semibold">{title}</h3>
            <p className="mt-1 text-sm text-muted-foreground">{description}</p>
          </div>
          {saIdStatus ? (
            <TrustBadge
              indicator={{
                key: "identity-check",
                label: isIdentityVerificationAcceptableStatus(saIdStatus)
                  ? "ID verified"
                  : statusLabel(saIdStatus),
                status: saIdStatus
              }}
            />
          ) : null}
        </div>

        {apiErrors.length ? (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-3 text-sm text-destructive">
            {apiErrors.map((message) => (
              <p key={message}>{message}</p>
            ))}
          </div>
        ) : null}

        {!idPassed ? (
          <div className="grid gap-4 sm:grid-cols-[minmax(0,1fr)_auto] sm:items-end">
            <FormField
              id="idNumber"
              label="South African ID number"
              error={idFieldError}
              inputMode="numeric"
              maxLength={13}
              autoComplete="off"
              disabled={disabled || isWorking || isBlockingVerificationProcessing}
              {...register("idNumber")}
            />
            <Button
              className="w-full sm:w-auto"
              disabled={
                disabled ||
                isWorking ||
                isBlockingVerificationProcessing ||
                !isValid ||
                !canSubmit ||
                (!canRetryIdentity && Boolean(result))
              }
              type="submit"
            >
              <ShieldCheck className="h-4 w-4" aria-hidden="true" />
              {verifyIdentityState.isLoading ? "Checking" : "Check ID"}
            </Button>
          </div>
        ) : null}

        {!canSubmit && !disabledReason ? (
          <p className="text-sm text-muted-foreground">The profile is still loading.</p>
        ) : null}
        {disabled && disabledReason ? (
          <p className="text-sm text-muted-foreground">{disabledReason}</p>
        ) : null}
        {isBlockingVerificationProcessing ? (
          <div className="flex flex-col gap-2 text-sm text-muted-foreground sm:flex-row sm:items-center sm:justify-between">
            <p>
              Your ID or selfie verification is still processing. Refresh the status before
              retrying.
            </p>
            {onRefreshStatus ? (
              <Button
                className="w-full shrink-0 sm:w-auto"
                disabled={isStatusRefreshBusy}
                onClick={(event) => {
                  event.preventDefault();
                  void Promise.resolve(onRefreshStatus()).finally(() => {
                    setResult(null);
                  });
                }}
                size="sm"
                type="button"
                variant="outline"
              >
                <RefreshCw
                  className={cn("h-4 w-4", isStatusRefreshBusy ? "animate-spin" : "")}
                  aria-hidden="true"
                />
                {isStatusRefreshBusy ? "Refreshing" : "Refresh status"}
              </Button>
            ) : null}
          </div>
        ) : null}
        {submittedIdNumber ? (
          <p className="text-sm text-muted-foreground">
            Submitted ID: {maskSouthAfricanId(submittedIdNumber)}
          </p>
        ) : null}

        <div className="grid gap-3 [grid-template-columns:repeat(auto-fit,minmax(min(100%,220px),1fr))]">
          {checks.map((check) => (
            <div className="min-w-0 rounded-md border bg-muted/20 p-3" key={check.key}>
              <div className="flex min-w-0 flex-col gap-2 sm:flex-row sm:items-start sm:justify-between">
                <p className="min-w-0 text-sm font-medium leading-5">{check.label}</p>
                <div className="flex flex-wrap items-center gap-2 sm:justify-end">
                  {check.key === "alive-death" ? (
                    <LifeStatusBadge status={lifeStatus} />
                  ) : (
                    <TrustBadge
                      indicator={{
                        key: check.key,
                        label: statusLabel(check.status),
                        status: check.status
                      }}
                    />
                  )}
                  {check.key === "alive-death" && canRetryAliveDeath ? (
                    <Button
                      className="h-8 shrink-0 px-2.5"
                      disabled={
                        disabled ||
                        isWorking ||
                        isBlockingVerificationProcessing ||
                        !isValid ||
                        !canSubmit
                      }
                      onClick={(event) => {
                        event.preventDefault();
                        void onSubmitId();
                      }}
                      size="sm"
                      type="button"
                      variant="outline"
                    >
                      <ShieldCheck className="h-4 w-4" aria-hidden="true" />
                      Retry
                    </Button>
                  ) : null}
                  {check.key === "alive-death" && isAliveDeathProcessing && onRefreshStatus ? (
                    <Button
                      className="h-6 shrink-0 gap-1 px-2 text-xs"
                      disabled={isStatusRefreshBusy}
                      onClick={(event) => {
                        event.preventDefault();
                        void Promise.resolve(onRefreshStatus()).finally(() => {
                          setResult(null);
                        });
                      }}
                      size="sm"
                      type="button"
                      variant="outline"
                    >
                      <RefreshCw
                        className={cn("h-3 w-3", isStatusRefreshBusy ? "animate-spin" : "")}
                        aria-hidden="true"
                      />
                      {isStatusRefreshBusy ? "Refreshing" : "Refresh status"}
                    </Button>
                  ) : null}
                </div>
              </div>
              {check.key === "alive-death" && isDeceased ? (
                <p className="mt-2 text-xs text-destructive">
                  Home Affairs holds a death record for this ID number
                  {deceasedDate ? ` (recorded ${formatDeceasedDate(deceasedDate)})` : ""}. This
                  blocks overall verification even though the check itself completed successfully.
                </p>
              ) : check.key === "alive-death" && isAliveDeathProcessing ? (
                <p className="mt-2 text-xs text-muted-foreground">
                  Alive/death status can take a bit longer to process. You can continue with selfie
                  verification and submit once ID and selfie are verified.
                </p>
              ) : (
                <p className="mt-2 text-xs text-muted-foreground">{checkDescription(check.key)}</p>
              )}
              {check.cached ? (
                <p className="mt-2 text-xs text-muted-foreground">Verified recently</p>
              ) : null}
            </div>
          ))}
        </div>

        {idPassed && !selfieVerified ? (
          isDeceased ? (
            <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
              This ID number is recorded as deceased with Home Affairs
              {deceasedDate ? ` (recorded ${formatDeceasedDate(deceasedDate)})` : ""}. This profile
              cannot proceed to selfie verification.
            </div>
          ) : (
            <div className="space-y-3 rounded-md border bg-muted/20 p-4">
              <p className="text-sm font-medium">Selfie verification</p>
              {selfiePreview ? (
                <div className="flex items-center gap-3">
                  <div className="h-16 w-16 shrink-0 overflow-hidden rounded-full border-2 border-primary/30">
                    <Image
                      src={selfiePreview}
                      alt="Captured selfie"
                      width={64}
                      height={64}
                      unoptimized
                      className="h-full w-full object-cover"
                    />
                  </div>
                  <div className="min-w-0 flex-1">
                    <div className="flex items-center gap-1.5 text-sm font-medium text-teal-600">
                      <CheckCircle2 className="h-4 w-4 shrink-0" aria-hidden="true" />
                      Selfie captured
                    </div>
                    <p className="mt-0.5 text-xs text-muted-foreground">
                      Ready to match against your ID.
                    </p>
                  </div>
                  <Button
                    type="button"
                    variant="ghost"
                    size="sm"
                    className="text-xs text-muted-foreground"
                    disabled={disabled || isWorking || isBlockingVerificationProcessing}
                    onClick={() => setSelfieModalOpen(true)}
                  >
                    Retake
                  </Button>
                </div>
              ) : (
                <div className="flex items-center gap-3">
                  <div
                    className={cn(
                      "flex h-16 w-16 shrink-0 items-center justify-center rounded-full border-2 border-dashed",
                      disabled
                        ? "border-muted-foreground/20 text-muted-foreground/30"
                        : "border-muted-foreground/40 text-muted-foreground/50"
                    )}
                  >
                    <UserRound className="h-7 w-7" aria-hidden="true" />
                  </div>
                  <div className="min-w-0 flex-1">
                    <p className="text-sm text-muted-foreground">
                      Take a selfie to match against your ID photo.
                    </p>
                  </div>
                  <Button
                    type="button"
                    variant="outline"
                    size="sm"
                    disabled={disabled || isWorking || isBlockingVerificationProcessing}
                    onClick={() => setSelfieModalOpen(true)}
                  >
                    <Camera className="h-4 w-4" aria-hidden="true" />
                    Take selfie
                  </Button>
                </div>
              )}
              <div className="flex justify-end">
                <Button
                  disabled={
                    disabled ||
                    isWorking ||
                    isBlockingVerificationProcessing ||
                    !canSubmit ||
                    !selfiePreview
                  }
                  onClick={(event) => {
                    event.preventDefault();
                    void submitSelfie();
                  }}
                  type="button"
                  variant="outline"
                >
                  <Camera className="h-4 w-4" aria-hidden="true" />
                  {verifySelfieState.isLoading ? "Matching…" : "Match selfie"}
                </Button>
              </div>
            </div>
          )
        ) : null}

        <SelfieCaptureModal
          open={selfieModalOpen}
          onClose={() => setSelfieModalOpen(false)}
          onCaptured={(preview) => {
            setSelfiePreview(preview);
            setSelfieModalOpen(false);
          }}
        />

        {result?.message ? (
          <p className="rounded-md border bg-muted/30 p-3 text-sm text-muted-foreground">
            {getSafeIdentityVerificationMessage(result)}
          </p>
        ) : null}
        {selfieResult?.message ? (
          <p className="rounded-md border bg-muted/30 p-3 text-sm text-muted-foreground">
            {getSafeSelfieVerificationMessage(selfieResult)}
          </p>
        ) : null}
      </form>
    </section>
  );
}

export function isIdentityVerificationAcceptableStatus(status?: string | null) {
  const normalized = normalizeStatus(status);
  return normalized === "verified" || normalized === "approved" || normalized === "2";
}

export function isDeceasedLifeStatus(status?: string | null) {
  return normalizeStatus(status) === "deceased";
}

function normalizeStatus(status?: string | null) {
  return String(status ?? "")
    .replace(/\s+/g, "")
    .toLowerCase();
}

function isProcessingStatus(status?: string | null) {
  const normalized = normalizeStatus(status);
  return normalized === "processing" || normalized === "inprogress";
}

function isFailedStatus(status?: string | null) {
  const normalized = normalizeStatus(status);
  return (
    normalized === "failed" || normalized === "rejected" || normalized === "providerunavailable"
  );
}

function isRetryableStatus(status?: string | null) {
  const normalized = normalizeStatus(status);
  return normalized === "failed" || normalized === "providerunavailable";
}

function pickDisplayStatus(localStatus?: string | null, summaryStatus?: string | null) {
  if (!localStatus) return summaryStatus ?? null;
  if (!summaryStatus) return localStatus;
  return statusRank(summaryStatus) >= statusRank(localStatus) ? summaryStatus : localStatus;
}

function statusRank(status?: string | null) {
  const normalized = normalizeStatus(status);
  if (normalized === "verified" || normalized === "approved" || normalized === "2") return 5;
  if (normalized === "processing" || normalized === "inprogress") return 4;
  if (normalized === "submitted" || normalized === "pending") return 3;
  if (normalized === "requiresmanualreview" || normalized === "manualreviewrequired") return 3;
  if (normalized === "failed" || normalized === "rejected" || normalized === "providerunavailable")
    return 2;
  if (normalized === "notstarted" || normalized === "") return 1;
  return 0;
}

function maskSouthAfricanId(idNumber: string) {
  return `${idNumber.slice(0, 6)}${"*".repeat(Math.max(idNumber.length - 6, 0))}`;
}

function statusLabel(status?: string | null) {
  if (normalizeStatus(status) === "2") return "Verified";
  return getVerificationStatusMeta(status ?? undefined).label;
}

function checkDescription(key: string) {
  if (key === "sa-id") {
    return "Confirms the saved South African ID number is valid and matches your profile.";
  }

  if (key === "face-match") {
    return "Matches your selfie against the verified ID record before final submission.";
  }

  return "Confirms whether Home Affairs holds a death record for the saved South African ID number.";
}

function formatDeceasedDate(value?: string | null) {
  if (!value) return null;
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return value;
  return new Intl.DateTimeFormat("en-ZA", {
    day: "2-digit",
    month: "short",
    year: "numeric"
  }).format(date);
}

function getSafeIdentityVerificationMessage(result: VerifyWorkerIdentityResponse) {
  const normalized = normalizeStatus(result.status);

  if (result.usedCachedSaIdResult || result.usedCachedAliveDeathResult) {
    return "Already verified with a recent result.";
  }

  if (normalized === "processing") {
    return "Verification is still running and may update shortly.";
  }

  if (normalized === "providerunavailable") {
    return "Verification is temporarily unavailable. Please try again later.";
  }

  if (result.message?.trim()) {
    return result.message;
  }

  if (isIdentityVerificationAcceptableStatus(result.status)) {
    return "ID verified.";
  }

  if (normalized === "failed") {
    return "We could not verify the ID from the details provided.";
  }

  if (normalized === "requiresmanualreview" || normalized === "manualreviewrequired") {
    return "This check needs a manual Vettly review.";
  }

  return "Verification status updated.";
}

function getSafeSelfieVerificationMessage(result: VerifyWorkerSelfieResponse) {
  const normalized = normalizeStatus(result.status);

  if (result.usedCachedResult) {
    return "Already verified with a recent result.";
  }

  if (normalized === "processing") {
    return "Selfie verification is still running and may update shortly.";
  }

  if (normalized === "providerunavailable") {
    return "Selfie verification is temporarily unavailable. Please try again later.";
  }

  if (result.message?.trim()) {
    return result.message;
  }

  if (isIdentityVerificationAcceptableStatus(result.status)) {
    return "Selfie matched.";
  }

  if (normalized === "failed") {
    return "We could not match the selfie to the verified ID.";
  }

  if (normalized === "requiresmanualreview" || normalized === "manualreviewrequired") {
    return "This check needs a manual Vettly review.";
  }

  return "Selfie verification status updated.";
}
