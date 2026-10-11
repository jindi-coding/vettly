import { useState } from "react";
import {
  AlertTriangle,
  BarChart3,
  CheckCircle2,
  Edit2,
  Plus,
  Power,
  PowerOff,
  Users,
  Wallet
} from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import {
  useCreateBillingPlanMutation,
  useGetAdminBillingDashboardQuery,
  useGetAllBillingPlansQuery,
  useGetAllEmployerSubscriptionsQuery,
  useGetAllWorkerAccessQuery,
  useSetPlanActiveMutation,
  useUpdateBillingPlanMutation
} from "@/features/billing/api/billingApi";
import type { BillingPlanDto, CreatePlanRequest } from "@/features/billing/types/billing.types";
import { formatDate, formatMoney, getStatusClasses } from "@/features/billing/utils/billing.utils";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

const PLAN_TYPES = [
  "EmployerAccess",
  "UnlockPackage",
  "HireCreditsPackage",
  "WorkerVerification",
  "PremiumSupport",
  "Subscription",
  "OneTime"
] as const;

type Tab = "plans" | "employer" | "worker";

function StatusBadge({ status }: { status: string }) {
  return (
    <span
      className={cn(
        "inline-flex items-center rounded-md border px-2.5 py-1 text-xs font-medium capitalize",
        getStatusClasses(status)
      )}
    >
      {status}
    </span>
  );
}

function StatCard({
  label,
  value,
  icon: Icon,
  highlight
}: {
  label: string;
  value: string | number;
  icon: React.ElementType;
  highlight?: boolean;
}) {
  return (
    <div className={cn("rounded-md border bg-card p-5 shadow-sm", highlight && "border-amber-300")}>
      <div className="flex items-center gap-2 text-muted-foreground">
        <Icon className="h-4 w-4" aria-hidden="true" />
        <p className="text-xs font-medium">{label}</p>
      </div>
      <p className={cn("mt-2 text-2xl font-bold", highlight && "text-amber-700")}>{value}</p>
    </div>
  );
}

function DashboardStats() {
  const query = useGetAdminBillingDashboardQuery();

  if (query.isLoading) return <LoadingState label="Loading billing statistics" />;
  if (query.isError)
    return (
      <ErrorState
        description="Unable to load billing statistics."
        onRetry={() => void query.refetch()}
      />
    );
  if (!query.data) return null;

  const d = query.data;
  const totalExpiring = d.subscriptionsExpiringIn7Days + d.workerAccessExpiringIn7Days;

  return (
    <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
      <StatCard
        icon={CheckCircle2}
        label="Active employer subscriptions"
        value={d.totalActiveEmployerSubscriptions}
      />
      <StatCard icon={Users} label="Active worker access" value={d.totalActiveWorkerAccess} />
      <StatCard
        icon={Wallet}
        label="Revenue this month"
        value={formatMoney(d.totalRevenueThisMonth)}
      />
      <StatCard
        highlight={totalExpiring > 0}
        icon={AlertTriangle}
        label="Expiring in 7 days"
        value={totalExpiring}
      />
      <StatCard icon={BarChart3} label="Active plans" value={d.totalActivePlans} />
      <StatCard
        icon={BarChart3}
        label="Profile view credits issued"
        value={d.totalUnlockCreditsIssued}
      />
      <StatCard
        icon={BarChart3}
        label="Profile view credits used"
        value={d.totalUnlockCreditsConsumed}
      />
      <StatCard icon={Wallet} label="Total revenue" value={formatMoney(d.totalRevenueAllTime)} />
    </div>
  );
}

const EMPTY_PLAN: CreatePlanRequest = {
  code: "",
  name: "",
  description: "",
  planType: "EmployerAccess",
  durationDays: 0,
  creditAmount: 0,
  viewCreditAmount: 0,
  hireCreditAmount: 0,
  price: 0,
  currency: "ZAR",
  isRecurring: false,
  displayOrder: 0
};

