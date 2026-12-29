// <copyright file="ProfileDocumentEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Links a worker profile to an uploaded verification document and its review state.
    /// </summary>
    [Table("ProfileDocument")]
    public class ProfileDocumentEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the worker profile that owns this document.
        /// </summary>
        public int ProfileId { get; set; }

        /// <summary>
        /// Foreign key to the stored file attachment.
        /// </summary>
        public int AttachmentId { get; set; }

        /// <summary>
        /// Navigation property to the worker profile.
        /// </summary>
        [ForeignKey(nameof(ProfileId))]
        public virtual required WorkerProfileEntity Profile { get; set; }

        /// <summary>
        /// Navigation property to the stored file attachment.
        /// </summary>
        [ForeignKey(nameof(AttachmentId))]
        public virtual required AttachmentsEntity Attachment { get; set; }

        /// <summary>
        /// Category of the uploaded document (e.g. Identity, DrivingLicense).
        /// </summary>
        public required DocumentType DocumentType { get; set; }

        /// <summary>
        /// Current review status of the document.
        /// </summary>
        public VerificationStatus Status { get; set; } = VerificationStatus.Submitted;

        /// <summary>
        /// UTC timestamp when the worker submitted this document.
        /// </summary>
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// When the document expires; null if it does not expire.
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// When an admin reviewed this document; null if not yet reviewed.
        /// </summary>
        public DateTime? ReviewedAt { get; set; }

        /// <summary>
        /// Application user ID of the admin who reviewed this document.
        /// </summary>
        public string? ReviewedByAdminId { get; set; }

        /// <summary>
        /// Reason provided by the admin if the document was rejected.
        /// </summary>
        public string RejectionReason { get; set; } = string.Empty;

        /// <summary>
        /// Audit history of all review actions taken on this document.
        /// </summary>
        public virtual ICollection<DocumentReviewEntity> Reviews { get; set; } = [];
    }
}
