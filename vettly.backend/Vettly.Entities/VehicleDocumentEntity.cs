// <copyright file="VehicleDocumentEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Links a vehicle to an uploaded verification document (e.g. insurance, roadworthy) and its review state.
    /// </summary>
    [Table("VehicleDocument")]
    public class VehicleDocumentEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the vehicle this document belongs to.
        /// </summary>
        public int VehicleId { get; set; }

        /// <summary>
        /// Foreign key to the stored file attachment.
        /// </summary>
        public int AttachmentId { get; set; }

        /// <summary>
        /// Category of the uploaded vehicle document (e.g. Insurance, LicenseDisk, Roadworthy).
        /// </summary>
        public required VehicleDocumentType DocumentType { get; set; }

        /// <summary>
        /// Current review status of the document.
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
        /// Navigation property to the vehicle.
        /// </summary>
        [ForeignKey(nameof(VehicleId))]
        public virtual VehicleEntity Vehicle { get; set; } = null!;

        /// <summary>
        /// Navigation property to the stored file attachment.
        /// </summary>
        [ForeignKey(nameof(AttachmentId))]
        public virtual AttachmentsEntity Attachment { get; set; } = null!;
    }
}
