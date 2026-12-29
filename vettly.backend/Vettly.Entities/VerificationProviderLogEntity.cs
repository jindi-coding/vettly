// <copyright file="VerificationProviderLogEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Secure provider interaction log containing references and sanitized summaries only.
    /// </summary>
    [Table("VerificationProviderLog")]
    public class VerificationProviderLogEntity : BaseEntity
    {
        public int VerificationRequestId { get; set; }

        [ForeignKey(nameof(VerificationRequestId))]
        public virtual required VerificationRequestEntity VerificationRequest { get; set; }

        public VerificationProviderType ProviderType { get; set; }

        public string ProviderReferenceId { get; set; } = string.Empty;

        public string? ProviderRequestId { get; set; }

        public string? ProviderTransactionId { get; set; }

        public string Operation { get; set; } = string.Empty;

        public int? HttpStatusCode { get; set; }

        public decimal? RemainingCredits { get; set; }

        public string Summary { get; set; } = string.Empty;

        public string? FailureReason { get; set; }

        public bool WasSuccessful { get; set; }

        public string ActorUserId { get; set; } = string.Empty;

        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    }
}