function PlanModal({ plan, onClose }: { plan: BillingPlanDto | null; onClose: () => void }) {
  const { showToast } = useToast();
  const [form, setForm] = useState<CreatePlanRequest>(
    plan
      ? {
          code: plan.code,
          name: plan.name,
          description: plan.description,
          planType: plan.planType,
          durationDays: plan.durationDays,
          creditAmount: plan.creditAmount,
          viewCreditAmount: plan.viewCreditAmount,
          hireCreditAmount: plan.hireCreditAmount,
          price: plan.price,
          currency: plan.currency,
          isRecurring: plan.isRecurring,
          displayOrder: plan.displayOrder
        }
      : EMPTY_PLAN
  );
  const [errors, setErrors] = useState<string[]>([]);

  const [createPlan, createState] = useCreateBillingPlanMutation();
  const [updatePlan, updateState] = useUpdateBillingPlanMutation();
  const isBusy = createState.isLoading || updateState.isLoading;

  const set = <K extends keyof CreatePlanRequest>(key: K, value: CreatePlanRequest[K]) => {
    setForm((prev) => ({ ...prev, [key]: value }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setErrors([]);

    try {
      if (plan) {
        await updatePlan({ id: plan.id, ...form }).unwrap();
        showToast({ title: "Plan updated", variant: "success" });
      } else {
        await createPlan(form).unwrap();
        showToast({ title: "Plan created", variant: "success" });
      }
      onClose();
    } catch (error) {
      setErrors(getApiErrorMessages(error));
    }
  };

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4"
      onClick={onClose}
    >
      <div
        className="w-full max-w-lg overflow-y-auto rounded-lg bg-background shadow-xl"
        onClick={(e) => e.stopPropagation()}
        style={{ maxHeight: "90vh" }}
      >
        <div className="border-b px-6 py-4">
          <h2 className="text-base font-semibold">{plan ? "Edit plan" : "Create plan"}</h2>
        </div>

        <form className="space-y-4 px-6 py-5" onSubmit={(e) => void handleSubmit(e)}>
          {errors.length > 0 && (
            <div className="rounded-md border border-destructive/30 bg-destructive/5 p-3 text-sm text-destructive">
              {errors.map((msg) => (
                <p key={msg}>{msg}</p>
              ))}
            </div>
          )}

          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-1.5">
              <Label htmlFor="plan-name">Name</Label>
              <Input
                id="plan-name"
                onChange={(e) => set("name", e.target.value)}
                placeholder="e.g. Employer Basic"
                required
                value={form.name}
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="plan-code">Code</Label>
              <Input
                id="plan-code"
                onChange={(e) => set("code", e.target.value)}
                placeholder="e.g. EMPLOYER_BASIC"
                required
                value={form.code}
              />
            </div>
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="plan-description">Description</Label>
            <Textarea
              id="plan-description"
              onChange={(e) => set("description", e.target.value)}
              placeholder="Brief description of this plan"
              rows={2}
              value={form.description}
            />
          </div>

          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-1.5">
              <Label htmlFor="plan-type">Plan type</Label>
              <select
                className="flex h-11 w-full rounded-md border border-input bg-transparent px-3 py-1 text-sm shadow-sm transition-colors focus-visible:outline-none focus-visible:ring-1 focus-visible:ring-ring"
                id="plan-type"
                onChange={(e) => set("planType", e.target.value)}
                value={form.planType}
              >
                {PLAN_TYPES.map((t) => (
                  <option key={t} value={t}>
                    {t.replace(/([A-Z])/g, " $1").trim()}
                  </option>
                ))}
              </select>
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="plan-currency">Currency</Label>
              <Input
                id="plan-currency"
                maxLength={3}
                onChange={(e) => set("currency", e.target.value.toUpperCase())}
                placeholder="ZAR"
                required
                value={form.currency}
              />
            </div>
          </div>

          <div className="grid gap-4 sm:grid-cols-3">
            <div className="space-y-1.5">
              <Label htmlFor="plan-price">Price</Label>
              <Input
                id="plan-price"
                min={0}
                onChange={(e) => set("price", Number(e.target.value))}
                required
                step={0.01}
                type="number"
                value={form.price}
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="plan-days">Duration (days)</Label>
              <Input
                id="plan-days"
                min={0}
                onChange={(e) => set("durationDays", Number(e.target.value))}
                type="number"
                value={form.durationDays}
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="plan-view-credits">View credits</Label>
              <Input
                id="plan-view-credits"
                min={0}
                onChange={(e) => set("viewCreditAmount", Number(e.target.value))}
                type="number"
                value={form.viewCreditAmount}
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="plan-hire-credits">Hire credits</Label>
              <Input
                id="plan-hire-credits"
                min={0}
                onChange={(e) => set("hireCreditAmount", Number(e.target.value))}
                type="number"
                value={form.hireCreditAmount}
              />
            </div>
          </div>

          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-1.5">
              <Label htmlFor="plan-order">Display order</Label>
              <Input
                id="plan-order"
                min={0}
                onChange={(e) => set("displayOrder", Number(e.target.value))}
                type="number"
                value={form.displayOrder}
              />
            </div>
            <div className="flex items-end pb-1">
              <label className="flex min-h-11 cursor-pointer items-center gap-2 text-sm">
                <input
                  checked={form.isRecurring}
                  className="h-5 w-5 rounded border-input"
                  onChange={(e) => set("isRecurring", e.target.checked)}
                  type="checkbox"
                />
                Recurring
              </label>
            </div>
          </div>

          <div className="flex justify-end gap-3 border-t pt-4">
            <Button onClick={onClose} type="button" variant="outline">
              Cancel
            </Button>
            <Button disabled={isBusy} type="submit">
              {isBusy ? "Saving…" : plan ? "Save changes" : "Create plan"}
            </Button>
          </div>
        </form>
      </div>
    </div>
  );
}

function PlansTab() {
  const { showToast } = useToast();
  const [editingPlan, setEditingPlan] = useState<BillingPlanDto | null | undefined>(undefined);
  const plansQuery = useGetAllBillingPlansQuery();
  const [setPlanActive] = useSetPlanActiveMutation();

  const toggleActive = async (plan: BillingPlanDto) => {
    try {
      await setPlanActive({ id: plan.id, active: !plan.isActive }).unwrap();
      showToast({
        title: plan.isActive ? "Plan deactivated" : "Plan activated",
        variant: "success"
      });
    } catch (error) {
      showToast({ title: getApiErrorMessages(error)[0] ?? "Action failed", variant: "error" });
    }
  };

  if (plansQuery.isLoading) return <LoadingState label="Loading plans" />;
  if (plansQuery.isError)
    return (
      <ErrorState description="Unable to load plans." onRetry={() => void plansQuery.refetch()} />
    );

  const plans = plansQuery.data ?? [];

  const sortedPlans = plans.slice().sort((a, b) => a.displayOrder - b.displayOrder);

  return (
    <>
      {editingPlan !== undefined && (
        <PlanModal onClose={() => setEditingPlan(undefined)} plan={editingPlan} />
      )}

      <div className="mb-4 flex items-center justify-between gap-3">
        <p className="text-sm text-muted-foreground">
          {plans.length} plan{plans.length === 1 ? "" : "s"}
        </p>
        <Button onClick={() => setEditingPlan(null)} size="sm" type="button">
          <Plus className="mr-2 h-4 w-4" aria-hidden="true" />
          Create plan
        </Button>
      </div>

      {plans.length === 0 ? (
        <div className="rounded-md border border-dashed bg-card p-8 text-center">
          <p className="font-medium">No billing plans</p>
          <p className="mt-1 text-sm text-muted-foreground">
            Create your first plan to get started.
          </p>
        </div>
      ) : (
        <div className="overflow-hidden rounded-md border">
          <div className="divide-y md:hidden">
            {sortedPlans.map((plan) => (
              <article className={cn("bg-card p-4", !plan.isActive && "opacity-60")} key={plan.id}>
                <div className="flex items-start justify-between gap-3">
                  <div className="min-w-0">
                    <p className="font-medium">{plan.name}</p>
                    <p className="truncate font-mono text-xs text-muted-foreground">{plan.code}</p>
                  </div>
                  <StatusBadge status={plan.isActive ? "Active" : "Inactive"} />
                </div>
                <dl className="mt-4 grid gap-3 text-sm">
                  <div className="flex justify-between gap-4">
                    <dt className="text-muted-foreground">Type</dt>
                    <dd className="text-right font-medium">
                      {plan.planType.replace(/([A-Z])/g, " $1").trim()}
                    </dd>
                  </div>
                  <div className="flex justify-between gap-4">
                    <dt className="text-muted-foreground">Price</dt>
                    <dd className="font-medium">{formatMoney(plan.price, plan.currency)}</dd>
                  </div>
                  <div className="flex justify-between gap-4">
                    <dt className="text-muted-foreground">Credits</dt>
                    <dd>
                      {plan.viewCreditAmount || plan.hireCreditAmount
                        ? `${plan.viewCreditAmount} / ${plan.hireCreditAmount}`
                        : "None"}
                    </dd>
                  </div>
                  <div className="flex justify-between gap-4">
                    <dt className="text-muted-foreground">Duration</dt>
                    <dd>{plan.durationDays > 0 ? `${plan.durationDays}d` : "None"}</dd>
                  </div>
                </dl>
                <div className="mt-4 grid grid-cols-2 gap-2">
                  <Button onClick={() => setEditingPlan(plan)} type="button" variant="outline">
                    <Edit2 className="h-4 w-4" aria-hidden="true" />
                    Edit
                  </Button>
                  <Button
                    onClick={() => void toggleActive(plan)}
                    type="button"
                    variant={plan.isActive ? "destructive" : "outline"}
                  >
                    {plan.isActive ? (
                      <PowerOff className="h-4 w-4" aria-hidden="true" />
                    ) : (
                      <Power className="h-4 w-4" aria-hidden="true" />
                    )}
                    {plan.isActive ? "Deactivate" : "Activate"}
                  </Button>
                </div>
              </article>
            ))}
          </div>
          <div className="hidden overflow-x-auto md:block">
            <table className="w-full text-sm">
              <thead className="border-b bg-muted/30">
                <tr className="text-left text-xs text-muted-foreground">
                  <th className="px-4 py-3 font-medium">Name</th>
                  <th className="px-4 py-3 font-medium">Type</th>
                  <th className="px-4 py-3 font-medium">Price</th>
                  <th className="px-4 py-3 font-medium">Credits (view / hire)</th>
                  <th className="px-4 py-3 font-medium">Duration</th>
                  <th className="px-4 py-3 font-medium">Status</th>
                  <th className="px-4 py-3 font-medium">Actions</th>
                </tr>
              </thead>
              <tbody className="divide-y">
                {sortedPlans.map((plan) => (
                  <tr key={plan.id} className={cn(!plan.isActive && "opacity-60")}>
                    <td className="px-4 py-3">
                      <p className="font-medium">{plan.name}</p>
                      <p className="font-mono text-xs text-muted-foreground">{plan.code}</p>
                    </td>
                    <td className="px-4 py-3 text-muted-foreground">
                      {plan.planType.replace(/([A-Z])/g, " $1").trim()}
                    </td>
                    <td className="px-4 py-3 font-medium">
                      {formatMoney(plan.price, plan.currency)}
                    </td>
                    <td className="px-4 py-3">
                      {plan.viewCreditAmount || plan.hireCreditAmount
                        ? `${plan.viewCreditAmount} / ${plan.hireCreditAmount}`
                        : "—"}
                    </td>
                    <td className="px-4 py-3">
                      {plan.durationDays > 0 ? `${plan.durationDays}d` : "—"}
                    </td>
                    <td className="px-4 py-3">
                      <StatusBadge status={plan.isActive ? "Active" : "Inactive"} />
                    </td>
                    <td className="px-4 py-3">
                      <div className="flex items-center gap-2">
                        <Button
                          aria-label="Edit plan"
                          onClick={() => setEditingPlan(plan)}
                          size="icon"
                          type="button"
                          variant="ghost"
                        >
                          <Edit2 className="h-4 w-4" aria-hidden="true" />
                        </Button>
                        <Button
                          aria-label={plan.isActive ? "Deactivate plan" : "Activate plan"}
                          className={cn(
                            plan.isActive
                              ? "text-destructive hover:text-destructive"
                              : "text-green-700 hover:text-green-700"
                          )}
                          onClick={() => void toggleActive(plan)}
                          size="icon"
                          type="button"
                          variant="ghost"
                        >
                          {plan.isActive ? (
                            <PowerOff className="h-4 w-4" aria-hidden="true" />
                          ) : (
                            <Power className="h-4 w-4" aria-hidden="true" />
                          )}
                        </Button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </>
  );
}

function EmployerSubscriptionsTab() {
  const query = useGetAllEmployerSubscriptionsQuery();

  if (query.isLoading) return <LoadingState label="Loading employer subscriptions" />;
  if (query.isError)
    return (
      <ErrorState
        description="Unable to load subscriptions."
        onRetry={() => void query.refetch()}
      />
    );

  const subscriptions = query.data ?? [];

  return subscriptions.length === 0 ? (
    <p className="text-sm text-muted-foreground">No employer subscriptions found.</p>
  ) : (
    <div className="overflow-hidden rounded-md border">
      <div className="divide-y md:hidden">
        {subscriptions.map((sub) => (
          <article className="bg-card p-4" key={sub.id}>
            <div className="flex items-start justify-between gap-3">
              <p className="font-medium">{sub.planName}</p>
              <StatusBadge status={sub.status} />
            </div>
            <dl className="mt-4 grid gap-3 text-sm">
              <div className="flex justify-between gap-4">
                <dt className="text-muted-foreground">Expires</dt>
                <dd className="text-right">{formatDate(sub.expiresAt)}</dd>
              </div>
              <div className="flex justify-between gap-4">
                <dt className="text-muted-foreground">Credits</dt>
                <dd className="font-medium">
                  {sub.remainingCredits} / {sub.totalCredits}
                </dd>
              </div>
            </dl>
          </article>
        ))}
      </div>
      <div className="hidden overflow-x-auto md:block">
        <table className="w-full text-sm">
          <thead className="border-b bg-muted/30">
            <tr className="text-left text-xs text-muted-foreground">
              <th className="px-4 py-3 font-medium">Plan</th>
              <th className="px-4 py-3 font-medium">Status</th>
              <th className="px-4 py-3 font-medium">Expires</th>
              <th className="px-4 py-3 font-medium">Profile view credits remaining</th>
            </tr>
          </thead>
          <tbody className="divide-y">
            {subscriptions.map((sub) => (
              <tr key={sub.id}>
                <td className="px-4 py-3 font-medium">{sub.planName}</td>
                <td className="px-4 py-3">
                  <StatusBadge status={sub.status} />
                </td>
                <td className="px-4 py-3 text-muted-foreground">{formatDate(sub.expiresAt)}</td>
                <td className="px-4 py-3">
                  {sub.remainingCredits} / {sub.totalCredits}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}

function WorkerAccessTab() {
  const query = useGetAllWorkerAccessQuery();

  if (query.isLoading) return <LoadingState label="Loading worker access records" />;
  if (query.isError)
    return (
      <ErrorState
        description="Unable to load worker access records."
        onRetry={() => void query.refetch()}
      />
    );

  const records = query.data ?? [];

  return records.length === 0 ? (
    <p className="text-sm text-muted-foreground">No worker access records found.</p>
  ) : (
    <div className="overflow-hidden rounded-md border">
      <div className="divide-y md:hidden">
        {records.map((record) => (
          <article className="bg-card p-4" key={record.id}>
            <div className="flex items-start justify-between gap-3">
              <p className="font-medium">{record.planName}</p>
              <StatusBadge status={record.status} />
            </div>
            <dl className="mt-4 grid gap-3 text-sm">
              <div className="flex justify-between gap-4">
                <dt className="text-muted-foreground">Started</dt>
                <dd className="text-right">{formatDate(record.startDate)}</dd>
              </div>
              <div className="flex justify-between gap-4">
                <dt className="text-muted-foreground">Expires</dt>
                <dd className="text-right">{formatDate(record.expiresAt)}</dd>
              </div>
            </dl>
          </article>
        ))}
      </div>
      <div className="hidden overflow-x-auto md:block">
        <table className="w-full text-sm">
          <thead className="border-b bg-muted/30">
            <tr className="text-left text-xs text-muted-foreground">
              <th className="px-4 py-3 font-medium">Plan</th>
              <th className="px-4 py-3 font-medium">Status</th>
              <th className="px-4 py-3 font-medium">Started</th>
              <th className="px-4 py-3 font-medium">Expires</th>
            </tr>
          </thead>
          <tbody className="divide-y">
            {records.map((record) => (
              <tr key={record.id}>
                <td className="px-4 py-3 font-medium">{record.planName}</td>
                <td className="px-4 py-3">
                  <StatusBadge status={record.status} />
                </td>
                <td className="px-4 py-3 text-muted-foreground">{formatDate(record.startDate)}</td>
                <td className="px-4 py-3 text-muted-foreground">{formatDate(record.expiresAt)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}

const TAB_LABELS: Record<Tab, string> = {
  plans: "Plans",
  employer: "Employer subscriptions",
  worker: "Worker access"
};

function AdminBillingContent() {
  const [activeTab, setActiveTab] = useState<Tab>("plans");

  return (
    <DashboardLayout
      title="Billing overview"
      description="Monitor subscriptions, access, and billing plans."
    >
      <div className="space-y-8">
        <DashboardStats />

        <div>
          <div className="flex gap-1 border-b">
            {(Object.keys(TAB_LABELS) as Tab[]).map((tab) => (
              <button
                className={cn(
                  "px-4 py-2.5 text-sm font-medium transition-colors",
                  activeTab === tab
                    ? "border-b-2 border-primary text-foreground"
                    : "text-muted-foreground hover:text-foreground"
                )}
                key={tab}
                onClick={() => setActiveTab(tab)}
                type="button"
              >
                {TAB_LABELS[tab]}
              </button>
            ))}
          </div>

          <div className="mt-6">
            {activeTab === "plans" && <PlansTab />}
            {activeTab === "employer" && <EmployerSubscriptionsTab />}
            {activeTab === "worker" && <WorkerAccessTab />}
          </div>
        </div>
      </div>
    </DashboardLayout>
  );
}

export default function AdminBillingPage() {
  return (
    <RequireAuth roles={["admin"]}>
      <AdminBillingContent />
    </RequireAuth>
  );
}
