// <copyright file="HireCreditPoolEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Account;
using Vettly.Entities.Common;

/// <summary>
/// Represents a pool of hire/request credits issued to an employer profile.
/// Tracks total, consumed, and remaining credits with optional expiry.
/// </summary>
[Table("HireCreditPool")]
public class HireCreditPoolEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the employer profile that owns these credits.
    /// </summary>
    public required int EmployerProfileId { get; set; }

    /// <summary>
    /// Navigation property to the employer profile.
    /// </summary>
    [ForeignKey(nameof(EmployerProfileId))]
    public virtual EmployerProfileEntity EmployerProfile { get; set; } = null!;

    /// <summary>
    /// Foreign key to the billing plan from which these credits were purchased.
    /// </summary>
    public required int BillingPlanId { get; set; }

    /// <summary>
    /// Navigation property to the billing plan.
    /// </summary>
    [ForeignKey(nameof(BillingPlanId))]
    public virtual BillingPlanEntity BillingPlan { get; set; } = null!;

    /// <summary>
    /// Foreign key to the employer subscription that issued these credits; null if purchased standalone.
    /// </summary>
    public int? EmployerSubscriptionId { get; set; }

    /// <summary>
    /// Navigation property to the employer subscription, if applicable.
    /// </summary>
    [ForeignKey(nameof(EmployerSubscriptionId))]
    public virtual EmployerSubscriptionEntity? EmployerSubscription { get; set; }

    /// <summary>
    /// Total hire credits issued in this pool.
    /// </summary>
    public required int TotalCredits { get; set; }

    /// <summary>
    /// Hire credits still available for use.
    /// </summary>
    public required int RemainingCredits { get; set; }

    /// <summary>
    /// Hire credits that have been consumed.
    /// </summary>
    public required int ConsumedCredits { get; set; }

    /// <summary>
    /// UTC timestamp when the credits were issued.
    /// </summary>
    public required DateTime IssuedAt { get; set; }

    /// <summary>
    /// When the credits expire; null for no expiry.
    /// </summary>
    public DateTime? ExpiryDate { get; set; }

    /// <summary>
    /// Indicates whether these credits have expired.
    /// </summary>
    [NotMapped]
    public bool IsExpired => this.ExpiryDate.HasValue && DateTime.UtcNow > this.ExpiryDate.Value;

    /// <summary>
    /// Individual credit consumption transactions drawn from this pool.
    /// </summary>
    public virtual ICollection<HireCreditTransactionEntity> Transactions { get; set; } = [];
}
