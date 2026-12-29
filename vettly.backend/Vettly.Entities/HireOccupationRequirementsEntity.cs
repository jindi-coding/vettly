// <copyright file="HireOccupationRequirementsEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Common;

/// <summary>
/// Stores occupation-specific requirement answers attached to a formal hire request.
/// </summary>
[Table("HireOccupationRequirements")]
public class HireOccupationRequirementsEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the hire request these requirements are associated with.
    /// </summary>
    public required int HireRequestId { get; set; }

    /// <summary>
    /// Navigation property to the associated hire request.
    /// </summary>
    [ForeignKey(nameof(HireRequestId))]
    public virtual HireRequestEntity HireRequest { get; set; } = null!;

    /// <summary>
    /// Foreign key to the occupation category the requirements belong to.
    /// </summary>
    public required int OccupationCategoryId { get; set; }

    /// <summary>
    /// Slug identifying the specific occupation (e.g. "driver", "cleaner", "electrician").
    /// </summary>
    public required string OccupationSlug { get; set; }

    /// <summary>
    /// Serialised JSON blob of the occupation-specific requirement fields.
    /// </summary>
    public required string RequirementsJson { get; set; }
}
