import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type {
  AdminBillingDashboardDto,
  BillingPlanListDto,
  BillingPlanDto,
  CanUnlockDetailsDto,
  CreatePlanRequest,
  CreateSubscriptionRequest,
  EmployerBillingDashboardDto,
  EmployerSubscriptionDto,
  PaymentDto,
  ProfileUnlockTransactionDto,
  PurchaseHireCreditsRequest,
  PurchaseUnlockCreditsRequest,
  PurchaseWorkerAccessRequest,
  RenewSubscriptionRequest,
  RenewWorkerAccessRequest,
  UnlockCreditsDto,
  UnlockProfileDto,
  UnlockWorkerRequest,
  UpdatePlanRequest,
  VerificationPricingDto,
  WorkerAccessDto,
  WorkerBillingDashboardDto
} from "@/features/billing/types/billing.types";

function unwrap<T>(response: ApiResponse<T> | T): T {
  return response && typeof response === "object" && "data" in response
    ? (response as ApiResponse<T>).data
    : (response as T);
}

function p(raw: Record<string, unknown>, key: string): unknown {
  const camel = raw[key];
  if (camel !== undefined) return camel;
  return raw[key.charAt(0).toUpperCase() + key.slice(1)];
}

function normalizePlanType(value: unknown): string {
  const raw = String(value ?? "OneTime");
  const byNumber: Record<string, string> = {
    "1": "OneTime",
    "2": "Subscription",
    "3": "UnlockPackage",
    "4": "PremiumSupport",
    "5": "EmployerAccess",
    "6": "WorkerVerification",
    "7": "HireCreditsPackage"
  };

  return byNumber[raw] ?? raw;
}

function normalizePlan(raw: unknown): BillingPlanDto {
  const r = (raw ?? {}) as Record<string, unknown>;

  return {
    id: Number(p(r, "id") ?? 0),
    code: String(p(r, "code") ?? ""),
    name: String(p(r, "name") ?? ""),
    description: String(p(r, "description") ?? ""),
    planType: normalizePlanType(p(r, "planType")),
    durationDays: Number(p(r, "durationDays") ?? 0),
    creditAmount: Number(p(r, "creditAmount") ?? 0),
    viewCreditAmount: Number(p(r, "viewCreditAmount") ?? p(r, "creditAmount") ?? 0),
    hireCreditAmount: Number(p(r, "hireCreditAmount") ?? 0),
    price: Number(p(r, "price") ?? p(r, "amount") ?? 0),
    currency: String(p(r, "currency") ?? "ZAR"),
    isRecurring: Boolean(p(r, "isRecurring") ?? false),
    isActive: Boolean(p(r, "isActive") ?? true),
    displayOrder: Number(p(r, "displayOrder") ?? 0)
  };
}

function normalizePlanList(raw: unknown): BillingPlanListDto {
  const r = (raw ?? {}) as Record<string, unknown>;
  const ungroupedPlans = (p(r, "plans") ??
    p(r, "availablePlans") ??
    p(r, "billingPlans")) as unknown;
  const allPlans = Array.isArray(ungroupedPlans) ? ungroupedPlans.map(normalizePlan) : [];
  const employerPlans = p(r, "employerPlans");
  const workerPlans = p(r, "workerPlans");
  const unlockPackages = p(r, "unlockPackages");
  const hireCreditPackages = p(r, "hireCreditPackages") ?? p(r, "hireCreditsPackages");
  const premiumSupportPlans = p(r, "premiumSupportPlans");

  return {
    employerPlans: Array.isArray(employerPlans)
      ? employerPlans.map(normalizePlan)
      : allPlans.filter(
          (plan) => plan.planType === "EmployerAccess" || plan.planType === "Subscription"
        ),
    workerPlans: Array.isArray(workerPlans)
      ? workerPlans.map(normalizePlan)
      : allPlans.filter((plan) => plan.planType === "WorkerVerification"),
    unlockPackages: Array.isArray(unlockPackages)
      ? unlockPackages.map(normalizePlan)
      : allPlans.filter((plan) => plan.planType === "UnlockPackage"),
    hireCreditPackages: Array.isArray(hireCreditPackages)
      ? hireCreditPackages.map(normalizePlan)
      : allPlans.filter((plan) => plan.planType === "HireCreditsPackage"),
    premiumSupportPlans: Array.isArray(premiumSupportPlans)
      ? premiumSupportPlans.map(normalizePlan)
      : allPlans.filter((plan) => plan.planType === "PremiumSupport")
  };
}

