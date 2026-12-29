/**
 * BillingDashboard — minimal sample React component
 *
 * Demonstrates fetching and displaying data from BillingClient.getDashboard().
 * This is intentionally kept small; style it to match your design system.
 *
 * USAGE:
 *   import { BillingDashboard } from './components/BillingDashboard';
 *   import { useBillingClient } from './hooks/useBillingClient';
 *
 *   function EmployerBillingPage() {
 *     const client = useBillingClient({
 *       baseUrl: process.env.NEXT_PUBLIC_API_URL,
 *       getAuthToken: () => localStorage.getItem('token'),
 *     });
 *     return <BillingDashboard client={client} />;
 *   }
 */

import { useEffect, useState } from 'react';
import {
  BillingClient,
  BillingDashboardResponseDto,
  SubscriptionStatus,
  ApiError,
} from '../billingClient';

const STATUS_LABEL: Record<SubscriptionStatus, string> = {
  [SubscriptionStatus.PendingPayment]: 'Pending payment',
  [SubscriptionStatus.Active]: 'Active',
  [SubscriptionStatus.PastDue]: 'Past due',
  [SubscriptionStatus.Cancelled]: 'Cancelled',
  [SubscriptionStatus.Expired]: 'Expired',
  [SubscriptionStatus.SubscriptionExpired]: 'Expired',
};

interface Props {
  client: BillingClient;
}

export function BillingDashboard({ client }: Props) {
  const [dashboard, setDashboard] = useState<BillingDashboardResponseDto | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const controller = new AbortController();
    setLoading(true);
    setError(null);

    client
      .getDashboard(controller.signal)
      .then((res) => setDashboard(res.data ?? null))
      .catch((err: unknown) => {
        if ((err as Error)?.name === 'AbortError') return;
        if (err instanceof ApiError) {
          setError(`Server error ${err.status}: unable to load billing data.`);
        } else {
          setError('Failed to load billing dashboard.');
        }
      })
      .finally(() => setLoading(false));

    return () => controller.abort();
  }, [client]);

  if (loading) {
    return <p>Loading billing dashboard…</p>;
  }

  if (error) {
    return <p style={{ color: 'red' }}>{error}</p>;
  }

  if (!dashboard) {
    return <p>No billing data available.</p>;
  }

  const sub = dashboard.activeSubscription;

  return (
    <div>
      <h2>Billing Dashboard</h2>

      <section>
        <h3>Overview</h3>
        <ul>
          <li>Unlock credits remaining: <strong>{dashboard.totalUnlocksRemaining}</strong></li>
          <li>Days until subscription expiry: <strong>{dashboard.daysUntilSubscriptionExpiry}</strong></li>
          <li>Premium support: <strong>{dashboard.hasPremiumSupport ? 'Yes' : 'No'}</strong></li>
        </ul>
      </section>

      {sub && (
        <section>
          <h3>Active Subscription</h3>
          <ul>
            <li>Plan: <strong>{sub.billingPlan.name}</strong></li>
            <li>Status: <strong>{STATUS_LABEL[sub.status] ?? sub.status}</strong></li>
            <li>Expires: <strong>{new Date(sub.expiryDate).toLocaleDateString()}</strong></li>
            <li>Credits included: <strong>{sub.includedUnlockCredits}</strong></li>
            <li>Credits remaining: <strong>{sub.remainingUnlockCredits}</strong></li>
          </ul>
        </section>
      )}

      {dashboard.availablePlans.length > 0 && (
        <section>
          <h3>Available Plans</h3>
          <ul>
            {dashboard.availablePlans.map((plan) => (
              <li key={plan.id}>
                {plan.name} — {plan.currency} {plan.price.toFixed(2)}
                {plan.creditAmount != null && ` (${plan.creditAmount} credits)`}
              </li>
            ))}
          </ul>
        </section>
      )}
    </div>
  );
}
