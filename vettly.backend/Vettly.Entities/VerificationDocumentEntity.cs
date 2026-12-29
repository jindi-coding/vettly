// <copyright file="VerificationDocumentEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Document metadata linked to a provider-agnostic verification request.
    /// </summary>
    [Table("VerificationDocument")]
    public class VerificationDocumentEntity : BaseEntity
    {
        public int VerificationRequestId { get; set; }

        [ForeignKey(nameof(VerificationRequestId))]
        public virtual required VerificationRequestEntity VerificationRequest { get; set; }

        public int AttachmentId { get; set; }

        [ForeignKey(nameof(AttachmentId))]
        public virtual required AttachmentsEntity Attachment { get; set; }

        public VerificationType VerificationType { get; set; }

        public VerificationStatus Status { get; set; } = VerificationStatus.Uploaded;

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public string? ReviewedByAdminId { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string? Notes { get; set; }

        public string? RejectionReason { get; set; }

        public DateTime? ExpiryDate { get; set; }
    }
}
