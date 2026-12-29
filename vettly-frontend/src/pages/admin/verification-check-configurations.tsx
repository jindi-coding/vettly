import { useMemo, useState, type ReactNode } from "react";
import { createPortal } from "react-dom";
import { AlertTriangle, Pencil, Plus, RefreshCw, Save, Trash2, X } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { EmptyState } from "@/components/states/EmptyState";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Select } from "@/components/ui/select";
import {
  useCreateAdminVerificationCheckConfigurationMutation,
  useDeleteAdminVerificationCheckConfigurationMutation,
  useGetAdminVerificationCheckConfigurationsQuery,
  useUpdateAdminVerificationCheckConfigurationMutation
} from "@/features/verification/api/verificationApi";
import type {
  CreateVerificationCheckConfigurationRequest,
  VerificationCheckConfiguration
} from "@/features/verification/types/verification.types";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

const subjectTypeOptions = ["EmployerCompany", "EmployerIndividual", "Worker", "Vehicle"];

const checkTypeOptions = [
  "Identity",
  "CriminalCheck",
  "CreditCheck",
  "VehicleLookup",
  "QualificationCheck",
  "AmlPepScreening",
  "BankAccountVerification",
  "FaceMatch",
  "CipcCheck",
  "SAID",
  "CIPCCompany",
  "Licence",
  "NumberPlate",
  "VinDecode",
  "DocumentVerification",
  "AliveDeathStatus",
  "HomeAffairsIdPhoto",
  "PassportOcr",
  "FaceMatchStandard",
  "FaceMatchVerified",
  "PassiveLiveness",
  "ManualDocumentReview"
];

const providerTypeOptions = ["VerifyNow", "Manual", "SmileId", "Unknown"];

const emptyForm: CreateVerificationCheckConfigurationRequest = {
  subjectType: "EmployerCompany",
  checkType: "CIPCCompany",
  providerType: "VerifyNow",
  providerReportType: "",
  displayLabel: "",
  isEnabled: true,
  isRequired: true,
  displayOrder: 0,
  freshnessDays: null,
  maxRetries: 3,
  cooldownSeconds: 60,
  requiresCompanyDocumentsSubmitted: false,
  isBillable: true
};

function toForm(
  config: VerificationCheckConfiguration
): CreateVerificationCheckConfigurationRequest {
  return {
    subjectType: config.subjectType,
    checkType: config.checkType,
    providerType: config.providerType,
    providerReportType: config.providerReportType ?? "",
    displayLabel: config.displayLabel,
    isEnabled: config.isEnabled,
    isRequired: config.isRequired,
    displayOrder: config.displayOrder,
    freshnessDays: config.freshnessDays ?? null,
    maxRetries: config.maxRetries,
    cooldownSeconds: config.cooldownSeconds,
    requiresCompanyDocumentsSubmitted: config.requiresCompanyDocumentsSubmitted,
    isBillable: config.isBillable
  };
}

function toggleLabel(value: boolean, onLabel: string, offLabel: string) {
  return value ? onLabel : offLabel;
}

function StatusPill({
  value,
  onLabel,
  offLabel
}: {
  value: boolean;
  onLabel: string;
  offLabel: string;
}) {
  return (
    <span
      className={cn(
        "inline-flex rounded-md border px-2 py-1 text-xs font-medium",
        value
          ? "border-primary/30 bg-primary/10 text-primary"
          : "border-border bg-muted/40 text-muted-foreground"
      )}
    >
      {toggleLabel(value, onLabel, offLabel)}
    </span>
  );
}

function BooleanToggle({
  checked,
  disabled,
  offLabel,
  onChange,
  onLabel
}: {
  checked: boolean;
  disabled?: boolean;
  offLabel: string;
  onChange: (checked: boolean) => void;
  onLabel: string;
}) {
  return (
    <button
      aria-pressed={checked}
      className={cn(
        "inline-flex h-9 min-w-24 items-center justify-center rounded-md border px-3 text-xs font-medium transition-colors disabled:cursor-not-allowed disabled:opacity-50",
        checked
          ? "border-primary/30 bg-primary/10 text-primary"
          : "border-border bg-background text-muted-foreground hover:bg-muted"
      )}
      disabled={disabled}
      onClick={() => onChange(!checked)}
      type="button"
    >
      {toggleLabel(checked, onLabel, offLabel)}
    </button>
  );
}

