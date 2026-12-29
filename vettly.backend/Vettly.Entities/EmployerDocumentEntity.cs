// <copyright file="EmployerDocumentEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Account;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Links an employer profile to an uploaded business verification document and its review state.
    /// </summary>
    [Table("EmployerDocument")]
    public class EmployerDocumentEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the employer profile that uploaded this document.
        /// </summary>
        public int EmployerProfileId { get; set; }

        /// <summary>
        /// Foreign key to the stored file attachment.
        /// </summary>
        public int AttachmentId { get; set; }

        /// <summary>
        /// Category of the uploaded document (e.g. CompanyRegistration, TaxClearance).
        /// </summary>
        public required EmployerDocumentType DocumentType { get; set; }

        /// <summary>
        /// Current review status of this document.
        /// </summary>
        public VerificationStatus Status { get; set; } = VerificationStatus.Submitted;

        /// <summary>
        /// UTC timestamp when the document was uploaded.
        /// </summary>
        public DateTime UploadedAt { get; set; }

        /// <summary>
        /// When the document expires; null if it does not expire.
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// UTC timestamp when an admin reviewed this document; null if not yet reviewed.
        /// </summary>
        public DateTime? ReviewedAt { get; set; }

        /// <summary>
        /// Application user ID of the admin who reviewed this document.
        /// </summary>
        public string? ReviewedByAdminId { get; set; }

        /// <summary>
        /// Reason provided by the admin if the document was rejected.
        /// </summary>
        public string? RejectionReason { get; set; }

        /// <summary>
        /// Navigation property to the employer profile.
        /// </summary>
        [ForeignKey(nameof(EmployerProfileId))]
        public virtual required EmployerProfileEntity EmployerProfile { get; set; }

        /// <summary>
        /// Navigation property to the stored file attachment.
        /// </summary>
        [ForeignKey(nameof(AttachmentId))]
        public virtual required AttachmentsEntity Attachment { get; set; }
    }
}