function normalizePayment(raw: unknown): PaymentDto {
  const r = (raw ?? {}) as Record<string, unknown>;

  return {
    paymentReference: String(p(r, "paymentReference") ?? ""),
    paymentUrl: String(p(r, "paymentUrl") ?? ""),
    amount: Number(p(r, "amount") ?? 0),
    currency: String(p(r, "currency") ?? "ZAR"),
    status: String(p(r, "status") ?? "Pending"),
    paymentType: String(p(r, "paymentType") ?? ""),
    provider: String(p(r, "provider") ?? ""),
    providerReference: String(p(r, "providerReference") ?? ""),
    paidAt: p(r, "paidAt") as string | null | undefined,
    retryCount: Number(p(r, "retryCount") ?? 0),
    nextRetryAt: p(r, "nextRetryAt") as string | null | undefined
  };
}

function normalizeEmployerSubscription(raw: unknown): EmployerSubscriptionDto {
  const r = (raw ?? {}) as Record<string, unknown>;
  const plan = (p(r, "billingPlan") ?? {}) as Record<string, unknown>;

  return {
    id: Number(p(r, "id") ?? 0),
    planId: Number(p(plan, "id") ?? p(r, "planId") ?? 0),
    planName: String(p(plan, "name") ?? p(r, "planName") ?? ""),
    status: String(p(r, "status") ?? ""),
    startDate: p(r, "startDate") as string | null | undefined,
    expiresAt: (p(r, "expiryDate") ?? p(r, "expiresAt")) as string | null | undefined,
    remainingCredits: Number(p(r, "remainingUnlockCredits") ?? p(r, "remainingCredits") ?? 0),
    totalCredits: Number(p(r, "includedUnlockCredits") ?? p(r, "totalCredits") ?? 0)
  };
}

function normalizeUnlockCredits(raw: unknown): UnlockCreditsDto {
  const r = (raw ?? {}) as Record<string, unknown>;
  const plan = (p(r, "billingPlan") ?? {}) as Record<string, unknown>;
  const isExpired = Boolean(p(r, "isExpired") ?? false);

  return {
    id: Number(p(r, "id") ?? 0),
    planId: Number(p(plan, "id") ?? p(r, "planId") ?? 0),
    planName: String(p(plan, "name") ?? p(r, "planName") ?? ""),
    totalCredits: Number(p(r, "totalCredits") ?? 0),
    remainingCredits: Number(p(r, "remainingCredits") ?? p(r, "creditsRemaining") ?? 0),
    expiresAt: (p(r, "expiryDate") ?? p(r, "expiresAt")) as string | null | undefined,
    status: String(p(r, "status") ?? (isExpired ? "Expired" : "Active"))
  };
}

function normalizeUnlockProfile(raw: unknown): UnlockProfileDto {
  const r = (raw ?? {}) as Record<string, unknown>;

  return {
    profileUnlockId: Number(p(r, "profileUnlockId") ?? 0),
    workerProfileId: String(p(r, "workerProfileId") ?? ""),
    workerName: String(p(r, "workerName") ?? ""),
    creditsConsumed: Number(p(r, "creditsConsumed") ?? 0),
    remainingCredits: Number(p(r, "remainingCredits") ?? 0),
    unlockedAt: String(p(r, "unlockedAt") ?? new Date().toISOString()),
    expiresAt: p(r, "expiresAt") as string | null | undefined
  };
}

