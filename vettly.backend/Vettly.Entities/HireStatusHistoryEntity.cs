// <copyright file="HireStatusHistoryEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Common;
using Vettly.Enums;

/// <summary>
/// Immutable audit entry for every hire request workflow transition.
/// Records who made the change, from which status to which, and why.
/// </summary>
[Table("HireStatusHistory")]
public class HireStatusHistoryEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the hire request whose status changed.
    /// </summary>
    public required int HireRequestId { get; set; }

    /// <summary>
    /// Navigation property to the associated hire request.
    /// </summary>
    [ForeignKey(nameof(HireRequestId))]
    public virtual HireRequestEntity HireRequest { get; set; } = null!;

    /// <summary>
    /// The status the hire request was in before this transition; null for the initial entry.
    /// </summary>
    public HireRequestStatus? FromStatus { get; set; }

    /// <summary>
    /// The status the hire request moved to as a result of this action.
    /// </summary>
    public required HireRequestStatus ToStatus { get; set; }

    /// <summary>
    /// Application user ID of the actor who triggered this status change.
    /// </summary>
    public required string ActorUserId { get; set; }

    /// <summary>
    /// Role of the actor who triggered the change (e.g. "Employer", "Worker", "Admin").
    /// </summary>
    public required string ActorRole { get; set; }

    /// <summary>
    /// Short reason for the status change (e.g. "Rejected by worker").
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Additional context notes recorded at the time of the change.
    /// </summary>
    public string Notes { get; set; } = string.Empty;

    /// <summary>
    /// UTC timestamp when the status change occurred.
    /// </summary>
    public required DateTime ChangedAt { get; set; }
}
