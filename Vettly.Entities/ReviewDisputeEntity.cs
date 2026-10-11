// <copyright file="ReviewDisputeEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Records a dispute raised against a rating by either party; tracked and resolved by admin.
    /// </summary>
    public class ReviewDisputeEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the rating being disputed.
        /// </summary>
        public int RatingId { get; set; }

        /// <summary>
        /// Application user ID of the user who raised the dispute.
        /// </summary>
        public required string RaisedByUserId { get; set; }

        /// <summary>
        /// Short category or reason code for the dispute (e.g. "Inaccurate", "Inappropriate").
        /// </summary>
        public required string Reason { get; set; }

        /// <summary>
        /// Detailed description of why the rating is being disputed.
        /// </summary>
        public required string Description { get; set; }

        /// <summary>
        /// Current status of the dispute (Open, UnderReview, Resolved, Dismissed).
        /// </summary>
        public DisputeStatus Status { get; set; } = DisputeStatus.Open;

        /// <summary>
        /// Application user ID of the admin assigned to review this dispute.
        /// </summary>
        public string? AdminReviewerId { get; set; }

        /// <summary>
        /// Decision made by the admin (e.g. "Upheld", "Dismissed", "Edited").
        /// </summary>
        public string? AdminDecision { get; set; }

        /// <summary>
        /// Notes entered by the admin during review.
        /// </summary>
        public string? AdminNotes { get; set; }

        /// <summary>
        /// UTC timestamp when the dispute was resolved; null if still open.
        /// </summary>
        public DateTime? ResolvedDate { get; set; }

        /// <summary>
        /// Navigation property to the disputed rating.
        /// </summary>
        public RatingEntity Rating { get; set; } = null!;
    }
}
