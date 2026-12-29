// <copyright file="CertificationVerificationEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Account;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Audit record capturing a single admin review action on a worker certification document.
    /// </summary>
    [Table("CertificationVerification")]
    public class CertificationVerificationEntity : BaseEntity
    {
        /// <summary>FK to the worker certification that was reviewed.</summary>
        public int WorkerCertificationId { get; set; }

        /// <summary>Application user ID of the admin who performed the review.</summary>
        public string? ReviewedByAdminUserId { get; set; }

        /// <summary>Certification status before this review action was applied.</summary>
        public CertificationVerificationStatus FromStatus { get; set; }

        /// <summary>Certification status after this review action was applied.</summary>
        public CertificationVerificationStatus ToStatus { get; set; }

        /// <summary>Notes entered by the admin explaining the decision.</summary>
        public string? ReviewNotes { get; set; }

        /// <summary>Timestamp when the admin completed this review.</summary>
        public DateTime? ReviewedDate { get; set; }

        [ForeignKey(nameof(WorkerCertificationId))]
        public virtual required WorkerCertificationEntity WorkerCertification { get; set; }

        [ForeignKey(nameof(ReviewedByAdminUserId))]
        public virtual ApplicationUserEntity? ReviewedByAdmin { get; set; }
    }
}
