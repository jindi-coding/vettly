import Link from "next/link";
import { useRouter } from "next/router";
import { useEffect, useRef, useState } from "react";
import {
  AlertTriangle,
  ArrowUpRight,
  CalendarDays,
  Check,
  CreditCard,
  Eye,
  ExternalLink,
  History,
  Loader2,
  Package,
  ReceiptText,
  RefreshCw,
  Send,
  ShieldCheck,
  Sparkles,
  TrendingUp,
  WalletCards
} from "lucide-react";

import { RequireAuth } from "@/components/business/auth/RequireAuth";
import { useToast } from "@/components/feedback/ToastProvider";
import { DashboardLayout } from "@/components/layouts/DashboardLayout";
import { ErrorState } from "@/components/states/ErrorState";
import { LoadingState } from "@/components/states/LoadingState";
import { Button } from "@/components/ui/button";
import {
  useCreateSubscriptionMutation,
  useDevVerifyBillingPaymentMutation,
  useGetBillingPaymentQuery,
  useGetEmployerDashboardQuery,
  useGetEmployerPendingSubscriptionPaymentQuery,
  useGetPublicBillingPlansQuery,
  useRenewSubscriptionMutation,
  useVerifyBillingPaymentMutation
} from "@/features/billing/api/billingApi";
import type {
  BillingPlanDto,
  EmployerBillingDashboardDto
} from "@/features/billing/types/billing.types";
import {
  formatDate,
  formatMoney,
  getStatusClasses,
  moneyAmountsEqual,
  normalizePaymentStatus,
  paymentAmountMismatchMessage
} from "@/features/billing/utils/billing.utils";
import { getApiErrorMessages } from "@/features/workers/utils/apiErrors";
import { cn } from "@/lib/utils";

const PAYMENT_REF_KEY = "employer.billing.subscriptionRef";
const POLL_TIMEOUT_MS = 120_000;

function getStringQuery(value: string | string[] | undefined) {
  return Array.isArray(value) ? value[0] : (value ?? null);
}

function getCurrentPageCallbackUrl() {
  return typeof window === "undefined"
    ? "/employer/billing"
    : `${window.location.origin}${window.location.pathname}`;
}

function ExpiryBanner({ days }: { days: number }) {
  if (days > 30) return null;

  const isDanger = days <= 7;

  return (
    <div
      className={cn(
        "flex items-start gap-3 rounded-md border p-4",
        isDanger
          ? "border-destructive/30 bg-destructive/10 text-destructive"
          : "border-amber-300 bg-amber-50 text-amber-800"
      )}
      role="alert"
    >
      <AlertTriangle className="mt-0.5 h-4 w-4 shrink-0" aria-hidden="true" />
      <p className="text-sm font-medium">
        {days <= 0
          ? "Your subscription has expired. Renew now to maintain access."
          : `Your subscription expires in ${days} day${days === 1 ? "" : "s"}. Renew soon to avoid losing access.`}
      </p>
    </div>
  );
}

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

function getPlanTierValue(plan: BillingPlanDto) {
  return plan.displayOrder || plan.creditAmount || plan.price || plan.id;
}

function isEmployerSubscriptionPlan(plan: BillingPlanDto) {
  return plan.planType === "EmployerAccess" || plan.planType === "Subscription";
}

function getUpgradePlans(dashboard: EmployerBillingDashboardDto, plans: BillingPlanDto[]) {
  const activePlanId = dashboard.activeSubscription?.planId;
  if (!activePlanId) return [];

  const currentPlan = plans.find((plan) => plan.id === activePlanId);
  if (!currentPlan) return [];

  const currentTier = getPlanTierValue(currentPlan);

  return plans
    .filter((plan) => isEmployerSubscriptionPlan(plan))
    .filter((plan) => plan.id !== activePlanId && getPlanTierValue(plan) > currentTier)
    .sort((a, b) => getPlanTierValue(a) - getPlanTierValue(b));
}

function getPlanFeatureList(plan: BillingPlanDto) {
  const features = [
    `${plan.durationDays > 0 ? Math.round(plan.durationDays / 30) : 6} months of employer platform access`,
    `${plan.viewCreditAmount || plan.creditAmount} profile view credit${(plan.viewCreditAmount || plan.creditAmount) === 1 ? "" : "s"}`,
    `${plan.hireCreditAmount} hire credit${plan.hireCreditAmount === 1 ? "" : "s"}`,
    "Worker search and filtering",
    "Hire request management"
  ];

  if (plan.viewCreditAmount >= 10 || plan.creditAmount >= 10) {
    features.push("Priority worker matching");
  }

  if (plan.viewCreditAmount >= 25 || plan.creditAmount >= 25) {
    features.push("High-volume hiring support");
  }

  return features;
}

function getCreditUsagePercent(total: number, remaining: number) {
  if (total <= 0) return 0;

  return Math.min(100, Math.max(0, Math.round(((total - remaining) / total) * 100)));
}

