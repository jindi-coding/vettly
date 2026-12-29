// <copyright file="BillingEntitlementEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Account;
using Vettly.Entities.Common;
using Vettly.Enums;

/// <summary>
/// Represents a billing entitlement granted to a user, providing access to a specific
/// feature or capability for a defined period (e.g. verified profile badge, premium search).
/// </summary>
[Table("BillingEntitlement")]
public class BillingEntitlementEntity : BaseEntity
{
    /// <summary>
    /// Gets or sets foreign key to the user who holds this entitlement.
    /// </summary>
    public required string UserId { get; set; }

    /// <summary>
    /// Gets or sets navigation property to the application user.
    /// </summary>
    [ForeignKey(nameof(UserId))]
    public virtual ApplicationUserEntity User { get; set; } = null!;

    /// <summary>
    /// Gets or sets short code identifying the type of entitlement (e.g. "PROFILE_BADGE", "PREMIUM_SEARCH").
    /// </summary>
    [MaxLength(80)]
    public required string EntitlementType { get; set; }

    /// <summary>
    /// Gets or sets current lifecycle status of the entitlement (Active, Expired, Revoked).
    /// </summary>
    public required EntitlementStatus Status { get; set; } = EntitlementStatus.Active;

    /// <summary>
    /// Gets or sets uTC timestamp when the entitlement was activated; null if pending activation.
    /// </summary>
    public DateTime? ActivatedAt { get; set; }

    /// <summary>
    /// Gets or sets uTC timestamp when the entitlement expires; null for indefinite entitlements.
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// Gets or sets jSON or key-value string holding additional entitlement-specific data.
    /// </summary>
    [MaxLength(500)]
    public string Metadata { get; set; } = string.Empty;
}
