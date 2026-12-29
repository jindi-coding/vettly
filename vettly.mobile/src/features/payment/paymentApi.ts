import { baseApi } from '@/api/baseApi';
import type { PaymentStatus } from '@/features/onboarding/types';

/** Vettly.Dto.Response.VerificationCheckLineItemDto */
export interface VerificationCheck {
  /** Vettly.Enums.VerificationCheckType name, e.g. "CriminalCheck". */
  checkType: string;
  label: string;
  price: number;
  isRequired: boolean;
}

/** Vettly.Dto.Response.VerificationPricingBreakdownResponseDto; null when no price is configured. */
export interface VerificationPricing {
  occupationName: string;
  occupationPricingId: number;
  baseVerificationFee: number;
  checks: VerificationCheck[];
  totalAmount: number;
  currency: string;
}

/** Vettly.Dto.Requests.CreateVerificationPaymentRequestDto */
export interface CreateVerificationPayment {
  provider: 'Paystack';
  idempotencyKey: string;
  /** Where Paystack sends the payer afterwards; the checkout WebView stops there. */
  callbackUrl: string;
  optionalCheckTypes: string[];
}

/** Vettly.Dto.Response.PaymentResponseDto */
export interface Payment {
  paymentId: number;
  paymentReference: string;
  provider: string;
  providerReference: string;
  paymentUrl: string;
  amount: number;
  currency: string;
  status: PaymentStatus;
  paymentType: string;
  paidAt: string | null;
  retryCount: number;
  nextRetryAt: string | null;
}

export const paymentApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    getVerificationPricing: build.query<VerificationPricing | null, void>({
      query: () => 'WorkerBilling/verification-pricing',
      providesTags: ['Payment'],
    }),
    createVerificationPayment: build.mutation<Payment, CreateVerificationPayment>({
      query: (body) => ({ url: 'payments/verification', method: 'POST', body }),
      extraOptions: { silent: true },
    }),
    /** Asks the provider for the payment's outcome and records it. */
    verifyPayment: build.mutation<Payment, string>({
      query: (reference) => ({
        url: `payments/${encodeURIComponent(reference)}/verify`,
        method: 'POST',
      }),
      invalidatesTags: ['Payment', 'Worker'],
      extraOptions: { silent: true },
    }),
    /**
     * Development-only twin of verifyPayment: the API applies the provider's current status the
     * same way, and refuses the call outside Development. It does not mark the payment paid.
     */
    devVerifyPayment: build.mutation<Payment, string>({
      query: (reference) => ({
        url: `payments/${encodeURIComponent(reference)}/dev-verify`,
        method: 'POST',
      }),
      invalidatesTags: ['Payment', 'Worker'],
      extraOptions: { silent: true },
    }),
  }),
});

export const {
  useGetVerificationPricingQuery,
  useCreateVerificationPaymentMutation,
  useVerifyPaymentMutation,
  useDevVerifyPaymentMutation,
} = paymentApi;
