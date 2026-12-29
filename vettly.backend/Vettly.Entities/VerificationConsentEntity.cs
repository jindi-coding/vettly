// <copyright file="VerificationConsentEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Consent captured before executing a verification check.
    /// </summary>
    [Table("VerificationConsent")]
    public class VerificationConsentEntity : BaseEntity
    {
        public int? VerificationRequestId { get; set; }

        [ForeignKey(nameof(VerificationRequestId))]
        public virtual VerificationRequestEntity? VerificationRequest { get; set; }

        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public VerificationType VerificationType { get; set; }

        public string ConsentType { get; set; } = string.Empty;

        public DateTime ConsentDate { get; set; } = DateTime.UtcNow;

        public string UserIp { get; set; } = string.Empty;

        public string UserAgent { get; set; } = string.Empty;

        public string TermsVersion { get; set; } = string.Empty;

        public string ConsentReference { get; set; } = string.Empty;
    }
}
