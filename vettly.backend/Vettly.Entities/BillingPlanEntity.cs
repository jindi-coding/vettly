// <copyright file="BillingPlanEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Common;
using Vettly.Enums;

/// <summary>
/// Represents a billable plan that can be purchased by employers or workers on the platform.
/// </summary>
[Table("BillingPlan")]
public class BillingPlanEntity : BaseEntity
{
    /// <summary>
    /// Gets or sets unique code identifier for the billing plan.
    /// </summary>
    [MaxLength(80)]
    public required string Code { get; set; }

    /// <summary>
    /// Gets or sets display name of the billing plan.
    /// </summary>
    [MaxLength(120)]
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets detailed description of what the billing plan offers.
    /// </summary>
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the type of billing plan (e.g., one-time, subscription, unlock package).
    /// </summary>
    public required BillingPlanType PlanType { get; set; }

    /// <summary>
    /// Gets or sets duration in days that the plan remains valid (null for indefinite).
    /// </summary>
    public int? DurationDays { get; set; }

    /// <summary>
    /// Gets or sets legacy number of unlock credits included with this plan (if applicable).
    /// Kept for compatibility while profile view credits are rolled out.
    /// </summary>
    public int? CreditAmount { get; set; }

    /// <summary>
    /// Gets or sets number of profile view credits included with this plan (if applicable).
    /// A profile view credit reveals a worker's private contact details.
    /// </summary>
    public int? ViewCreditAmount { get; set; }

    /// <summary>
    /// Gets or sets number of hire/request credits included with this plan (if applicable).
    /// A hire credit is consumed when creating a hire request.
    /// </summary>
    public int? HireCreditAmount { get; set; }

    /// <summary>
    /// Gets or sets price of the billing plan.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets iSO 4217 currency code for the plan price.
    /// </summary>
    [MaxLength(3)]
    public string Currency { get; set; } = "ZAR";

    /// <summary>
    /// Gets or sets a value indicating whether whether this plan automatically renews at the end of each period.
    /// </summary>
    public bool IsRecurring { get; set; }

    /// <summary>
    /// Gets or sets additional metadata stored as JSON or key-value pairs.
    /// </summary>
    [MaxLength(1000)]
    public string Metadata { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets display order for rendering plans in a sorted list.
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Gets or sets subscriptions associated with this billing plan.
    /// </summary>
    public virtual ICollection<EmployerSubscriptionEntity> EmployerSubscriptions { get; set; } = [];

    /// <summary>
    /// Gets or sets worker accesses associated with this billing plan.
    /// </summary>
    public virtual ICollection<WorkerAccessEntity> WorkerAccesses { get; set; } = [];
}
