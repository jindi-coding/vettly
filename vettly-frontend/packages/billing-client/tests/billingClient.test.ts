/**
 * Unit tests for BillingClient.
 * Run with: npx vitest run   (or npx jest if you configure a Jest transform)
 */

import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import {
  BillingClient,
  ApiError,
  type ResponseDto,
  type BillingDashboardResponseDto,
  type PaymentResponseDto,
  PaymentStatus,
  PaymentType,
} from '../billingClient';

// ─── Helpers ─────────────────────────────────────────────────────────────────

function makeFetchResponse(status: number, body: unknown): Response {
  return {
    ok: status >= 200 && status < 300,
    status,
    json: () => Promise.resolve(body),
  } as unknown as Response;
}

const OK_VALIDATION = { code: 200, messages: ['OK'] };

function dashboardPayload(): ResponseDto<BillingDashboardResponseDto> {
  return {
    data: {
      activeSubscription: null,
      unlockCredits: [],
      recentPayments: [],
      availablePlans: [],
      hasPremiumSupport: false,
      totalUnlocksRemaining: 10,
      daysUntilSubscriptionExpiry: 30,
    },
    validation: OK_VALIDATION,
  };
}

function paymentPayload(): ResponseDto<PaymentResponseDto> {
  return {
    data: {
      paymentId: 42,
      paymentReference: 'ref-001',
      provider: 'Paystack',
      providerReference: 'ps-001',
      paymentUrl: 'https://pay.example.com/checkout/ref-001',
      amount: 299.99,
      currency: 'ZAR',
      status: PaymentStatus.Pending,
      paymentType: PaymentType.Subscription,
      paidAt: null,
      retryCount: 0,
      nextRetryAt: null,
    },
    validation: { code: 201, messages: ['Created'] },
  };
}

// ─── Tests ────────────────────────────────────────────────────────────────────

