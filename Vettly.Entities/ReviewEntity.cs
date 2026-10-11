// <copyright file="ReviewEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Stores the written review text associated with a rating.
    /// Supports visibility control and admin moderation workflow.
    /// </summary>
    public class ReviewEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the rating this written review accompanies.
        /// </summary>
        public int RatingId { get; set; }

        /// <summary>
        /// Optional short heading for the review.
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// Full body text of the review.
        /// </summary>
        public required string Comment { get; set; }

        /// <summary>
        /// Whether this review is publicly visible on the reviewee's profile.
        /// </summary>
        public bool IsPublic { get; set; } = true;

        /// <summary>
        /// Granular visibility setting controlling who can see this review.
        /// </summary>
        public ReviewVisibility Visibility { get; set; } = ReviewVisibility.Public;

        /// <summary>
        /// Current moderation state of the review (Pending, Approved, Rejected, Hidden).
        /// </summary>
        public ReviewModerationStatus ModerationStatus { get; set; } = ReviewModerationStatus.Approved;

        /// <summary>
        /// Navigation property to the parent rating.
        /// </summary>
        public RatingEntity Rating { get; set; } = null!;
    }
}