function BillingSummaryHero({
  dashboard,
  onRenew,
  isBusy
}: {
  dashboard: EmployerBillingDashboardDto;
  onRenew: () => void;
  isBusy: boolean;
}) {
  const sub = dashboard.activeSubscription;
  const days = dashboard.daysUntilSubscriptionExpiry;
  const needsRenewal = Boolean(sub) && days <= 30;
  const paymentsTotal = dashboard.recentPayments.length;
  const status = sub ? sub.status : "No plan";

  return (
    <section className="overflow-hidden rounded-md border bg-card shadow-sm">
      <div className="grid gap-0 lg:grid-cols-[1.2fr_0.8fr]">
        <div className="border-b bg-gradient-to-br from-primary/10 via-background to-accent/10 p-5 sm:p-6 lg:border-b-0 lg:border-r">
          <div className="flex flex-wrap items-center gap-2">
            <StatusBadge status={status} />
            {dashboard.hasPremiumSupport ? (
              <span className="inline-flex items-center gap-1.5 rounded-md border border-green-300 bg-green-50 px-2.5 py-1 text-xs font-semibold text-green-800">
                <ShieldCheck className="h-3.5 w-3.5" aria-hidden="true" />
                Premium support
              </span>
            ) : null}
          </div>

          <div className="mt-5 max-w-3xl">
            <p className="text-sm font-medium text-muted-foreground">Employer billing</p>
            <h2 className="mt-2 text-2xl font-semibold tracking-normal sm:text-3xl">
              {sub ? sub.planName : "Choose a plan to start hiring"}
            </h2>
            <p className="mt-3 text-sm leading-6 text-muted-foreground">
              {sub
                ? "Track your access, profile view balance, hire credits, and recent payments from one place."
                : "Pick an employer plan to unlock worker search access, profile views, and hire request credits."}
            </p>
          </div>

          <div className="mt-6 flex flex-wrap gap-3">
            {needsRenewal ? (
              <Button disabled={isBusy} onClick={onRenew} type="button">
                {isBusy ? (
                  <Loader2 className="h-4 w-4 animate-spin" aria-hidden="true" />
                ) : (
                  <RefreshCw className="h-4 w-4" aria-hidden="true" />
                )}
                Renew subscription
              </Button>
            ) : null}
            <Button asChild variant={sub ? "outline" : "secondary"}>
              <Link href={sub ? "/employer/search" : "#employer-plans"}>
                {sub ? (
                  <ArrowUpRight className="h-4 w-4" aria-hidden="true" />
                ) : (
                  <Sparkles className="h-4 w-4" aria-hidden="true" />
                )}
                {sub ? "Find workers" : "Compare plans"}
              </Link>
            </Button>
          </div>
        </div>

        <div className="grid grid-cols-2 gap-px bg-border">
          {[
            {
              label: "Profile views",
              value: dashboard.totalUnlocksRemaining,
              note: "available",
              icon: Eye,
              className: "text-primary"
            },
            {
              label: "Hire credits",
              value: dashboard.remainingHireCredits,
              note: "ready to use",
              icon: Send,
              className: "text-accent"
            },
            {
              label: "Days left",
              value: sub ? (days > 0 ? days : 0) : "--",
              note: sub ? "until renewal" : "no active plan",
              icon: CalendarDays,
              className: days <= 7 && sub ? "text-destructive" : "text-amber-700"
            },
            {
              label: "Payments",
              value: paymentsTotal,
              note: "recent records",
              icon: ReceiptText,
              className: "text-green-700"
            }
          ].map((item) => {
            const Icon = item.icon;

            return (
              <div className="min-h-32 bg-card p-4 sm:p-5" key={item.label}>
                <div
                  className={cn(
                    "flex h-9 w-9 items-center justify-center rounded-md bg-muted",
                    item.className
                  )}
                >
                  <Icon className="h-4 w-4" aria-hidden="true" />
                </div>
                <p className="mt-4 text-xs font-medium uppercase tracking-wide text-muted-foreground">
                  {item.label}
                </p>
                <p className="mt-1 text-2xl font-semibold tracking-normal">{item.value}</p>
                <p className="mt-1 text-xs text-muted-foreground">{item.note}</p>
              </div>
            );
          })}
        </div>
      </div>
    </section>
  );
}

function PlanCard({
  plan,
  isBusy,
  onBuy,
  highlighted = false
}: {
  plan: BillingPlanDto;
  isBusy: boolean;
  onBuy: (plan: BillingPlanDto) => void;
  highlighted?: boolean;
}) {
  const viewCredits = plan.viewCreditAmount || plan.creditAmount;
  const features = getPlanFeatureList(plan);

  return (
    <article
      className={cn(
        "relative flex h-full flex-col overflow-hidden rounded-md border bg-card shadow-sm transition-colors hover:border-primary/50",
        highlighted && "border-primary shadow-md ring-2 ring-primary/15"
      )}
    >
      {highlighted ? (
        <span className="absolute right-4 top-4 rounded-md bg-primary px-3 py-1 text-xs font-semibold text-primary-foreground">
          Most popular
        </span>
      ) : null}

      <div className="border-b bg-muted/20 p-5">
        <div className="flex items-start justify-between gap-3">
          <div className={cn("min-w-0", highlighted && "pr-24")}>
            <h3 className="font-semibold">{plan.name}</h3>
            <p className="mt-1 text-xs text-muted-foreground">Once-off payment, manual renewal</p>
          </div>
        </div>

        {plan.description ? (
          <p className="mt-3 min-h-10 text-sm leading-6 text-muted-foreground">
            {plan.description}
          </p>
        ) : null}

        <div className="mt-5">
          <span className="text-3xl font-semibold tracking-normal">
            {formatMoney(plan.price, plan.currency)}
          </span>
          <span className="ml-1 text-sm text-muted-foreground">once-off</span>
        </div>
      </div>

      <div className="grid grid-cols-2 gap-px bg-border">
        <div className="bg-card p-4 text-center">
          <p className="text-xl font-bold text-primary">{viewCredits}</p>
          <p className="text-xs text-muted-foreground">profile views</p>
        </div>
        <div className="bg-card p-4 text-center">
          <p className="text-xl font-bold text-accent">{plan.hireCreditAmount}</p>
          <p className="text-xs text-muted-foreground">
            hire credit{plan.hireCreditAmount === 1 ? "" : "s"}
          </p>
        </div>
      </div>

      <ul className="flex-1 space-y-2.5 p-5 pb-0">
        {features.map((feature) => (
          <li className="flex items-start gap-2 text-sm" key={feature}>
            <Check className="mt-0.5 h-4 w-4 shrink-0 text-primary" aria-hidden="true" />
            <span>{feature}</span>
          </li>
        ))}
      </ul>

      {plan.durationDays > 0 ? (
        <p className="px-5 pt-5 text-xs text-muted-foreground">
          Valid for {plan.durationDays} day{plan.durationDays === 1 ? "" : "s"}. Credits stay
          available during the plan period.
        </p>
      ) : null}

      <Button
        className="m-5 w-[calc(100%-2.5rem)]"
        disabled={isBusy}
        onClick={() => onBuy(plan)}
        size="sm"
        type="button"
        variant={highlighted ? "default" : "outline"}
      >
        {isBusy ? <Loader2 className="mr-2 h-4 w-4 animate-spin" aria-hidden="true" /> : null}
        Choose plan
      </Button>
    </article>
  );
}

