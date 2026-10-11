// <copyright file="HireContractEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Vettly.Entities.Account;
using Vettly.Entities.Common;
using Vettly.Enums;

/// <summary>
/// Contract record created when an accepted hire request moves into active hiring.
/// Tracks the parties involved, the agreed hourly rate, and the contract period.
/// </summary>
[Table("HireContract")]
public class HireContractEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the hire request that originated this contract.
    /// </summary>
    public required int HireRequestId { get; set; }

    /// <summary>
    /// Navigation property to the originating hire request.
    /// </summary>
    [ForeignKey(nameof(HireRequestId))]
    public virtual HireRequestEntity HireRequest { get; set; } = null!;

    /// <summary>
    /// Foreign key to the employer profile party to this contract.
    /// </summary>
    public required int EmployerProfileId { get; set; }

    /// <summary>
    /// Navigation property to the employer profile.
    /// </summary>
    [ForeignKey(nameof(EmployerProfileId))]
    public virtual EmployerProfileEntity EmployerProfile { get; set; } = null!;

    /// <summary>
    /// Foreign key to the worker profile party to this contract.
    /// </summary>
    public required int WorkerProfileId { get; set; }

    /// <summary>
    /// Navigation property to the worker profile.
    /// </summary>
    [ForeignKey(nameof(WorkerProfileId))]
    public virtual WorkerProfileEntity WorkerProfile { get; set; } = null!;

    /// <summary>
    /// Current lifecycle status of the contract (e.g. Active, Completed, Terminated).
    /// </summary>
    public required HireContractStatus Status { get; set; } = HireContractStatus.Active;

    /// <summary>
    /// UTC timestamp when the contract commenced.
    /// </summary>
    public required DateTime StartedAt { get; set; }

    /// <summary>
    /// UTC timestamp when the contract ended; null if still active.
    /// </summary>
    public DateTime? EndedAt { get; set; }

    /// <summary>
    /// Agreed hourly rate for the engagement; null if not rate-based.
    /// </summary>
    [Precision(18, 2)]
    public decimal? HourlyRate { get; set; }

    /// <summary>
    /// Brief plain-text summary of the agreed contract terms.
    /// </summary>
    public string TermsSummary { get; set; } = string.Empty;
}