function normalizeProfileUnlockTransaction(raw: unknown): ProfileUnlockTransactionDto {
  const r = (raw ?? {}) as Record<string, unknown>;

  return {
    profileUnlockId: Number(p(r, "profileUnlockId") ?? 0),
    workerProfileId: String(p(r, "workerProfileId") ?? ""),
    workerName: String(p(r, "workerName") ?? ""),
    creditsConsumed: Number(p(r, "creditsConsumed") ?? 0),
    unlockedAt: String(p(r, "unlockedAt") ?? ""),
    expiresAt: p(r, "expiresAt") as string | null | undefined
  };
}

function normalizeWorkerAccess(raw: unknown): WorkerAccessDto {
  const r = (raw ?? {}) as Record<string, unknown>;

  return {
    id: Number(p(r, "id") ?? 0),
    planId: Number(p(r, "planId") ?? 0),
    planName: String(p(r, "planName") ?? ""),
    status: String(p(r, "status") ?? ""),
    startDate: p(r, "startDate") as string | null | undefined,
    expiresAt: p(r, "expiresAt") as string | null | undefined
  };
}

function normalizeVerificationPricing(raw: unknown): VerificationPricingDto {
  const r = (raw ?? {}) as Record<string, unknown>;

  return {
    basePrice: Number(p(r, "basePrice") ?? p(r, "price") ?? 0),
    currency: String(p(r, "currency") ?? "ZAR"),
    description: p(r, "description") as string | undefined,
    durationDays: Number(p(r, "durationDays") ?? 180)
  };
}

function normalizeEmployerDashboard(raw: unknown): EmployerBillingDashboardDto {
  const r = (raw ?? {}) as Record<string, unknown>;
  const sub = p(r, "activeSubscription");
  const plans = (p(r, "availablePlans") ?? []) as unknown[];
  const credits = (p(r, "unlockCredits") ?? []) as unknown[];
  const payments = (p(r, "recentPayments") ?? []) as unknown[];

  return {
    activeSubscription: sub ? normalizeEmployerSubscription(sub) : null,
    unlockCredits: Array.isArray(credits) ? credits.map(normalizeUnlockCredits) : [],
    recentPayments: Array.isArray(payments) ? payments.map(normalizePayment) : [],
    availablePlans: Array.isArray(plans) ? plans.map(normalizePlan) : [],
    hasPremiumSupport: Boolean(p(r, "hasPremiumSupport") ?? false),
    totalUnlocksRemaining: Number(p(r, "totalUnlocksRemaining") ?? 0),
    remainingHireCredits: Number(p(r, "remainingHireCredits") ?? 0),
    daysUntilSubscriptionExpiry: Number(p(r, "daysUntilSubscriptionExpiry") ?? 0)
  };
}

function normalizeWorkerDashboard(raw: unknown): WorkerBillingDashboardDto {
  const r = (raw ?? {}) as Record<string, unknown>;
  const access = p(r, "activeAccess");
  const plans = (p(r, "availablePlans") ?? []) as unknown[];
  const payments = (p(r, "recentPayments") ?? []) as unknown[];

  return {
    activeAccess: access ? normalizeWorkerAccess(access) : null,
    recentPayments: Array.isArray(payments) ? payments.map(normalizePayment) : [],
    availablePlans: Array.isArray(plans) ? plans.map(normalizePlan) : [],
    daysUntilExpiry: Number(p(r, "daysUntilExpiry") ?? 0),
    needsRenewal: Boolean(p(r, "needsRenewal") ?? false)
  };
}

