// <copyright file="WorkerCertificationEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Records an occupation-specific certification document uploaded by a worker.
    /// The underlying file bytes are stored via the linked AttachmentsEntity.
    /// </summary>
    [Table("WorkerCertification")]
    public class WorkerCertificationEntity : BaseEntity
    {
        /// <summary>FK to the worker's profile record.</summary>
        public int WorkerProfileId { get; set; }

        /// <summary>FK to the stored file attachment.</summary>
        public int AttachmentId { get; set; }

        /// <summary>Technical occupation this certification belongs to, e.g. "electrician".</summary>
        public required string OccupationSlug { get; set; }

        /// <summary>Registry key identifying the certification type, e.g. "wireman-license".</summary>
        public required string CertificationTypeKey { get; set; }

        /// <summary>Human-readable name of the certification, e.g. "Wireman's License".</summary>
        public required string CertificateName { get; set; }

        /// <summary>Authority that issued the certification, e.g. "Dept. of Employment &amp; Labour".</summary>
        public string? IssuingAuthority { get; set; }

        /// <summary>Reference number printed on the certificate, if available.</summary>
        public string? CertificateNumber { get; set; }

        /// <summary>Date the certification was issued.</summary>
        public DateTime? IssueDate { get; set; }

        /// <summary>Date the certification expires; null if it does not expire.</summary>
        public DateTime? ExpiryDate { get; set; }

        /// <summary>Current verification state of this certification document.</summary>
        public CertificationVerificationStatus Status { get; set; } = CertificationVerificationStatus.Uploaded;

        /// <summary>Timestamp when the worker uploaded this document.</summary>
        public DateTime UploadedAt { get; set; }

        /// <summary>Timestamp when an admin verified this document; null if not yet verified.</summary>
        public DateTime? VerifiedAt { get; set; }

        /// <summary>Application user ID of the admin who actioned this document.</summary>
        public string? VerifiedByAdminId { get; set; }

        /// <summary>Notes added by admin during the verification review.</summary>
        public string? VerificationNotes { get; set; }

        [ForeignKey(nameof(WorkerProfileId))]
        public virtual required WorkerProfileEntity WorkerProfile { get; set; }

        [ForeignKey(nameof(AttachmentId))]
        public virtual required AttachmentsEntity Attachment { get; set; }
    }
}
