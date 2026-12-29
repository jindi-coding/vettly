import type { BillingPlanDto, BillingPlanType } from "@/features/billing/types/billing.types";

/**
 * The shipped billing catalogue, mirrored from
 * `Vettly.Data/Context/Extension/BillingPlanSeeder.cs`.
 *
 * The public pages read live plans from the API, but the API is not always
 * reachable from a marketing page — and a visitor who is deciding whether to
 * sign up should never be shown an error where the price belongs. When the
 * query has nothing, these values stand in. They are the same records the
 * database is seeded with, not marketing estimates.
 *
 * If the seeder changes, change this too. `plan.utils.ts` consumers cannot tell
 * the difference between these and a live response.
 */
function seeded(plan: {
  id: number;
  code: string;
  name: string;
  description: string;
  planType: BillingPlanType;
  durationDays: number;
  viewCreditAmount: number;
  hireCreditAmount: number;
  price: number;
  displayOrder: number;
}): BillingPlanDto {
  return {
    ...plan,
    creditAmount: plan.viewCreditAmount,
    currency: "ZAR",
    isRecurring: false,
    isActive: true
  };
}

export const seededWorkerPlans: BillingPlanDto[] = [
  seeded({
    id: 6,
    code: "WORKER_VERIFICATION",
    name: "Worker Verification Access",
    description:
      "6 months of verified visibility to employers. Renew it yourself before it runs out.",
    planType: "WorkerVerification",
    durationDays: 180,
    viewCreditAmount: 0,
    hireCreditAmount: 0,
    price: 199,
    displayOrder: 1
  })
];

export const seededEmployerPlans: BillingPlanDto[] = [
  seeded({
    id: 1,
    code: "EMPLOYER_ACCESS",
    name: "Access",
    description: "For hiring now and then.",
    planType: "EmployerAccess",
    durationDays: 180,
    viewCreditAmount: 6,
    hireCreditAmount: 3,
    price: 499,
    displayOrder: 1
  }),
  seeded({
    id: 2,
    code: "EMPLOYER_GROWTH",
    name: "Growth",
    description: "For hiring most months.",
    planType: "EmployerAccess",
    durationDays: 180,
    viewCreditAmount: 12,
    hireCreditAmount: 6,
    price: 999,
    displayOrder: 2
  }),
  seeded({
    id: 7,
    code: "EMPLOYER_PRO",
    name: "Pro",
    description: "For hiring all the time.",
    planType: "EmployerAccess",
    durationDays: 180,
    viewCreditAmount: 24,
    hireCreditAmount: 14,
    price: 1999,
    displayOrder: 3
  })
];

export const seededViewPacks: BillingPlanDto[] = [
  seeded({
    id: 3,
    code: "UNLOCK_PACK_5",
    name: "5 profile views",
    description: "",
    planType: "UnlockPackage",
    durationDays: 0,
    viewCreditAmount: 5,
    hireCreditAmount: 0,
    price: 1.4,
    displayOrder: 4
  }),
  seeded({
    id: 4,
    code: "UNLOCK_PACK_10",
    name: "10 profile views",
    description: "",
    planType: "UnlockPackage",
    durationDays: 0,
    viewCreditAmount: 10,
    hireCreditAmount: 0,
    price: 2.79,
    displayOrder: 5
  }),
  seeded({
    id: 8,
    code: "UNLOCK_PACK_20",
    name: "20 profile views",
    description: "",
    planType: "UnlockPackage",
    durationDays: 0,
    viewCreditAmount: 20,
    hireCreditAmount: 0,
    price: 5.59,
    displayOrder: 6
  }),
  seeded({
    id: 9,
    code: "UNLOCK_PACK_30",
    name: "30 profile views",
    description: "",
    planType: "UnlockPackage",
    durationDays: 0,
    viewCreditAmount: 30,
    hireCreditAmount: 0,
    price: 8.38,
    displayOrder: 7
  })
];

export const seededHirePacks: BillingPlanDto[] = [
  seeded({
    id: 10,
    code: "HIRE_CREDITS_5",
    name: "5 job offers",
    description: "",
    planType: "HireCreditsPackage",
    durationDays: 0,
    viewCreditAmount: 0,
    hireCreditAmount: 5,
    price: 199,
    displayOrder: 8
  }),
  seeded({
    id: 11,
    code: "HIRE_CREDITS_10",
    name: "10 job offers",
    description: "",
    planType: "HireCreditsPackage",
    durationDays: 0,
    viewCreditAmount: 0,
    hireCreditAmount: 10,
    price: 549,
    displayOrder: 9
  }),
  seeded({
    id: 12,
    code: "HIRE_CREDITS_25",
    name: "25 job offers",
    description: "",
    planType: "HireCreditsPackage",
    durationDays: 0,
    viewCreditAmount: 0,
    hireCreditAmount: 25,
    price: 1099,
    displayOrder: 10
  })
];

export const seededSupportPlans: BillingPlanDto[] = [
  /*
  seeded({
    id: 5,
    code: "PRIORITY_HIRING_SUPPORT",
    name: "Priority hiring support",
    description: "Faster checks and someone to help you hire.",
    planType: "PremiumSupport",
    durationDays: 180,
    viewCreditAmount: 0,
    hireCreditAmount: 0,
    price: 499,
    displayOrder: 11
  })
  */
];

/** What the one worker payment buys, as the four lines under the price. */
export const workerPlanLines: readonly string[] = [
  "We check your ID, your face and your papers",
  "Employers can find you and offer you work",
  "Add certificates later at no extra cost",
  "Renew it yourself when it runs out"
];

export type PricingFaqItem = { q: string; a: string };

/** The three money questions. Everything else is answered on the home page. */
export const pricingFaq: readonly PricingFaqItem[] = [
  {
    q: "Will you charge me again next month?",
    a: "No. You pay once. We never keep your card, so nothing can come off it later."
  },
  {
    q: "What does an employer pay for?",
    a: "Seeing a worker's phone number costs a view. Sending them a job offer costs a hire. Looking at profiles is free."
  },
  {
    q: "Do the credits come back every month?",
    a: "No. A plan carries a set number, and anything left over goes when the plan runs out. Paying again before that day carries the balance over."
  }
];
