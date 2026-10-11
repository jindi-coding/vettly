// <copyright file="VerificationCheckConfigurationRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    public sealed class VerificationCheckConfigurationRequestDto
    {
        public VerificationSubjectType SubjectType { get; set; }

        public VerificationCheckType CheckType { get; set; }

        public VerificationProviderType ProviderType { get; set; }

        public string ProviderReportType { get; set; } = string.Empty;

        public string DisplayLabel { get; set; } = string.Empty;

        public bool IsEnabled { get; set; } = true;

        public bool IsRequired { get; set; } = true;

        public int DisplayOrder { get; set; }

        public int? FreshnessDays { get; set; }

        public int MaxRetries { get; set; } = 3;

        public int CooldownSeconds { get; set; } = 60;

        public bool RequiresCompanyDocumentsSubmitted { get; set; }

        public bool IsBillable { get; set; }
    }
}