function FormToggle({
  checked,
  label,
  onChange
}: {
  checked: boolean;
  label: string;
  onChange: (checked: boolean) => void;
}) {
  return (
    <button
      aria-pressed={checked}
      className={cn(
        "flex min-h-11 items-center justify-between gap-3 rounded-md border px-3 py-2 text-left text-sm transition-colors",
        checked
          ? "border-primary/40 bg-primary/10 text-primary"
          : "border-input bg-background text-muted-foreground"
      )}
      onClick={() => onChange(!checked)}
      type="button"
    >
      <span className="font-medium">{label}</span>
      <span
        className={cn(
          "relative h-5 w-9 rounded-full transition-colors",
          checked ? "bg-primary" : "bg-muted-foreground/30"
        )}
      >
        <span
          className={cn(
            "absolute top-0.5 h-4 w-4 rounded-full bg-background shadow transition-transform",
            checked ? "translate-x-4" : "translate-x-0.5"
          )}
        />
      </span>
    </button>
  );
}

function numericValue(value: string): number;
function numericValue(value: string, nullable: true): number | null;
function numericValue(value: string, nullable = false) {
  if (value === "" && nullable) return null;
  const parsed = Number(value);
  return Number.isFinite(parsed) ? parsed : 0;
}

function ConfigFormModal({
  children,
  isOpen,
  onClose,
  title
}: {
  children: ReactNode;
  isOpen: boolean;
  onClose: () => void;
  title: string;
}) {
  if (!isOpen || typeof document === "undefined") {
    return null;
  }

  return createPortal(
    <div className="animate-overlay-in fixed inset-0 z-[9999] flex items-center justify-center bg-black/45 p-4 backdrop-blur-sm">
      <button
        aria-label="Close configuration dialog"
        className="absolute inset-0 cursor-default"
        onClick={onClose}
        type="button"
      />
      <section
        aria-labelledby="verification-config-dialog-title"
        aria-modal="true"
        className="animate-modal-in relative flex max-h-[min(92vh,58rem)] w-[min(96vw,54rem)] flex-col overflow-hidden rounded-md border bg-card shadow-xl"
        role="dialog"
      >
        <div className="flex shrink-0 items-start justify-between gap-4 border-b p-5">
          <div>
            <h2 className="text-base font-semibold" id="verification-config-dialog-title">
              {title}
            </h2>
            <p className="mt-1 text-sm text-muted-foreground">
              Provider payloads and raw idempotency data are intentionally not shown here.
            </p>
          </div>
          <Button
            aria-label="Close configuration dialog"
            onClick={onClose}
            size="icon"
            type="button"
            variant="ghost"
          >
            <X className="h-4 w-4" aria-hidden="true" />
          </Button>
        </div>
        <div className="theme-scrollbar min-h-0 flex-1 overflow-y-auto p-5">{children}</div>
      </section>
    </div>,
    document.body
  );
}

