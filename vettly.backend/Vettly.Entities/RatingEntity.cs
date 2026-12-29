// <copyright file="RatingEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Stores a single rating event from one party to another following a completed engagement.
    /// Supports both worker-to-employer and employer-to-worker directions.
    /// </summary>
    public class RatingEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the hire request this rating relates to.
        /// </summary>
        public int HireRequestId { get; set; }

        /// <summary>
        /// Foreign key to the monthly review cycle in which this rating was submitted; null for one-time engagements.
        /// </summary>
        public int? ReviewCycleId { get; set; }

        /// <summary>
        /// Application user ID of the user who submitted this rating.
        /// </summary>
        public required string ReviewerUserId { get; set; }

        /// <summary>
        /// Application user ID of the user being rated.
        /// </summary>
        public required string RevieweeUserId { get; set; }

        /// <summary>
        /// Profile type of the reviewer (Worker or Employer).
        /// </summary>
        public ReputationProfileType ReviewerType { get; set; }

        /// <summary>
        /// Profile type of the person being reviewed (Worker or Employer).
        /// </summary>
        public ReputationProfileType RevieweeType { get; set; }

        /// <summary>
        /// Composite overall score derived from the individual criteria scores.
        /// </summary>
        public decimal OverallScore { get; set; }

        /// <summary>
        /// Indicates whether this is a worker-to-employer or employer-to-worker rating.
        /// </summary>
        public RatingDirection Direction { get; set; }

        /// <summary>
        /// Current moderation/workflow status of this rating.
        /// </summary>
        public RatingStatus Status { get; set; } = RatingStatus.Submitted;

        /// <summary>
        /// UTC timestamp when the rating was submitted.
        /// </summary>
        public DateTime SubmittedDate { get; set; }

        /// <summary>
        /// Whether this rating is visible to the rated party and on public profiles.
        /// </summary>
        public bool IsVisible { get; set; } = true;

        /// <summary>
        /// Whether this rating was submitted against a confirmed, completed engagement.
        /// </summary>
        public bool IsVerifiedEngagement { get; set; } = true;

        /// <summary>
        /// Navigation property to the hire request.
        /// </summary>
        public HireRequestEntity HireRequest { get; set; } = null!;

        /// <summary>
        /// Navigation property to the monthly review cycle, if applicable.
        /// </summary>
        public EngagementReviewCycleEntity? ReviewCycle { get; set; }

        /// <summary>
        /// The written review text associated with this rating.
        /// </summary>
        public ReviewEntity? Review { get; set; }

        /// <summary>
        /// Individual criterion scores that make up the overall rating.
        /// </summary>
        public ICollection<RatingCriteriaScoreEntity> CriteriaScores { get; set; } = [];

        /// <summary>
        /// Disputes raised against this rating.
        /// </summary>
        public ICollection<ReviewDisputeEntity> Disputes { get; set; } = [];
    }
}
