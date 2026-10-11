// <copyright file="VerificationCheckEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Individual check executed as part of a verification request.
    /// </summary>
    [Table("VerificationCheck")]
    public class VerificationCheckEntity : BaseEntity
    {
        public int VerificationRequestId { get; set; }

        [ForeignKey(nameof(VerificationRequestId))]
        public virtual required VerificationRequestEntity VerificationRequest { get; set; }

        public VerificationType VerificationType { get; set; }

        public VerificationStatus Status { get; set; } = VerificationStatus.Submitted;

        public VerificationProviderType ProviderType { get; set; } = VerificationProviderType.Manual;

        public string? ProviderReferenceId { get; set; }

        public string? SummaryResult { get; set; }

        public string? FailureReason { get; set; }

        public DateTime? StartedAt { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}
