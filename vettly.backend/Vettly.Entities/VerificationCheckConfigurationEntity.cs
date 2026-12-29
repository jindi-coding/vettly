// <copyright file="VerificationCheckConfigurationEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    [Table("VerificationCheckConfiguration")]
    public class VerificationCheckConfigurationEntity : BaseEntity
    {
        public VerificationSubjectType SubjectType { get; set; }

        public VerificationCheckType CheckType { get; set; }

        public VerificationProviderType ProviderType { get; set; }

        public string ProviderReportType { get; set; } = string.Empty;

        public string DisplayLabel { get; set; } = string.Empty;

        public bool IsEnabled { get; set; }

        public bool IsRequired { get; set; }

        public int DisplayOrder { get; set; }

        public int? FreshnessDays { get; set; }

        public int MaxRetries { get; set; }

        public int CooldownSeconds { get; set; }

        public bool RequiresCompanyDocumentsSubmitted { get; set; }

        public bool IsBillable { get; set; }
    }
}
