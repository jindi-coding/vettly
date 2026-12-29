import { paymentCallbackHref } from '@/features/payment/checkout';

/**
 * Deep links from outside the app. Expo Router routes file paths itself; this pins the payment
 * callback (vettly://payments/callback?reference=…) to its route in whichever URL form the
 * provider or OS hands over. Everything else passes through unchanged. Must never throw.
 */
export function redirectSystemPath({ path }: { path: string; initial: boolean }) {
  try {
    return paymentCallbackHref(path) ?? path;
  } catch {
    return path;
  }
}
