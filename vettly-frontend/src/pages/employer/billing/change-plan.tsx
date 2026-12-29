import Link from "next/link";
import { useMemo, useState } from "react";
import { CheckCircle2 } from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useChangeSubscriptionPlanMutation,
  useGetSubscriptionPaymentQuery,
  useGetSubscriptionPlansQuery
} from "@/features/employers/api/employersApi";
import type { SubscriptionPlan } from "@/features/employers/types/employer.types";
import {
  moneyAmountsEqual,
  paymentAmountMismatchMessage
} from "@/features/billing/utils/billing.utils";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

function formatMoney(amount?: number, currency?: string) {
  return new Intl.NumberFormat("en-ZA", {
    style: "currency",
    currency: currency || "ZAR"
  }).format(amount ?? 0);
}

function getPaymentStatus(status: string | number | undefined) {
  const s = String(status ?? "").toLowerCase();

  if (s === "3" || s === "completed" || s === "paid" || s === "success") {
    return "completed";
  }

  if (
    s === "4" ||
    s === "failed" ||
    s === "5" ||
    s === "cancelled" ||
    s === "canceled" ||
    s === "expired"
  ) {
    return "failed";
  }

  if (s === "1" || s === "pending" || s === "2" || s === "processing") {
    return "pending";
  }

  return "idle";
}

function PlanCard({
  plan,
  tag,
  disabled,
  onChoose
}: {
  plan: SubscriptionPlan;
  tag: "Upgrade" | "Downgrade" | null;
  disabled: boolean;
  onChoose: () => void;
}) {
  return (
    <article className={cn("flex flex-col rounded-md border bg-card p-5 shadow-sm")}>
      <div className="flex items-start justify-between gap-3">
        <div>
          <h2 className="text-lg font-semibold">{plan.name}</h2>
          <p className="mt-1 text-sm text-muted-foreground">
            {plan.description || `${plan.billingInterval} subscription access`}
          </p>
        </div>
        {tag ? (
          <span className="rounded-md bg-muted px-2 py-1 text-xs font-medium">{tag}</span>
        ) : null}
      </div>

      <p className="mt-5 text-2xl font-semibold">
        {formatMoney(plan.amount, plan.currency)}
        <span className="ml-1 text-sm font-normal text-muted-foreground">
          /{plan.billingInterval}
        </span>
      </p>

      {plan.features.length ? (
        <ul className="mt-5 flex-1 space-y-2 text-sm">
          {plan.features.map((feature) => (
            <li className="flex items-start gap-2" key={feature}>
              <CheckCircle2 className="mt-0.5 h-4 w-4 shrink-0 text-primary" aria-hidden="true" />
              <span>{feature}</span>
            </li>
          ))}
        </ul>
      ) : null}

      <Button className="mt-5 w-full" disabled={disabled} onClick={onChoose} type="button">
        {tag === "Downgrade" ? "Switch to this plan" : "Upgrade"}
      </Button>
    </article>
  );
}

