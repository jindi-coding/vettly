// <copyright file="ProfileUnlockCreditEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Account;
using Vettly.Entities.Common;

/// <summary>
/// Represents a pool of profile unlock credits issued to an employer profile.
/// Tracks total, consumed, and remaining credits with optional expiry.
/// </summary>
[Table("ProfileUnlockCredit")]
public class ProfileUnlockCreditEntity : BaseEntity
{
    /// <summary>
    /// The employer profile that owns these unlock credits.
    /// </summary>
    public required int EmployerProfileId { get; set; }

    [ForeignKey(nameof(EmployerProfileId))]
    public virtual EmployerProfileEntity EmployerProfile { get; set; } = null!;

    /// <summary>
    /// The billing plan from which these credits were purchased.
    /// </summary>
    public required int BillingPlanId { get; set; }

    [ForeignKey(nameof(BillingPlanId))]
    public virtual BillingPlanEntity BillingPlan { get; set; } = null!;

    /// <summary>
    /// Total credits issued in this pool.
    /// </summary>
    public required int TotalCredits { get; set; }

    /// <summary>
    /// Credits still available for use.
    /// </summary>
    public required int RemainingCredits { get; set; }

    /// <summary>
    /// Credits that have been consumed.
    /// </summary>
    public required int ConsumedCredits { get; set; }

    /// <summary>
    /// When the credits were issued.
    /// </summary>
    public required DateTime IssuedAt { get; set; }

    /// <summary>
    /// When the credits expire (null for no expiry).
    /// </summary>
    public DateTime? ExpiryDate { get; set; }

    public int? EmployerSubscriptionId { get; set; }

    [ForeignKey(nameof(EmployerSubscriptionId))]
    public virtual EmployerSubscriptionEntity? EmployerSubscription { get; set; }

    /// <summary>
    /// Indicates whether these credits have expired.
    /// </summary>
    [NotMapped]
    public bool IsExpired => this.ExpiryDate.HasValue && DateTime.UtcNow > this.ExpiryDate.Value;

    /// <summary>
    /// Transactions representing individual credit consumption events.
    /// </summary>
    public virtual ICollection<ProfileUnlockTransactionEntity> Transactions { get; set; } = [];
}
