/**
 * Optional React helper — useBillingClient
 *
 * Returns a stable BillingClient instance for the lifetime of the component.
 * Requires React ≥ 17. If you are not using React, use BillingClient directly.
 *
 * USAGE:
 *   const client = useBillingClient({
 *     baseUrl: process.env.NEXT_PUBLIC_API_URL,
 *     getAuthToken: () => getSession()?.accessToken ?? null,
 *   });
 */

import { useMemo } from 'react';
import { BillingClient, type BillingApiOptions } from '../billingClient';

/**
 * Creates and memoises a BillingClient instance.
 * The instance is only recreated when `baseUrl` changes.
 * `getAuthToken` is read on every request, so token refreshes are picked up
 * automatically without causing a re-render.
 */
export function useBillingClient(options: BillingApiOptions): BillingClient {
  // eslint-disable-next-line react-hooks/exhaustive-deps
  return useMemo(() => new BillingClient(options), [options.baseUrl]);
}
