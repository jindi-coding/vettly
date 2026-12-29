// <copyright file="HireRequestDraftEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Account;
using Vettly.Entities.Common;

/// <summary>
/// Persists a partially completed hire request form so the employer can continue from where they left off.
/// </summary>
[Table("HireRequestDraft")]
public class HireRequestDraftEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the employer profile that owns this draft.
    /// </summary>
    public required int EmployerProfileId { get; set; }

    /// <summary>
    /// Navigation property to the employer profile.
    /// </summary>
    [ForeignKey(nameof(EmployerProfileId))]
    public virtual EmployerProfileEntity EmployerProfile { get; set; } = null!;

    /// <summary>
    /// Foreign key to the worker profile this draft hire request targets.
    /// </summary>
    public required int WorkerProfileId { get; set; }

    /// <summary>
    /// Navigation property to the target worker profile.
    /// </summary>
    [ForeignKey(nameof(WorkerProfileId))]
    public virtual WorkerProfileEntity WorkerProfile { get; set; } = null!;

    /// <summary>
    /// Foreign key to the profile-occupation entry being targeted; null if not yet selected.
    /// </summary>
    public int? ProfileOccupationId { get; set; }

    /// <summary>
    /// Navigation property to the selected profile-occupation, if applicable.
    /// </summary>
    [ForeignKey(nameof(ProfileOccupationId))]
    public virtual ProfileOccupationEntity? ProfileOccupation { get; set; }

    /// <summary>
    /// Foreign key to the occupation category; null if not yet selected.
    /// </summary>
    public int? OccupationCategoryId { get; set; }

    /// <summary>
    /// Slug identifying the specific occupation; null if not yet selected.
    /// </summary>
    public string? OccupationSlug { get; set; }

    /// <summary>
    /// Serialised JSON blob containing the current wizard form state.
    /// </summary>
    public required string DraftJson { get; set; }

    /// <summary>
    /// Name of the wizard step at which the draft was saved (e.g. "core", "vehicle-selector").
    /// </summary>
    public required string CurrentStep { get; set; }

    /// <summary>
    /// UTC timestamp when this draft expires and will be eligible for cleanup; null for no expiry.
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
}