describe('BillingClient', () => {
  const mockFetch = vi.fn<Parameters<typeof fetch>, ReturnType<typeof fetch>>();

  beforeEach(() => {
    vi.stubGlobal('fetch', mockFetch);
  });

  afterEach(() => {
    mockFetch.mockReset();
    vi.unstubAllGlobals();
  });

  // ── getDashboard ──────────────────────────────────────────────────────────

  describe('getDashboard', () => {
    it('returns typed ResponseDto on a 200 response', async () => {
      const payload = dashboardPayload();
      mockFetch.mockResolvedValueOnce(makeFetchResponse(200, payload));

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });
      const result = await client.getDashboard();

      expect(result).toEqual(payload);
      expect(result.data?.totalUnlocksRemaining).toBe(10);
    });

    it('calls the correct URL', async () => {
      mockFetch.mockResolvedValueOnce(makeFetchResponse(200, dashboardPayload()));

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });
      await client.getDashboard();

      expect(mockFetch).toHaveBeenCalledWith(
        'https://api.example.com/api/EmployerBilling/dashboard',
        expect.any(Object),
      );
    });

    it('forwards the AbortSignal to fetch', async () => {
      mockFetch.mockResolvedValueOnce(makeFetchResponse(200, dashboardPayload()));

      const controller = new AbortController();
      const client = new BillingClient({ baseUrl: 'https://api.example.com' });
      await client.getDashboard(controller.signal);

      expect(mockFetch).toHaveBeenCalledWith(
        expect.any(String),
        expect.objectContaining({ signal: controller.signal }),
      );
    });

    it('throws ApiError on a 401 response', async () => {
      const errorBody = { validation: { code: 401, messages: ['Unauthorized'] } };
      mockFetch.mockResolvedValueOnce(makeFetchResponse(401, errorBody));

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });
      await expect(client.getDashboard()).rejects.toThrow(ApiError);
    });

    it('ApiError carries status, body, and endpoint', async () => {
      const errorBody = { validation: { code: 403, messages: ['Forbidden'] } };
      mockFetch.mockResolvedValueOnce(makeFetchResponse(403, errorBody));

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });

      let caught: ApiError | null = null;
      try {
        await client.getDashboard();
      } catch (err) {
        caught = err as ApiError;
      }

      expect(caught).toBeInstanceOf(ApiError);
      expect(caught?.status).toBe(403);
      expect(caught?.body).toEqual(errorBody);
      expect(caught?.endpoint).toContain('/dashboard');
    });
  });

  // ── createSubscription ────────────────────────────────────────────────────

  describe('createSubscription', () => {
    it('returns PaymentResponseDto on a 201 response', async () => {
      const payload = paymentPayload();
      mockFetch.mockResolvedValueOnce(makeFetchResponse(201, payload));

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });
      const result = await client.createSubscription({ billingPlanId: 3 });

      expect(result.data?.paymentUrl).toBe('https://pay.example.com/checkout/ref-001');
    });

    it('sends a POST with a JSON body', async () => {
      mockFetch.mockResolvedValueOnce(makeFetchResponse(201, paymentPayload()));

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });
      await client.createSubscription({ billingPlanId: 3, idempotencyKey: 'idem-1' });

      const [, init] = mockFetch.mock.calls[0];
      expect((init as RequestInit).method).toBe('POST');
      expect(JSON.parse((init as RequestInit).body as string)).toMatchObject({
        billingPlanId: 3,
        idempotencyKey: 'idem-1',
      });
    });

    it('throws ApiError on a 400 response', async () => {
      mockFetch.mockResolvedValueOnce(
        makeFetchResponse(400, { validation: { code: 400, messages: ['Bad request'] } }),
      );

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });
      await expect(client.createSubscription({ billingPlanId: 99 })).rejects.toThrow(ApiError);
    });
  });

  // ── canUnlockWorker ───────────────────────────────────────────────────────

  describe('canUnlockWorker', () => {
    it('interpolates workerProfileId into the URL', async () => {
      mockFetch.mockResolvedValueOnce(
        makeFetchResponse(200, { data: true, validation: OK_VALIDATION }),
      );

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });
      const result = await client.canUnlockWorker(77);

      expect(result.data).toBe(true);
      expect(mockFetch).toHaveBeenCalledWith(
        'https://api.example.com/api/EmployerBilling/can-unlock/77',
        expect.any(Object),
      );
    });
  });

  // ── getUnlockHistory ──────────────────────────────────────────────────────

  describe('getUnlockHistory', () => {
    it('appends the count query parameter', async () => {
      mockFetch.mockResolvedValueOnce(
        makeFetchResponse(200, { data: [], validation: OK_VALIDATION }),
      );

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });
      await client.getUnlockHistory(5);

      expect(mockFetch).toHaveBeenCalledWith(
        'https://api.example.com/api/EmployerBilling/unlock-history?count=5',
        expect.any(Object),
      );
    });

    it('uses count=20 by default', async () => {
      mockFetch.mockResolvedValueOnce(
        makeFetchResponse(200, { data: [], validation: OK_VALIDATION }),
      );

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });
      await client.getUnlockHistory();

      expect(mockFetch).toHaveBeenCalledWith(
        expect.stringContaining('count=20'),
        expect.any(Object),
      );
    });
  });

  // ── Auth header behaviour ─────────────────────────────────────────────────

  describe('auth header', () => {
    it('includes Bearer token when getAuthToken returns a value', async () => {
      mockFetch.mockResolvedValueOnce(makeFetchResponse(200, dashboardPayload()));

      const client = new BillingClient({
        baseUrl: 'https://api.example.com',
        getAuthToken: () => 'test-jwt-token',
      });
      await client.getDashboard();

      const [, init] = mockFetch.mock.calls[0];
      expect((init as RequestInit & { headers: Record<string, string> }).headers['Authorization']).toBe(
        'Bearer test-jwt-token',
      );
    });

    it('supports async getAuthToken', async () => {
      mockFetch.mockResolvedValueOnce(makeFetchResponse(200, dashboardPayload()));

      const client = new BillingClient({
        baseUrl: 'https://api.example.com',
        getAuthToken: async () => 'async-token',
      });
      await client.getDashboard();

      const [, init] = mockFetch.mock.calls[0];
      expect((init as RequestInit & { headers: Record<string, string> }).headers['Authorization']).toBe(
        'Bearer async-token',
      );
    });

    it('omits Authorization header when getAuthToken is not provided', async () => {
      mockFetch.mockResolvedValueOnce(makeFetchResponse(200, dashboardPayload()));

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });
      await client.getDashboard();

      const [, init] = mockFetch.mock.calls[0];
      expect((init as RequestInit & { headers: Record<string, string> }).headers).not.toHaveProperty(
        'Authorization',
      );
    });

    it('omits Authorization header when getAuthToken returns null', async () => {
      mockFetch.mockResolvedValueOnce(makeFetchResponse(200, dashboardPayload()));

      const client = new BillingClient({
        baseUrl: 'https://api.example.com',
        getAuthToken: () => null,
      });
      await client.getDashboard();

      const [, init] = mockFetch.mock.calls[0];
      expect((init as RequestInit & { headers: Record<string, string> }).headers).not.toHaveProperty(
        'Authorization',
      );
    });

    it('always sets Content-Type: application/json', async () => {
      mockFetch.mockResolvedValueOnce(makeFetchResponse(200, dashboardPayload()));

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });
      await client.getDashboard();

      const [, init] = mockFetch.mock.calls[0];
      expect(
        (init as RequestInit & { headers: Record<string, string> }).headers['Content-Type'],
      ).toBe('application/json');
    });
  });

  // ── baseUrl normalisation ─────────────────────────────────────────────────

  describe('baseUrl normalisation', () => {
    it('strips trailing slash from baseUrl', async () => {
      mockFetch.mockResolvedValueOnce(makeFetchResponse(200, dashboardPayload()));

      const client = new BillingClient({ baseUrl: 'https://api.example.com/' });
      await client.getDashboard();

      const [url] = mockFetch.mock.calls[0];
      expect(url as string).toBe('https://api.example.com/api/EmployerBilling/dashboard');
    });

    it('works without a baseUrl (relative paths)', async () => {
      mockFetch.mockResolvedValueOnce(makeFetchResponse(200, dashboardPayload()));

      const client = new BillingClient();
      await client.getDashboard();

      expect(mockFetch).toHaveBeenCalledWith(
        '/api/EmployerBilling/dashboard',
        expect.any(Object),
      );
    });
  });

  // ── ApiError properties ───────────────────────────────────────────────────

  describe('ApiError', () => {
    it('is instanceof ApiError', async () => {
      mockFetch.mockResolvedValueOnce(makeFetchResponse(500, null));
      const client = new BillingClient();

      await expect(client.getDashboard()).rejects.toBeInstanceOf(ApiError);
    });

    it('has a descriptive message', async () => {
      mockFetch.mockResolvedValueOnce(makeFetchResponse(404, null));
      const client = new BillingClient({ baseUrl: 'https://api.example.com' });

      await expect(client.getDashboard()).rejects.toThrow('API 404');
    });

    it('handles a non-JSON body gracefully (body = null)', async () => {
      mockFetch.mockResolvedValueOnce({
        ok: false,
        status: 503,
        json: () => Promise.reject(new SyntaxError('unexpected token')),
      } as unknown as Response);

      const client = new BillingClient({ baseUrl: 'https://api.example.com' });

      let caught: ApiError | null = null;
      try {
        await client.getDashboard();
      } catch (err) {
        caught = err as ApiError;
      }

      expect(caught).toBeInstanceOf(ApiError);
      expect(caught?.status).toBe(503);
      expect(caught?.body).toBeNull();
    });
  });
});