function normalizeAdminDashboard(raw: unknown): AdminBillingDashboardDto {
  const r = (raw ?? {}) as Record<string, unknown>;

  return {
    totalActivePlans: Number(p(r, "totalActivePlans") ?? 0),
    totalInactivePlans: Number(p(r, "totalInactivePlans") ?? 0),
    totalActiveEmployerSubscriptions: Number(p(r, "totalActiveEmployerSubscriptions") ?? 0),
    totalExpiredEmployerSubscriptions: Number(p(r, "totalExpiredEmployerSubscriptions") ?? 0),
    totalActiveWorkerAccess: Number(p(r, "totalActiveWorkerAccess") ?? 0),
    totalExpiredWorkerAccess: Number(p(r, "totalExpiredWorkerAccess") ?? 0),
    subscriptionsExpiringIn30Days: Number(p(r, "subscriptionsExpiringIn30Days") ?? 0),
    subscriptionsExpiringIn7Days: Number(p(r, "subscriptionsExpiringIn7Days") ?? 0),
    workerAccessExpiringIn30Days: Number(p(r, "workerAccessExpiringIn30Days") ?? 0),
    workerAccessExpiringIn7Days: Number(p(r, "workerAccessExpiringIn7Days") ?? 0),
    totalRevenueAllTime: Number(p(r, "totalRevenueAllTime") ?? 0),
    totalRevenueThisMonth: Number(p(r, "totalRevenueThisMonth") ?? 0),
    totalUnlockCreditsIssued: Number(p(r, "totalUnlockCreditsIssued") ?? 0),
    totalUnlockCreditsConsumed: Number(p(r, "totalUnlockCreditsConsumed") ?? 0)
  };
}

