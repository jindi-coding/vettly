export type BillingPlanType =
  | "OneTime"
  | "Subscription"
  | "UnlockPackage"
  | "PremiumSupport"
  | "EmployerAccess"
  | "WorkerVerification"
  | "HireCreditsPackage"
  | (string & {});

export type BillingPlanDto = {
  id: number;
  code: string;
  name: string;
  description: string;
  planType: BillingPlanType;
  durationDays: number;
  creditAmount: number;
  viewCreditAmount: number;
  hireCreditAmount: number;
  price: number;
  currency: string;
  isRecurring: boolean;
  isActive: boolean;
  displayOrder: number;
};

export type BillingPlanListDto = {
  employerPlans: BillingPlanDto[];
  workerPlans: BillingPlanDto[];
  unlockPackages: BillingPlanDto[];
  hireCreditPackages: BillingPlanDto[];
  premiumSupportPlans: BillingPlanDto[];
};

export type PaymentDto = {
  paymentReference: string;
  paymentUrl: string;
  amount: number;
  currency: string;
  status: string;
  paymentType: string;
  provider: string;
  providerReference: string;
  paidAt?: string | null;
  retryCount: number;
  nextRetryAt?: string | null;
};

export type EmployerSubscriptionDto = {
  id: number;
  planId: number;
  planName: string;
  status: string;
  startDate?: string | null;
  expiresAt?: string | null;
  remainingCredits: number;
  totalCredits: number;
};

export type UnlockCreditsDto = {
  id: number;
  planId: number;
  planName: string;
  totalCredits: number;
  remainingCredits: number;
  expiresAt?: string | null;
  status: string;
};

export type ProfileUnlockTransactionDto = {
  profileUnlockId: number;
  workerProfileId: string;
  workerName: string;
  creditsConsumed: number;
  unlockedAt: string;
  expiresAt?: string | null;
};

export type UnlockProfileDto = {
  profileUnlockId: number;
  workerProfileId: string;
  workerName: string;
  creditsConsumed: number;
  remainingCredits: number;
  unlockedAt: string;
  expiresAt?: string | null;
};

export type EmployerBillingDashboardDto = {
  activeSubscription: EmployerSubscriptionDto | null;
  unlockCredits: UnlockCreditsDto[];
  recentPayments: PaymentDto[];
  availablePlans: BillingPlanDto[];
  hasPremiumSupport: boolean;
  totalUnlocksRemaining: number;
  remainingHireCredits: number;
  daysUntilSubscriptionExpiry: number;
};

export type WorkerAccessDto = {
  id: number;
  planId: number;
  planName: string;
  status: string;
  startDate?: string | null;
  expiresAt?: string | null;
};

export type VerificationPricingDto = {
  basePrice: number;
  currency: string;
  description?: string;
  durationDays: number;
};

export type WorkerBillingDashboardDto = {
  activeAccess: WorkerAccessDto | null;
  recentPayments: PaymentDto[];
  availablePlans: BillingPlanDto[];
  daysUntilExpiry: number;
  needsRenewal: boolean;
};

export type AdminBillingDashboardDto = {
  totalActivePlans: number;
  totalInactivePlans: number;
  totalActiveEmployerSubscriptions: number;
  totalExpiredEmployerSubscriptions: number;
  totalActiveWorkerAccess: number;
  totalExpiredWorkerAccess: number;
  subscriptionsExpiringIn30Days: number;
  subscriptionsExpiringIn7Days: number;
  workerAccessExpiringIn30Days: number;
  workerAccessExpiringIn7Days: number;
  totalRevenueAllTime: number;
  totalRevenueThisMonth: number;
  totalUnlockCreditsIssued: number;
  totalUnlockCreditsConsumed: number;
};

export type CreateSubscriptionRequest = {
  billingPlanId: number;
  provider: string;
  idempotencyKey?: string;
  callbackUrl?: string;
};

export type RenewSubscriptionRequest = {
  subscriptionId: number;
  provider: string;
  idempotencyKey: string;
  callbackUrl?: string;
};

export type PurchaseUnlockCreditsRequest = {
  billingPlanId: number;
  provider: string;
  idempotencyKey?: string;
  callbackUrl?: string;
};

export type PurchaseHireCreditsRequest = {
  planId: number;
  provider: string;
  idempotencyKey?: string;
  callbackUrl?: string;
};

export type UnlockWorkerRequest = {
  workerProfileId: number;
  profileOccupationId: number;
};

export type CreatePlanRequest = {
  code: string;
  name: string;
  description: string;
  planType: string;
  durationDays: number;
  creditAmount: number;
  viewCreditAmount: number;
  hireCreditAmount: number;
  price: number;
  currency: string;
  isRecurring: boolean;
  displayOrder: number;
};

export type CanUnlockDetailsDto = {
  canUnlock: boolean;
  isAlreadyUnlocked: boolean;
  hasViewCredits: boolean;
  remainingViewCredits: number;
  requiresPayment: boolean;
  workerUnlockable: boolean;
  profileOccupationId?: number;
};

export type UpdatePlanRequest = CreatePlanRequest & { id: number };

export type PurchaseWorkerAccessRequest = {
  billingPlanId: number;
  provider: string;
  idempotencyKey?: string;
  callbackUrl?: string;
};

export type RenewWorkerAccessRequest = {
  workerAccessId: number;
  provider: string;
  idempotencyKey?: string;
  callbackUrl?: string;
};