function ActiveSubscriptionCard({
  dashboard,
  isBusy,
  upgradePlans,
  onUpgrade,
  onRenew
}: {
  dashboard: EmployerBillingDashboardDto;
  isBusy: boolean;
  upgradePlans: BillingPlanDto[];
  onUpgrade: (plan: BillingPlanDto) => void;
  onRenew: () => void;
}) {
  const sub = dashboard.activeSubscription;
  const days = dashboard.daysUntilSubscriptionExpiry;
  const showRenew = Boolean(sub) && days <= 30;
  const subscriptionUsage = sub ? getCreditUsagePercent(sub.totalCredits, sub.remainingCredits) : 0;

  return (
    <section className="rounded-md border bg-card p-5 shadow-sm">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
        <div className="flex items-center gap-2">
          <span className="flex h-10 w-10 items-center justify-center rounded-md bg-primary/10 text-primary">
            <CreditCard className="h-5 w-5" aria-hidden="true" />
          </span>
          <div>
            <h2 className="text-base font-semibold">Subscription</h2>
            <p className="mt-0.5 text-sm text-muted-foreground">
              Access period and included profile views.
            </p>
          </div>
        </div>
        {dashboard.totalUnlocksRemaining > 0 ? (
          <span className="inline-flex w-fit items-center rounded-md bg-primary/10 px-3 py-1 text-xs font-semibold text-primary">
            {dashboard.totalUnlocksRemaining} view credit
            {dashboard.totalUnlocksRemaining === 1 ? "" : "s"} remaining
          </span>
        ) : null}
      </div>

      {sub ? (
        <>
          <div className="mt-5 grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
            <div className="rounded-md border bg-muted/20 p-4">
              <p className="text-xs text-muted-foreground">Plan</p>
              <p className="mt-1 font-medium">{sub.planName}</p>
            </div>
            <div className="rounded-md border bg-muted/20 p-4">
              <p className="text-xs text-muted-foreground">Status</p>
              <div className="mt-1">
                <StatusBadge status={sub.status} />
              </div>
            </div>
            <div className="rounded-md border bg-muted/20 p-4">
              <p className="text-xs text-muted-foreground">Expires</p>
              <p className="mt-1 font-medium">{formatDate(sub.expiresAt)}</p>
            </div>
            <div className="rounded-md border bg-muted/20 p-4">
              <p className="text-xs text-muted-foreground">Days remaining</p>
              <p className="mt-1 font-medium">{days > 0 ? days : "Expired"}</p>
            </div>
          </div>
          {sub.totalCredits > 0 ? (
            <div className="mt-4 rounded-md border bg-muted/20 p-4">
              <div className="flex items-center justify-between gap-3 text-sm">
                <span className="font-medium">Profile view usage</span>
                <span className="text-muted-foreground">
                  {sub.totalCredits - sub.remainingCredits} used of {sub.totalCredits}
                </span>
              </div>
              <div className="mt-3 h-2 overflow-hidden rounded-full bg-background">
                <div
                  className="h-full rounded-full bg-primary"
                  style={{ width: `${subscriptionUsage}%` }}
                />
              </div>
            </div>
          ) : null}
        </>
      ) : (
        <p className="mt-3 text-sm text-muted-foreground">
          No active subscription. Choose a plan below to get started.
        </p>
      )}

      {showRenew && (
        <div className="mt-4 flex justify-end">
          <Button disabled={isBusy} onClick={onRenew} size="sm" type="button">
            {isBusy ? (
              <Loader2 className="mr-2 h-4 w-4 animate-spin" aria-hidden="true" />
            ) : (
              <RefreshCw className="mr-2 h-4 w-4" aria-hidden="true" />
            )}
            {sub ? "Renew subscription" : "Buy subscription"}
          </Button>
        </div>
      )}

      {sub && upgradePlans.length > 0 ? (
        <div className="mt-5 border-t pt-5">
          <div className="flex items-center gap-2">
            <TrendingUp className="h-4 w-4 text-primary" aria-hidden="true" />
            <h3 className="text-sm font-semibold">Upgrade plan</h3>
          </div>
          <div className="mt-3 grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
            {upgradePlans.map((plan) => (
              <div key={plan.id} className="rounded-md border bg-muted/20 p-4">
                <div className="flex items-start justify-between gap-3">
                  <div>
                    <p className="font-medium">{plan.name}</p>
                    {plan.viewCreditAmount > 0 && (
                      <p className="mt-1 text-xs text-muted-foreground">
                        {plan.viewCreditAmount} profile view credit
                        {plan.viewCreditAmount === 1 ? "" : "s"} included
                      </p>
                    )}
                    {plan.hireCreditAmount > 0 && (
                      <p className="mt-0.5 text-xs text-muted-foreground">
                        {plan.hireCreditAmount} hire credit{plan.hireCreditAmount === 1 ? "" : "s"}{" "}
                        included
                      </p>
                    )}
                  </div>
                  <p className="text-sm font-semibold">{formatMoney(plan.price, plan.currency)}</p>
                </div>
                <Button
                  className="mt-4 w-full"
                  disabled={isBusy}
                  onClick={() => onUpgrade(plan)}
                  size="sm"
                  type="button"
                  variant="outline"
                >
                  {isBusy ? (
                    <Loader2 className="mr-2 h-4 w-4 animate-spin" aria-hidden="true" />
                  ) : null}
                  Upgrade
                </Button>
              </div>
            ))}
          </div>
        </div>
      ) : null}
    </section>
  );
}