export const billingApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getPublicBillingPlans: builder.query<BillingPlanListDto, void>({
      query: () => "/Billing/plans",
      transformResponse: (response) => normalizePlanList(unwrap(response)),
      providesTags: ["Billing"]
    }),

    // --- Employer ---
    getEmployerDashboard: builder.query<EmployerBillingDashboardDto, void>({
      query: () => "/EmployerBilling/dashboard",
      transformResponse: (response) => normalizeEmployerDashboard(unwrap(response)),
      providesTags: ["Billing"]
    }),

    createSubscription: builder.mutation<PaymentDto, CreateSubscriptionRequest>({
      query: (body) => ({
        url: "/EmployerBilling/subscription",
        method: "POST",
        body
      }),
      transformResponse: (response) => normalizePayment(unwrap(response)),
      invalidatesTags: ["Billing"]
    }),

    renewSubscription: builder.mutation<PaymentDto, RenewSubscriptionRequest>({
      query: (body) => ({
        url: "/EmployerBilling/subscription/renew",
        method: "POST",
        body
      }),
      transformResponse: (response) => normalizePayment(unwrap(response)),
      invalidatesTags: ["Billing"]
    }),

    purchaseUnlockCredits: builder.mutation<PaymentDto, PurchaseUnlockCreditsRequest>({
      query: (body) => ({
        url: "/EmployerBilling/unlock-credits",
        method: "POST",
        body
      }),
      transformResponse: (response) => normalizePayment(unwrap(response)),
      invalidatesTags: ["Billing"]
    }),

    purchaseHireCredits: builder.mutation<PaymentDto, PurchaseHireCreditsRequest>({
      query: (body) => ({
        url: "/EmployerBilling/hire-credits",
        method: "POST",
        body
      }),
      transformResponse: (response) => normalizePayment(unwrap(response)),
      invalidatesTags: ["Billing"]
    }),

    getUnlockCredits: builder.query<UnlockCreditsDto[], void>({
      query: () => "/EmployerBilling/unlock-credits",
      transformResponse: (response) => {
        const data = unwrap(response);
        return Array.isArray(data) ? data.map(normalizeUnlockCredits) : [];
      },
      providesTags: ["Billing"]
    }),

    unlockWorker: builder.mutation<UnlockProfileDto, UnlockWorkerRequest>({
      query: (body) => ({
        url: "/EmployerBilling/unlock-worker",
        method: "POST",
        body
      }),
      transformResponse: (response) => normalizeUnlockProfile(unwrap(response)),
      invalidatesTags: ["Billing", "Worker"]
    }),

    canUnlockWorker: builder.query<boolean, string>({
      query: (workerProfileId) =>
        `/EmployerBilling/can-unlock/${encodeURIComponent(workerProfileId)}`,
      transformResponse: (response) => Boolean(unwrap(response)),
      providesTags: ["Billing"]
    }),

    getUnlockDetails: builder.query<CanUnlockDetailsDto, string>({
      query: (workerProfileId) =>
        `/EmployerBilling/can-unlock-details/${encodeURIComponent(workerProfileId)}`,
      transformResponse: (response) => {
        const r = (unwrap(response) ?? {}) as Record<string, unknown>;
        return {
          canUnlock: Boolean(p(r, "canUnlock") ?? false),
          isAlreadyUnlocked: Boolean(p(r, "isAlreadyUnlocked") ?? false),
          hasViewCredits: Boolean(p(r, "hasViewCredits") ?? false),
          remainingViewCredits: Number(p(r, "remainingViewCredits") ?? 0),
          requiresPayment: Boolean(p(r, "requiresPayment") ?? false),
          workerUnlockable: Boolean(p(r, "workerUnlockable") ?? false),
          profileOccupationId:
            p(r, "profileOccupationId") != null ? Number(p(r, "profileOccupationId")) : undefined
        };
      },
      providesTags: ["Billing"]
    }),

    getSubscriptions: builder.query<EmployerSubscriptionDto[], void>({
      query: () => "/EmployerBilling/subscriptions",
      transformResponse: (response) => {
        const data = unwrap(response);
        return Array.isArray(data) ? data.map(normalizeEmployerSubscription) : [];
      },
      providesTags: ["Billing"]
    }),

    getUnlockHistory: builder.query<ProfileUnlockTransactionDto[], void>({
      query: () => "/EmployerBilling/unlock-history",
      transformResponse: (response) => {
        const data = unwrap(response);
        return Array.isArray(data) ? data.map(normalizeProfileUnlockTransaction) : [];
      },
      providesTags: ["Billing"]
    }),

    // --- Worker ---
    getWorkerDashboard: builder.query<WorkerBillingDashboardDto, void>({
      query: () => "/WorkerBilling/dashboard",
      transformResponse: (response) => normalizeWorkerDashboard(unwrap(response)),
      providesTags: ["Billing"]
    }),

    purchaseWorkerAccess: builder.mutation<PaymentDto, PurchaseWorkerAccessRequest>({
      query: (body) => ({
        url: "/WorkerBilling/verification-access",
        method: "POST",
        body
      }),
      transformResponse: (response) => normalizePayment(unwrap(response)),
      invalidatesTags: ["Billing"]
    }),

    renewWorkerAccess: builder.mutation<PaymentDto, RenewWorkerAccessRequest>({
      query: (body) => ({
        url: "/WorkerBilling/renew-access",
        method: "POST",
        body
      }),
      transformResponse: (response) => normalizePayment(unwrap(response)),
      invalidatesTags: ["Billing"]
    }),

    getWorkerAccessHistory: builder.query<WorkerAccessDto[], void>({
      query: () => "/WorkerBilling/access-history",
      transformResponse: (response) => {
        const data = unwrap(response);
        return Array.isArray(data) ? data.map(normalizeWorkerAccess) : [];
      },
      providesTags: ["Billing"]
    }),

    hasActiveAccess: builder.query<boolean, void>({
      query: () => "/WorkerBilling/has-active-access",
      transformResponse: (response) => Boolean(unwrap(response)),
      providesTags: ["Billing"]
    }),

    getVerificationPricing: builder.query<VerificationPricingDto, void>({
      query: () => "/WorkerBilling/verification-pricing",
      transformResponse: (response) => normalizeVerificationPricing(unwrap(response)),
      providesTags: ["Billing"]
    }),

    // --- Admin ---
    getAdminBillingDashboard: builder.query<AdminBillingDashboardDto, void>({
      query: () => "/admin/billing/dashboard",
      transformResponse: (response) => normalizeAdminDashboard(unwrap(response)),
      providesTags: ["Billing"]
    }),

    getAllBillingPlans: builder.query<BillingPlanDto[], void>({
      query: () => "/admin/billing/plans",
      transformResponse: (response) => {
        const data = unwrap(response);
        return Array.isArray(data) ? data.map(normalizePlan) : [];
      },
      providesTags: ["Billing"]
    }),

    createBillingPlan: builder.mutation<BillingPlanDto, CreatePlanRequest>({
      query: (body) => ({
        url: "/admin/billing/plans",
        method: "POST",
        body
      }),
      transformResponse: (response) => normalizePlan(unwrap(response)),
      invalidatesTags: ["Billing"]
    }),

    updateBillingPlan: builder.mutation<BillingPlanDto, UpdatePlanRequest>({
      query: ({ id, ...body }) => ({
        url: `/admin/billing/plans/${encodeURIComponent(String(id))}`,
        method: "PUT",
        body
      }),
      transformResponse: (response) => normalizePlan(unwrap(response)),
      invalidatesTags: ["Billing"]
    }),

    setPlanActive: builder.mutation<void, { id: number; active: boolean }>({
      query: ({ id, active }) => ({
        url: `/admin/billing/plans/${encodeURIComponent(String(id))}/${active ? "activate" : "deactivate"}`,
        method: "PUT"
      }),
      invalidatesTags: ["Billing"]
    }),

    getAllEmployerSubscriptions: builder.query<EmployerSubscriptionDto[], void>({
      query: () => "/admin/billing/subscriptions/employers",
      transformResponse: (response) => {
        const data = unwrap(response);
        return Array.isArray(data) ? data.map(normalizeEmployerSubscription) : [];
      },
      providesTags: ["Billing"]
    }),

    getAllWorkerAccess: builder.query<WorkerAccessDto[], void>({
      query: () => "/admin/billing/subscriptions/workers",
      transformResponse: (response) => {
        const data = unwrap(response);
        return Array.isArray(data) ? data.map(normalizeWorkerAccess) : [];
      },
      providesTags: ["Billing"]
    }),

    getEmployerPendingSubscriptionPayment: builder.query<PaymentDto | null, void>({
      query: () => "/EmployerBilling/subscription/pending-payment",
      transformResponse: (response) => {
        const data = unwrap(response);
        return data ? normalizePayment(data) : null;
      },
      providesTags: ["Billing", "Payment"]
    }),

    // --- Shared payment polling ---
    getBillingPayment: builder.query<PaymentDto, string>({
      query: (reference) => `/payments/${encodeURIComponent(reference)}`,
      transformResponse: (response) => normalizePayment(unwrap(response)),
      providesTags: ["Billing", "Payment"]
    }),

    verifyBillingPayment: builder.mutation<PaymentDto, string>({
      query: (reference) => ({
        url: `/payments/${encodeURIComponent(reference)}/verify`,
        method: "POST"
      }),
      transformResponse: (response) => normalizePayment(unwrap(response)),
      invalidatesTags: ["Billing", "Payment"]
    }),

    devVerifyBillingPayment: builder.mutation<void, string>({
      query: (reference) => ({
        url: `/payments/${encodeURIComponent(reference)}/dev-verify`,
        method: "POST"
      }),
      invalidatesTags: ["Billing", "Payment"]
    })
  })
});

