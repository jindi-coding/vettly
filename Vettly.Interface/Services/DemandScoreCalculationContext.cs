// <copyright file="DemandScoreCalculationContext.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto.Configuration;
    using Vettly.Entities;

    /// <summary>
    /// Immutable input passed to each demand score rule.
    /// </summary>
    public class DemandScoreCalculationContext
    {
        /// <summary>
        /// The worker's occupation profile record being scored.
        /// </summary>
        public required ProfileOccupationEntity ProfileOccupation { get; init; }

        /// <summary>
        /// Platform-level demand scoring configuration values (weights, thresholds, etc.).
        /// </summary>
        public required DemandScoring Settings { get; init; }

        /// <summary>
        /// The UTC timestamp at which this score calculation was initiated.
        /// </summary>
        public required DateTime CalculatedAt { get; init; }

        /// <summary>
        /// Number of profile views recorded for this occupation within the scoring window.
        /// </summary>
        public int RecentProfileViews { get; init; }

        /// <summary>
        /// Number of location unlock events for this occupation within the scoring window.
        /// </summary>
        public int RecentLocationUnlocks { get; init; }

        /// <summary>
        /// Number of hire requests currently in an active or pending state for this occupation.
        /// </summary>
        public int ActiveRequestCount { get; init; }

        /// <summary>
        /// Normalized 0–100 reputation score from the reputation engine; 0 when the worker has no ratings.
        /// </summary>
        public decimal WorkerReputationScore { get; init; }
    }
}