function HireCreditsSection({ dashboard }: { dashboard: EmployerBillingDashboardDto }) {
  const remaining = dashboard.remainingHireCredits;

  return (
    <section className="rounded-md border bg-card p-5 shadow-sm">
      <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
        <div className="flex items-center gap-3">
          <span className="flex h-10 w-10 items-center justify-center rounded-md bg-accent/10 text-accent">
            <Send className="h-5 w-5" aria-hidden="true" />
          </span>
          <div>
            <h2 className="text-base font-semibold">Hire credits</h2>
            <p className="mt-1 text-sm text-muted-foreground">
              Each formal hire request uses 1 credit.
            </p>
          </div>
        </div>
        <div className="flex items-center gap-3">
          <div className="rounded-md bg-muted/50 px-4 py-2 text-right">
            <p className="text-2xl font-semibold leading-none text-accent">{remaining}</p>
            <p className="mt-1 text-xs text-muted-foreground">remaining</p>
          </div>
          <Button asChild size="sm" variant={remaining === 0 ? "default" : "outline"}>
            <Link href="/employer/billing/hire-credits">
              <WalletCards className="h-4 w-4" aria-hidden="true" />
              Buy credits
            </Link>
          </Button>
        </div>
      </div>

      {remaining === 0 && (
        <div className="mt-3 flex items-start gap-2 rounded-md border border-amber-200 bg-amber-50 p-3 text-sm text-amber-800">
          <AlertTriangle className="mt-0.5 h-4 w-4 shrink-0" aria-hidden="true" />
          <p>You have no hire credits. Purchase a package to send hire requests.</p>
        </div>
      )}
    </section>
  );
}

