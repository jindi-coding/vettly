export function formatMoney(amount: number, currency = "ZAR") {
  return new Intl.NumberFormat("en-ZA", {
    style: "currency",
    currency,
    maximumFractionDigits: 2
  }).format(amount);
}

export function moneyAmountsEqual(left: number, right: number) {
  return Math.round(left * 100) === Math.round(right * 100);
}

export function paymentAmountMismatchMessage(
  expectedAmount: number,
  expectedCurrency: string,
  actualAmount: number,
  actualCurrency: string
) {
  return `Payment amount mismatch. Vettly shows ${formatMoney(expectedAmount, expectedCurrency)}, but Paystack was prepared for ${formatMoney(actualAmount, actualCurrency)}. Please contact support before paying.`;
}

export function formatDate(value?: string | null) {
  if (!value) return "—";
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return value;
  return new Intl.DateTimeFormat("en-ZA", {
    day: "2-digit",
    month: "short",
    year: "numeric"
  }).format(date);
}

export function normalizePaymentStatus(
  status: string | number
): "completed" | "failed" | "pending" | "idle" {
  const s = String(status).toLowerCase().replace(/\s/g, "");

  if (["3", "completed", "paid", "success"].includes(s)) return "completed";
  if (["4", "failed", "5", "cancelled", "canceled", "expired", "6", "refunded"].includes(s))
    return "failed";
  if (["1", "pending", "2", "processing", "7", "retrypending"].includes(s)) return "pending";

  return "idle";
}

export function getStatusClasses(status: string) {
  const s = status.toLowerCase().replace(/\s/g, "");

  if (s === "active") return "border-green-300 bg-green-50 text-green-800";

  if (
    [
      "expired",
      "subscriptionexpired",
      "failed",
      "cancelled",
      "canceled",
      "revoked",
      "consumed"
    ].includes(s)
  ) {
    return "border-red-300 bg-red-50 text-red-700";
  }

  if (["pendingpayment", "pastdue", "pending", "processing", "retrypending"].includes(s)) {
    return "border-amber-300 bg-amber-50 text-amber-800";
  }

  return "border-border bg-muted/50 text-muted-foreground";
}
