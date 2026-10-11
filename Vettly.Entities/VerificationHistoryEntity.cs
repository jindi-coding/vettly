// <copyright file="VerificationHistoryEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Immutable moderation audit entry for every verification workflow transition.
    /// Applies to both occupation-level verifications and individual document reviews.
    /// </summary>
    [Table("VerificationHistory")]
    public class VerificationHistoryEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the occupation-level verification record, if this entry relates to one.
        /// </summary>
        public int? VerificationId { get; set; }

        /// <summary>
        /// Foreign key to the profile document, if this entry relates to a document review.
        /// </summary>
        public int? ProfileDocumentId { get; set; }

        /// <summary>
        /// Navigation property to the related verification, if applicable.
        /// </summary>
        [ForeignKey(nameof(VerificationId))]
        public virtual VerificationEntity? Verification { get; set; }

        /// <summary>
        /// Navigation property to the related profile document, if applicable.
        /// </summary>
        [ForeignKey(nameof(ProfileDocumentId))]
        public virtual ProfileDocumentEntity? ProfileDocument { get; set; }

        /// <summary>
        /// The status the verification was in before this transition.
        /// </summary>
        public required VerificationStatus FromStatus { get; set; }

        /// <summary>
        /// The status the verification moved to as a result of this action.
        /// </summary>
        public required VerificationStatus ToStatus { get; set; }

        /// <summary>
        /// Application user ID of the admin who performed this review action.
        /// </summary>
        public string ReviewerId { get; set; } = string.Empty;

        /// <summary>
        /// Reason provided by the reviewer if the status was moved to Rejected.
        /// </summary>
        public string RejectionReason { get; set; } = string.Empty;

        /// <summary>
        /// Additional notes recorded by the reviewer.
        /// </summary>
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// UTC timestamp when this review action was performed.
        /// </summary>
        public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;
    }
}