export const {
  useGetEmployerDashboardQuery,
  useCreateSubscriptionMutation,
  useRenewSubscriptionMutation,
  usePurchaseUnlockCreditsMutation,
  usePurchaseHireCreditsMutation,
  useGetUnlockCreditsQuery,
  useUnlockWorkerMutation,
  useCanUnlockWorkerQuery,
  useGetUnlockDetailsQuery,
  useGetSubscriptionsQuery,
  useGetUnlockHistoryQuery,
  useGetWorkerDashboardQuery,
  usePurchaseWorkerAccessMutation,
  useRenewWorkerAccessMutation,
  useGetWorkerAccessHistoryQuery,
  useHasActiveAccessQuery,
  useGetVerificationPricingQuery,
  useGetAdminBillingDashboardQuery,
  useGetAllBillingPlansQuery,
  useCreateBillingPlanMutation,
  useUpdateBillingPlanMutation,
  useSetPlanActiveMutation,
  useGetAllEmployerSubscriptionsQuery,
  useGetAllWorkerAccessQuery,
  useGetBillingPaymentQuery,
  useGetPublicBillingPlansQuery,
  useGetEmployerPendingSubscriptionPaymentQuery,
  useVerifyBillingPaymentMutation,
  useDevVerifyBillingPaymentMutation
} = billingApi;
