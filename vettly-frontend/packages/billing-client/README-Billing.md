# Vettly Billing Client

Framework-agnostic TypeScript client for the `/api/EmployerBilling` endpoints.

---

## Installation

```bash
# Inside the vettly-frontend/packages/billing-client/ directory
npm install
```

Run tests:

```bash
npm test
```

TypeScript check:

```bash
npm run typecheck
```

---

## Quick start

```ts
import { BillingClient, ApiError } from './billingClient';

const client = new BillingClient({
  baseUrl: 'https://api.vettly.com',          // trailing slash is normalised automatically
  getAuthToken: () => localStorage.getItem('accessToken'),  // sync or async
});
```

### Loading the dashboard

```ts
const res = await client.getDashboard();
const dashboard = res.data;  // BillingDashboardResponseDto | undefined

console.log('Credits remaining:', dashboard?.totalUnlocksRemaining);
console.log('Active plan:', dashboard?.activeSubscription?.billingPlan.name);
```

### Creating a subscription

```ts
try {
  const res = await client.createSubscription({
    billingPlanId: 3,
    idempotencyKey: crypto.randomUUID(),  // optional but recommended
  });

  // Redirect to the hosted payment page
  window.location.href = res.data!.paymentUrl;

} catch (err) {
  if (err instanceof ApiError) {
    console.error(`HTTP ${err.status} on ${err.endpoint}:`, err.body);
  }
}
```

### Unlocking a worker profile

```ts
// 1. Check eligibility first (saves a credit if already unlocked)
const eligibility = await client.canUnlockWorker(workerProfileId);
if (!eligibility.data) {
  alert('You do not have enough credits to unlock this profile.');
  return;
}

// 2. Unlock
const res = await client.unlockWorkerProfile({ workerProfileId, profileOccupationId });
console.log('Unlocked:', res.data?.workerName, '— credits left:', res.data?.remainingCredits);
```

---

## Aborting requests

Every method accepts an optional `AbortSignal`:

```ts
const controller = new AbortController();

// cancel after 5 s
setTimeout(() => controller.abort(), 5000);

const res = await client.getDashboard(controller.signal);
```

---

## Error handling

When the server returns a non-2xx status, the client throws `ApiError`:

| Property   | Type      | Description                                      |
|------------|-----------|--------------------------------------------------|
| `status`   | `number`  | HTTP status code (e.g. 400, 401, 403)            |
| `body`     | `unknown` | Parsed JSON body (`ResponseDto<never>`) or `null` if the response had no JSON body |
| `endpoint` | `string`  | Full URL that was called                         |

```ts
import { ApiError } from './billingClient';

try {
  await client.renewSubscription({ subscriptionId: 7 });
} catch (err) {
  if (err instanceof ApiError) {
    const messages = (err.body as any)?.validation?.messages ?? [];
    showUserError(messages.join(', ') || `Error ${err.status}`);
  }
}
```

---

## React integration (optional)

### Hook

```tsx
import { useBillingClient } from './hooks/useBillingClient';

function MyPage() {
  const client = useBillingClient({
    baseUrl: process.env.NEXT_PUBLIC_API_URL,
    getAuthToken: () => getSession()?.accessToken ?? null,
  });
  // pass client to child components or call methods directly
}
```

The hook memoises the client instance; it is only recreated when `baseUrl` changes. Because `getAuthToken` is called on every request, rotating tokens are automatically picked up without triggering a re-render.

### Sample dashboard component

```tsx
import { BillingDashboard } from './components/BillingDashboard';
import { useBillingClient } from './hooks/useBillingClient';

export function EmployerBillingPage() {
  const client = useBillingClient({ baseUrl: process.env.NEXT_PUBLIC_API_URL });
  return <BillingDashboard client={client} />;
}
```

---

## Updating types when the backend changes

All TypeScript interfaces in `billingClient.ts` mirror the corresponding C# DTOs in
`Vettly.Dto/`. When a backend DTO changes:

1. Open `Vettly.Dto/Response/Billing/<DtoName>.cs` (or the matching `Requests/` file).
2. Find the matching TypeScript interface in `billingClient.ts`.
3. Add/remove/rename fields to match. Use:
   - `string` for `string` / `DateTime` (dates come as ISO 8601)
   - `number` for `int` / `decimal`
   - `boolean` for `bool`
   - `T | null` for nullable C# types (`T?`)
   - Enum values: add the new member to the matching TypeScript enum.

---

## Known assumptions / TODOs

> These items need confirmation from the backend team before shipping to production.

| # | Assumption | Where to confirm |
|---|-----------|-----------------|
| 1 | Enums are serialised as **integers** (e.g. `"status": 2`). If `JsonStringEnumConverter` is configured, convert TypeScript enums to string union types. | `Vettly.Web/Program.cs` — check `AddJsonOptions` or `AddNewtonsoftJson` config |
| 2 | Date/time fields arrive as ISO 8601 strings (`"2025-06-01T00:00:00"`). | Inspect a live API response |
| 3 | `BillingDashboardResponseDto.activeSubscription` is `null` (not omitted) when there is no active subscription. | Inspect a live API response |
| 4 | `decimal` fields (`price`, `amount`) serialise to JSON numbers without precision loss. | Confirm via a live payment response — if precision matters, switch to `string` on the TS side |
