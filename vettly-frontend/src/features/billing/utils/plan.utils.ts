import type { BillingPlanDto } from "@/features/billing/types/billing.types";

/**
 * Older plan records carry the view allowance on `creditAmount`; newer ones use
 * the explicit `viewCreditAmount`. Read both so pricing never renders a zero.
 */
export function getViewCredits(plan: BillingPlanDto): number {
  return plan.viewCreditAmount || plan.creditAmount;
}

export function getPlanMonths(plan: BillingPlanDto): number {
  return plan.durationDays > 0 ? Math.round(plan.durationDays / 30) : 0;
}

export function getDurationLabel(plan: BillingPlanDto): string {
  if (plan.durationDays <= 0) return "once-off";

  const months = getPlanMonths(plan);
  if (months > 0 && plan.durationDays % 30 === 0) {
    return `${months} month${months === 1 ? "" : "s"}`;
  }

  return `${plan.durationDays} day${plan.durationDays === 1 ? "" : "s"}`;
}

/**
 * The exact day count, but only when the friendly label does not already say it.
 * A 365-day plan reads "365 days" either way, and printing both looks broken.
 */
export function getDurationDetail(plan: BillingPlanDto): string | null {
  if (plan.durationDays <= 0) return null;

  const days = `${plan.durationDays} day${plan.durationDays === 1 ? "" : "s"}`;
  return getDurationLabel(plan) === days ? null : days;
}

/** Display order first, then price — the ordering every plan list expects. */
export function sortPlans(plans: readonly BillingPlanDto[]): BillingPlanDto[] {
  return plans.slice().sort((a, b) => a.displayOrder - b.displayOrder || a.price - b.price);
}

/** Credit packs are ordered by size once display order ties. */
export function sortCreditPacks(packs: readonly BillingPlanDto[]): BillingPlanDto[] {
  return packs
    .slice()
    .sort((a, b) => a.displayOrder - b.displayOrder || getViewCredits(a) - getViewCredits(b));
}
