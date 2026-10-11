// <copyright file="EmployerSubscriptionEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Account;
using Vettly.Entities.Common;
using Vettly.Enums;

/// <summary>
/// Represents an active subscription purchased by an employer to a specific billing plan.
/// Tracks subscription period, remaining unlock credits, and renewal status.
/// </summary>
[Table("EmployerSubscription")]
public class EmployerSubscriptionEntity : BaseEntity
{
    /// <summary>
    /// The employer profile that owns this subscription.
    /// </summary>
    public required int EmployerProfileId { get; set; }

    [ForeignKey(nameof(EmployerProfileId))]
    public virtual EmployerProfileEntity EmployerProfile { get; set; } = null!;

    /// <summary>
    /// The billing plan this subscription is based on.
    /// </summary>
    public required int BillingPlanId { get; set; }

    [ForeignKey(nameof(BillingPlanId))]
    public virtual BillingPlanEntity BillingPlan { get; set; } = null!;

    /// <summary>
    /// When the subscription period starts.
    /// </summary>
    public required DateTime StartDate { get; set; }

    /// <summary>
    /// When the subscription period ends.
    /// </summary>
    public required DateTime ExpiryDate { get; set; }

    /// <summary>
    /// Current lifecycle state of the subscription.
    /// </summary>
    public required SubscriptionStatus Status { get; set; } = SubscriptionStatus.PendingPayment;

    /// <summary>
    /// Total profile view credits granted with this subscription.
    /// </summary>
    public int IncludedUnlockCredits { get; set; }

    /// <summary>
    /// Remaining profile view credits available for use.
    /// </summary>
    public int RemainingUnlockCredits { get; set; }

    /// <summary>
    /// Total hire/request credits granted with this subscription.
    /// </summary>
    public int IncludedHireCredits { get; set; }

    /// <summary>
    /// Remaining hire/request credits available for use.
    /// </summary>
    public int RemainingHireCredits { get; set; }

    /// <summary>
    /// When the subscription was last renewed.
    /// </summary>
    public DateTime? LastRenewalDate { get; set; }

    /// <summary>
    /// Whether a renewal reminder has been sent to the employer.
    /// </summary>
    public bool RenewalReminderSent { get; set; }

    /// <summary>
    /// Whether the final urgent reminder (7-day window) has been sent to the employer.
    /// </summary>
    public bool FinalReminderSent { get; set; }

    /// <summary>
    /// Indicates whether the subscription has passed its expiry date.
    /// </summary>
    [NotMapped]
    public bool IsExpired => DateTime.UtcNow > this.ExpiryDate;

    /// <summary>
    /// Indicates whether the subscription is currently active and valid.
    /// </summary>
    [NotMapped]
    public bool IsCurrentlyActive => this.IsActive && this.Status == SubscriptionStatus.Active && !this.IsExpired;

    /// <summary>
    /// Unlock credits associated with this subscription.
    /// </summary>
    public virtual ICollection<ProfileUnlockCreditEntity> UnlockCredits { get; set; } = [];

    /// <summary>
    /// Hire credits associated with this subscription.
    /// </summary>
    public virtual ICollection<HireCreditPoolEntity> HireCredits { get; set; } = [];

    /// <summary>
    /// Payments associated with this subscription.
    /// </summary>
    public virtual ICollection<PaymentEntity> Payments { get; set; } = [];
}
