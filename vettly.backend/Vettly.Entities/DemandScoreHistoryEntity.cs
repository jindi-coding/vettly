// <copyright file="DemandScoreHistoryEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Vettly.Entities.Common;

/// <summary>
/// Immutable snapshot of each demand score recalculation for ranking audits and trend analysis.
/// </summary>
[Table("DemandScoreHistory")]
public class DemandScoreHistoryEntity : BaseEntity
{
    /// <summary>
    /// Foreign key to the current demand score record; null if the score has since been replaced.
    /// </summary>
    public int? DemandScoreId { get; set; }

    /// <summary>
    /// Navigation property to the associated demand score record.
    /// </summary>
    [ForeignKey(nameof(DemandScoreId))]
    public virtual DemandScoreEntity? DemandScore { get; set; }

    /// <summary>
    /// Foreign key to the profile-occupation this snapshot was calculated for.
    /// </summary>
    public required int ProfileOccupationId { get; set; }

    /// <summary>
    /// Navigation property to the profile-occupation.
    /// </summary>
    [ForeignKey(nameof(ProfileOccupationId))]
    public virtual ProfileOccupationEntity ProfileOccupation { get; set; } = null!;

    /// <summary>
    /// Foreign key to the worker profile.
    /// </summary>
    public required int ProfileId { get; set; }

    /// <summary>
    /// Base score before multipliers were applied at the time of this calculation (0.00–100.00).
    /// </summary>
    [Precision(5, 2)]
    public required decimal BaseScore { get; set; }

    /// <summary>
    /// Additive bonus from profile completeness rules at the time of this calculation.
    /// </summary>
    [Precision(5, 2)]
    public decimal ProfileCompletenessBonus { get; set; }

    /// <summary>
    /// Experience multiplier applied during this calculation.
    /// </summary>
    [Precision(5, 2)]
    public required decimal ExperienceMultiplier { get; set; }

    /// <summary>
    /// Verification bonus applied during this calculation.
    /// </summary>
    [Precision(5, 2)]
    public required decimal VerificationBonus { get; set; }

    /// <summary>
    /// View-count multiplier applied during this calculation.
    /// </summary>
    [Precision(5, 2)]
    public required decimal ViewCountMultiplier { get; set; }

    /// <summary>
    /// Location demand multiplier applied during this calculation.
    /// </summary>
    [Precision(5, 2)]
    public required decimal LocationDemandMultiplier { get; set; }

    /// <summary>
    /// Active request multiplier applied during this calculation (default 1).
    /// </summary>
    [Precision(5, 2)]
    public decimal ActiveRequestMultiplier { get; set; } = 1m;

    /// <summary>
    /// Final computed score resulting from this calculation.
    /// </summary>
    [Precision(5, 2)]
    public required decimal FinalScore { get; set; }

    /// <summary>
    /// Final score from the previous calculation, used to detect significant score changes.
    /// </summary>
    [Precision(5, 2)]
    public decimal PreviousScore { get; set; }

    /// <summary>
    /// Suggested hourly rate derived from the final score at the time of this calculation.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public required decimal SuggestedHourlyRate { get; set; }

    /// <summary>
    /// Version of the scoring configuration used for this calculation.
    /// </summary>
    public string CalculationVersion { get; set; } = string.Empty;

    /// <summary>
    /// Serialised JSON contribution breakdown for composable scoring rules.
    /// </summary>
    public string RuleBreakdownJson { get; set; } = "[]";

    /// <summary>
    /// UTC timestamp when this calculation was performed.
    /// </summary>
    public required DateTime CalculatedAt { get; set; }

    /// <summary>
    /// Short description of what triggered this recalculation (e.g. "ProfileUpdated", "Scheduled").
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Identity (user or system job) that triggered this recalculation.
    /// </summary>
    public string CalculatedBy { get; set; } = string.Empty;
}
