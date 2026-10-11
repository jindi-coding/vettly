// <copyright file="VerificationAuditLogEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Immutable audit entry for provider and manual verification actions.
    /// </summary>
    [Table("VerificationAuditLog")]
    public class VerificationAuditLogEntity : BaseEntity
    {
        public int? VerificationRequestId { get; set; }

        [ForeignKey(nameof(VerificationRequestId))]
        public virtual VerificationRequestEntity? VerificationRequest { get; set; }

        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public VerificationType VerificationType { get; set; }

        public string Action { get; set; } = string.Empty;

        public VerificationStatus? FromStatus { get; set; }

        public VerificationStatus? ToStatus { get; set; }

        public string ActorUserId { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    }
}
