// <copyright file="PaymentEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Common;
using Vettly.Enums;

/// <summary>
/// Central audit trail for every monetary transaction on the platform.
/// Every ProfileUnlock and Subscription generates exactly one Payment record.
/// Supports multiple payment providers (e.g. PayFast, Stripe, Ozow).
/// </summary>
[Table("Payment")]
public class PaymentEntity : BaseEntity
{
    /// <summary>
    /// Stable platform reference generated before the provider payment is created.
    /// </summary>
    public required string PaymentReference { get; set; }

    /// <summary>
    /// Caller-supplied idempotency key for safely retrying payment creation requests.
    /// </summary>
    public string IdempotencyKey { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to the profile unlock this payment is for; null if this is a subscription payment.
    /// </summary>
    public int? ProfileUnlockId { get; set; }

    /// <summary>
    /// Navigation property to the associated profile unlock.
    /// </summary>
    [ForeignKey(nameof(ProfileUnlockId))]
    public virtual ProfileUnlockEntity? ProfileUnlock { get; set; }

    /// <summary>
    /// Foreign key to the subscription this payment is for; null if this is a profile unlock payment.
    /// </summary>
    public int? SubscriptionId { get; set; }

    /// <summary>
    /// Navigation property to the associated subscription.
    /// </summary>
    [ForeignKey(nameof(SubscriptionId))]
    public virtual SubscriptionEntity? Subscription { get; set; }

    /// <summary>
    /// Foreign key to the employer subscription this payment funds; null if not an employer billing payment.
    /// </summary>
    public int? EmployerSubscriptionId { get; set; }

    /// <summary>
    /// Navigation property to the associated employer subscription.
    /// </summary>
    [ForeignKey(nameof(EmployerSubscriptionId))]
    public virtual EmployerSubscriptionEntity? EmployerSubscription { get; set; }

    /// <summary>
    /// Foreign key to the worker access record this payment activates; null if not a worker access payment.
    /// </summary>
    public int? WorkerAccessId { get; set; }

    /// <summary>
    /// Navigation property to the associated worker access.
    /// </summary>
    [ForeignKey(nameof(WorkerAccessId))]
    public virtual WorkerAccessEntity? WorkerAccess { get; set; }

    /// <summary>
    /// Foreign key to the worker profile this payment activates for verification.
    /// </summary>
    public int? WorkerProfileId { get; set; }

    /// <summary>
    /// Navigation property to the worker profile being activated.
    /// </summary>
    [ForeignKey(nameof(WorkerProfileId))]
    public virtual WorkerProfileEntity? WorkerProfile { get; set; }

    /// <summary>
    /// Foreign key to the pricing row used to calculate this payment amount.
    /// </summary>
    public int? OccupationPricingId { get; set; }

    /// <summary>
    /// Navigation property to the occupation pricing configuration.
    /// </summary>
    [ForeignKey(nameof(OccupationPricingId))]
    public virtual OccupationPricingEntity? OccupationPricing { get; set; }

    /// <summary>
    /// Foreign key to the billing plan this payment funds; null if not a billing-plan payment.
    /// </summary>
    public int? BillingPlanId { get; set; }

    /// <summary>
    /// Navigation property to the billing plan.
    /// </summary>
    [ForeignKey(nameof(BillingPlanId))]
    public virtual BillingPlanEntity? BillingPlan { get; set; }

    /// <summary>
    /// The amount charged.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public required decimal Amount { get; set; }

    /// <summary>
    /// ISO 4217 currency code (e.g. "ZAR", "USD").
    /// </summary>
    [MaxLength(3)]
    public required string Currency { get; set; }

    /// <summary>
    /// Current status of this payment.
    /// </summary>
    public required PaymentStatus Status { get; set; }

    /// <summary>
    /// The payment provider used (e.g. "PayFast", "Stripe", "Ozow").
    /// </summary>
    public required string Provider { get; set; }

    /// <summary>
    /// The transaction reference returned by the payment provider, used for reconciliation.
    /// </summary>
    public string ProviderReference { get; set; } = string.Empty;

    /// <summary>
    /// The immutable provider-side transaction ID, when supplied by the provider.
    /// </summary>
    public string ProviderTransactionId { get; set; } = string.Empty;

    /// <summary>
    /// Redirect or hosted checkout URL returned by the provider.
    /// </summary>
    public string PaymentUrl { get; set; } = string.Empty;

    /// <summary>
    /// The type of payment made (e.g. ProfileUnlock, Subscription, WorkerActivation).
    /// </summary>
    public required PaymentType PaymentType { get; set; }

    /// <summary>
    /// UTC timestamp when the payment was successfully confirmed.
    /// </summary>
    public DateTime? PaidAt { get; set; }

    /// <summary>
    /// UTC timestamp of the most recent payment attempt.
    /// </summary>
    public DateTime? LastAttemptAt { get; set; }

    /// <summary>
    /// UTC timestamp scheduled for the next automatic retry; null if no retry is pending.
    /// </summary>
    public DateTime? NextRetryAt { get; set; }

    /// <summary>
    /// Number of times this payment has been retried after an initial failure.
    /// </summary>
    public int RetryCount { get; set; }

    /// <summary>
    /// UTC timestamp when this payment was reconciled against provider records.
    /// </summary>
    public DateTime? ReconciledAt { get; set; }

    /// <summary>
    /// Reason for payment failure or cancellation, if applicable.
    /// </summary>
    public string? FailureReason { get; set; }

    /// <summary>
    /// Raw status string returned by the provider (e.g. "COMPLETE", "FAILED").
    /// </summary>
    public string ProviderStatus { get; set; } = string.Empty;

    /// <summary>
    /// ID of the last webhook event received from the provider for this payment.
    /// </summary>
    public string LastWebhookEventId { get; set; } = string.Empty;
}