function ChangePlanContent() {
  const { showToast } = useToast();
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [paymentReference, setPaymentReference] = useState<string | null>(null);
  const plansQuery = useGetSubscriptionPlansQuery();
  const [changeSubscriptionPlan, changeState] = useChangeSubscriptionPlanMutation();
  const paymentQuery = useGetSubscriptionPaymentQuery(paymentReference ?? "", {
    skip: !paymentReference,
    pollingInterval: paymentReference ? 5000 : 0
  });
  const payment = paymentQuery.data;
  const paymentStatus = getPaymentStatus(payment?.status);
  const isCompleted = paymentStatus === "completed";

  const activeSubscription = plansQuery.data?.activeSubscription ?? null;
  const activePlan = useMemo(
    () => plansQuery.data?.plans.find((p) => p.id === activeSubscription?.planId) ?? null,
    [plansQuery.data?.plans, activeSubscription?.planId]
  );

  const otherPlans = useMemo(
    () => (plansQuery.data?.plans ?? []).filter((p) => !p.isCurrentPlan),
    [plansQuery.data?.plans]
  );

  const isBusy = changeState.isLoading || paymentStatus === "pending";

  async function onChoose(planId: number) {
    try {
      setApiErrors([]);
      const result = await changeSubscriptionPlan({
        subscriptionPlanId: planId,
        idempotencyKey: `change-${planId}-${crypto.randomUUID()}`,
        // Preserve the employer's current auto-renew preference across the switch.
        autoRenew: activeSubscription?.renewsAt != null
      }).unwrap();
      const selectedPlan = plansQuery.data?.plans.find((plan) => plan.id === planId);

      if (selectedPlan && !moneyAmountsEqual(result.amount, selectedPlan.amount)) {
        setApiErrors([
          paymentAmountMismatchMessage(
            selectedPlan.amount,
            selectedPlan.currency,
            result.amount,
            result.currency
          )
        ]);
        return;
      }

      setPaymentReference(result.paymentReference);
      if (result.paymentUrl) {
        window.open(result.paymentUrl, "_blank", "noopener,noreferrer");
      }
      showToast({
        title: "Plan change initiated",
        description: "Complete the payment to switch your subscription.",
        variant: "success"
      });
    } catch (error) {
      setApiErrors(getApiErrorMessages(error));
    }
  }

  if (plansQuery.isLoading || plansQuery.isFetching) {
    return (
      <DashboardLayout
        title="Change plan"
        description="Switch your subscription to a different plan."
      >
        <LoadingState label="Loading subscription plans" />
      </DashboardLayout>
    );
  }

  if (plansQuery.isError) {
    return (
      <DashboardLayout
        title="Change plan"
        description="Switch your subscription to a different plan."
      >
        <ErrorState
          description="Unable to load subscription plans."
          onRetry={() => void plansQuery.refetch()}
        />
      </DashboardLayout>
    );
  }

  if (!activeSubscription) {
    return (
      <DashboardLayout
        title="Change plan"
        description="Switch your subscription to a different plan."
      >
        <div className="space-y-4 rounded-md border bg-card p-6">
          <p className="text-sm text-muted-foreground">
            You have no active subscription to change.
          </p>
          <Button asChild variant="outline">
            <Link href="/employer/billing">Go to billing</Link>
          </Button>
        </div>
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout
      title="Change plan"
      description="Switch your subscription to a different plan."
    >
      <div className="space-y-6">
        {apiErrors.length ? (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
            {apiErrors.map((message) => (
              <p key={message}>{message}</p>
            ))}
          </div>
        ) : null}

        <section className="rounded-md border bg-card p-5">
          <p className="text-sm text-muted-foreground">Current plan</p>
          <p className="mt-1 text-lg font-semibold">
            {activePlan?.name ?? activeSubscription.planName ?? "Current plan"}
          </p>
          <p className="mt-1 text-sm capitalize text-muted-foreground">
            Status: {activeSubscription.status}
          </p>
          {activeSubscription.renewsAt ? (
            <p className="mt-1 text-sm text-muted-foreground">
              Renews {new Date(activeSubscription.renewsAt).toLocaleDateString()}
            </p>
          ) : null}
        </section>

        {paymentReference ? (
          <section className="rounded-md border bg-card p-5">
            <div className="flex items-start justify-between gap-3">
              <div>
                <p className="text-sm font-medium">Plan change payment</p>
                <p className="mt-1 text-sm text-muted-foreground">{paymentReference}</p>
              </div>
              <span className="w-fit rounded-md bg-background px-3 py-1 text-sm capitalize">
                {paymentStatus}
              </span>
            </div>
            {paymentQuery.isFetching ? (
              <p className="mt-3 text-sm text-muted-foreground">Checking payment status...</p>
            ) : null}
            {isCompleted ? (
              <p className="mt-3 text-sm font-medium text-primary">
                Plan change complete. Your subscription has been updated.
              </p>
            ) : null}
            {payment?.paymentUrl && paymentStatus !== "completed" ? (
              <Button
                className="mt-4"
                onClick={() => window.open(payment.paymentUrl, "_blank", "noopener,noreferrer")}
                type="button"
                variant="outline"
              >
                Open payment provider
              </Button>
            ) : null}
          </section>
        ) : null}

        {!otherPlans.length ? (
          <div className="rounded-md border border-dashed bg-card p-8 text-center">
            <h2 className="text-base font-semibold">No other plans available</h2>
            <p className="mt-2 text-sm text-muted-foreground">
              There are no other plans to switch to at this time.
            </p>
          </div>
        ) : (
          <section className="grid gap-4 lg:grid-cols-3">
            {otherPlans.map((plan) => {
              const tag: "Upgrade" | "Downgrade" | null =
                activePlan && plan.amount > activePlan.amount
                  ? "Upgrade"
                  : activePlan && plan.amount < activePlan.amount
                    ? "Downgrade"
                    : null;

              return (
                <PlanCard
                  disabled={isBusy}
                  key={plan.id}
                  onChoose={() => void onChoose(plan.id)}
                  plan={plan}
                  tag={tag}
                />
              );
            })}
          </section>
        )}

        <div className="flex gap-3">
          <Button asChild variant="outline">
            <Link href="/employer/billing">Back to billing</Link>
          </Button>
        </div>
      </div>
    </DashboardLayout>
  );
}

export default function ChangePlanPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <ChangePlanContent />
    </RequireAuth>
  );
}
