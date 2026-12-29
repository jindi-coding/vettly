// <copyright file="VerificationEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Represents an occupation-level worker verification check and its latest review outcome.
    /// </summary>
    [Table("Verification")]
    public class VerificationEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the profile-occupation this verification is scoped to.
        /// </summary>
        public int ProfileOccupationId { get; set; }

        /// <summary>
        /// Navigation property to the profile-occupation being verified.
        /// </summary>
        [ForeignKey(nameof(ProfileOccupationId))]
        public virtual required ProfileOccupationEntity ProfileOccupation { get; set; }

        /// <summary>
        /// The kind of verification check performed (e.g. BackgroundCheck, IdentityCheck).
        /// </summary>
        public required VerificationType Type { get; set; }

        /// <summary>
        /// Current outcome status of the verification check.
        /// </summary>
        public required VerificationStatus Status { get; set; }

        /// <summary>
        /// Optional free-text notes from the reviewing admin.
        /// </summary>
        public string? Notes { get; set; } = string.Empty;

        /// <summary>
        /// Application user ID of the admin who last reviewed this verification.
        /// </summary>
        public string ReviewedByAdminId { get; set; } = string.Empty;

        /// <summary>
        /// UTC timestamp of the most recent review; null if not yet reviewed.
        /// </summary>
        public DateTime? ReviewedAt { get; set; }

        /// <summary>
        /// Reason provided by the admin if this verification was rejected.
        /// </summary>
        public string RejectionReason { get; set; } = string.Empty;

        /// <summary>
        /// Full audit trail of status transitions for this verification.
        /// </summary>
        public virtual ICollection<VerificationHistoryEntity> History { get; set; } = [];
    }
}
