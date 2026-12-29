// <copyright file="EngagementReviewCycleEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Represents one monthly review window within a long-running hire engagement.
    /// Each cycle gates rating collection for the period it covers.
    /// </summary>
    public class EngagementReviewCycleEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the hire request this cycle belongs to.
        /// </summary>
        public int HireRequestId { get; set; }

        /// <summary>
        /// Sequential cycle number within the engagement (1-based).
        /// </summary>
        public int CycleNumber { get; set; }

        /// <summary>
        /// UTC start date of this review cycle.
        /// </summary>
        public DateTime CycleStartDate { get; set; }

        /// <summary>
        /// UTC end date of this review cycle.
        /// </summary>
        public DateTime CycleEndDate { get; set; }

        /// <summary>
        /// Deadline by which ratings must be submitted for this cycle.
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Current state of the review cycle (Pending, Open, Closed).
        /// </summary>
        public ReviewCycleStatus Status { get; set; } = ReviewCycleStatus.Pending;

        /// <summary>
        /// Navigation property to the associated hire request.
        /// </summary>
        public HireRequestEntity HireRequest { get; set; } = null!;

        /// <summary>
        /// Ratings submitted during this review cycle.
        /// </summary>
        public ICollection<RatingEntity> Ratings { get; set; } = [];
    }
}
