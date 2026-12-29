// <copyright file="VerificationConsentResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    public class VerificationConsentResponseDto
    {
        public int Id { get; set; }

        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public VerificationType VerificationType { get; set; }

        public string ConsentType { get; set; } = string.Empty;

        public DateTime ConsentDate { get; set; }

        public string TermsVersion { get; set; } = string.Empty;

        public string ConsentReference { get; set; } = string.Empty;
    }
}
