// <copyright file="RatingCriteriaScoreEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using Vettly.Entities.Common;

    /// <summary>
    /// Stores the score awarded for one specific criterion within a rating.
    /// </summary>
    public class RatingCriteriaScoreEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the parent rating record.
        /// </summary>
        public int RatingId { get; set; }

        /// <summary>
        /// Short code identifying the scoring criterion (e.g. "communication", "punctuality").
        /// </summary>
        public required string CriteriaCode { get; set; }

        /// <summary>
        /// Human-readable display name of the criterion.
        /// </summary>
        public required string CriteriaName { get; set; }

        /// <summary>
        /// Score awarded for this criterion (typically 1–5).
        /// </summary>
        public decimal Score { get; set; }

        /// <summary>
        /// Weighting factor applied to this criterion when computing the overall score (default 1).
        /// </summary>
        public decimal Weight { get; set; } = 1m;

        /// <summary>
        /// Navigation property to the parent rating.
        /// </summary>
        public RatingEntity Rating { get; set; } = null!;
    }
}
