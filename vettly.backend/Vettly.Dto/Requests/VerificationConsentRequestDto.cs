// <copyright file="VerificationConsentRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    public class VerificationConsentRequestDto
    {
        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public VerificationType VerificationType { get; set; }

        public string ConsentType { get; set; } = string.Empty;

        public string TermsVersion { get; set; } = string.Empty;
    }
}
