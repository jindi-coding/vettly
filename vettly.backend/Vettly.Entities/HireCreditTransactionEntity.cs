// <copyright file="HireCreditTransactionEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Account;
using Vettly.Entities.Common;

/// <summary>
/// Represents a hire/request credit consumption event where an employer used credits
/// from a pool to submit a hire request for a specific worker.
/// </summary>
[Table("HireCreditTransaction")]
public class HireCreditTransactionEntity : BaseEntity
{
    /// <summary>
    /// Gets or sets foreign key to the credit pool from which credits were deducted.
    /// </summary>
    public required int HireCreditPoolId { get; set; }

    /// <summary>
    /// Gets or sets navigation property to the hire credit pool.
    /// </summary>
    [ForeignKey(nameof(HireCreditPoolId))]
    public virtual HireCreditPoolEntity HireCreditPool { get; set; } = null!;

    /// <summary>
    /// Gets or sets foreign key to the employer profile that consumed the credits.
    /// </summary>
    public required int EmployerProfileId { get; set; }

    /// <summary>
    /// Gets or sets navigation property to the employer profile.
    /// </summary>
    [ForeignKey(nameof(EmployerProfileId))]
    public virtual EmployerProfileEntity EmployerProfile { get; set; } = null!;

    /// <summary>
    /// Gets or sets foreign key to the worker profile for which a hire request was submitted.
    /// </summary>
    public required int WorkerProfileId { get; set; }

    /// <summary>
    /// Gets or sets navigation property to the worker profile.
    /// </summary>
    [ForeignKey(nameof(WorkerProfileId))]
    public virtual WorkerProfileEntity WorkerProfile { get; set; } = null!;

    /// <summary>
    /// Gets or sets foreign key to the hire request that consumed these credits; null if not yet linked.
    /// </summary>
    public int? HireRequestId { get; set; }

    /// <summary>
    /// Gets or sets navigation property to the associated hire request.
    /// </summary>
    [ForeignKey(nameof(HireRequestId))]
    public virtual HireRequestEntity? HireRequest { get; set; }

    /// <summary>
    /// Gets or sets number of hire credits deducted in this transaction.
    /// </summary>
    public required int CreditsConsumed { get; set; }

    /// <summary>
    /// Gets or sets uTC timestamp when the credits were consumed.
    /// </summary>
    public required DateTime ConsumedAt { get; set; }

    /// <summary>
    /// Gets or sets optional notes or context for this consumption event.
    /// </summary>
    public string? Notes { get; set; }
}
