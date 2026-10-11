// <copyright file="ReputationSnapshotEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using Vettly.Entities.Common;

    /// <summary>
    /// Historical point-in-time snapshot of a reputation profile for trend analysis and auditing.
    /// One row is written each time the reputation profile is recalculated.
    /// </summary>
    public class ReputationSnapshotEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the reputation profile this snapshot was taken from.
        /// </summary>
        public int ReputationProfileId { get; set; }

        /// <summary>
        /// UTC date when this snapshot was recorded.
        /// </summary>
        public DateTime SnapshotDate { get; set; }

        /// <summary>
        /// Weighted average rating at the time of the snapshot.
        /// </summary>
        public decimal AverageRating { get; set; }

        /// <summary>
        /// Total number of ratings at the time of the snapshot.
        /// </summary>
        public int TotalRatings { get; set; }

        /// <summary>
        /// Trust score at the time of the snapshot.
        /// </summary>
        public decimal TrustScore { get; set; }

        /// <summary>
        /// Reliability score at the time of the snapshot.
        /// </summary>
        public decimal ReliabilityScore { get; set; }

        /// <summary>
        /// Communication score at the time of the snapshot.
        /// </summary>
        public decimal CommunicationScore { get; set; }

        /// <summary>
        /// Payment reliability score at the time of the snapshot.
        /// </summary>
        public decimal PaymentReliabilityScore { get; set; }

        /// <summary>
        /// Optional JSON blob with additional scoring metadata for the calculation.
        /// </summary>
        public string? CalculationMetadataJson { get; set; }

        /// <summary>
        /// Navigation property to the parent reputation profile.
        /// </summary>
        public ReputationProfileEntity ReputationProfile { get; set; } = null!;
    }
}
