/**
 * Vettly — Employer Billing API Client
 *
 * Framework-agnostic TypeScript client for /api/EmployerBilling endpoints.
 *
 * USAGE:
 *   const client = new BillingClient({
 *     baseUrl: 'https://api.vettly.com',
 *     getAuthToken: () => localStorage.getItem('accessToken'),
 *   });
 *
 *   try {
 *     const res = await client.createSubscription({ billingPlanId: 3 });
 *     const payment = res.data; // PaymentResponseDto
 *     window.location.href = payment!.paymentUrl;
 *   } catch (err) {
 *     if (err instanceof ApiError) {
 *       console.error(`HTTP ${err.status}:`, err.body);
 *     }
 *   }
 */

// ─── Enums ─────────────────────────────────────────────────────────────────
// Numeric values match Vettly.Enums exactly; ASP.NET Core serialises enums
// as integers by default unless JsonStringEnumConverter is configured.
// TODO: Confirm with backend team whether enums are serialised as integers or
// strings. If strings, convert these to string union types instead.

export enum SubscriptionStatus {
  PendingPayment = 1,
  Active = 2,
  PastDue = 3,
  Cancelled = 4,
  Expired = 5,
  SubscriptionExpired = 6,
}

export enum PaymentStatus {
  Pending = 1,
  Processing = 2,
  Completed = 3,
  Failed = 4,
  Cancelled = 5,
  Refunded = 6,
  RetryPending = 7,
}

export enum PaymentType {
  ProfileUnlock = 1,
  Subscription = 2,
  WorkerActivation = 3,
  UnlockCredits = 4,
}

export enum BillingPlanType {
  OneTime = 1,
  Subscription = 2,
  UnlockPackage = 3,
  PremiumSupport = 4,
  EmployerAccess = 5,
  WorkerVerification = 6,
}

export enum EntitlementStatus {
  Active = 1,
  Expired = 2,
  Revoked = 3,
  Consumed = 4,
  Pending = 5,
}

// ─── Shared wrapper ─────────────────────────────────────────────────────────

export interface ValidationMessage {
  /** HTTP status code echoed by the backend. */
  code: number;
  /** Human-readable messages from the server. */
  messages: string[];
}

/**
 * Standard envelope returned by every Vettly API endpoint.
 * `data` may be absent on error responses.
 */
export interface ResponseDto<T> {
  data?: T;
  validation: ValidationMessage;
}

// ─── Response DTOs ───────────────────────────────────────────────────────────
// All date/time fields are ISO 8601 strings as serialised by System.Text.Json.

export interface BillingPlanResponseDto {
  id: number;
  code: string;
  name: string;
  description: string;
  planType: BillingPlanType;
  /** null for non-subscription plans */
  durationDays: number | null;
  /** null for subscription plans that don't include credits */
  creditAmount: number | null;
  price: number;
  currency: string;
  isRecurring: boolean;
  isActive: boolean;
  displayOrder: number;
}

export interface EmployerSubscriptionResponseDto {
  id: number;
  employerProfileId: number;
  billingPlan: BillingPlanResponseDto;
  startDate: string;
  expiryDate: string;
  status: SubscriptionStatus;
  includedUnlockCredits: number;
  remainingUnlockCredits: number;
  lastRenewalDate: string | null;
  isExpired: boolean;
  isCurrentlyActive: boolean;
  daysUntilExpiry: number;
}

export interface PaymentResponseDto {
  paymentId: number;
  paymentReference: string;
  /** Payment gateway name, e.g. "Paystack" */
  provider: string;
  /** Reference returned by the payment provider */
  providerReference: string;
  /** Redirect URL for the hosted payment page */
  paymentUrl: string;
  amount: number;
  currency: string;
  status: PaymentStatus;
  paymentType: PaymentType;
  paidAt: string | null;
  retryCount: number;
  nextRetryAt: string | null;
}

