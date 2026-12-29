// <copyright file="ProfileUnlockTransactionEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Account;
using Vettly.Entities.Common;

/// <summary>
/// Represents an individual transaction where an employer consumed unlock credits
/// to view or access a specific worker's profile.
/// </summary>
[Table("ProfileUnlockTransaction")]
public class ProfileUnlockTransactionEntity : BaseEntity
{
    /// <summary>
    /// The credit pool from which credits were consumed.
    /// </summary>
    public required int ProfileUnlockCreditId { get; set; }

    [ForeignKey(nameof(ProfileUnlockCreditId))]
    public virtual ProfileUnlockCreditEntity ProfileUnlockCredit { get; set; } = null!;

    /// <summary>
    /// The employer profile that consumed the credits.
    /// </summary>
    public required int EmployerProfileId { get; set; }

    [ForeignKey(nameof(EmployerProfileId))]
    public virtual EmployerProfileEntity EmployerProfile { get; set; } = null!;

    /// <summary>
    /// The worker profile that was unlocked.
    /// </summary>
    public required int WorkerProfileId { get; set; }

    [ForeignKey(nameof(WorkerProfileId))]
    public virtual WorkerProfileEntity WorkerProfile { get; set; } = null!;

    /// <summary>
    /// Number of credits consumed in this transaction.
    /// </summary>
    public required int CreditsConsumed { get; set; }

    /// <summary>
    /// When the credits were consumed.
    /// </summary>
    public required DateTime ConsumedAt { get; set; }

    /// <summary>
    /// Optional notes or reason for the unlock.
    /// </summary>
    public string? Notes { get; set; }
}
