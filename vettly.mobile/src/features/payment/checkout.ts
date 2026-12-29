import * as Linking from 'expo-linking';

import { secureStorage } from '@/api/tokenStorage';
import type { PaymentStatus } from '@/features/onboarding/types';

/**
 * The verification payment's Paystack checkout. The web redirects the browser to Paystack and
 * back to `${origin}/payment/callback`; the app opens Paystack in a WebView and stops at its own
 * deep link instead (the same approach as the Koya app, which uses the same provider).
 */

/**
 * The provider's return address. Never actually loaded in the app: the checkout WebView stops
 * at it, and on web it is the app's own /payments/callback route.
 */
export const paymentCallbackUrl = () => Linking.createURL('/payments/callback');

const PENDING_REFERENCE_KEY = 'vettly.verificationPaymentReference';

/** The reference of a checkout that was opened but not yet confirmed, so "check status" works later. */
export const pendingPayment = {
  get: () => secureStorage.getItemAsync(PENDING_REFERENCE_KEY),
  set: (reference: string) => secureStorage.setItemAsync(PENDING_REFERENCE_KEY, reference),
  clear: () => secureStorage.deleteItemAsync(PENDING_REFERENCE_KEY),
};

/** Once a payment reaches one of these it won't change, so the saved reference can go. */
export const isFinalPaymentStatus = (status: PaymentStatus | null | undefined) =>
  status === 'Completed' || status === 'Failed' || status === 'Cancelled' || status === 'Refunded';

const stripQuery = (url: string) => url.split(/[?#]/)[0].replace(/\/+$/, '').toLowerCase();

const queryParam = (url: string, name: string) => {
  const query = url.split('#')[0].split('?')[1];
  if (!query) return null;
  for (const pair of query.split('&')) {
    const [key, value = ''] = pair.split('=');
    if (decodeURIComponent(key) === name) {
      const decoded = decodeURIComponent(value.replace(/\+/g, ' ')).trim();
      return decoded || null;
    }
  }
  return null;
};

const PROVIDER_HOST = /^https?:\/\/([a-z0-9-]+\.)*paystack\.(com|co)(\/|$|[?#])/i;
const PROVIDER_CLOSE = /^https?:\/\/standard\.paystack\.co\/close(\/|$|[?#])/i;

/**
 * Whether a navigation inside checkout ends it, and the payment reference if it carries one:
 * the redirect to `callbackUrl` (Paystack adds `reference` and `trxref`); Paystack falling back
 * to the account's default callback, still adding `trxref`; or its close page when the payer
 * cancels, which carries no reference.
 */
export function matchCheckoutReturn(
  url: string,
  callbackUrl: string,
): { reference: string | null } | null {
  if (stripQuery(url) === stripQuery(callbackUrl)) {
    return { reference: queryParam(url, 'reference') ?? queryParam(url, 'trxref') };
  }
  if (PROVIDER_CLOSE.test(url)) return { reference: null };
  if (PROVIDER_HOST.test(url)) return null;
  // Only `trxref`: Paystack always adds it, while bank 3-D Secure pages may use `reference`.
  const reference = queryParam(url, 'trxref');
  return reference ? { reference } : null;
}

const CALLBACK_PATH = /^\/*payments\/callback\/?(?=[?#]|$)/i;

/**
 * The in-app href for an incoming payment callback link, or null for any other link. Accepts
 * `vettly://payments/callback?…` (where the URL host is `payments`), `vettly:///payments/callback`,
 * Expo Go's `exp://host/--/payments/callback` and a bare `/payments/callback`, keeping the query.
 */
export function paymentCallbackHref(link: string): string | null {
  let rest = link.trim();
  const expoGo = rest.indexOf('/--/');
  if (expoGo >= 0) rest = rest.slice(expoGo + 3);
  else rest = rest.replace(/^[a-z][a-z0-9+.-]*:(\/\/)?/i, '');
  const match = CALLBACK_PATH.exec(rest);
  if (!match) return null;
  const query = rest.slice(match[0].length).split('#')[0];
  return `/payments/callback${query.startsWith('?') && query.length > 1 ? query : ''}`;
}

/** The total the worker will pay: base fee, required checks, and the optional ones chosen. */
export function payableTotal(
  pricing: {
    baseVerificationFee: number;
    checks: { checkType: string; price: number; isRequired: boolean }[];
  },
  optionalCheckTypes: string[],
) {
  const chosen = new Set(optionalCheckTypes);
  return (
    pricing.baseVerificationFee +
    pricing.checks
      .filter((check) => check.isRequired || chosen.has(check.checkType))
      .reduce((total, check) => total + check.price, 0)
  );
}

export const formatMoney = (amount: number, currency = 'ZAR') =>
  new Intl.NumberFormat('en-ZA', { style: 'currency', currency }).format(amount);
