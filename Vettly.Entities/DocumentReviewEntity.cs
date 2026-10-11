// <copyright file="DocumentReviewEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Captures an admin review action against a submitted worker document.
    /// </summary>
    [Table("DocumentReview")]
    public class DocumentReviewEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the profile document that was reviewed.
        /// </summary>
        public int ProfileDocumentId { get; set; }

        /// <summary>
        /// Navigation property to the reviewed profile document.
        /// </summary>
        [ForeignKey(nameof(ProfileDocumentId))]
        public virtual required ProfileDocumentEntity ProfileDocument { get; set; }

        /// <summary>
        /// The document status before this review action was applied.
        /// </summary>
        public required VerificationStatus FromStatus { get; set; }

        /// <summary>
        /// The document status after this review action was applied.
        /// </summary>
        public required VerificationStatus ToStatus { get; set; }

        /// <summary>
        /// Application user ID of the admin who performed this review.
        /// </summary>
        public required string ReviewerId { get; set; }

        /// <summary>
        /// Additional notes recorded by the reviewer.
        /// </summary>
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// Reason provided by the reviewer if the document was rejected.
        /// </summary>
        public string RejectionReason { get; set; } = string.Empty;

        /// <summary>
        /// UTC timestamp when the review was performed.
        /// </summary>
        public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;
    }
}
