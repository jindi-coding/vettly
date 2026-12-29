// <copyright file="DemandScoreEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Vettly.Entities.Common;

/// <summary>
/// Represents a calculated trust and demand score for a worker's occupation profile.
/// This score drives profile visibility ranking and suggested hourly rate.
/// Recalculated periodically based on experience, verification status, views, and location demand.
/// </summary>
[Table("DemandScore")]
public class DemandScoreEntity : BaseEntity
{
    /// <summary>
    /// The occupation profile this score belongs to.
    /// </summary>
    public required int ProfileOccupationId { get; set; }

    [ForeignKey(nameof(ProfileOccupationId))]
    public virtual ProfileOccupationEntity ProfileOccupation { get; set; } = null!;

    /// <summary>
    /// Starting score before multipliers are applied (0.00 - 100.00).
    /// </summary>
    [Precision(5, 2)]
    public required decimal BaseScore { get; set; }

    /// <summary>
    /// Additive score from profile completeness rules.
    /// </summary>
    [Precision(5, 2)]
    public decimal ProfileCompletenessBonus { get; set; }

    /// <summary>
    /// Multiplier based on years of experience (e.g. 0-2yrs = 1.0, 2-5yrs = 1.2, 5+ = 1.5).
    /// </summary>
    [Precision(5, 2)]
    public required decimal ExperienceMultiplier { get; set; }

    /// <summary>
    /// Bonus applied when the worker is fully verified (e.g. +0.3).
    /// </summary>
    [Precision(5, 2)]
    public required decimal VerificationBonus { get; set; }

    /// <summary>
    /// Multiplier based on how many times the profile was viewed in the last 30 days.
    /// </summary>
    [Precision(5, 2)]
    public required decimal ViewCountMultiplier { get; set; }

    /// <summary>
    /// Multiplier based on demand for this occupation in the worker's location (High = 1.5, Medium = 1.2, Low = 1.0).
    /// </summary>
    [Precision(5, 2)]
    public required decimal LocationDemandMultiplier { get; set; }

    /// <summary>
    /// Multiplier reserved for active hiring/request demand signals.
    /// </summary>
    [Precision(5, 2)]
    public decimal ActiveRequestMultiplier { get; set; } = 1m;

    /// <summary>
    /// Final computed score = (BaseScore + VerificationBonus) * ExperienceMultiplier * ViewCountMultiplier * LocationDemandMultiplier.
    /// </summary>
    [Precision(5, 2)]
    public required decimal FinalScore { get; set; }

    /// <summary>
    /// Suggested hourly rate derived from the final score and occupation base rate.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public required decimal SuggestedHourlyRate { get; set; }

    /// <summary>
    /// Whether this row is the current ranking score for the profile occupation.
    /// </summary>
    public bool IsCurrent { get; set; } = true;

    /// <summary>
    /// Version of the scoring configuration used for this calculation.
    /// </summary>
    public string CalculationVersion { get; set; } = string.Empty;

    /// <summary>
    /// Serialized contribution details for composable scoring rules.
    /// </summary>
    public string RuleBreakdownJson { get; set; } = "[]";

    /// <summary>
    /// Timestamp of the last score recalculation.
    /// </summary>
    public required DateTime LastCalculated { get; set; }
}