export interface UnlockCreditsResponseDto {
  id: number;
  employerProfileId: number;
  totalCredits: number;
  remainingCredits: number;
  consumedCredits: number;
  issuedAt: string;
  expiryDate: string | null;
  isExpired: boolean;
  billingPlan: BillingPlanResponseDto;
}

export interface BillingDashboardResponseDto {
  activeSubscription: EmployerSubscriptionResponseDto | null;
  unlockCredits: UnlockCreditsResponseDto[];
  recentPayments: PaymentResponseDto[];
  availablePlans: BillingPlanResponseDto[];
  hasPremiumSupport: boolean;
  totalUnlocksRemaining: number;
  daysUntilSubscriptionExpiry: number;
}

export interface UnlockProfileResponseDto {
  profileUnlockId: number;
  workerProfileId: number;
  workerName: string;
  creditsConsumed: number;
  remainingCredits: number;
  unlockedAt: string;
  expiresAt: string;
}

export interface ProfileUnlockTransactionResponseDto {
  id: number;
  workerProfileId: number;
  workerName: string;
  creditsConsumed: number;
  consumedAt: string;
  notes: string | null;
}

// ─── Request DTOs ────────────────────────────────────────────────────────────

export interface CreateEmployerSubscriptionRequestDto {
  billingPlanId: number;
  /** Defaults to "Paystack" on the server if omitted */
  provider?: string;
  /** Client-generated idempotency key to prevent duplicate charges */
  idempotencyKey?: string;
}

export interface RenewEmployerSubscriptionRequestDto {
  subscriptionId: number;
  provider?: string;
  idempotencyKey?: string;
}

export interface PurchaseUnlockCreditsRequestDto {
  billingPlanId: number;
  provider?: string;
  idempotencyKey?: string;
}

export interface UnlockWorkerProfileRequestDto {
  workerProfileId: number;
  /** The occupation context for which the worker is being unlocked */
  profileOccupationId: number;
}

// ─── Error ───────────────────────────────────────────────────────────────────

/**
 * Thrown by BillingClient when the server returns a non-2xx HTTP status.
 * `body` holds the parsed JSON error body (typically ResponseDto<never>).
 */
export class ApiError extends Error {
  constructor(
    public readonly status: number,
    public readonly body: unknown,
    public readonly endpoint: string,
  ) {
    super(`API ${status} on ${endpoint}`);
    this.name = 'ApiError';
    // Restore the prototype chain when compiling to ES5 targets.
    Object.setPrototypeOf(this, ApiError.prototype);
  }
}

// ─── Client ──────────────────────────────────────────────────────────────────

export interface BillingApiOptions {
  /** Root URL of the Vettly API server, e.g. "https://api.vettly.com". */
  baseUrl?: string;
  /**
   * Async or sync function that returns the current JWT access token.
   * Return null/undefined to make unauthenticated requests.
   */
  getAuthToken?: () => Promise<string | null> | string | null;
}

export class BillingClient {
  private readonly baseUrl: string;
  private readonly getAuthToken?: () => Promise<string | null> | string | null;

  constructor(options: BillingApiOptions = {}) {
    // Normalise trailing slashes so url() always produces clean paths.
    this.baseUrl = options.baseUrl?.replace(/\/+$/, '') ?? '';
    this.getAuthToken = options.getAuthToken;
  }

  private async authHeader(): Promise<Record<string, string>> {
    const headers: Record<string, string> = { 'Content-Type': 'application/json' };
    if (!this.getAuthToken) return headers;
    const token = await Promise.resolve(this.getAuthToken());
    if (token) headers['Authorization'] = `Bearer ${token}`;
    return headers;
  }

  private url(path: string): string {
    return `${this.baseUrl}/api/EmployerBilling${path}`;
  }