function AdminVerificationCheckConfigurationsContent() {
  const { showToast } = useToast();
  const [subjectType, setSubjectType] = useState("EmployerCompany");
  const [selectedConfigId, setSelectedConfigId] = useState<number | null>(null);
  const [form, setForm] = useState<CreateVerificationCheckConfigurationRequest>(emptyForm);
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [isFormOpen, setIsFormOpen] = useState(false);
  const queryArgs = useMemo(() => ({ subjectType }), [subjectType]);
  const {
    data = [],
    isError,
    isFetching,
    isLoading,
    refetch
  } = useGetAdminVerificationCheckConfigurationsQuery(queryArgs);
  const [createConfig, createState] = useCreateAdminVerificationCheckConfigurationMutation();
  const [updateConfig, updateState] = useUpdateAdminVerificationCheckConfigurationMutation();
  const [deleteConfig, deleteState] = useDeleteAdminVerificationCheckConfigurationMutation();
  const selectedConfig = selectedConfigId
    ? data.find((config) => config.id === selectedConfigId)
    : null;
  const isMutating = createState.isLoading || updateState.isLoading || deleteState.isLoading;

  const sortedConfigs = useMemo(
    () =>
      [...data].sort(
        (a, b) => a.displayOrder - b.displayOrder || a.displayLabel.localeCompare(b.displayLabel)
      ),
    [data]
  );

  const updateField = <TKey extends keyof CreateVerificationCheckConfigurationRequest>(
    key: TKey,
    value: CreateVerificationCheckConfigurationRequest[TKey]
  ) => {
    setForm((current) => ({ ...current, [key]: value }));
  };

  const startCreate = () => {
    setSelectedConfigId(null);
    setApiErrors([]);
    setForm({ ...emptyForm, subjectType });
    setIsFormOpen(true);
  };

  const startEdit = (config: VerificationCheckConfiguration) => {
    setSelectedConfigId(config.id);
    setApiErrors([]);
    setForm(toForm(config));
    setIsFormOpen(true);
  };

  const handleSubjectTypeChange = (nextSubjectType: string) => {
    setSubjectType(nextSubjectType);
    setSelectedConfigId(null);
    setApiErrors([]);
    setForm({ ...emptyForm, subjectType: nextSubjectType });
    setIsFormOpen(false);
  };

  const closeForm = () => {
    if (isMutating) return;
    setIsFormOpen(false);
  };

  const saveConfig = async () => {
    if (!form.displayLabel.trim() || !form.checkType.trim() || !form.providerType.trim()) {
      setApiErrors(["Display label, check type, and provider type are required."]);
      return;
    }

    try {
      setApiErrors([]);
      if (selectedConfig) {
        const updated = await updateConfig({ id: selectedConfig.id, body: form }).unwrap();
        setForm(toForm(updated));
        showToast({
          title: "Configuration updated",
          description: "Verification requirements will reflect this after status refresh.",
          variant: "success"
        });
      } else {
        const created = await createConfig(form).unwrap();
        setSelectedConfigId(created.id);
        setForm(toForm(created));
        showToast({
          title: "Configuration created",
          description: "The check configuration is now available for this subject type.",
          variant: "success"
        });
      }
      setIsFormOpen(false);
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  const patchConfig = async (
    config: VerificationCheckConfiguration,
    patch: Partial<CreateVerificationCheckConfigurationRequest>,
    successMessage: string
  ) => {
    try {
      setApiErrors([]);
      const updated = await updateConfig({
        id: config.id,
        body: { ...toForm(config), ...patch }
      }).unwrap();
      if (selectedConfigId === config.id) {
        setForm(toForm(updated));
      }
      showToast({
        title: successMessage,
        description: "Employer verification requirements update on the next status refresh.",
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  const removeConfig = async (config: VerificationCheckConfiguration) => {
    const confirmed = window.confirm(
      `Delete "${config.displayLabel}"? This permanently removes the configuration. Disabling is safer when you only want to hide a requirement.`
    );

    if (!confirmed) return;

    try {
      setApiErrors([]);
      await deleteConfig(config.id).unwrap();
      if (selectedConfigId === config.id) {
        setSelectedConfigId(null);
        setForm({ ...emptyForm, subjectType });
        setIsFormOpen(false);
      }
      showToast({
        title: "Configuration deleted",
        description: "The verification check configuration was removed.",
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  };

  return (
    <DashboardLayout
      title="Verification check configurations"
      description="Control which verification checks appear for each subject type and how provider requests are retried."
    >
      <div className="space-y-5">
        <section className="rounded-md border bg-card p-4">
          <div className="flex flex-col gap-4 lg:flex-row lg:items-end lg:justify-between">
            <div className="grid gap-3 sm:grid-cols-[minmax(14rem,18rem)_auto] sm:items-end">
              <label className="text-sm font-medium" htmlFor="subject-type-filter">
                Subject type
                <Select
                  className="mt-2"
                  id="subject-type-filter"
                  onChange={(event) => handleSubjectTypeChange(event.target.value)}
                  value={subjectType}
                >
                  {subjectTypeOptions.map((option) => (
                    <option key={option} value={option}>
                      {option}
                    </option>
                  ))}
                </Select>
              </label>
              <Button onClick={startCreate} type="button" variant="outline">
                <Plus className="h-4 w-4" aria-hidden="true" />
                New configuration
              </Button>
            </div>
            <Button
              disabled={isFetching}
              onClick={() => void refetch()}
              type="button"
              variant="outline"
            >
              <RefreshCw
                className={cn("h-4 w-4", isFetching ? "animate-spin" : "")}
                aria-hidden="true"
              />
              Refresh
            </Button>
          </div>
        </section>

        <div className="flex items-start gap-3 rounded-md border border-amber-300 bg-amber-50 p-4 text-sm text-amber-900">
          <AlertTriangle className="mt-0.5 h-4 w-4 shrink-0" aria-hidden="true" />
          <p>
            Disabling a check removes it from employer verification requirements after the next
            status refresh. Delete only when the configuration should no longer exist.
          </p>
        </div>

        {apiErrors.length && !isFormOpen ? (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
            {apiErrors.map((message) => (
              <p key={message}>{message}</p>
            ))}
          </div>
        ) : null}

        {isLoading ? <LoadingState label="Loading verification check configurations" /> : null}

        {!isLoading && isError ? (
          <ErrorState
            description="Unable to load verification check configurations."
            onRetry={() => void refetch()}
          />
        ) : null}

        {!isLoading && !isError ? (
          <div className="grid gap-5">
            <section className="min-w-0 rounded-md border bg-card">
              <div className="flex flex-col gap-1 border-b p-4 sm:flex-row sm:items-center sm:justify-between">
                <div>
                  <h2 className="text-base font-semibold">Configured checks</h2>
                  <p className="text-sm text-muted-foreground">
                    {sortedConfigs.length} configuration{sortedConfigs.length === 1 ? "" : "s"} for{" "}
                    {subjectType}
                  </p>
                </div>
              </div>

              {!sortedConfigs.length ? (
                <div className="p-6">
                  <EmptyState
                    title="No check configurations"
                    description="Create the first verification check configuration for this subject type."
                  />
                </div>
              ) : (
                <div className="theme-scrollbar overflow-x-auto">
                  <table className="w-full min-w-[78rem] border-collapse text-sm">
                    <thead className="bg-muted/40 text-left text-xs uppercase text-muted-foreground">
                      <tr>
                        <th className="px-4 py-3 font-medium">Display label</th>
                        <th className="px-3 py-3 font-medium">Check type</th>
                        <th className="px-3 py-3 font-medium">Provider</th>
                        <th className="px-3 py-3 font-medium">Report type</th>
                        <th className="px-3 py-3 font-medium">Enabled</th>
                        <th className="px-3 py-3 font-medium">Required</th>
                        <th className="px-3 py-3 font-medium">Billing</th>
                        <th className="px-3 py-3 text-right font-medium">Order</th>
                        <th className="px-3 py-3 text-right font-medium">Freshness</th>
                        <th className="px-3 py-3 text-right font-medium">Retries</th>
                        <th className="px-3 py-3 text-right font-medium">Cooldown</th>
                        <th className="px-3 py-3 font-medium">Company docs</th>
                        <th className="px-4 py-3 text-right font-medium">Actions</th>
                      </tr>
                    </thead>
                    <tbody>
                      {sortedConfigs.map((config) => (
                        <tr className="border-t align-middle" key={config.id}>
                          <td className="max-w-56 px-4 py-3">
                            <button
                              className="truncate text-left font-medium hover:text-primary"
                              onClick={() => startEdit(config)}
                              type="button"
                            >
                              {config.displayLabel}
                            </button>
                          </td>
                          <td className="px-3 py-3 text-muted-foreground">{config.checkType}</td>
                          <td className="px-3 py-3 text-muted-foreground">{config.providerType}</td>
                          <td className="px-3 py-3 text-muted-foreground">
                            {config.providerReportType || "Not set"}
                          </td>
                          <td className="px-3 py-3">
                            <BooleanToggle
                              checked={config.isEnabled}
                              disabled={isMutating}
                              offLabel="Disabled"
                              onChange={(checked) =>
                                patchConfig(
                                  config,
                                  { isEnabled: checked },
                                  checked ? "Check enabled" : "Check disabled"
                                )
                              }
                              onLabel="Enabled"
                            />
                          </td>
                          <td className="px-3 py-3">
                            <BooleanToggle
                              checked={config.isRequired}
                              disabled={isMutating}
                              offLabel="Optional"
                              onChange={(checked) =>
                                patchConfig(
                                  config,
                                  { isRequired: checked },
                                  checked ? "Check required" : "Check optional"
                                )
                              }
                              onLabel="Required"
                            />
                          </td>
                          <td className="px-3 py-3">
                            <BooleanToggle
                              checked={config.isBillable}
                              disabled={isMutating}
                              offLabel="Free"
                              onChange={(checked) =>
                                patchConfig(
                                  config,
                                  { isBillable: checked },
                                  checked ? "Check marked billable" : "Check marked free"
                                )
                              }
                              onLabel="Billable"
                            />
                          </td>
                          <td className="px-3 py-3 text-right tabular-nums">
                            {config.displayOrder}
                          </td>
                          <td className="px-3 py-3 text-right tabular-nums">
                            {config.freshnessDays ?? "None"}
                          </td>
                          <td className="px-3 py-3 text-right tabular-nums">{config.maxRetries}</td>
                          <td className="px-3 py-3 text-right tabular-nums">
                            {config.cooldownSeconds}
                          </td>
                          <td className="px-3 py-3">
                            <StatusPill
                              offLabel="No"
                              onLabel="Required"
                              value={config.requiresCompanyDocumentsSubmitted}
                            />
                          </td>
                          <td className="px-4 py-3">
                            <div className="flex justify-end gap-2">
                              <Button
                                aria-label={`Edit ${config.displayLabel}`}
                                onClick={() => startEdit(config)}
                                size="icon"
                                type="button"
                                variant="ghost"
                              >
                                <Pencil className="h-4 w-4" aria-hidden="true" />
                              </Button>
                              <Button
                                aria-label={`Delete ${config.displayLabel}`}
                                disabled={isMutating}
                                onClick={() => void removeConfig(config)}
                                size="icon"
                                type="button"
                                variant="ghost"
                              >
                                <Trash2 className="h-4 w-4 text-destructive" aria-hidden="true" />
                              </Button>
                            </div>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
            </section>

            <ConfigFormModal
              isOpen={isFormOpen}
              onClose={closeForm}
              title={selectedConfig ? "Edit configuration" : "Create configuration"}
            >
              {selectedConfig ? (
                <StatusPill
                  offLabel="Disabled"
                  onLabel="Enabled"
                  value={selectedConfig.isEnabled}
                />
              ) : null}
              {apiErrors.length ? (
                <div className="mt-4 rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
                  {apiErrors.map((message) => (
                    <p key={message}>{message}</p>
                  ))}
                </div>
              ) : null}

              <div className="mt-4 space-y-4">
                <label className="block text-sm font-medium" htmlFor="config-subject-type">
                  Subject type
                  <Select
                    className="mt-2"
                    id="config-subject-type"
                    onChange={(event) => updateField("subjectType", event.target.value)}
                    value={form.subjectType}
                  >
                    {subjectTypeOptions.map((option) => (
                      <option key={option} value={option}>
                        {option}
                      </option>
                    ))}
                  </Select>
                </label>

                <label className="block text-sm font-medium" htmlFor="config-check-type">
                  Check type
                  <Select
                    className="mt-2"
                    id="config-check-type"
                    onChange={(event) => updateField("checkType", event.target.value)}
                    value={form.checkType}
                  >
                    {checkTypeOptions.map((option) => (
                      <option key={option} value={option}>
                        {option}
                      </option>
                    ))}
                  </Select>
                </label>

                <label className="block text-sm font-medium" htmlFor="config-display-label">
                  Display label
                  <Input
                    className="mt-2"
                    id="config-display-label"
                    onChange={(event) => updateField("displayLabel", event.target.value)}
                    value={form.displayLabel}
                  />
                </label>

                <div className="grid gap-4 sm:grid-cols-2">
                  <label className="block text-sm font-medium" htmlFor="config-provider-type">
                    Provider type
                    <Select
                      className="mt-2"
                      id="config-provider-type"
                      onChange={(event) => updateField("providerType", event.target.value)}
                      value={form.providerType}
                    >
                      {providerTypeOptions.map((option) => (
                        <option key={option} value={option}>
                          {option}
                        </option>
                      ))}
                    </Select>
                  </label>

                  <label
                    className="block text-sm font-medium"
                    htmlFor="config-provider-report-type"
                  >
                    Provider report type
                    <Input
                      className="mt-2"
                      id="config-provider-report-type"
                      onChange={(event) =>
                        updateField("providerReportType", event.target.value || null)
                      }
                      value={form.providerReportType ?? ""}
                    />
                  </label>
                </div>

                <div className="grid gap-4 sm:grid-cols-2">
                  <label className="block text-sm font-medium" htmlFor="config-display-order">
                    Display order
                    <Input
                      className="mt-2"
                      id="config-display-order"
                      min={0}
                      onChange={(event) =>
                        updateField("displayOrder", numericValue(event.target.value))
                      }
                      type="number"
                      value={form.displayOrder}
                    />
                  </label>
                  <label className="block text-sm font-medium" htmlFor="config-freshness-days">
                    Freshness days
                    <Input
                      className="mt-2"
                      id="config-freshness-days"
                      min={0}
                      onChange={(event) =>
                        updateField("freshnessDays", numericValue(event.target.value, true))
                      }
                      placeholder="No expiry"
                      type="number"
                      value={form.freshnessDays ?? ""}
                    />
                  </label>
                  <label className="block text-sm font-medium" htmlFor="config-max-retries">
                    Max retries
                    <Input
                      className="mt-2"
                      id="config-max-retries"
                      min={0}
                      onChange={(event) =>
                        updateField("maxRetries", numericValue(event.target.value))
                      }
                      type="number"
                      value={form.maxRetries}
                    />
                  </label>
                  <label className="block text-sm font-medium" htmlFor="config-cooldown-seconds">
                    Cooldown seconds
                    <Input
                      className="mt-2"
                      id="config-cooldown-seconds"
                      min={0}
                      onChange={(event) =>
                        updateField("cooldownSeconds", numericValue(event.target.value))
                      }
                      type="number"
                      value={form.cooldownSeconds}
                    />
                  </label>
                </div>

                <div className="grid gap-2">
                  <FormToggle
                    checked={form.isEnabled}
                    label="Enabled"
                    onChange={(checked) => updateField("isEnabled", checked)}
                  />
                  <FormToggle
                    checked={form.isRequired}
                    label="Required for completion"
                    onChange={(checked) => updateField("isRequired", checked)}
                  />
                  <FormToggle
                    checked={form.isBillable}
                    label="Billable provider action"
                    onChange={(checked) => updateField("isBillable", checked)}
                  />
                  <FormToggle
                    checked={form.requiresCompanyDocumentsSubmitted}
                    label="Requires company documents submitted"
                    onChange={(checked) =>
                      updateField("requiresCompanyDocumentsSubmitted", checked)
                    }
                  />
                </div>

                <div className="flex flex-col gap-2 sm:flex-row sm:justify-end">
                  {selectedConfig ? (
                    <Button
                      disabled={isMutating}
                      onClick={() => void removeConfig(selectedConfig)}
                      type="button"
                      variant="outline"
                    >
                      <Trash2 className="h-4 w-4" aria-hidden="true" />
                      Delete
                    </Button>
                  ) : null}
                  <Button disabled={isMutating} onClick={() => void saveConfig()} type="button">
                    <Save className="h-4 w-4" aria-hidden="true" />
                    {isMutating
                      ? "Saving"
                      : selectedConfig
                        ? "Save changes"
                        : "Create configuration"}
                  </Button>
                </div>
              </div>
            </ConfigFormModal>
          </div>
        ) : null}
      </div>
    </DashboardLayout>
  );
}

export default function AdminVerificationCheckConfigurationsPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <AdminVerificationCheckConfigurationsContent />
    </RequireAuth>
  );
}
