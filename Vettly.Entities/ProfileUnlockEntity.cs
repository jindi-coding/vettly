// <copyright file="ProfileUnlockEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Common;

/// <summary>
/// Records a pay-per-view purchase granting an employer access to a worker's contact details.
/// Linked to OccupationPricing to capture the fee paid at the time of purchase.
/// Access expires after a configurable period (e.g. 30 days).
/// </summary>
[Table("ProfileUnlock")]
public class ProfileUnlockEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the worker profile that was unlocked.
    /// </summary>
    public required int ProfileId { get; set; }

    /// <summary>
    /// Navigation property to the unlocked worker profile.
    /// </summary>
    [ForeignKey(nameof(ProfileId))]
    public virtual WorkerProfileEntity Profile { get; set; } = null!;

    /// <summary>
    /// Foreign key to the pricing configuration used at the time of purchase.
    /// Stored so historical pricing is preserved even if OccupationPricing changes.
    /// </summary>
    public required int OccupationPricingId { get; set; }

    /// <summary>
    /// Navigation property to the occupation pricing used at purchase time.
    /// </summary>
    [ForeignKey(nameof(OccupationPricingId))]
    public virtual OccupationPricingEntity OccupationPricing { get; set; } = null!;

    /// <summary>
    /// The amount actually paid (snapshot of ProfileUnlockFee at time of purchase).
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public required decimal AmountPaid { get; set; }

    /// <summary>
    /// UTC timestamp when the unlock was purchased.
    /// </summary>
    public required DateTime UnlockedAt { get; set; }

    /// <summary>
    /// UTC timestamp when access to the worker's contact details expires.
    /// </summary>
    public required DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Payment records associated with this profile unlock.
    /// </summary>
    public ICollection<PaymentEntity> Payments { get; set; } = [];
}
