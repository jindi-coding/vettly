// <copyright file="ReputationProfileEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Aggregated reputation profile for a worker or employer, updated after every rating event.
    /// Holds running averages and dimensional scores used in platform trust calculations.
    /// </summary>
    public class ReputationProfileEntity : BaseEntity
    {
        /// <summary>
        /// Application user ID this reputation profile belongs to.
        /// </summary>
        public required string UserId { get; set; }

        /// <summary>
        /// Foreign key to the associated worker or employer profile record; null for user-level aggregation.
        /// </summary>
        public int? ProfileId { get; set; }

        /// <summary>
        /// Whether this profile aggregates worker or employer reputation data.
        /// </summary>
        public ReputationProfileType ProfileType { get; set; }

        /// <summary>
        /// Weighted average of all rating scores received.
        /// </summary>
        public decimal AverageRating { get; set; }

        /// <summary>
        /// Total number of ratings that contributed to this profile.
        /// </summary>
        public int TotalRatings { get; set; }

        /// <summary>
        /// Dimensional score reflecting reliability in fulfilling commitments.
        /// </summary>
        public decimal ReliabilityScore { get; set; }

        /// <summary>
        /// Dimensional score reflecting quality of communication.
        /// </summary>
        public decimal CommunicationScore { get; set; }

        /// <summary>
        /// Dimensional score reflecting professionalism displayed during engagements.
        /// </summary>
        public decimal ProfessionalismScore { get; set; }

        /// <summary>
        /// Dimensional score reflecting payment reliability (relevant for employers).
        /// </summary>
        public decimal PaymentReliabilityScore { get; set; }

        /// <summary>
        /// Dimensional score reflecting the proportion of engagements completed successfully.
        /// </summary>
        public decimal CompletionScore { get; set; }

        /// <summary>
        /// Final composite trust score derived from all dimensions.
        /// </summary>
        public decimal TrustScore { get; set; }

        /// <summary>
        /// UTC timestamp of the most recent score recalculation.
        /// </summary>
        public DateTime LastCalculatedDate { get; set; }

        /// <summary>
        /// Historical point-in-time snapshots for trend analysis.
        /// </summary>
        public ICollection<ReputationSnapshotEntity> Snapshots { get; set; } = [];
    }
}
