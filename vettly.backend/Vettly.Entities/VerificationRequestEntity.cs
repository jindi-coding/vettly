// <copyright file="VerificationRequestEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Provider-agnostic verification request for a worker, employer, company, or vehicle subject.
    /// </summary>
    [Table("VerificationRequest")]
    public class VerificationRequestEntity : BaseEntity
    {
        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public VerificationType VerificationType { get; set; }

        public VerificationStatus Status { get; set; } = VerificationStatus.Submitted;

        public VerificationProviderType ProviderType { get; set; } = VerificationProviderType.Manual;

        public VerificationCheckType? CheckType { get; set; }

        public string? ProviderReportType { get; set; }

        public string? ProviderMode { get; set; }

        public string? ProviderReferenceId { get; set; }

        public string IdempotencyKey { get; set; } = string.Empty;

        public string? NormalizedIdentityHash { get; set; }

        public string? BiometricReferenceHash { get; set; }

        public string? IdentityLast4 { get; set; }

        public string? ProviderStatus { get; set; }

        public string? ProviderRequestId { get; set; }

        public string? ProviderTransactionId { get; set; }

        public string? RequestJson { get; set; }

        public string? ResponseJson { get; set; }

        public decimal? ConfidenceScore { get; set; }

        public decimal? ProviderRemainingCredits { get; set; }

        public int? ProviderHttpStatusCode { get; set; }

        public int RetryCount { get; set; }

        public string? SummaryResult { get; set; }

        public string? FailureReason { get; set; }

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        public DateTime? CompletedAt { get; set; }

        public DateTime? VerifiedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public bool IsManualReview { get; set; }

        /// <summary>
        /// The Home Affairs alive/deceased fact for this check, populated only on
        /// <see cref="VerificationCheckType.AliveDeathStatus"/> rows produced by the combined
        /// <c>home_affairs_real_time_idv</c> identity-and-alive check. This is independent of
        /// <see cref="Status"/>: a deceased result is a successfully completed check, not a failed one.
        /// </summary>
        public LifeStatus? LifeStatus { get; set; }

        /// <summary>The Home Affairs recorded date of death, when <see cref="LifeStatus"/> is <see cref="Enums.LifeStatus.Deceased"/>.</summary>
        public DateTime? DeceasedDate { get; set; }

        public virtual ICollection<VerificationCheckEntity> Checks { get; set; } = [];

        public virtual ICollection<VerificationConsentEntity> Consents { get; set; } = [];

        public virtual ICollection<VerificationAuditLogEntity> AuditLogs { get; set; } = [];
    }
}
