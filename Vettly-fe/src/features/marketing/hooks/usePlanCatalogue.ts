import { useGetPublicBillingPlansQuery } from "@/features/billing/api/billingApi";
import type { BillingPlanDto } from "@/features/billing/types/billing.types";
import { sortCreditPacks, sortPlans } from "@/features/billing/utils/plan.utils";
import {
  seededEmployerPlans,
  seededHirePacks,
  seededSupportPlans,
  seededViewPacks,
  seededWorkerPlans
} from "@/features/marketing/data/pricing";

export type PlanCatalogue = {
  workerPlan: BillingPlanDto | undefined;
  employerPlans: BillingPlanDto[];
  viewPacks: BillingPlanDto[];
  hirePacks: BillingPlanDto[];
  supportPlans: BillingPlanDto[];
  /** True when the numbers came from the API rather than the seeded fallback. */
  isLive: boolean;
};

function pick(live: BillingPlanDto[] | undefined, fallback: BillingPlanDto[]): BillingPlanDto[] {
  return live && live.length > 0 ? live : fallback;
}

/**
 * Prices for the public pages.
 *
 * Live plans win when the API answers. When it does not, the catalogue falls
 * back to the values the database is seeded with, so a visitor deciding whether
 * to sign up always sees a price instead of an error. Nothing here is invented:
 * the fallback mirrors `BillingPlanSeeder.cs`.
 */
export function usePlanCatalogue(): PlanCatalogue {
  const query = useGetPublicBillingPlansQuery(undefined, { refetchOnMountOrArgChange: 60 });
  const data = query.data;

  const employerPlans = sortPlans(pick(data?.employerPlans, seededEmployerPlans));
  const workerPlans = sortPlans(pick(data?.workerPlans, seededWorkerPlans));

  return {
    workerPlan: workerPlans[0],
    employerPlans,
    viewPacks: sortCreditPacks(pick(data?.unlockPackages, seededViewPacks)),
    hirePacks: sortCreditPacks(pick(data?.hireCreditPackages, seededHirePacks)),
    supportPlans: sortPlans(pick(data?.premiumSupportPlans, seededSupportPlans)),
    isLive: Boolean(data?.employerPlans?.length)
  };
}
