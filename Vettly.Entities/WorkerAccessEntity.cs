// <copyright file="WorkerAccessEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Account;
using Vettly.Entities.Common;
using Vettly.Enums;

/// <summary>
/// Represents a worker's access to a specific billing plan feature or entitlement.
/// Tracks access period and status for worker-facing premium features.
/// </summary>
[Table("WorkerAccess")]
public class WorkerAccessEntity : BaseEntity
{
    /// <summary>
    /// The worker profile that has been granted access.
    /// </summary>
    public required int WorkerProfileId { get; set; }

    [ForeignKey(nameof(WorkerProfileId))]
    public virtual WorkerProfileEntity WorkerProfile { get; set; } = null!;

    /// <summary>
    /// The billing plan granting this access.
    /// </summary>
    public required int BillingPlanId { get; set; }

    [ForeignKey(nameof(BillingPlanId))]
    public virtual BillingPlanEntity BillingPlan { get; set; } = null!;

    /// <summary>
    /// When the access period begins.
    /// </summary>
    public required DateTime AccessStartDate { get; set; }

    /// <summary>
    /// When the access period ends.
    /// </summary>
    public required DateTime AccessExpiryDate { get; set; }

    /// <summary>
    /// Current status of this access entitlement.
    /// </summary>
    public required EntitlementStatus Status { get; set; } = EntitlementStatus.Pending;

    /// <summary>
    /// Whether a renewal reminder has been sent to the worker.
    /// </summary>
    public bool RenewalReminderSent { get; set; }

    /// <summary>
    /// Whether the final urgent reminder (7-day window) has been sent to the worker.
    /// </summary>
    public bool FinalReminderSent { get; set; }

    /// <summary>
    /// When the access was last renewed.
    /// </summary>
    public DateTime? LastRenewalDate { get; set; }

    /// <summary>
    /// Indicates whether the access has expired.
    /// </summary>
    [NotMapped]
    public bool IsExpired => DateTime.UtcNow > this.AccessExpiryDate;

    /// <summary>
    /// Indicates whether the access is currently active and valid.
    /// </summary>
    [NotMapped]
    public bool IsCurrentlyActive => this.IsActive && this.Status == EntitlementStatus.Active && !this.IsExpired;

    /// <summary>
    /// Payments associated with this worker access.
    /// </summary>
    public virtual ICollection<PaymentEntity> Payments { get; set; } = [];
}