  /**
   * Core fetch wrapper. Throws ApiError for any non-2xx response.
   * Callers never need to pass `headers` — auth headers are always injected.
   */
  private async request<T>(
    endpoint: string,
    init: Omit<RequestInit, 'headers'> = {},
  ): Promise<ResponseDto<T>> {
    const headers = await this.authHeader();
    const res = await fetch(endpoint, { ...init, headers });

    let body: unknown;
    try {
      body = await res.json();
    } catch {
      body = null;
    }

    if (!res.ok) {
      throw new ApiError(res.status, body, endpoint);
    }

    return body as ResponseDto<T>;
  }

  // ── Endpoints ──────────────────────────────────────────────────────────────

  /** GET /dashboard — employer billing summary, subscription, and available plans. */
  async getDashboard(signal?: AbortSignal): Promise<ResponseDto<BillingDashboardResponseDto>> {
    return this.request<BillingDashboardResponseDto>(this.url('/dashboard'), { signal });
  }

  /** POST /subscription — start a new subscription; returns a payment redirect URL. */
  async createSubscription(
    body: CreateEmployerSubscriptionRequestDto,
    signal?: AbortSignal,
  ): Promise<ResponseDto<PaymentResponseDto>> {
    return this.request<PaymentResponseDto>(this.url('/subscription'), {
      method: 'POST',
      body: JSON.stringify(body),
      signal,
    });
  }

  /** POST /subscription/renew — renew an existing subscription. */
  async renewSubscription(
    body: RenewEmployerSubscriptionRequestDto,
    signal?: AbortSignal,
  ): Promise<ResponseDto<PaymentResponseDto>> {
    return this.request<PaymentResponseDto>(this.url('/subscription/renew'), {
      method: 'POST',
      body: JSON.stringify(body),
      signal,
    });
  }

  /** POST /unlock-credits — purchase an unlock-credit package. */
  async purchaseUnlockCredits(
    body: PurchaseUnlockCreditsRequestDto,
    signal?: AbortSignal,
  ): Promise<ResponseDto<PaymentResponseDto>> {
    return this.request<PaymentResponseDto>(this.url('/unlock-credits'), {
      method: 'POST',
      body: JSON.stringify(body),
      signal,
    });
  }

  /** GET /unlock-credits — current unlock-credit balances for the employer. */
  async getUnlockCredits(signal?: AbortSignal): Promise<ResponseDto<UnlockCreditsResponseDto[]>> {
    return this.request<UnlockCreditsResponseDto[]>(this.url('/unlock-credits'), { signal });
  }

  /** POST /unlock-worker — spend a credit to reveal a worker's contact details. */
  async unlockWorkerProfile(
    body: UnlockWorkerProfileRequestDto,
    signal?: AbortSignal,
  ): Promise<ResponseDto<UnlockProfileResponseDto>> {
    return this.request<UnlockProfileResponseDto>(this.url('/unlock-worker'), {
      method: 'POST',
      body: JSON.stringify(body),
      signal,
    });
  }

  /** GET /can-unlock/:workerProfileId — check credit eligibility before unlocking. */
  async canUnlockWorker(
    workerProfileId: number,
    signal?: AbortSignal,
  ): Promise<ResponseDto<boolean>> {
    return this.request<boolean>(this.url(`/can-unlock/${workerProfileId}`), { signal });
  }

  /** GET /subscriptions — full subscription history for the employer. */
  async getSubscriptions(
    signal?: AbortSignal,
  ): Promise<ResponseDto<EmployerSubscriptionResponseDto[]>> {
    return this.request<EmployerSubscriptionResponseDto[]>(this.url('/subscriptions'), { signal });
  }

  /** GET /unlock-history?count={n} — most-recent profile unlock transactions. */
  async getUnlockHistory(
    count = 20,
    signal?: AbortSignal,
  ): Promise<ResponseDto<ProfileUnlockTransactionResponseDto[]>> {
    const query = `?count=${encodeURIComponent(String(count))}`;
    return this.request<ProfileUnlockTransactionResponseDto[]>(
      this.url(`/unlock-history${query}`),
      { signal },
    );
  }
}