function UnlockCreditsSection({ dashboard }: { dashboard: EmployerBillingDashboardDto }) {
  const credits = dashboard.unlockCredits;

  return (
    <section className="rounded-md border bg-card p-5 shadow-sm">
      <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
        <div className="flex items-center gap-3">
          <span className="flex h-10 w-10 items-center justify-center rounded-md bg-primary/10 text-primary">
            <Eye className="h-5 w-5" aria-hidden="true" />
          </span>
          <div>
            <h2 className="text-base font-semibold">Profile view credits</h2>
            <p className="mt-1 text-sm text-muted-foreground">
              Reveal verified worker contact details.
            </p>
          </div>
        </div>
        <Button asChild size="sm" variant="outline">
          <Link href="/employer/billing/unlock-credits">
            <Package className="h-4 w-4" aria-hidden="true" />
            Buy views
          </Link>
        </Button>
      </div>

      {credits.length > 0 ? (
        <div className="mt-5 divide-y rounded-md border md:hidden">
          {credits.map((credit) => (
            <article className="p-4" key={credit.id}>
              <div className="flex items-start justify-between gap-3">
                <div>
                  <p className="font-medium">{credit.planName}</p>
                  <p className="mt-1 text-sm text-primary">{credit.remainingCredits} remaining</p>
                </div>
                <StatusBadge status={credit.status} />
              </div>
              <div className="mt-4 h-2 overflow-hidden rounded-full bg-muted">
                <div
                  className="h-full rounded-full bg-primary"
                  style={{
                    width: `${100 - getCreditUsagePercent(credit.totalCredits, credit.remainingCredits)}%`
                  }}
                />
              </div>
              <dl className="mt-4 grid gap-3 text-sm">
                <div className="flex justify-between gap-4">
                  <dt className="text-muted-foreground">Used</dt>
                  <dd>{credit.totalCredits - credit.remainingCredits}</dd>
                </div>
                <div className="flex justify-between gap-4">
                  <dt className="text-muted-foreground">Expires</dt>
                  <dd className="text-right">{formatDate(credit.expiresAt)}</dd>
                </div>
              </dl>
            </article>
          ))}
        </div>
      ) : (
        <p className="mt-3 text-sm text-muted-foreground">
          No profile view credit packages. Buy a package to reveal worker contact details.
        </p>
      )}

      {credits.length > 0 ? (
        <div className="mt-5 hidden overflow-hidden rounded-md border md:block">
          <table className="w-full text-sm">
            <thead className="border-b bg-muted/30">
              <tr className="text-left text-xs text-muted-foreground">
                <th className="px-4 py-3 font-medium">Package</th>
                <th className="px-4 py-3 font-medium">Usage</th>
                <th className="px-4 py-3 font-medium">Remaining</th>
                <th className="px-4 py-3 font-medium">Expires</th>
                <th className="px-4 py-3 font-medium">Status</th>
              </tr>
            </thead>
            <tbody className="divide-y">
              {credits.map((credit) => (
                <tr key={credit.id}>
                  <td className="px-4 py-3 font-medium">{credit.planName}</td>
                  <td className="px-4 py-3">
                    <div className="flex min-w-40 items-center gap-3">
                      <div className="h-2 flex-1 overflow-hidden rounded-full bg-muted">
                        <div
                          className="h-full rounded-full bg-primary"
                          style={{
                            width: `${getCreditUsagePercent(credit.totalCredits, credit.remainingCredits)}%`
                          }}
                        />
                      </div>
                      <span className="text-xs text-muted-foreground">
                        {credit.totalCredits - credit.remainingCredits}/{credit.totalCredits}
                      </span>
                    </div>
                  </td>
                  <td className="px-4 py-3 font-semibold text-primary">
                    {credit.remainingCredits}
                  </td>
                  <td className="px-4 py-3 text-muted-foreground">
                    {formatDate(credit.expiresAt)}
                  </td>
                  <td className="px-4 py-3">
                    <StatusBadge status={credit.status} />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      ) : null}
    </section>
  );
}

function RecentPaymentsSection({ dashboard }: { dashboard: EmployerBillingDashboardDto }) {
  const payments = dashboard.recentPayments;

  return (
    <section className="rounded-md border bg-card p-5 shadow-sm">
      <div className="flex items-center gap-3">
        <span className="flex h-10 w-10 items-center justify-center rounded-md bg-green-50 text-green-700">
          <History className="h-5 w-5" aria-hidden="true" />
        </span>
        <div>
          <h2 className="text-base font-semibold">Recent payments</h2>
          <p className="mt-1 text-sm text-muted-foreground">
            Latest Paystack payment records for this employer account.
          </p>
        </div>
      </div>

      {payments.length > 0 ? (
        <div className="mt-5 divide-y rounded-md border md:hidden">
          {payments.map((payment) => (
            <article className="p-4" key={payment.paymentReference}>
              <div className="flex items-start justify-between gap-3">
                <div className="min-w-0">
                  <p className="truncate font-mono text-xs text-muted-foreground">
                    {payment.paymentReference}
                  </p>
                  <p className="mt-1 capitalize">{payment.paymentType || "None"}</p>
                </div>
                <StatusBadge status={payment.status} />
              </div>
              <dl className="mt-4 grid gap-3 text-sm">
                <div className="flex justify-between gap-4">
                  <dt className="text-muted-foreground">Amount</dt>
                  <dd className="font-medium">{formatMoney(payment.amount, payment.currency)}</dd>
                </div>
                <div className="flex justify-between gap-4">
                  <dt className="text-muted-foreground">Date</dt>
                  <dd className="text-right">{formatDate(payment.paidAt)}</dd>
                </div>
              </dl>
            </article>
          ))}
        </div>
      ) : (
        <p className="mt-3 text-sm text-muted-foreground">No payment history yet.</p>
      )}

      {payments.length > 0 ? (
        <div className="mt-5 hidden overflow-hidden rounded-md border md:block">
          <table className="w-full text-sm">
            <thead className="border-b bg-muted/30">
              <tr className="text-left text-xs text-muted-foreground">
                <th className="px-4 py-3 font-medium">Reference</th>
                <th className="px-4 py-3 font-medium">Type</th>
                <th className="px-4 py-3 font-medium">Amount</th>
                <th className="px-4 py-3 font-medium">Status</th>
                <th className="px-4 py-3 font-medium">Date</th>
              </tr>
            </thead>
            <tbody className="divide-y">
              {payments.map((payment) => (
                <tr key={payment.paymentReference}>
                  <td className="px-4 py-3 font-mono text-xs text-muted-foreground">
                    {payment.paymentReference}
                  </td>
                  <td className="px-4 py-3 capitalize">{payment.paymentType || "None"}</td>
                  <td className="px-4 py-3 font-medium">
                    {formatMoney(payment.amount, payment.currency)}
                  </td>
                  <td className="px-4 py-3">
                    <StatusBadge status={payment.status} />
                  </td>
                  <td className="px-4 py-3 text-muted-foreground">{formatDate(payment.paidAt)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      ) : null}
    </section>
  );
}

function AvailablePlansSection({
  plans,
  isBusy,
  onBuy
}: {
  plans: BillingPlanDto[];
  isBusy: boolean;
  onBuy: (plan: BillingPlanDto) => void;
}) {
  if (!plans.length) return null;

  return (
    <section id="employer-plans" className="scroll-mt-24">
      <div className="mb-4 flex flex-col gap-1 sm:flex-row sm:items-end sm:justify-between">
        <div>
          <h2 className="text-base font-semibold">Available plans</h2>
          <p className="mt-1 text-sm text-muted-foreground">
            Restart access with one once-off employer plan.
          </p>
        </div>
      </div>
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {plans.map((plan, index) => (
          <PlanCard
            highlighted={index === 1}
            isBusy={isBusy}
            key={plan.id}
            onBuy={onBuy}
            plan={plan}
          />
        ))}
      </div>
    </section>
  );
}

function EmptyBillingStart({
  plans,
  isBusy,
  onBuy
}: {
  plans: BillingPlanDto[];
  isBusy: boolean;
  onBuy: (plan: BillingPlanDto) => void;
}) {
  return (
    <div className="space-y-6">
      <section className="overflow-hidden rounded-md border bg-card shadow-sm">
        <div className="grid gap-6 lg:grid-cols-[0.9fr_1.1fr] lg:items-center">
          <div className="bg-gradient-to-br from-primary/10 via-background to-accent/10 p-6">
            <p className="text-sm font-semibold text-primary">Employer billing</p>
            <h2 className="mt-2 text-2xl font-semibold tracking-normal sm:text-3xl">
              Choose a plan to start hiring
            </h2>
            <p className="mt-3 max-w-2xl text-sm leading-6 text-muted-foreground">
              You do not have an active subscription yet. Pick one employer plan to unlock search
              access, profile view credits, and hire credits in a single purchase.
            </p>
            <Button asChild className="mt-5" variant="outline">
              <Link href="#employer-plans">
                <Sparkles className="h-4 w-4" aria-hidden="true" />
                Compare plans
              </Link>
            </Button>
          </div>
          <div className="grid gap-3 p-6 sm:grid-cols-3">
            {[
              {
                label: "Subscription",
                value: "Required",
                text: "Gives employer platform access.",
                icon: CreditCard
              },
              {
                label: "Profile views",
                value: "Included",
                text: "Reveal worker contact details.",
                icon: Eye
              },
              {
                label: "Hire credits",
                value: "Included",
                text: "Send formal hire requests.",
                icon: Send
              }
            ].map((item) => {
              const Icon = item.icon;

              return (
                <div className="rounded-md border bg-muted/30 p-4" key={item.label}>
                  <Icon className="h-5 w-5 text-primary" aria-hidden="true" />
                  <p className="mt-3 text-xs text-muted-foreground">{item.label}</p>
                  <p className="mt-1 font-semibold">{item.value}</p>
                  <p className="mt-2 text-xs leading-5 text-muted-foreground">{item.text}</p>
                </div>
              );
            })}
          </div>
        </div>
      </section>

      {plans.length > 0 ? (
        <section id="employer-plans" className="scroll-mt-24">
          <div className="mb-4 flex flex-col gap-1 sm:flex-row sm:items-end sm:justify-between">
            <div>
              <h2 className="text-base font-semibold">Employer plans</h2>
              <p className="mt-1 text-sm text-muted-foreground">
                Pay once. Renew manually when your access period ends.
              </p>
            </div>
          </div>
          <div className="grid gap-4 lg:grid-cols-3">
            {plans.map((plan, index) => (
              <PlanCard
                highlighted={index === 1}
                isBusy={isBusy}
                key={plan.id}
                onBuy={onBuy}
                plan={plan}
              />
            ))}
          </div>
        </section>
      ) : (
        <section className="rounded-md border bg-card p-6 shadow-sm">
          <h2 className="text-base font-semibold">No employer plans available</h2>
          <p className="mt-2 text-sm text-muted-foreground">
            Employer plans have not been configured yet. Please check back shortly.
          </p>
        </section>
      )}

      <section className="rounded-md border bg-muted/30 px-5 py-4 text-sm leading-6 text-muted-foreground">
        <strong className="text-foreground">How credits work:</strong> A profile view credit reveals
        a worker&apos;s contact details. A hire credit is used when you send a formal hire request.
        Extra profile view and hire credit packs become available after you have an active employer
        subscription.
      </section>
    </div>
  );
}

function PaymentGatewayLoading({ paymentReference }: { paymentReference?: string | null }) {
  return (
    <section
      className="rounded-md border bg-card p-8 text-center shadow-sm"
      role="status"
      aria-live="polite"
    >
      <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-primary/10 text-primary">
        <Loader2 className="h-6 w-6 animate-spin" aria-hidden="true" />
      </div>
      <h2 className="mt-4 text-base font-semibold">Opening secure payment gateway</h2>
      <p className="mt-2 text-sm text-muted-foreground">
        Please wait while we send you to Paystack. Do not refresh this page.
      </p>
      {paymentReference ? (
        <p className="mt-3 font-mono text-xs text-muted-foreground">{paymentReference}</p>
      ) : null}
    </section>
  );
}

function PaymentTracker({
  paymentReference,
  onClear,
  onSuccess
}: {
  paymentReference: string;
  onClear: () => void;
  onSuccess: () => void;
}) {
  const paymentQuery = useGetBillingPaymentQuery(paymentReference, {
    pollingInterval: 5_000
  });
  const [verifyPayment] = useVerifyBillingPaymentMutation();
  const [devVerify, devVerifyState] = useDevVerifyBillingPaymentMutation();
  const { showToast } = useToast();
  const timeoutRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const verifyStartedRef = useRef(false);
  const terminalStatusHandledRef = useRef(false);
  const status = normalizePaymentStatus(paymentQuery.data?.status ?? "");

  useEffect(() => {
    if (verifyStartedRef.current) {
      return;
    }

    verifyStartedRef.current = true;
    void verifyPayment(paymentReference);
  }, [paymentReference, verifyPayment]);

  useEffect(() => {
    timeoutRef.current = setTimeout(() => {
      onClear();
      showToast({
        title: "Payment verification timed out",
        description: "Check your payment history to confirm the status.",
        variant: "error"
      });
    }, POLL_TIMEOUT_MS);

    return () => {
      if (timeoutRef.current) clearTimeout(timeoutRef.current);
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  useEffect(() => {
    if (terminalStatusHandledRef.current) {
      return;
    }

    if (status === "completed") {
      terminalStatusHandledRef.current = true;
      if (timeoutRef.current) clearTimeout(timeoutRef.current);
      showToast({
        title: "Payment completed",
        description: "Your subscription has been updated.",
        variant: "success"
      });
      onSuccess();
    }

    if (status === "failed") {
      terminalStatusHandledRef.current = true;
      if (timeoutRef.current) clearTimeout(timeoutRef.current);
      showToast({
        title: "Payment failed",
        description: "Please try again or contact support.",
        variant: "error"
      });
      onClear();
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [status]);

  const handleDevVerify = async () => {
    try {
      await devVerify(paymentReference).unwrap();
      if (timeoutRef.current) clearTimeout(timeoutRef.current);
      showToast({
        title: "Payment marked as paid",
        description: "Dashboard will refresh shortly.",
        variant: "success"
      });
      onSuccess();
    } catch (error) {
      showToast({
        title: "Dev verify failed",
        description: getApiErrorMessages(error)[0] ?? "Unable to verify payment.",
        variant: "error"
      });
    }
  };

  return (
    <div className="rounded-md border bg-muted/30 p-4">
      <div className="flex items-start justify-between gap-3">
        <div>
          <p className="text-sm font-medium">Processing payment</p>
          <p className="mt-0.5 font-mono text-xs text-muted-foreground">{paymentReference}</p>
        </div>
        <span className="rounded-md bg-background px-2.5 py-1 text-xs font-medium capitalize">
          {status === "idle" ? "verifying" : status}
        </span>
      </div>

      {paymentQuery.data?.paymentUrl ? (
        <div className="mt-3 flex justify-end">
          <Button
            onClick={() => {
              window.location.href = paymentQuery.data!.paymentUrl;
            }}
            size="sm"
            type="button"
            variant="outline"
          >
            <ExternalLink className="mr-2 h-4 w-4" aria-hidden="true" />
            Re-open payment page
          </Button>
        </div>
      ) : null}

      <div className="mt-3 flex flex-wrap justify-end gap-2">
        {process.env.NODE_ENV === "development" ? (
          <Button
            disabled={devVerifyState.isLoading}
            onClick={() => void handleDevVerify()}
            size="sm"
            type="button"
            variant="outline"
          >
            {devVerifyState.isLoading ? (
              <Loader2 className="mr-2 h-4 w-4 animate-spin" aria-hidden="true" />
            ) : null}
            [Dev] Mark as paid
          </Button>
        ) : null}
        <Button
          disabled={status === "pending"}
          onClick={onClear}
          size="sm"
          type="button"
          variant="ghost"
        >
          Cancel tracking
        </Button>
      </div>
    </div>
  );
}

function EmployerBillingContent() {
  const router = useRouter();
  const [apiErrors, setApiErrors] = useState<string[]>([]);
  const [paymentReference, setPaymentReference] = useState<string | null>(() =>
    typeof window === "undefined" ? null : window.sessionStorage.getItem(PAYMENT_REF_KEY)
  );
  const [isOpeningGateway, setIsOpeningGateway] = useState(false);
  const returnedReference =
    getStringQuery(router.query.reference) ?? getStringQuery(router.query.trxref);

  const dashboardQuery = useGetEmployerDashboardQuery();
  const publicPlansQuery = useGetPublicBillingPlansQuery(undefined, {
    refetchOnMountOrArgChange: 30
  });
  const pendingPaymentQuery = useGetEmployerPendingSubscriptionPaymentQuery();
  const [createSubscription, createState] = useCreateSubscriptionMutation();
  const [renewSubscription, renewState] = useRenewSubscriptionMutation();

  const isBusy = createState.isLoading || renewState.isLoading || Boolean(paymentReference);
  const dashboard = dashboardQuery.data;
  const subscriptionPlans = (publicPlansQuery.data?.employerPlans ?? [])
    .slice()
    .sort((a, b) => a.displayOrder - b.displayOrder || a.price - b.price);
  const days = dashboard?.daysUntilSubscriptionExpiry ?? 0;
  const upgradePlans = dashboard ? getUpgradePlans(dashboard, subscriptionPlans) : [];
  const hasNoBillingActivity = Boolean(
    dashboard &&
    dashboard.activeSubscription === null &&
    dashboard.remainingHireCredits === 0 &&
    dashboard.unlockCredits.length === 0 &&
    dashboard.recentPayments.length === 0
  );

  // Restore pending payment tracker: prefer sessionStorage (set locally), fall back to API
  useEffect(() => {
    if (!router.isReady) {
      return;
    }
    if (paymentReference) {
      return;
    }
    if (returnedReference) {
      window.sessionStorage.setItem(PAYMENT_REF_KEY, returnedReference);
      window.setTimeout(() => setPaymentReference(returnedReference), 0);
      void router.replace(router.pathname, undefined, { shallow: true });
      return;
    }
    if (pendingPaymentQuery.data?.paymentReference) {
      const pendingReference = pendingPaymentQuery.data.paymentReference;
      window.sessionStorage.setItem(PAYMENT_REF_KEY, pendingReference);
      window.setTimeout(() => setPaymentReference(pendingReference), 0);
    }
  }, [paymentReference, pendingPaymentQuery.data?.paymentReference, returnedReference, router]);

  const startPayment = (paymentUrl: string, reference: string) => {
    setIsOpeningGateway(true);
    setPaymentReference(reference);
    window.sessionStorage.setItem(PAYMENT_REF_KEY, reference);
    window.location.assign(paymentUrl);
    window.setTimeout(() => {
      setIsOpeningGateway(false);
      setApiErrors(["Paystack did not open. Please try again."]);
    }, 5_000);
  };

  const clearPayment = () => {
    window.sessionStorage.removeItem(PAYMENT_REF_KEY);
    setPaymentReference(null);
    setIsOpeningGateway(false);
  };

  const handleSuccess = () => {
    clearPayment();
    void dashboardQuery.refetch();
  };

  const handleBuyPlan = async (plan: BillingPlanDto) => {
    try {
      setApiErrors([]);
      const result = await createSubscription({
        billingPlanId: plan.id,
        provider: "Paystack",
        idempotencyKey: crypto.randomUUID(),
        callbackUrl: getCurrentPageCallbackUrl()
      }).unwrap();

      if (!moneyAmountsEqual(result.amount, plan.price)) {
        setApiErrors([
          paymentAmountMismatchMessage(plan.price, plan.currency, result.amount, result.currency)
        ]);
        return;
      }

      startPayment(result.paymentUrl, result.paymentReference);
    } catch (error) {
      setIsOpeningGateway(false);
      const messages = getApiErrorMessages(error);
      if (messages.some((m) => m.toLowerCase().includes("pending"))) {
        setApiErrors([
          "You already have a pending payment. Complete it before starting a new one."
        ]);
      } else {
        setApiErrors(messages);
      }
    }
  };

  const handleRenew = async () => {
    if (!dashboard?.activeSubscription) return;
    try {
      setApiErrors([]);
      const result = await renewSubscription({
        subscriptionId: dashboard.activeSubscription.id,
        provider: "Paystack",
        idempotencyKey: crypto.randomUUID(),
        callbackUrl: getCurrentPageCallbackUrl()
      }).unwrap();
      const currentPlan = subscriptionPlans.find(
        (plan) => plan.id === dashboard.activeSubscription?.planId
      );

      if (currentPlan && !moneyAmountsEqual(result.amount, currentPlan.price)) {
        setApiErrors([
          paymentAmountMismatchMessage(
            currentPlan.price,
            currentPlan.currency,
            result.amount,
            result.currency
          )
        ]);
        return;
      }

      startPayment(result.paymentUrl, result.paymentReference);
    } catch (error) {
      setIsOpeningGateway(false);
      setApiErrors(getApiErrorMessages(error));
    }
  };

  return (
    <DashboardLayout
      title="Billing"
      description="Manage your subscription and profile view credits."
    >
      {dashboardQuery.isLoading || publicPlansQuery.isLoading ? (
        <LoadingState label="Loading billing dashboard" />
      ) : null}
      {dashboardQuery.isError ? (
        <ErrorState
          description="Unable to load billing information."
          onRetry={() => void dashboardQuery.refetch()}
        />
      ) : null}
      {publicPlansQuery.isError ? (
        <ErrorState
          description="Unable to load billing plans."
          onRetry={() => void publicPlansQuery.refetch()}
        />
      ) : null}

      {dashboard && !publicPlansQuery.isLoading && !publicPlansQuery.isError ? (
        <div className="space-y-6">
          {dashboard.activeSubscription !== null ? <ExpiryBanner days={days} /> : null}

          {apiErrors.length > 0 && (
            <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4 text-sm text-destructive">
              {apiErrors.map((msg) => (
                <p key={msg}>{msg}</p>
              ))}
            </div>
          )}

          {paymentReference ? (
            isOpeningGateway ? (
              <PaymentGatewayLoading paymentReference={paymentReference} />
            ) : (
              <PaymentTracker
                onClear={clearPayment}
                onSuccess={handleSuccess}
                paymentReference={paymentReference}
              />
            )
          ) : null}

          {hasNoBillingActivity ? (
            <EmptyBillingStart
              isBusy={isBusy}
              onBuy={(plan) => void handleBuyPlan(plan)}
              plans={subscriptionPlans}
            />
          ) : (
            <>
              <BillingSummaryHero
                dashboard={dashboard}
                isBusy={isBusy}
                onRenew={() => void handleRenew()}
              />

              <ActiveSubscriptionCard
                dashboard={dashboard}
                isBusy={isBusy}
                onRenew={() => void handleRenew()}
                onUpgrade={(plan) => void handleBuyPlan(plan)}
                upgradePlans={upgradePlans}
              />

              <HireCreditsSection dashboard={dashboard} />

              <UnlockCreditsSection dashboard={dashboard} />

              <RecentPaymentsSection dashboard={dashboard} />

              {dashboard.activeSubscription === null ? (
                <AvailablePlansSection
                  isBusy={isBusy}
                  onBuy={(plan) => void handleBuyPlan(plan)}
                  plans={subscriptionPlans}
                />
              ) : null}
            </>
          )}
        </div>
      ) : null}
    </DashboardLayout>
  );
}

export default function EmployerBillingPage() {
  return (
    <RequireAuth roles={["employer"]}>
      <EmployerBillingContent />
    </RequireAuth>
  );
}
