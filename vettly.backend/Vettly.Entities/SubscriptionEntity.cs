// <copyright file="SubscriptionEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Account;
using Vettly.Entities.Common;
using Vettly.Enums;

/// <summary>
/// Represents a monthly subscription purchased by a ServiceProvider.
/// Grants unlimited or quota-based access to verified worker profiles
/// within a specific occupation category, without paying per-profile.
/// </summary>
[Table("Subscription")]
public class SubscriptionEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the ServiceProvider who owns this subscription.
    /// </summary>
    public required string UserId { get; set; }

    /// <summary>
    /// Navigation property to the subscribing application user.
    /// </summary>
    [ForeignKey(nameof(UserId))]
    public virtual ApplicationUserEntity User { get; set; } = null!;

    /// <summary>
    /// Foreign key to the occupation pricing tier this subscription is linked to.
    /// Determines the MonthlySubscriptionFee charged.
    /// </summary>
    public int? OccupationPricingId { get; set; }

    /// <summary>
    /// Navigation property to the occupation pricing configuration.
    /// </summary>
    [ForeignKey(nameof(OccupationPricingId))]
    public virtual OccupationPricingEntity? OccupationPricing { get; set; }

    /// <summary>
    /// Foreign key to the subscription plan product this subscription is based on.
    /// </summary>
    public int? SubscriptionPlanId { get; set; }

    /// <summary>
    /// Navigation property to the subscription plan.
    /// </summary>
    [ForeignKey(nameof(SubscriptionPlanId))]
    public virtual SubscriptionPlanEntity? SubscriptionPlan { get; set; }

    /// <summary>
    /// The subscription tier level (e.g. Basic, Professional, Enterprise).
    /// </summary>
    public required SubscriptionTier Tier { get; set; }

    /// <summary>
    /// Current subscription lifecycle state.
    /// </summary>
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.PendingPayment;

    /// <summary>
    /// UTC timestamp when the subscription period starts.
    /// </summary>
    public required DateTime StartDate { get; set; }

    /// <summary>
    /// UTC timestamp when the subscription period ends.
    /// </summary>
    public required DateTime EndDate { get; set; }

    /// <summary>
    /// Whether the subscription should automatically renew at the end of the period.
    /// </summary>
    public bool AutoRenew { get; set; } = false;

    /// <summary>
    /// The amount charged for this subscription period (snapshot at time of purchase).
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public required decimal AmountPaid { get; set; }

    /// <summary>
    /// Returns <see langword="true"/> when the subscription is within its valid period and marked active.
    /// </summary>
    [NotMapped]
    public bool IsCurrentlyActive => this.IsActive && this.Status == SubscriptionStatus.Active && DateTime.UtcNow >= this.StartDate && DateTime.UtcNow <= this.EndDate;

    /// <summary>
    /// The payment transaction associated with this subscription period.
    /// </summary>
    public virtual PaymentEntity? Payment { get; set; }
}
