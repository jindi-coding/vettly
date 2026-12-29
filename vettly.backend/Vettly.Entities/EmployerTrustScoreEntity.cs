// <copyright file="EmployerTrustScoreEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using Vettly.Entities.Account;
    using Vettly.Entities.Common;

    /// <summary>
    /// Aggregated trust score for an employer, calculated from worker-to-employer ratings.
    /// Breaks down into individual scoring dimensions and a final composite score.
    /// </summary>
    public class EmployerTrustScoreEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the employer profile this score belongs to.
        /// </summary>
        public int EmployerProfileId { get; set; }

        /// <summary>
        /// Average overall rating score received from workers.
        /// </summary>
        public decimal AverageRatingScore { get; set; }

        /// <summary>
        /// Score reflecting the employer's reliability in making payments on time.
        /// </summary>
        public decimal PaymentReliabilityScore { get; set; }

        /// <summary>
        /// Score reflecting the quality of communication by the employer.
        /// </summary>
        public decimal CommunicationScore { get; set; }

        /// <summary>
        /// Score reflecting the quality of working conditions offered by the employer.
        /// </summary>
        public decimal WorkConditionsScore { get; set; }

        /// <summary>
        /// Score reflecting the employer's respect and professionalism toward workers.
        /// </summary>
        public decimal RespectProfessionalismScore { get; set; }

        /// <summary>
        /// Score indicating how often workers would accept another engagement from this employer.
        /// </summary>
        public decimal WouldWorkAgainScore { get; set; }

        /// <summary>
        /// Score based on the proportion of engagements completed successfully.
        /// </summary>
        public decimal CompletedEngagementScore { get; set; }

        /// <summary>
        /// Penalty applied for unresolved disputes raised against this employer.
        /// </summary>
        public decimal DisputePenaltyScore { get; set; }

        /// <summary>
        /// Final composite trust score derived from all individual dimension scores.
        /// </summary>
        public decimal FinalEmployerTrustScore { get; set; }

        /// <summary>
        /// UTC timestamp of the most recent score recalculation.
        /// </summary>
        public DateTime LastCalculatedDate { get; set; }

        /// <summary>
        /// Navigation property to the employer profile.
        /// </summary>
        public EmployerProfileEntity EmployerProfile { get; set; } = null!;
    }
}
