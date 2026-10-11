// <copyright file="SubscriptionPlanEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Common;
using Vettly.Enums;

/// <summary>
/// Defines a subscription plan product available for purchase, including tier, pricing,
/// billing interval, and the feature set included.
/// </summary>
[Table("SubscriptionPlan")]
public class SubscriptionPlanEntity : BaseEntity
{
    /// <summary>
    /// Unique short code identifying this plan (e.g. "BASIC_MONTHLY", "PRO_ANNUAL").
    /// </summary>
    [MaxLength(80)]
    public required string Code { get; set; }

    /// <summary>
    /// Human-readable display name of the plan.
    /// </summary>
    [MaxLength(120)]
    public required string Name { get; set; }

    /// <summary>
    /// Marketing description of what the plan offers.
    /// </summary>
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Price charged per billing interval.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    /// <summary>
    /// ISO 4217 currency code for the plan price (default "ZAR").
    /// </summary>
    [MaxLength(3)]
    public string Currency { get; set; } = "ZAR";

    /// <summary>
    /// Billing recurrence interval (e.g. "Monthly", "Annual").
    /// </summary>
    [MaxLength(40)]
    public string BillingInterval { get; set; } = "Monthly";

    /// <summary>
    /// Subscription tier this plan maps to (e.g. Basic, Professional, Enterprise).
    /// </summary>
    public SubscriptionTier Tier { get; set; }

    /// <summary>
    /// Ordering hint for rendering plans in a sorted list on the UI.
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// JSON-serialised or newline-delimited list of features included in this plan.
    /// </summary>
    [MaxLength(1000)]
    public string Features { get; set; } = string.Empty;

    /// <summary>
    /// Subscriptions purchased against this plan.
    /// </summary>
    public virtual ICollection<SubscriptionEntity> Subscriptions { get; set; } = [];
}
